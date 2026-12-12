using CritterCards.TradeIns;
using JasperFx.Events;

namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking, selling and trade-ins decide on it: its game and price, set by the SinglesStocked or
/// SinglesTradedIn that opened it, and how many are on hand. A restock or a trade-in adds its count, and a sale
/// takes one off.
/// </summary>
public sealed record Listing(Guid Id, string Game, decimal Price, int OnHand)
{
    /// <summary>
    /// The listing after one more of its events. Marten folds a listing's stream with it, event by event, starting
    /// from an empty listing, so the event that opens a listing sets its id, game and price, and no later one does.
    /// </summary>
    public Listing Evolve(IEvent e) => e.Data switch
    {
        SinglesStocked stocked =>
            OpenedBy(stocked.ListingId, stocked.Game, stocked.Price) with { OnHand = OnHand + stocked.Count },
        SinglesTradedIn tradedIn =>
            OpenedBy(tradedIn.ListingId, tradedIn.Game, tradedIn.Price) with { OnHand = OnHand + tradedIn.Count },
        SingleSold => this with { OnHand = OnHand - 1 },
        _ => this,
    };

    /// <summary>This listing, opened with an id, a game and a price if no event has opened it yet.</summary>
    private Listing OpenedBy(Guid id, string game, decimal price) =>
        Game is null ? this with { Id = id, Game = game, Price = price } : this;

    /// <summary>
    /// A listing's id, derived from its game, card, set, finish and condition, so the same five
    /// always give the same id: a name-based UUID, version 5 of RFC 9562.
    /// </summary>
    public static Guid IdFor(string game, string card, string set, Finish finish, Condition condition) =>
        NameBasedId.For(Namespace, $"{game}\n{card}\n{set}\n{finish}\n{condition}");

    /// <summary>The namespace for listing ids. Fixed for good: changing it changes every listing's id.</summary>
    private static readonly Guid Namespace = new("6f1c2d8e-4b7a-4e0b-9c3d-2a5e8f1b7c40");
}
