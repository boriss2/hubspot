# HubSpot.Client

A typed .NET client for the HubSpot CRM API. The low-level HTTP clients are
generated from HubSpot's public OpenAPI specs via [NSwag](https://github.com/RicoSuter/NSwag);
`HubSpot.Client` wraps them with authentication, dependency injection, retry/
resilience, cursor-based pagination, webhook signature validation, and a
facade so consumers never have to touch the generated namespaces directly.

## Repository layout

```
HubSpot.sln
apispecs.json              HubSpot's full API catalog (name/group/version -> OpenAPI spec URL)
gen-hubspot.sh              downloads specs + runs NSwag to (re)generate the clients
Specs/                      downloaded OpenAPI specs, one per API group/name
src/HubSpot.Client/
  Generated/                 NSwag output - build artifact, never hand-edited
  Auth/                       ITokenProvider, StaticTokenProvider, OAuthTokenProvider, HubSpotAuthHandler
  DependencyInjection/         HubSpotOptions, AddHubSpot
  Paging/                      AsyncPager - generic cursor-paging IAsyncEnumerable helper
  Webhooks/                    HubSpotWebhookValidator - v3 signature validation
  HubSpotClient.cs, CrmFacade.cs, *Facade.cs, HubSpotException.cs
tests/HubSpot.Client.Tests/   xUnit tests, no live HubSpot calls
samples/HubSpot.Sample/        console app listing the first 10 contacts
```

## Getting started

```bash
dotnet build HubSpot.sln
dotnet test HubSpot.sln
HUBSPOT_TOKEN=<your-private-app-token> dotnet run --project samples/HubSpot.Sample
```

```csharp
using HubSpot.Client;
using HubSpot.Client.DependencyInjection;

services.AddHubSpot(options => options.AccessToken = Environment.GetEnvironmentVariable("HUBSPOT_TOKEN"));

var hubSpot = provider.GetRequiredService<HubSpotClient>();

await foreach (var contact in hubSpot.Crm.Contacts.ListAllAsync())
    Console.WriteLine(contact.Id);
```

`HubSpotClient.Crm.{Notes,Contacts,Companies,Deals,Associations,Owners,Properties}`
and `HubSpotClient.Oauth` cover the generated clients — the `HubSpot.CRM.*`/
`HubSpot.Auth.Oauth` namespaces underneath are implementation detail.

## Regenerating the clients

```bash
./gen-hubspot.sh                              # regenerate using the default API version
VERSION=2026-09 ./gen-hubspot.sh apispecs.json # pin a different HubSpot API version
```

`gen-hubspot.sh` downloads each API listed in its `WANT` array into `Specs/`,
sanitizes a HubSpot spec quirk (see below), and runs `nswag openapi2csclient`
to emit `src/HubSpot.Client/Generated/<Group>.<Name>.cs`. **Never hand-edit
files under `Generated/`** — if a generated file won't compile, fix the NSwag
flags (or the spec-preprocessing step) in `gen-hubspot.sh` and regenerate.

Two non-obvious fixes are already baked into the script:

- `/operationGenerationMode:SingleClientFromOperationId` — NSwag's default
  mode splits each spec into multiple class fragments that all share the same
  forced class name, which fails to compile (`CS0102`, duplicate
  fields/constructor) once more than one fragment is in the same project.
- An inline `jq` step that strips `{`/`}` from every `operationId` before
  nswag sees it — HubSpot's specs embed version-aliased path templates
  directly into `operationId` (including the literal `{param}` braces), and
  `SingleClientFromOperationId` uses `operationId` verbatim as the C# method
  name, so the braces would otherwise produce invalid identifiers.

## Packaging

```bash
dotnet pack src/HubSpot.Client/HubSpot.Client.csproj -c Release -o ./nupkg
```

Produces `HubSpot.Client.<version>.nupkg` + a `.snupkg` symbols package. See
[`src/HubSpot.Client/README.md`](src/HubSpot.Client/README.md) for the
package-level README that ships inside the `.nupkg`.

## Notes

- Targets `net8.0` only (not multi-targeted to `net10.0`) — adjust
  `<TargetFramework>` in `src/HubSpot.Client/HubSpot.Client.csproj` if/when a
  newer .NET SDK is available.
- `global.json` pins the SDK to `8.0.409` for reproducible builds.
