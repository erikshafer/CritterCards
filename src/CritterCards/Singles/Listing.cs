using CritterCards.TradeIns;

namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking, selling and trade-ins decide on it: its game and price, set by the SinglesStocked or
/// SinglesTradedIn that opened it, and how many are on hand. A restock or a trade-in adds its count, and a sale
/// takes one off.
/// </summary>
public sealed record Listing(Guid Id, string Game, decimal Price, int OnHand)
{
    public static Listing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Price, stocked.Count);

    public static Listing Create(SinglesTradedIn tradedIn) =>
        new(tradedIn.ListingId, tradedIn.Game, tradedIn.Price, tradedIn.Count);

    public Listing Apply(SinglesStocked stocked) => this with { OnHand = OnHand + stocked.Count };

    public Listing Apply(SinglesTradedIn tradedIn) => this with { OnHand = OnHand + tradedIn.Count };

    public Listing Apply(SingleSold sold) => this with { OnHand = OnHand - 1 };

    /// <summary>
    /// A listing's id, derived from its game, card, set, finish and condition, so the same five
    /// always give the same id: a name-based UUID, version 5 of RFC 9562.
    /// </summary>
    public static Guid IdFor(string game, string card, string set, Finish finish, Condition condition) =>
        NameBasedId.For(Namespace, $"{game}\n{card}\n{set}\n{finish}\n{condition}");

    /// <summary>The namespace for listing ids. Fixed for good: changing it changes every listing's id.</summary>
    private static readonly Guid Namespace = new("6f1c2d8e-4b7a-4e0b-9c3d-2a5e8f1b7c40");
}
