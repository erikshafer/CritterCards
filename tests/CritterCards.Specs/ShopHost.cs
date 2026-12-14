using Alba;
using CritterCards.Tournaments;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCards.Specs;

/// <summary>
/// The shop's host as the specs run it: started once per spec run with Alba, on the PostgreSQL container SpecStore
/// starts, with a clock stopped at Now and a draw that seats round 1 in reverse order of registration. Wolverine runs
/// in solo mode, with no external transports. It keeps its message store in PostgreSQL, so a handler can schedule a
/// message for later, as scheduling a tournament schedules the close of its registration. Solo mode also starts the
/// agents a node runs, so the host runs Marten's async daemon for today's sales; the specs of today's sales pause it
/// and then run a daemon of their own, since two on one store would race on its progress.
/// </summary>
public sealed class ShopHost : IAsyncInitializer, IAsyncDisposable
{
    /// <summary>The time the host's clock is stopped at: 4 PM UTC on 10 December 2026.</summary>
    public static readonly DateTimeOffset Now = new(2026, 12, 10, 16, 0, 0, TimeSpan.Zero);

    public IAlbaHost Host { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        JasperFxEnvironment.AutoStartHost = true;

        Host = await AlbaHost.For<Program>(builder =>
        {
            builder.UseSetting("ConnectionStrings:Marten", SpecStore.ConnectionString);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(new FixedClock(Now));
                services.RemoveAll<Draw>();
                services.AddSingleton<Draw>(new InReverseOrder());
                services.DisableAllExternalWolverineTransports();
                services.RunWolverineInSoloMode();
            });
        });
    }

    public async ValueTask DisposeAsync()
    {
        if (Host is not null)
            await Host.DisposeAsync();
    }

    /// <summary>
    /// A draw that seats round 1 in reverse order of registration, so a spec can say what round 1's tables are, and a
    /// handler that skipped the draw would pair them otherwise.
    /// </summary>
    private sealed class InReverseOrder : Draw
    {
        public override IReadOnlyList<Guid> Seat(IReadOnlyList<Guid> players) => [.. players.Reverse()];
    }

    /// <summary>A clock stopped at one time, so a spec can say when something happened.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
