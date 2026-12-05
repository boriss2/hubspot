# HubSpot.Client

A typed .NET client for the HubSpot CRM API. The low-level HTTP clients are
generated from HubSpot's public OpenAPI specs via [NSwag](https://github.com/RicoSuter/NSwag);
`HubSpot.Client` wraps them with authentication, dependency injection, retry/
resilience, cursor-based pagination, webhook signature validation, and a
facade over the most commonly used clients (notes, contacts, companies,
deals, associations).

```
HubSpot.sln
apispecs.json / Specs/ / gen-hubspot.sh   the NSwag generation pipeline
src/HubSpot.Client/                        the library (Generated/ + hand-written Auth, DI, Paging, Webhooks, facade)
tests/HubSpot.Client.Tests/                 xUnit tests, no live HubSpot calls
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

`HubSpotClient.Crm.{Notes,Contacts,Companies,Deals,Associations}` are full
wrappers (cursor paging + a unified `HubSpotException`) that hide the
generated `HubSpot.CRM.*` namespaces. `Crm.Owners`, `Crm.Properties`, and
`Oauth` are thin pass-throughs typed directly as the generated
`ICrmOwnersClient`/`IPropertiesClient`/`IOauthClient` interfaces — using
those three still means referencing their `HubSpot.CRM.CrmOwners` /
`HubSpot.CRM.Properties` / `HubSpot.Auth.Oauth` namespaces for types like
their request/response DTOs or `ApiException`.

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

- Targets `net8.0` only (not multi-targeted to `net10.0`) — adjust
  `<TargetFramework>` in `src/HubSpot.Client/HubSpot.Client.csproj` if/when a
  newer .NET SDK is available.
- `global.json` pins the SDK to `8.0.409` for reproducible builds.
