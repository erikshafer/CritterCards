using Marten;

namespace CritterCards.Singles;

/// <summary>Slice 3: the clerk sells one copy from a listing, at the listing's price.</summary>
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);

public static class SellSingleHandler
{
    public static async Task Handle(
        SellSingle command, IDocumentSession session, TimeProvider clock, CancellationToken cancellation = default)
    {
        var stream = await session.Events.FetchForWriting<Listing>(command.ListingId, cancellation);

        if (stream.Aggregate is not { } listing)
            throw new Refused("That listing was never stocked.");
        if (listing.OnHand < 1)
            throw new Refused("None are left on that listing.");

        stream.AppendOne(new SingleSold(listing.Id, listing.Game, listing.Price, clock.GetUtcNow()));
        await session.SaveChangesAsync(cancellation);
    }
}
