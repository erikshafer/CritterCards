using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// The tournaments the specs of chapter 4 run, their players, and the rounds they play. Friday Thicket starts at
/// 7:00 PM on Friday 18 December 2026 at the shop, which is 01:00 UTC on 19 December, with a $10.00 cash fee.
/// Wildwood Draft starts at the same time, with a buy-in of 3 Wildwood booster packs, $5.00 each. The night itself is
/// Friday Thicket's eight players and three rounds.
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

    /// <summary>The places of the players in <see cref="Players"/>, by name, for the night's rounds.</summary>
    public const int Robin = 0, Sam = 1, Alex = 2, Jordan = 3, Casey = 4, Morgan = 5, Riley = 6, Quinn = 7;

    /// <summary>The customer id of the player at a place in <see cref="Players"/>.</summary>
    public static Guid Id(int player) => Customer.IdFor(Players[player].Phone);

    /// <summary>
    /// Friday Thicket under way: scheduled with a minimum to fire of two and its entry, $10.00 unless one is given, the
    /// first players in <see cref="Players"/> registered, and registration closed at the start.
    /// </summary>
    public static object[] Underway(int players, Entry? entry = null) =>
    [
        Scheduled(minimum: 2, entry: entry), .. RegisteredFirst(players, entry: entry),
        new RegistrationClosed(FridayThicketId, players, StartsAt),
    ];

    /// <summary>A round of Friday Thicket paired, table 1 first, each table by the places of its two players.</summary>
    public static RoundPaired Paired(int round, params (int First, int Second)[] tables) =>
        PairedWithBye(round, null, tables);

    /// <summary>A round of Friday Thicket paired, with the player at a place given the bye.</summary>
    public static RoundPaired PairedWithBye(int round, int? bye, params (int First, int Second)[] tables) =>
        new(FridayThicketId, round,
            [.. tables.Select((table, at) => new Table(at + 1, Id(table.First), Id(table.Second)))],
            bye is { } player ? Id(player) : null, ShopHost.Now);

    /// <summary>A match of Friday Thicket reported, with the games each player won, the table's first player first.</summary>
    public static MatchReported Reported(int round, int table, int firstPlayerGames, int secondPlayerGames) =>
        new(FridayThicketId, round, table, firstPlayerGames, secondPlayerGames, ShopHost.Now);

    /// <summary>A match of Friday Thicket reported again, with the games each player won.</summary>
    public static MatchCorrected Corrected(int round, int table, int firstPlayerGames, int secondPlayerGames) =>
        new(FridayThicketId, round, table, firstPlayerGames, secondPlayerGames, ShopHost.Now);

    /// <summary>The player at a place dropped from Friday Thicket after a round.</summary>
    public static PlayerDropped Dropped(int player, int afterRound) =>
        new(FridayThicketId, Id(player), afterRound, ShopHost.Now);

    /// <summary>
    /// Friday Thicket with four players, both its rounds paired and reported: round 1 Robin beat Sam 2-0 and Alex
    /// beat Jordan 2-1, and round 2 Robin beat Alex 2-0 and Jordan beat Sam 2-0. The entry is $10.00 unless one is given.
    /// </summary>
    public static object[] BothRoundsPlayed(Entry? entry = null) =>
    [
        .. Underway(4, entry),
        Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        Paired(2, (Robin, Alex), (Jordan, Sam)), Reported(2, 1, 2, 0), Reported(2, 2, 2, 0),
    ];

    /// <summary>
    /// Friday Thicket with eight players, its two rounds paired and reported: round 1 Robin beat Sam, Alex beat Jordan,
    /// Casey beat Morgan and Riley beat Quinn, and round 2 Robin beat Alex, Casey beat Riley, Sam beat Jordan and Morgan
    /// beat Quinn.
    /// </summary>
    public static object[] TwoOfThreeRoundsPlayed() =>
    [
        .. Underway(8),
        Paired(1, (Robin, Sam), (Alex, Jordan), (Casey, Morgan), (Riley, Quinn)),
        Reported(1, 1, 2, 0), Reported(1, 2, 2, 1), Reported(1, 3, 2, 0), Reported(1, 4, 2, 1),
        Paired(2, (Robin, Alex), (Casey, Riley), (Sam, Jordan), (Morgan, Quinn)),
        Reported(2, 1, 2, 0), Reported(2, 2, 2, 1), Reported(2, 3, 2, 0), Reported(2, 4, 2, 1),
    ];

    /// <summary>
    /// The night: Friday Thicket with eight players at $10.00, all three rounds paired and reported, round 3 Robin beat
    /// Casey, Alex beat Sam, Riley beat Morgan and Jordan beat Quinn. Robin ends 3-0; Casey, Alex and Riley 2-1; Sam,
    /// Morgan and Jordan 1-2; and Quinn 0-3: 36 match points in all, and $80.00 in fees.
    /// </summary>
    public static object[] TheNight() =>
    [
        .. TwoOfThreeRoundsPlayed(),
        Paired(3, (Robin, Casey), (Alex, Sam), (Riley, Morgan), (Jordan, Quinn)),
        Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1), Reported(3, 4, 2, 0),
    ];

    /// <summary>Friday Thicket finished, with its prize pool, the four players' $40.00 unless another is given.</summary>
    public static TournamentFinished Finished(decimal prizePool = 40.00m) => new(FridayThicketId, prizePool, ShopHost.Now);

    /// <summary>The prize of the player at a place in Friday Thicket, for their match points, on their credit stream.</summary>
    public static PrizeAwarded Prize(int player, int matchPoints, decimal credit) =>
        new(Id(player), FridayThicketId, matchPoints, credit, ShopHost.Now);
}
