# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A .NET solution providing a typed HubSpot CRM API client. The low-level HTTP clients are generated from HubSpot's public OpenAPI specs via NSwag; `src/HubSpot.Client` wraps them with auth, DI registration, retry/resilience, cursor pagination, webhook signature validation, and a facade (`HubSpotClient`) so consumers never touch the generated namespaces directly.

## Commands

```bash
# Regenerate the NSwag clients (downloads fresh specs, regenerates all 20)
./gen-hubspot.sh
# Regenerate against a specific catalog file or API version
VERSION=2026-09 ./gen-hubspot.sh apispecs.json

# Build / test / pack
dotnet build HubSpot.sln
dotnet test HubSpot.sln
dotnet pack src/HubSpot.Client/HubSpot.Client.csproj -c Release -o ./nupkg

# Run a single test (xUnit)
dotnet test tests/HubSpot.Client.Tests --filter "FullyQualifiedName~OAuthTokenProviderTests"

# Run the sample (needs a real HubSpot private-app token)
HUBSPOT_TOKEN=<token> dotnet run --project samples/HubSpot.Sample

# Run integration tests against a real HubSpot account (skip cleanly without a token)
HUBSPOT_TOKEN=<token> dotnet test tests/HubSpot.Client.IntegrationTests
```

`VERSION` controls which HubSpot API version is pulled for each API (default `2026-03`; other options seen in `apispecs.json` include `3`, `2025-09`, `2027-03-beta`). "Done" bar for this repo: `dotnet build`/`dotnet test` pass with **zero warnings outside `Generated/`**, and `dotnet pack` produces a `.nupkg`. `src/HubSpot.Client` multi-targets `net8.0;net10.0;net11.0` (test/sample projects stay single-targeted `net8.0` and consume the matching slice via normal MSBuild TFM resolution). A root `global.json` pins the SDK to `11.0.100` — needed since building `net10.0`/`net11.0` outputs requires an SDK new enough to recognize those TFMs; this machine has SDKs ranging from 6.x through 11.x installed.

## Solution layout

```
HubSpot.sln
src/HubSpot.Client/HubSpot.Client.csproj   net8.0, nullable, LangVersion latest, packable (PackageId HubSpot.Client)
  Generated/            NSwag output — build artifact, never hand-edit (see below)
  Auth/                 ITokenProvider, StaticTokenProvider, OAuthTokenProvider, HubSpotAuthHandler
  DependencyInjection/   HubSpotOptions, AddHubSpot
  Paging/                AsyncPager (generic cursor-paging IAsyncEnumerable helper)
  Webhooks/              HubSpotWebhookValidator (v3 signature check)
  HubSpotClient.cs, CrmFacade.cs, *Facade.cs, HubSpotException.cs   the facade layer
tests/HubSpot.Client.Tests/      xUnit; FakeHttpMessageHandler/FakeOauthClient/FakeTimeProvider under TestInfrastructure/; no live calls
tests/HubSpot.Client.IntegrationTests/   xUnit + Xunit.SkippableFact; hits the real HubSpot API via HUBSPOT_TOKEN, [SkippableFact] + HubSpotIntegrationFixture.SkipIfNoToken() so the suite is a no-op (not a failure) without a token
samples/HubSpot.Sample/           console app; lists first 10 contacts using HUBSPOT_TOKEN
```

## The NSwag generation pipeline (`gen-hubspot.sh`)

