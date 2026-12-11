using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events.Projections;
using Marten;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf and the sealed shelf
/// are kept by inline projections, so each is up to date as soon as a save returns, and so is each customer's store
/// credit. The sales of each day are kept by an async projection, which Marten's async daemon runs after the save.
/// </summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    /// <summary>The event store's options, used by the shop's host and by the specs' own store alike.</summary>
    public static void Configure(StoreOptions options, string connectionString)
    {
        options.Connection(connectionString);
        options.DatabaseSchemaName = Schema;

        options.Schema.For<ShelfListing>().Identity(listing => listing.ListingId);
        options.Projections.Add<ShelfProjection>(ProjectionLifecycle.Inline);
        options.Schema.For<SealedShelfListing>().Identity(listing => listing.SealedListingId);
        options.Projections.Add<SealedShelfProjection>(ProjectionLifecycle.Inline);
        options.Projections.Add<SalesByDayProjection>(ProjectionLifecycle.Async);
        options.Schema.For<StoreCredit>().Identity(credit => credit.CustomerId);
        options.Projections.Add<StoreCreditProjection>(ProjectionLifecycle.Inline);
    }

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options => Configure(options, connectionString));
}
