using Marten;

namespace CritterCards.Singles;

/// <summary>Slice 1: the clerk stocks singles, opening a listing or adding to its count.</summary>
public sealed record StockSingles(
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

public sealed record SinglesStocked(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

public static class StockSinglesHandler
{
    public static async Task Handle(
        StockSingles command, IDocumentSession session, CancellationToken cancellation = default)
    {
        if (!Games.All.Contains(command.Game))
            throw new Refused($"The shop does not sell {command.Game}.");
        if (command.Price <= 0m)
            throw new Refused("A price must be more than zero.");
        if (command.Count < 1)
            throw new Refused("A count must be at least one.");

        var listingId = Listing.IdFor(
            command.Game, command.Card, command.Set, command.Finish, command.Condition);
        var stream = await session.Events.FetchForWriting<Listing>(listingId, cancellation);

        if (stream.Aggregate is { } listing && listing.Price != command.Price)
            throw new Refused($"This listing is priced at {listing.Price}; a restock must be too.");

        var stocked = new SinglesStocked(
            listingId,
            command.Game,
            command.Card,
            command.Set,
            command.Finish,
            command.Condition,
            command.Price,
            command.Count);

        stream.AppendOne(stocked);
        await session.SaveChangesAsync(cancellation);
    }
}
