using Marten;

namespace CritterCards.Sealed;

/// <summary>Slice 7: the clerk sells one sealed product from a sealed listing, at the listing's price.</summary>
public sealed record SellSealed(Guid SealedListingId);

public sealed record SealedSold(
    Guid SealedListingId,
    string Game,
    Kind Kind,
    decimal Price,
    DateTimeOffset SoldAt);

public static class SellSealedHandler
{
    public static async Task Handle(
        SellSealed command, IDocumentSession session, TimeProvider clock, CancellationToken cancellation = default)
    {
        var stream = await session.Events.FetchForWriting<SealedListing>(command.SealedListingId, cancellation);

        if (stream.Aggregate is not { } listing)
            throw new Refused("That sealed listing was never stocked.");
        if (listing.OnHand < 1)
            throw new Refused("None are left on that sealed listing.");

        stream.AppendOne(new SealedSold(listing.Id, listing.Game, listing.Kind, listing.Price, clock.GetUtcNow()));
        await session.SaveChangesAsync(cancellation);
    }
}
