Turn the NSwag-generated HubSpot clients in ./Generated into a reusable .NET class library.

Context
- Generated/*.cs were produced by ./gen-hubspot.sh from Specs/*.json (HubSpot OpenAPI).
  Treat Generated/ as build output: never hand-edit it. Any customization goes in
  partial classes or separate files, so I can re-run the script without losing work.
- Each file has its own namespace: HubSpot.<Group>.<Name>.

Deliverables
1. Solution layout:
   HubSpot.sln
   src/HubSpot.Client/HubSpot.Client.csproj   (net8.0;net10.0, nullable, LangVersion latest)
     Generated/   ← include ../../Generated/**/*.cs via <Compile Include>, or move it here
                    and update gen-hubspot.sh's output path to match
     Auth/  DependencyInjection/  Paging/  Webhooks/
   tests/HubSpot.Client.Tests/                (xUnit)
   samples/HubSpot.Sample/                    (console app)
2. Auth: a DelegatingHandler supporting a private-app token (Bearer) and OAuth access
   tokens with refresh (ITokenProvider abstraction). No secrets in code.
3. DI: services.AddHubSpot(options => { options.AccessToken = ...; options.BaseUrl = "https://api.hubapi.com"; })
   that registers every generated I*Client as a typed HttpClient, with
   Microsoft.Extensions.Http.Resilience standard handler (honor 429 Retry-After).
4. Helpers (hand-written, small): async paging enumerator for `after` cursors
   (IAsyncEnumerable<T>), webhook v3 signature validator (HMAC-SHA256 of
   method+uri+body+timestamp, reject >5 min old), a single HubSpotException
   that wraps NSwag's ApiException.
5. Facade: HubSpotClient exposing .Crm.Contacts, .Crm.Companies, .Crm.Deals, etc.
   so consumers don't need to know the generated namespaces.
6. NuGet-ready csproj metadata (PackageId HubSpot.Client, version 0.1.0,
   README, SourceLink, GenerateDocumentationFile with CS1591 suppressed for Generated/).
7. Tests: unit tests for the auth handler, paging, and signature validator using a
   fake HttpMessageHandler. No live HubSpot calls.
8. Sample: list the first 10 contacts using HUBSPOT_TOKEN from the environment.

Constraints
- If two generated files define conflicting types or the build fails, fix it by
  changing NSwag options in gen-hubspot.sh and regenerating, not by editing Generated/.
  Tell me what you changed.
- Done = `dotnet build` and `dotnet test` pass with zero warnings outside Generated/,
  and `dotnet pack` produces a .nupkg.

Show me the plan first.
