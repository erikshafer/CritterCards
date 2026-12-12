using Marten;
using Marten.AspNetCore;
using Marten.Events.Aggregation;
using Wolverine.Http;

namespace CritterCards.Sealed;

/// <summary>Slice 6: one sealed listing on the shelf with any left, built from SealedStocked and SealedSold.</summary>
public sealed record SealedShelfListing(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int OnHand);

/// <summary>
/// Keeps the sealed shelf: one SealedShelfListing for each sealed listing with any left, updated inline, in the
/// same save as the event that changes it. A restock adds its count, a sale takes one off, and the sale of the
/// last one takes the sealed listing off the shelf until it is restocked.
/// </summary>
public sealed class SealedShelfProjection : SingleStreamProjection<SealedShelfListing, Guid>
{
    public static SealedShelfListing Create(SealedStocked stocked) =>
        new(stocked.SealedListingId, stocked.Game, stocked.Set, stocked.Kind, stocked.Price, stocked.Count);

    public static SealedShelfListing Apply(SealedStocked stocked, SealedShelfListing listing) =>
        listing with { OnHand = listing.OnHand + stocked.Count };

    public static SealedShelfListing Apply(SealedSold sold, SealedShelfListing listing) =>
        listing with { OnHand = listing.OnHand - 1 };

    public static bool ShouldDelete(SealedSold sold, SealedShelfListing listing) => listing.OnHand <= 1;
}

/// <summary>Slice 6's view as a clerk asks for it, and as the endpoint GET /shelf/sealed answers it.</summary>
public static class SealedShelfEndpoint
{
    /// <summary>
    /// The sealed shelf: each sealed listing with any left, in order of game, then set, then kind, so each game's
    /// sealed listings come together. Marten streams the sealed listings' JSON straight from the store to the response.
    /// </summary>
    [WolverineGet("/shelf/sealed")]
    public static StreamMany<SealedShelfListing> Get(IQuerySession session) =>
        new(session.Query<SealedShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Set)
            .ThenBy(listing => listing.Kind));
}
