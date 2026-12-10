namespace CritterCards.Sealed;

/// <summary>Slice 7: the clerk sells one sealed product from a sealed listing, at the listing's price.</summary>
public sealed record SellSealed(Guid SealedListingId);

public sealed record SealedSold(
    Guid SealedListingId,
    string Game,
    Kind Kind,
    decimal Price,
    DateTimeOffset SoldAt);
