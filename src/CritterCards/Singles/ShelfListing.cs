using CritterCards.TradeIns;
using Marten;
using Marten.AspNetCore;
using Marten.Events.Aggregation;
using Wolverine.Http;

namespace CritterCards.Singles;

/// <summary>Slice 2: one listing on the shelf with any left, built from SinglesStocked, SinglesTradedIn and SingleSold.</summary>
public sealed record ShelfListing(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int OnHand);

/// <summary>
/// Keeps the shelf: one ShelfListing for each listing with any left, updated inline, in the same save
/// as the event that changes it. A restock or a trade-in adds its count, a sale takes one off, and the
/// sale of the last copy takes the listing off the shelf until it is restocked or traded in.
/// </summary>
public sealed class ShelfProjection : SingleStreamProjection<ShelfListing, Guid>
{
    public static ShelfListing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Card, stocked.Set, stocked.Finish, stocked.Condition, stocked.Price, stocked.Count);

    public static ShelfListing Create(SinglesTradedIn tradedIn) =>
        new(tradedIn.ListingId, tradedIn.Game, tradedIn.Card, tradedIn.Set, tradedIn.Finish, tradedIn.Condition, tradedIn.Price, tradedIn.Count);

    public static ShelfListing Apply(SinglesStocked stocked, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand + stocked.Count };

    public static ShelfListing Apply(SinglesTradedIn tradedIn, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand + tradedIn.Count };

    public static ShelfListing Apply(SingleSold sold, ShelfListing listing) =>
        listing with { OnHand = listing.OnHand - 1 };

    public static bool ShouldDelete(SingleSold sold, ShelfListing listing) => listing.OnHand <= 1;
}

/// <summary>Slice 2's view as a clerk asks for it, and as the endpoint GET /shelf answers it.</summary>
public static class ShelfEndpoint
{
    /// <summary>
    /// The shelf: each listing with any left, in order of game, then card, so each game's listings come together.
    /// Marten streams the listings' JSON straight from the store to the response.
    /// </summary>
    [WolverineGet("/shelf")]
    public static StreamMany<ShelfListing> Get(IQuerySession session) =>
        new(session.Query<ShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Card));
}
