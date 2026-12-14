using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
using CritterCards.Tournaments;
using JasperFx.Events.Projections;
using Marten;
using Weasel.Core;

namespace CritterCards;

/// <summary>
/// How the shop's event store is set up: Marten on PostgreSQL, in its own schema. The shelf and the sealed shelf
/// are kept by inline projections, so each is up to date as soon as a save returns, and so is each customer's store
/// credit. The sales of each day are kept by an async projection, which Marten's async daemon runs after the save.
/// Marten writes JSON in camel case, as the shop's endpoints answer, so a view streamed straight from the store
/// has the same shape as every other answer. An aggregate a handler fetches for writing is kept in the session's
/// identity map, so the inline projection that keeps it reuses it at the save instead of loading it again. Marten 10
/// does that by default; the store says so here because it is safe only while no handler changes an aggregate it
/// fetched, and every handler only appends events.
/// </summary>
public static class EventStore
{
    public const string Schema = "crittercards";

    /// <summary>The event store's options, used by the shop's host and by the specs' own store alike.</summary>
    public static void Configure(StoreOptions options, string connectionString)
    {
        options.Connection(connectionString);
        options.DatabaseSchemaName = Schema;
        options.UseSystemTextJsonForSerialization(casing: Casing.CamelCase);
        options.Events.UseIdentityMapForAggregates = true;

        options.Schema.For<ShelfListing>().Identity(listing => listing.ListingId);
        options.Projections.Add<ShelfProjection>(ProjectionLifecycle.Inline);
        options.Schema.For<SealedShelfListing>().Identity(listing => listing.SealedListingId);
        options.Projections.Add<SealedShelfProjection>(ProjectionLifecycle.Inline);
        options.Projections.Add<SalesByDayProjection>(ProjectionLifecycle.Async);
        options.Schema.For<StoreCredit>().Identity(credit => credit.CustomerId);
        options.Projections.Add<StoreCreditProjection>(ProjectionLifecycle.Inline);
        options.Schema.For<UpcomingTournament>().Identity(tournament => tournament.TournamentId);
        options.Projections.Add<UpcomingTournamentProjection>(ProjectionLifecycle.Inline);
    }

    public static DocumentStore For(string connectionString) =>
        DocumentStore.For(options => Configure(options, connectionString));
}
