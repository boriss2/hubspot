# HubSpot.Client

A typed .NET client for the HubSpot CRM API. The HTTP client classes themselves are
generated from HubSpot's OpenAPI specs via [NSwag](https://github.com/RicoSuter/NSwag)
(see `gen-hubspot.sh` in the repo root); this package adds the pieces a real
application needs on top: authentication, dependency injection, retry/resilience,
cursor-based pagination, webhook signature validation, and a facade so you never
have to reference the generated namespaces directly.

## Usage

```csharp
using HubSpot.Client.DependencyInjection;

services.AddHubSpot(options =>
{
    options.AccessToken = Environment.GetEnvironmentVariable("HUBSPOT_TOKEN");
});

var hubSpot = provider.GetRequiredService<HubSpot.Client.HubSpotClient>();

await foreach (var contact in hubSpot.Crm.Contacts.ListAllAsync())
{
    Console.WriteLine(contact.Id);
}
```

See `samples/HubSpot.Sample` in the repository for a complete runnable example.

## Facade

`HubSpotClient.Crm.{Notes,Contacts,Companies,Deals,Associations,Tickets,Products,
LineItems,Quotes,Calls,Emails,Meetings,Tasks,Leads,Records,Owners,Properties,
Pipelines,Schemas}` and `HubSpotClient.Oauth` expose everything — the underlying generated clients live
in separate namespaces per API group (`HubSpot.CRM.Notes`, `HubSpot.CRM.Contacts`,
etc.) that most consumers should never need to reference directly.
