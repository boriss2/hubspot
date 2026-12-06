# HubSpot.Client — Handoff

**Status:** Core library complete, CI green, published to GitHub. All three
done-bars pass: `dotnet build`/`dotnet test` clean (zero warnings outside
`Generated/`), `dotnet pack` produces a `.nupkg`.

**Repo:** https://github.com/boriss2/hubspot (public)
**Last session:** 2026-12-06

## What it is

A typed .NET client for the HubSpot CRM API. Low-level HTTP clients are
generated from HubSpot's OpenAPI specs via NSwag (`gen-hubspot.sh`);
`src/HubSpot.Client` adds auth, DI, retry/resilience, cursor pagination,
webhook signature validation, and a facade (`HubSpotClient`) hiding the
generated namespaces. See `CLAUDE.md` for the detailed architecture — this
doc is about *state and next steps*, not design.

## Coverage (20 generated clients)

Full CRM object facades (`HubSpotClient.Crm.<Name>`, cursor paging + unified
`HubSpotException`): Notes, Contacts, Companies, Deals, Associations,
Tickets, Products, LineItems, Quotes, Calls, Emails, Meetings, Tasks, Leads.

Generic records facade: `Crm.Records.ListAllAsync(objectType, ...)` — works
for any object type including custom objects (no dedicated generated client
needed for those).

Thin pass-throughs (raw generated interface, not paginated): `Crm.Owners`,
`Crm.Properties`, `Crm.Pipelines`, `Crm.Schemas`. Plus `HubSpotClient.Oauth`
(top-level, not under `.Crm`).

**Not covered**: everything outside the CRM + Auth/Oauth groups (Marketing,
CMS, Conversations, Automation, Files, Events, Webhooks, Settings,
Analytics, etc. — see `apispecs.json`'s full group list). Also skipped
within CRM: `Record Objects` (beta-only, no stable `2026-03` version —
`Custom Objects`/`Records` already covers the same use case), and a long
tail of lower-priority CRM APIs (Contracts, Carts, Orders, Invoices,
Discounts, Fees, Taxes, Commerce Payments/Subscriptions, Courses, Services,
Appointments, Listings, Partner Clients/Services, Deal Splits, Forecasts,
Goal Targets, Imports/Exports, Timeline, Users, Lists, Data Quality,
Property Validations — none of these have been requested or investigated).

## Immediate next step: test-account scopes

The HubSpot developer test account's private-app token is missing scopes
for several newer additions. Live integration tests currently fail with
clean `HubSpotException` 403s (not crashes) for:

- `crm.objects.tickets.read`
- `crm.objects.products.read`
- `crm.objects.line_items.read`
- `crm.objects.quotes.read`
- `crm.objects.emails.read`
- `crm.objects.leads.read`
- whatever scope covers `Schemas` (custom object type definitions — likely `crm.schemas.custom.read` or similar, not yet confirmed)

Add these in the test account: **Settings → Integrations → Private Apps →
your app → Scopes**, then re-run:

```bash
HUBSPOT_TOKEN=$(cat ~/.hubspot_token) dotnet test tests/HubSpot.Client.IntegrationTests
```

Everything else (Calls, Meetings, Tasks, Pipelines, Records, Associations,
Contacts, Companies, Deals, Owners, Properties) already passes live.

Note: the private-app token itself was pasted into the chat transcript at
one point during setup — it's stored locally at `~/.hubspot_token` (not in
the repo, gitignored via the usual rules), but consider rotating it from
the Private Apps page ("Rotate" button) since it's not a secret-safe
channel.

## Known gaps / judgment calls made this session

1. **No test for the `Schemas` scope requirement** — found live, not yet
   root-caused to an exact scope name. Whoever adds the scope should note
   which one actually fixed it, for future reference.
2. **Facade asymmetry is intentional, not an oversight**: `Owners`/
   `Properties`/`Pipelines`/`Schemas` are thin pass-throughs (no `ListAllAsync`
   wrapper) because none are cursor-paginated and/or didn't seem to warrant
   the extra wrapper class. If that changes, follow the existing `*Facade.cs`
   pattern exactly (see `NotesFacade.cs` as the template).
3. **`gen-hubspot.sh`'s `WANT` filter is scoped to `group == "CRM" or group
   == "Auth"`** — this was a real bug fix mid-session ("Meetings" exists in
   both `CRM` and `Scheduler` groups; without the group guard, both would
   get generated). Don't drop that guard when adding more APIs outside CRM.
4. **`net8.0;net10.0;net11.0` multi-targeting** depends on this machine
   having all three SDKs installed (confirmed via `dotnet --list-sdks`) and
   `global.json` pinned to `11.0.100`. If building on a machine without
   `net10.0`/`net11.0` SDKs, either install them or drop those TFMs from
   `src/HubSpot.Client/HubSpot.Client.csproj`.
5. **CI workflow requires `workflow` OAuth scope** on whatever token pushes
   to `.github/workflows/*.yml` — hit this once already (`gh auth refresh
   -h github.com -s workflow`, browser device-code flow).
6. A correctness-verification pass and a security-review pass were both run
   against the hand-written code (not the generated clients) earlier in the
   project; all findings from both were fixed and regression-tested. Worth
   re-running both whenever a new facade pattern (not just a mechanical
   copy of the existing 14) gets added.

## Commands cheat sheet

```bash
# Regenerate clients (edit WANT in gen-hubspot.sh first to add APIs)
./gen-hubspot.sh

# Build / test / pack
dotnet build HubSpot.sln
dotnet test HubSpot.sln
dotnet pack src/HubSpot.Client/HubSpot.Client.csproj -c Release -o ./nupkg

# Live integration tests (real HubSpot test account)
HUBSPOT_TOKEN=$(cat ~/.hubspot_token) dotnet test tests/HubSpot.Client.IntegrationTests

# Sample app
HUBSPOT_TOKEN=$(cat ~/.hubspot_token) dotnet run --project samples/HubSpot.Sample
```

## Suggested next steps (not started)

1. Add the missing Private App scopes (see above) and confirm all 20
   integration tests go green.
2. Pick the next batch of CRM APIs to cover, if continuing to expand
   coverage — Carts/Orders/Invoices (commerce) or Imports/Exports would be
   reasonable next candidates depending on what the consuming application
   actually needs.
3. Consider publishing the package to nuget.org if it's meant for broader
   reuse (currently only produces a local `.nupkg` via `dotnet pack`, no
   publish step in CI).
4. Consider a scheduled CI job that re-runs `gen-hubspot.sh` and opens a PR
   if HubSpot's specs changed, to catch upstream drift automatically.
