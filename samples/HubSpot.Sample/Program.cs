using HubSpot.Client;
using HubSpot.Client.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

var token = Environment.GetEnvironmentVariable("HUBSPOT_TOKEN")
    ?? throw new InvalidOperationException("Set the HUBSPOT_TOKEN environment variable to a HubSpot private-app token.");

var services = new ServiceCollection();
services.AddHubSpot(options => options.AccessToken = token);

using var provider = services.BuildServiceProvider();
var hubSpot = provider.GetRequiredService<HubSpotClient>();

Console.WriteLine("First 10 contacts:");

// IAsyncEnumerable<T> doesn't ship a built-in Take() on net8.0 without pulling in
// System.Linq.Async just for the sample, so a manual counter does the job.
var count = 0;
await foreach (var contact in hubSpot.Crm.Contacts.ListAllAsync(properties: ["email"]))
{
    var email = contact.Properties.TryGetValue("email", out var value) ? value : "(no email)";
    Console.WriteLine($"{contact.Id}: {email}");

    if (++count >= 10)
        break;
}
