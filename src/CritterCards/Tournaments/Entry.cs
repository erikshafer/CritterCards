namespace CritterCards.Tournaments;

/// <summary>
/// What a player pays to enter a tournament: a cash fee, or a buy-in of sealed product. One of the two is given, never
/// both: a fee of $0.00 is a free tournament. Make one with <see cref="CashFee"/> or <see cref="BuyInOf"/>.
/// </summary>
public sealed record Entry(decimal? Fee, BuyIn? BuyIn)
{
    /// <summary>An entry paid as a cash fee, in US dollars to the cent.</summary>
    public static Entry CashFee(decimal fee) => new(fee, null);

    /// <summary>An entry paid as a buy-in: a count of one sealed listing, sold at registration as at the counter.</summary>
    public static Entry BuyInOf(Guid sealedListingId, int count) => new(null, new BuyIn(sealedListingId, count));
}

/// <summary>A buy-in: a count of one sealed listing, such as three booster packs for a draft, or one prerelease kit.</summary>
public sealed record BuyIn(Guid SealedListingId, int Count);
