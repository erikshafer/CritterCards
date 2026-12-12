using Marten;
using Npgsql;

namespace CritterCards.Specs;

/// <summary>
/// Another clerk's sale, made at the same moment as a spec's own. It holds the stream it records on, as a sale does,
/// appends its events, and is saved only once a session of the spec's act is waiting on it. So the act is sure to
/// start while the other sale is still open, and to lose the race to it.
/// </summary>
public sealed class AnotherClerk : IAsyncDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly IDocumentSession session;
    private readonly Task saved;

    private AnotherClerk(IDocumentSession session)
    {
        this.session = session;
        saved = SaveOnceTheActWaits();
    }

    /// <summary>Starts another clerk's sale on a stream, holding the stream until the sale is saved.</summary>
    public static async Task<AnotherClerk> Records<TAggregate>(Guid streamId, params object[] events)
        where TAggregate : class
    {
        var session = SpecStore.Store.LightweightSession();
        var stream = await session.Events.FetchForExclusiveWriting<TAggregate>(streamId);
        stream.AppendMany(events);
        return new AnotherClerk(session);
    }

    /// <summary>Waits until the other clerk's sale is saved.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await saved;
        }
        finally
        {
            await session.DisposeAsync();
        }
    }

    private async Task SaveOnceTheActWaits()
    {
        await using var connection = new NpgsqlConnection(SpecStore.ConnectionString);
        await connection.OpenAsync();
        await using var waiting = new NpgsqlCommand("select count(*) from pg_locks where not granted", connection);

        var deadline = DateTimeOffset.UtcNow + Patience;
        while ((long)(await waiting.ExecuteScalarAsync())! == 0)
        {
            if (DateTimeOffset.UtcNow > deadline)
                throw new TimeoutException($"No session waited on the other clerk's sale within {Patience.TotalSeconds} seconds.");
            await Task.Delay(TimeSpan.FromMilliseconds(20));
        }

        await session.SaveChangesAsync();
    }
}
