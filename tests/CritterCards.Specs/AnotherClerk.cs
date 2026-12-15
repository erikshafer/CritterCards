using Marten;
using Marten.Services;
using Npgsql;

namespace CritterCards.Specs;

/// <summary>
/// Another clerk's command, made at the same moment as a spec's own. It writes its events and is saved only once a
/// session of the spec's act is waiting on it. So the act is sure to start while the other command is still open, and
/// to lose the race to it. On a stream already there, Records holds the stream, as a sale does, and the act waits to
/// take it. On a stream not yet there, there is no stream to hold, so Starts writes its first events and keeps them
/// uncommitted, and the act, which saw no stream, waits at its save.
/// </summary>
public sealed class AnotherClerk : IAsyncDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly Func<Task> save;
    private readonly IAsyncDisposable[] held;
    private readonly Task saved;

    private AnotherClerk(Func<Task> save, params IAsyncDisposable[] held)
    {
        this.save = save;
        this.held = held;
        saved = SaveOnceTheActWaits();
    }

    /// <summary>Records on a stream already there, holding the stream until the events are saved.</summary>
    public static async Task<AnotherClerk> Records<TAggregate>(Guid streamId, params object[] events)
        where TAggregate : class
    {
        var session = SpecStore.Store.LightweightSession();
        var stream = await session.Events.FetchForExclusiveWriting<TAggregate>(streamId);
        stream.AppendMany(events);
        return new AnotherClerk(() => session.SaveChangesAsync(), session);
    }

    /// <summary>Starts a stream not yet there, its first events written but not committed until the act waits.</summary>
    public static async Task<AnotherClerk> Starts<TAggregate>(Guid streamId, params object[] events)
        where TAggregate : class
    {
        var connection = new NpgsqlConnection(SpecStore.ConnectionString);
        await connection.OpenAsync();
        var transaction = await connection.BeginTransactionAsync();
        var session = SpecStore.Store.LightweightSession(SessionOptions.ForTransaction(transaction));
        var stream = await session.Events.FetchForWriting<TAggregate>(streamId);
        stream.AppendMany(events);
        await session.SaveChangesAsync();
        return new AnotherClerk(() => transaction.CommitAsync(), session, transaction, connection);
    }

    /// <summary>Waits until the other clerk's events are saved.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await saved;
        }
        finally
        {
            foreach (var resource in held)
                await resource.DisposeAsync();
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
                throw new TimeoutException($"No session waited on the other clerk within {Patience.TotalSeconds} seconds.");
            await Task.Delay(TimeSpan.FromMilliseconds(20));
        }

        await save();
    }
}
