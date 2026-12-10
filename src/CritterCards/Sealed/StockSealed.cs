using Marten;

namespace CritterCards.Sealed;

/// <summary>Slice 5: the clerk stocks sealed product, opening a sealed listing or adding to its count.</summary>
public sealed record StockSealed(
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

public sealed record SealedStocked(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

public static class StockSealedHandler
{
    public static async Task Handle(
        StockSealed command, IDocumentSession session, CancellationToken cancellation = default)
    {
        if (!Games.All.Contains(command.Game))
            throw new Refused($"The shop does not sell {command.Game}.");
        if (command.Price <= 0m)
            throw new Refused("A price must be more than zero.");
        if (command.Count < 1)
            throw new Refused("A count must be at least one.");

        var sealedListingId = SealedListing.IdFor(command.Game, command.Set, command.Kind);
        var stream = await session.Events.FetchForWriting<SealedListing>(sealedListingId, cancellation);

        if (stream.Aggregate is { } listing && listing.Price != command.Price)
            throw new Refused($"This sealed listing is priced at {listing.Price}; a restock must be too.");

        var stocked = new SealedStocked(
            sealedListingId,
            command.Game,
            command.Set,
            command.Kind,
            command.Price,
            command.Count);

        stream.AppendOne(stocked);
        await session.SaveChangesAsync(cancellation);
    }
}
