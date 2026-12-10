using Marten;
using Testcontainers.PostgreSql;

namespace CritterCards.Specs;

/// <summary>
/// The event store the specs run against: a PostgreSQL container that Testcontainers starts in
/// Docker once per spec run and removes at its end. Specs that use it run one at a time, and each
/// starts from an empty store: no events, and no documents the projections keep.
/// </summary>
public static class SpecStore
{
    public const string Image = "postgres:19.0";
    public const string NotInParallelKey = "event store";

    private static PostgreSqlContainer? postgres;
    private static DocumentStore? store;

    public static string ConnectionString =>
        postgres?.GetConnectionString() ?? throw new InvalidOperationException("The PostgreSQL container has not started.");

    public static DocumentStore Store =>
        store ?? throw new InvalidOperationException("The PostgreSQL container has not started.");

    [Before(TestSession)]
    public static async Task StartPostgres()
    {
        postgres = new PostgreSqlBuilder(Image).Build();
        await postgres.StartAsync();
        store = EventStore.For(postgres.GetConnectionString());
    }

    [After(TestSession)]
    public static async Task StopPostgres()
    {
        store?.Dispose();
        if (postgres is not null)
            await postgres.DisposeAsync();
    }

    public static async Task Empty()
    {
        await Store.Advanced.Clean.DeleteAllEventDataAsync();
        await Store.Advanced.Clean.DeleteAllDocumentsAsync();
    }

    public static async Task Given(Guid streamId, params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.Append(streamId, events);
        await session.SaveChangesAsync();
    }

    public static async Task<IReadOnlyList<object>> EventsOf(Guid streamId)
    {
        await using var session = Store.QuerySession();
        var events = await session.Events.FetchStreamAsync(streamId);
        return events.Select(e => e.Data).ToList();
    }

    public static async Task<int> EventCount()
    {
        await using var session = Store.QuerySession();
        return await session.Events.QueryAllRawEvents().CountAsync();
    }
}
