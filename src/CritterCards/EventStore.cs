using Marten;

namespace CritterCards;

/// <summary>How the shop's event store is set up: Marten on PostgreSQL, in its own schema.</summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options =>
        {
            options.Connection(connectionString);
            options.DatabaseSchemaName = Schema;
        });
}
