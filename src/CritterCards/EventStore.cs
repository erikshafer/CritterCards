using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf is kept by an inline
/// projection, so it is up to date as soon as a save returns. The sales of each day are kept by an async projection,
/// which Marten's async daemon runs after the save.
/// </summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options =>
        {
            options.Connection(connectionString);
            options.DatabaseSchemaName = Schema;

            options.Schema.For<ShelfListing>().Identity(listing => listing.ListingId);
            options.Projections.Add<ShelfProjection>(ProjectionLifecycle.Inline);
            options.Projections.Add<SalesByDayProjection>(ProjectionLifecycle.Async);
        });
}