1. **`apispecs.json`** — a snapshot of HubSpot's full API catalog (`results[]`, each with a `name`, `group`, and `versions[]`, each carrying an `openApi` URL). Re-fetch manually to pick up new/renamed HubSpot APIs; the script doesn't refresh it itself.
2. For each API listed in the `WANT` array, downloads the spec into `Specs/<Group>.<Name>.json`, **sanitizes `operationId`** (see below), then runs `nswag openapi2csclient` to emit `src/HubSpot.Client/Generated/<Group>.<Name>.cs`.
3. Currently generates 20 clients: `Notes`, `Contacts`, `Companies`, `Deals`, `Associations`, `Crm Owners` (→ `CrmOwners`), `Properties`, `Tickets`, `Products`, `Line Items` (→ `LineItems`), `Quotes`, `Calls`, `Emails`, `Meetings`, `Tasks`, `Leads`, `Pipelines`, `Custom Objects` (→ `CustomObjects`), `Schemas` (all group `CRM`), and `Oauth` (group `Auth`). The catalog select is scoped to `group == "CRM" or group == "Auth"` — several names in `WANT` (e.g. `Meetings`) also exist under other groups (`Scheduler`), and without the group guard the jq select would match both.
5. **Not generated**: `Record Objects` (the newer generic-records API) only has a `2027-03-beta` catalog version, no stable `2026-03` entry — adding it to `WANT` with the default `VERSION` silently produces nothing (the jq select's `.version == $v` filter just finds no match). `Custom Objects` already covers the same generic-records use case at the stable version, so this wasn't pursued further.
4. **`Generated/`** is pure build output under `src/HubSpot.Client/` — never hand-edit it. If a generated file won't compile, fix the NSwag flags (or the spec-preprocessing `jq` step) in `gen-hubspot.sh` and regenerate.

### Two non-obvious fixes already baked into the script — don't regress them

- **`/operationGenerationMode:SingleClientFromOperationId`**: without it, NSwag's default mode splits each spec into multiple class fragments sharing the same forced `/className`, which collide (duplicate fields/constructor, `CS0102`) the moment more than one fragment lands in a real project.
- **operationId sanitization via `jq`** (strips `{`/`}` before the spec reaches nswag): HubSpot's specs embed version-aliased path templates directly into `operationId` (e.g. `delete-/crm/properties/2026-03/{objectType}/{propertyName}_/crm/properties/2025-09/{objectType}/{propertyName}`). `SingleClientFromOperationId` uses `operationId` verbatim as the C# method name, and the literal braces produce invalid identifiers unless stripped first. The resulting generated method names are still long/ugly (e.g. `Get_crm_objects_202603_03_getPageAsync`) — that's expected, not a bug.

## Key conventions baked into the NSwag invocation

- Client classes implement an interface (`/generateClientInterfaces:true`) for DI/mocking — `INotesClient`, `IContactsClient`, etc.
- `HttpClient` is injected (`/injectHttpClient:true`); clients have **no `BaseUrl` property or string constructor** (`/useBaseUrl:false`) — the caller's `HttpClient.BaseAddress` must already be set, and `AddHubSpot` does this.
- JSON (de)serialization uses `System.Text.Json`.
- Nullable reference types are on (`/generateNullableReferenceTypes:true`).
- Each generated file defines its **own** `ApiException`/`ApiException<T>`, scoped to that file's namespace — there's no shared exception base across API groups. The facade translates these into a single `HubSpotException` via one small catch site per group (see `*Facade.cs`), not reflection.
- Each generated file already self-suppresses CS1591 and the nullable-warning set via its own `#pragma warning disable` block — don't add project-level `NoWarn` for `Generated/`; hand-written code needs real XML doc comments instead since `GenerateDocumentationFile` is on project-wide.

## Facade shape

`HubSpotClient.Crm.{Notes,Contacts,Companies,Deals,Associations,Tickets,Products,LineItems,Quotes,Calls,Emails,Meetings,Tasks,Leads}` are "thick" wrappers (cursor paging via `AsyncPager` + exception translation — all 14 share the identical `Get..._getPageAsync(after, archived, associations, limit, properties, propertiesWithHistory, ct)` → `CollectionResponseSimplePublicObjectWithAssociationsForwardPaging` shape). `.Crm.Records` is also "thick" (same shape) but generic: it wraps `ICustomObjectsClient`, whose `getPageAsync` takes `objectType` as a runtime parameter instead of a fixed type baked into the endpoint — this is how custom object records (no dedicated generated client of their own) get accessed. `.Crm.Owners`/`.Crm.Properties`/`.Crm.Pipelines`/`.Crm.Schemas` are thin pass-throughs to the generated interface — none of the four are cursor-paginated (Pipelines is scoped per object type, e.g. `Get_..._getAllAsync("deals")`; Schemas lists all custom object type definitions at once; both return a small non-paged list). `HubSpotClient.Oauth` is top-level, not nested under `.Crm` — it's a bootstrap concern, not a CRM resource.

## Adding a new HubSpot API to the pipeline

Add its exact `name` (as it appears in `apispecs.json`) to the `WANT` array in `gen-hubspot.sh`, rerun the script, then wire it into `AddHubSpot` (register the typed client) and, if it needs a facade wrapper, add a `<Name>Facade` under `src/HubSpot.Client/`. The `group` field determines the output filename prefix and C# namespace segment, so two APIs with the same `name` but different `group` won't collide.
