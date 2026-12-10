namespace CritterCards.Credit;

/// <summary>
/// Slice 11: the clerk sells one single at its listing's price, paid from the store credit of the customer whose
/// phone is given. It records the same SingleSold as a counter sale, plus StoreCreditSpent.
/// </summary>
public sealed record SellSingleForCredit(
    Guid ListingId,
    string Phone);

/// <summary>
/// Slice 11: the clerk sells one sealed product at its sealed listing's price, paid from the store credit of the
/// customer whose phone is given. It records the same SealedSold as a counter sale, plus StoreCreditSpent.
/// </summary>
public sealed record SellSealedForCredit(
    Guid SealedListingId,
    string Phone);
