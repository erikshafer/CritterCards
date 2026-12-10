using CritterCards.Singles;
using Marten;
using JasperFx.Events;

namespace CritterCards.TradeIns;

/// <summary>The listings a stack names, each fetched for writing: one stream for each listing, however many lines name it.</summary>
public sealed record StackListings(IReadOnlyDictionary<Guid, IEventStream<Listing>> Streams);

/// <summary>
/// What a trade-in does, however the shop pays for it: it fetches the listings a stack names, says why the stack is
/// refused if it is, takes the stack onto its listings, and works out what the shop pays for it.
/// </summary>
public static class TradeIn
{
    /// <summary>A trade-in line's listing id.</summary>
    public static Guid ListingIdOf(TradeInLine line) =>
        Listing.IdFor(line.Game, line.Card, line.Set, line.Finish, line.Condition);

    /// <summary>Fetches every listing the stack names in one round trip.</summary>
    public static async Task<StackListings> Fetch(
        IReadOnlyList<TradeInLine> lines, IDocumentSession session, CancellationToken cancellation = default)
    {
        var listingIds = lines.Select(ListingIdOf).Distinct().ToList();
        if (listingIds.Count == 0)
            return new StackListings(new Dictionary<Guid, IEventStream<Listing>>());

        var streams = await session.Events.FetchManyForWriting<Listing>(listingIds, cancellation);
        return new StackListings(streams.ToDictionary(stream => stream.Id));
    }

    /// <summary>
    /// Why the stack is refused, or null if it is not. One line that would be refused refuses the whole stack. A
    /// listing's price is its own, or for a listing the stack opens, its first line's.
    /// </summary>
    public static string? RefusalOf(IReadOnlyList<TradeInLine> lines, StackListings listings)
    {
        if (lines.Count == 0)
            return "A trade-in must have at least one line.";

        foreach (var line in lines)
        {
            if (!Games.All.Contains(line.Game))
                return $"The shop does not sell {line.Game}.";
            if (line.Price <= 0m)
                return "A price must be more than zero.";
            if (line.Count < 1)
                return "A count must be at least one.";
        }

        var prices = new Dictionary<Guid, decimal>();
        foreach (var line in lines)
        {
            var listingId = ListingIdOf(line);
            var price = listings.Streams[listingId].Aggregate?.Price ?? prices.GetValueOrDefault(listingId, line.Price);
            if (line.Price != price)
                return $"This listing is priced at {price}; a trade-in line must be too.";
            prices[listingId] = price;
        }

        return null;
    }

    /// <summary>
    /// Appends one SinglesTradedIn for each line to its listing's stream, opening any listing not yet stocked, and
    /// returns how many cards the stack holds. Nothing is saved here.
    /// </summary>
    public static int Buy(Guid tradeInId, IReadOnlyList<TradeInLine> lines, StackListings listings)
    {
        foreach (var line in lines)
        {
            var listingId = ListingIdOf(line);
            listings.Streams[listingId].AppendOne(new SinglesTradedIn(
                listingId,
                line.Game,
                line.Card,
                line.Set,
                line.Finish,
                line.Condition,
                line.Price,
                line.Count,
                tradeInId));
        }

        return lines.Sum(line => line.Count);
    }

    /// <summary>
    /// What the shop pays for a stack at a trade-in rate: for each card, the rate's share of its line's price, rounded
    /// down to the cent.
    /// </summary>
    public static decimal Pays(IReadOnlyList<TradeInLine> lines, decimal rate) =>
        lines.Sum(line => Math.Floor(line.Price * rate * 100m) / 100m * line.Count);
}
