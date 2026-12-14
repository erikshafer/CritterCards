using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// The tournaments the specs of chapter 4 run, and their players. Friday Thicket starts at 7:00 PM on Friday
/// 18 December 2026 at the shop, which is 01:00 UTC on 19 December, with a $10.00 cash fee. Wildwood Draft starts at
/// the same time, with a buy-in of 3 Wildwood booster packs, $5.00 each.
/// </summary>
public static class FridayNight
{
    public static readonly Guid FridayThicketId = new("0f1d4c2e-5b6a-4f7e-9c3d-2a1b0e9f8d71");

    public static readonly Guid WildwoodDraftId = new("6c2e8a41-3d5f-4b9a-8e07-1f4c6d2b9a53");

    /// <summary>7:00 PM on Friday 18 December 2026 at the shop.</summary>
    public static readonly DateTimeOffset StartsAt = new(2026, 12, 19, 1, 0, 0, TimeSpan.Zero);

    public static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    public static readonly Entry TenDollars = Entry.CashFee(10.00m);

    public static readonly Entry ThreePacks = Entry.BuyInOf(WildwoodPack, 3);

    /// <summary>The players, each by a phone and the name they give.</summary>
    public static readonly (string Phone, string Name)[] Players =
    [
        ("555-0142", "Robin"),
        ("555-0177", "Sam"),
        ("555-0123", "Alex"),
        ("555-0164", "Jordan"),
        ("555-0188", "Casey"),
        ("555-0131", "Morgan"),
        ("555-0119", "Riley"),
        ("555-0155", "Quinn"),
    ];

    public static ScheduleTournament Schedule(int seats = 16, int minimum = 4, Entry? entry = null) =>
        new(FridayThicketId, Games.Thicket, "Friday Thicket", StartsAt, seats, minimum, entry ?? TenDollars);

    public static TournamentScheduled Scheduled(int seats = 16, int minimum = 4, Entry? entry = null) =>
        new(FridayThicketId, Games.Thicket, "Friday Thicket", StartsAt, seats, minimum, entry ?? TenDollars, ShopHost.Now);

    public static TournamentScheduled WildwoodDraft(int seats = 8, int minimum = 4) =>
        new(WildwoodDraftId, Games.Thicket, "Wildwood Draft", StartsAt, seats, minimum, ThreePacks, ShopHost.Now);

    public static SealedStocked WildwoodPacksStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 5.00m, count);

    public static SealedSold WildwoodPackSold() =>
        new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 5.00m, ShopHost.Now);

    /// <summary>The player at a place in <see cref="Players"/>, registered for a tournament with its entry.</summary>
    public static PlayerRegistered Registered(int player, Guid? tournamentId = null, Entry? entry = null) =>
        new(tournamentId ?? FridayThicketId, Customer.IdFor(Players[player].Phone), Players[player].Name, entry ?? TenDollars,
            ShopHost.Now);

    /// <summary>The first players in <see cref="Players"/>, each registered for a tournament with its entry.</summary>
    public static PlayerRegistered[] RegisteredFirst(int count, Guid? tournamentId = null, Entry? entry = null) =>
        [.. Enumerable.Range(0, count).Select(player => Registered(player, tournamentId, entry))];
}
