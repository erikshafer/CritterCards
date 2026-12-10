namespace CritterCards.Sealed;

/// <summary>
/// A sealed listing as stocking and selling decide on it: its game, kind and price, set by the SealedStocked
/// that opened it, and how many are on hand. A restock adds its count, and a sale takes one off.
/// </summary>
public sealed record SealedListing(Guid Id, string Game, Kind Kind, decimal Price, int OnHand)
{
    public static SealedListing Create(SealedStocked stocked) =>
        new(stocked.SealedListingId, stocked.Game, stocked.Kind, stocked.Price, stocked.Count);

    public SealedListing Apply(SealedStocked stocked) => this with { OnHand = OnHand + stocked.Count };

    public SealedListing Apply(SealedSold sold) => this with { OnHand = OnHand - 1 };

    /// <summary>
    /// A sealed listing's id, derived from its game, set and kind, so the same three always give the
    /// same id: a name-based UUID, version 5 of RFC 9562, in a namespace of its own.
    /// </summary>
    public static Guid IdFor(string game, string set, Kind kind) =>
        NameBasedId.For(Namespace, $"{game}\n{set}\n{kind}");

    /// <summary>The namespace for sealed listing ids. Fixed for good: changing it changes every sealed listing's id.</summary>
    private static readonly Guid Namespace = new("a236ae13-b38f-4ed9-a590-772e52662d6b");
}
