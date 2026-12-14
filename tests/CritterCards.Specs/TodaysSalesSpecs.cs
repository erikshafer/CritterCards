using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Singles;
using CritterCards.Tournaments;
using Marten;
using Marten.Events.Daemon.Coordination;
using Microsoft.Extensions.DependencyInjection;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// See today's sales runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges sales, counts them, and
/// reads today's sales as a clerk does, from the endpoint GET /sales/today, on the host's clock: 10 AM on
/// 10 December 2026 at the shop. Today's sales are kept by an async projection. The host runs Marten's async daemon,
/// so each spec counts the sales by stopping the host's daemon, then running a daemon of its own until it has caught
/// up, so that only one daemon at a time writes the projection's progress.
/// </summary>
[BobcatFeature("See today's sales"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TodaysSales), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TodaysSalesSpecs(ShopHost shop) : ShopSpec(shop)
{
    /// <summary>The shop's day the host's clock is on.</summary>
    private static readonly DateOnly Today = new(2026, 12, 10);

    /// <summary>8:30 PM on 9 December at the shop: yesterday there, though already 10 December in UTC.</summary>
    private static readonly DateTimeOffset YesterdayEvening = new(2026, 12, 10, 2, 30, 0, TimeSpan.Zero);

    /// <summary>8 AM on 10 December at the shop.</summary>
    private static readonly DateTimeOffset EarlyThisMorning = new(2026, 12, 10, 14, 0, 0, TimeSpan.Zero);

    /// <summary>9:30 AM on 10 December at the shop.</summary>
    private static readonly DateTimeOffset ThisMorning = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static Guid ListingOf(string game, string card, string set) =>
        Listing.IdFor(game, card, set, Finish.NonFoil, Condition.NearMint);

    /// <summary>One copy of a card stocked and sold. A sale needs a listing stocked first, so both are its events.</summary>
    private static object[] Sold(string game, string card, string set, decimal price, DateTimeOffset soldAt)
    {
        var listing = ListingOf(game, card, set);
        return
        [
            new SinglesStocked(listing, game, card, set, Finish.NonFoil, Condition.NearMint, price, 1),
            new SingleSold(listing, game, price, soldAt),
        ];
    }

    /// <summary>One sealed product stocked and sold. A sale needs a sealed listing stocked first, so both are its events.</summary>
    private static object[] SoldSealed(string game, string set, Kind kind, decimal price, DateTimeOffset soldAt)
    {
        var sealedListing = SealedListing.IdFor(game, set, kind);
        return
        [
            new SealedStocked(sealedListing, game, set, kind, price, 1),
            new SealedSold(sealedListing, game, kind, price, soldAt),
        ];
    }

    /// <summary>
    /// The async daemon has counted every sale: the host's daemon stopped, and a daemon of the spec's own run until it
    /// has caught up.
    /// </summary>
    [Given("the sales are counted")]
    internal async Task GivenTheSalesAreCounted()
    {
        await Shop.Host.Services.GetRequiredService<IProjectionCoordinator>().PauseAsync();
        using var daemon = await SpecStore.Store.BuildProjectionDaemonAsync();
        await daemon.CatchUpAsync(CancellationToken.None);
    }

    [Test]
    public async Task Counts_todays_sales_only()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Fernback Toad", "Wildwood"),
            Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening));
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Mossback Badger", "Wildwood"),
            Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, EarlyThisMorning));
        await GivenEvents<Listing>(ListingOf(Games.Emberhowl, "Cinder Wolf", "Ashfall"),
            Sold(Games.Emberhowl, "Cinder Wolf", "Ashfall", 4.00m, ThisMorning));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenResponseIs(200);
        ThenMatches(sales, new TodaysSales(Today, 2, 0, 0, 6.50m));
    }

    [Test]
    public async Task Shows_none_sold_on_a_quiet_day()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Fernback Toad", "Wildwood"),
            Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 0, 0, 0m));
    }

    [Test]
    public async Task Counts_sealed_product_too()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Mossback Badger", "Wildwood"),
            Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, EarlyThisMorning));
        await GivenEvents<SealedListing>(SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox),
            SoldSealed(Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, ThisMorning));
        await GivenEvents<SealedListing>(SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.BoosterPack),
            SoldSealed(Games.Emberhowl, "Ashfall", Kind.BoosterPack, 4.50m, YesterdayEvening));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 1, 1, 0, 112.50m));
    }

    [Test]
    public async Task Counts_entry_fees()
    {
        await GivenEvents<Listing>(ListingOf(Games.Thicket, "Mossback Badger", "Wildwood"),
            Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, EarlyThisMorning));
        await GivenEventsOn<Tournament>(FridayThicketId, Scheduled(entry: TenDollars), Registered(0, entry: TenDollars));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 1, 0, 1, 12.50m));
    }

    [Test]
    public async Task Takes_off_fees_refunded()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(minimum: 4, entry: TenDollars), .. RegisteredFirst(3, entry: TenDollars),
                new TournamentDidNotFire(FridayThicketId, 3, 30.00m, ShopHost.Now)]);
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 0, 0, 0m));
    }

    [Test]
    public async Task Counts_a_buy_in_once()
    {
        await GivenEvents<SealedListing>(WildwoodPack,
            WildwoodPacksStocked(5), WildwoodPackSold(), WildwoodPackSold(), WildwoodPackSold());
        await GivenEventsOn<Tournament>(WildwoodDraftId, WildwoodDraft(), Registered(0, WildwoodDraftId, ThreePacks));
        await GivenTheSalesAreCounted();

        var sales = await WhenReading<TodaysSales>("/sales/today");

        ThenMatches(sales, new TodaysSales(Today, 0, 3, 0, 15.00m));
    }
}
