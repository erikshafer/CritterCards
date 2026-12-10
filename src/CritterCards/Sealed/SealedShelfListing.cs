using Marten;
using Marten.Events.Aggregation;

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

/// <summary>Slice 6's view as a clerk asks for it.</summary>
public static class SealedShelf
{
    /// <summary>The sealed shelf: each sealed listing with any left, under its game, in order of set, then kind.</summary>
    public static async Task<ILookup<string, SealedShelfListing>> ByGame(
        IQuerySession session, CancellationToken cancellation = default)
    {
        var listings = await session.Query<SealedShelfListing>()
            .OrderBy(listing => listing.Game)
            .ThenBy(listing => listing.Set)
            .ThenBy(listing => listing.Kind)
            .ToListAsync(cancellation);

        return listings.ToLookup(listing => listing.Game);
    }
}
