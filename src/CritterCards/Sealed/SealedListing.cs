using JasperFx.Events;

namespace CritterCards.Sealed;

/// <summary>
/// A sealed listing as stocking and selling decide on it: its game, kind and price, set by the SealedStocked
/// that opened it, and how many are on hand. A restock adds its count, and a sale takes one off.
/// </summary>
public sealed record SealedListing(Guid Id, string Game, Kind Kind, decimal Price, int OnHand)
{
    /// <summary>
    /// The sealed listing after one more of its events. Marten folds a sealed listing's stream with it, event by event,
    /// starting from an empty sealed listing, so the event that opens a sealed listing sets its id, game, kind and
    /// price, and no later one does.
    /// </summary>
    public SealedListing Evolve(IEvent e) => e.Data switch
    {
        SealedStocked stocked =>
            OpenedBy(stocked.SealedListingId, stocked.Game, stocked.Kind, stocked.Price)
                with { OnHand = OnHand + stocked.Count },
        SealedSold => this with { OnHand = OnHand - 1 },
        _ => this,
    };

    /// <summary>This sealed listing, opened with an id, a game, a kind and a price if no event has opened it yet.</summary>
    private SealedListing OpenedBy(Guid id, string game, Kind kind, decimal price) =>
        Game is null ? this with { Id = id, Game = game, Kind = kind, Price = price } : this;

    /// <summary>
    /// A sealed listing's id, derived from its game, set and kind, so the same three always give the
    /// same id: a name-based UUID, version 5 of RFC 9562, in a namespace of its own.
    /// </summary>
    public static Guid IdFor(string game, string set, Kind kind) =>
        NameBasedId.For(Namespace, $"{game}\n{set}\n{kind}");

    /// <summary>The namespace for sealed listing ids. Fixed for good: changing it changes every sealed listing's id.</summary>
    private static readonly Guid Namespace = new("a236ae13-b38f-4ed9-a590-772e52662d6b");
}
