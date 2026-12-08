namespace CritterCards.Singles;

/// <summary>Slice 2: one listing on the shelf with any left, built from SinglesStocked and SingleSold.</summary>
public sealed record ShelfListing(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int OnHand);
