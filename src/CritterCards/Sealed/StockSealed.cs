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
