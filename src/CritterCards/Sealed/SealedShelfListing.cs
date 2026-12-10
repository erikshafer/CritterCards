namespace CritterCards.Sealed;

/// <summary>Slice 6: one sealed listing on the shelf with any left, built from SealedStocked and SealedSold.</summary>
public sealed record SealedShelfListing(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int OnHand);
