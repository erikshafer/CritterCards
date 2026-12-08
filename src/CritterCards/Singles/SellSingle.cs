namespace CritterCards.Singles;

/// <summary>Slice 3: the clerk sells one copy from a listing, at the listing's price.</summary>
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);
