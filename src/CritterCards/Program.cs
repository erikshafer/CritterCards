using CritterCards;
using CritterCards.Tournaments;
using JasperFx;
using JasperFx.Core;
using JasperFx.Events;
using Marten;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Http;
using Wolverine.Marten;

// The shop's host: Marten on PostgreSQL, integrated with Wolverine, which handles commands as messages and as
// HTTP endpoints, and runs Marten's async daemon. The connection string is ConnectionStrings:Marten. A message
// scheduled for later, such as the close of a tournament's registration at its start, is kept in Wolverine's message
// store in PostgreSQL, so it survives a restart. A message whose handler cannot take a stream's lock in time is tried
// again after half a second, 2.5 seconds and 10 seconds, deciding afresh on what was saved, and then moved to the
// dead letter queue. Round 1 of a tournament seats its players by a draw at random.
var builder = WebApplication.CreateBuilder(args);

builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.TryAddSingleton(new Draw());

builder.Services
    .AddMarten(services =>
    {
        var connectionString = services.GetRequiredService<IConfiguration>().GetConnectionString("Marten")
            ?? throw new InvalidOperationException("The shop needs a connection string, ConnectionStrings:Marten.");
        var options = new StoreOptions();
        EventStore.Configure(options, connectionString);
        return options;
    })
    .UseLightweightSessions()
    .IntegrateWithWolverine(integration => integration.UseWolverineManagedEventSubscriptionDistribution = true);

builder.Host.UseWolverine(options =>
{
    options.Policies.AutoApplyTransactions();
    options.Policies.AlwaysMakeScheduledMessagesDurable();
    options.Policies.OnException<StreamLockedException>().RetryWithCooldown(500.Milliseconds(), 2500.Milliseconds(), 10.Seconds());
});
builder.Services.AddWolverineHttp();

var app = builder.Build();

app.MapWolverineEndpoints();

return await app.RunJasperFxCommands(args);

/// <summary>The shop's entry point, public so the specs can start the host with Alba.</summary>
public partial class Program;
