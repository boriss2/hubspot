# HubSpot.Client

[![CI](https://github.com/boriss2/hubspot/actions/workflows/ci.yml/badge.svg)](https://github.com/boriss2/hubspot/actions/workflows/ci.yml)

A typed .NET client for the HubSpot CRM API. The low-level HTTP clients are
generated from HubSpot's public OpenAPI specs via [NSwag](https://github.com/RicoSuter/NSwag);
`HubSpot.Client` wraps them with authentication, dependency injection, retry/
resilience, cursor-based pagination, webhook signature validation, and a
facade over 14 CRM objects (notes, contacts, companies, deals, associations,
tickets, products, line items, quotes, calls, emails, meetings, tasks, leads)
plus generic records for custom object types, and thin pass-throughs for
owners, properties, pipelines, and schemas.

```
HubSpot.sln
apispecs.json / Specs/ / gen-hubspot.sh   the NSwag generation pipeline
src/HubSpot.Client/                        the library (Generated/ + hand-written Auth, DI, Paging, Webhooks, facade)
tests/HubSpot.Client.Tests/                 xUnit tests, no live HubSpot calls
tests/HubSpot.Client.IntegrationTests/        opt-in tests against a real HubSpot account (see below)
samples/HubSpot.Sample/                      console app listing the first 10 contacts
```

See [`CLAUDE.md`](CLAUDE.md) for the detailed breakdown of the generation
pipeline, the NSwag fixes it depends on, and the full solution layout — this
file stays intentionally short to avoid drifting out of sync with it.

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

`HubSpotClient.Crm.{Notes,Contacts,Companies,Deals,Associations,Tickets,
Products,LineItems,Quotes,Calls,Emails,Meetings,Tasks,Leads,Records}` are full
wrappers (cursor paging + a unified `HubSpotException`) that hide the generated
`HubSpot.CRM.*` namespaces — `Records` is the generic one: it takes an
`objectType` parameter at call time instead of baking a fixed type into the
endpoint, which is how you work with custom object records. `Crm.Owners`,
`Crm.Properties`, `Crm.Pipelines`, `Crm.Schemas`, and `Oauth` are thin
pass-throughs typed directly as the generated interfaces — using those still
means referencing their own `HubSpot.CRM.*`/`HubSpot.Auth.Oauth` namespaces
for types like their request/response DTOs or `ApiException`.

## Integration tests

`tests/HubSpot.Client.IntegrationTests` makes real calls against a HubSpot
account — point it at a free [HubSpot developer test
account](https://developers.hubspot.com), never production data:

```bash
HUBSPOT_TOKEN=<a-service-key-or-private-app-token> dotnet test tests/HubSpot.Client.IntegrationTests
```

The token needs these scopes to pass the whole suite:

- `crm.objects.{contacts,companies,deals}.{read,write}`
- `crm.objects.owners.read`
- `crm.schemas.contacts.{read,write}`
- `crm.objects.{tickets,products,line_items,quotes,leads}.{read,write}`
- `crm.schemas.custom.read` (schemas)
- `sales-email-read` (emails)

The seeded-record tests create and then archive records in the account.

Every test calls `Skip.IfNot(HasToken, ...)` first, so without `HUBSPOT_TOKEN`
set the whole suite reports as **skipped**, not failed — it's always safe to
run `dotnet test HubSpot.sln` with no token configured.

## Regenerating the clients

```bash
./gen-hubspot.sh                              # regenerate using the default API version
VERSION=2026-09 ./gen-hubspot.sh apispecs.json # pin a different HubSpot API version
```

**Never hand-edit files under `src/HubSpot.Client/Generated/`** — if a
generated file won't compile, fix the NSwag flags (or the spec-preprocessing
step) in `gen-hubspot.sh` and regenerate. See `CLAUDE.md` for why two
non-default NSwag settings are required here.

## Packaging

```bash
dotnet pack src/HubSpot.Client/HubSpot.Client.csproj -c Release -o ./nupkg
```

Produces `HubSpot.Client.<version>.nupkg` + a `.snupkg` symbols package. See
[`src/HubSpot.Client/README.md`](src/HubSpot.Client/README.md) for the
package-level README that ships inside the `.nupkg`.

## Notes

- `src/HubSpot.Client` multi-targets `net8.0;net10.0;net11.0`. Test/sample
  projects stay single-targeted at `net8.0` and consume the matching slice.
- `global.json` pins the SDK to `11.0.100` — required to build `net10.0`/
  `net11.0` outputs; an older SDK won't recognize those TFMs.
