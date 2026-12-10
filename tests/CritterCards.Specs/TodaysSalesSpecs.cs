using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Singles;
using Marten;

namespace CritterCards.Specs;

[BobcatFeature("See today's sales"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TodaysSales), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class TodaysSalesSpecs
{
    /// <summary>4 PM on 9 December 2026 at the shop, in US Central time.</summary>
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 22, 0, 0, TimeSpan.Zero);

    /// <summary>8:30 PM on 8 December at the shop: yesterday there, though already 9 December in UTC.</summary>
    private static readonly DateTimeOffset YesterdayEvening = new(2026, 12, 9, 2, 30, 0, TimeSpan.Zero);

    /// <summary>9:30 AM on 9 December at the shop.</summary>
    private static readonly DateTimeOffset ThisMorning = new(2026, 12, 9, 15, 30, 0, TimeSpan.Zero);

    /// <summary>3 PM on 9 December at the shop.</summary>
    private static readonly DateTimeOffset ThisAfternoon = new(2026, 12, 9, 21, 0, 0, TimeSpan.Zero);

    /// <summary>One copy of a card stocked and sold. A sale needs a listing stocked first, so both are appended.</summary>
    private static async Task Sold(string game, string card, string set, decimal price, DateTimeOffset soldAt)
    {
        var listing = Listing.IdFor(game, card, set, Finish.NonFoil, Condition.NearMint);
        await SpecStore.Given(listing,
            new SinglesStocked(listing, game, card, set, Finish.NonFoil, Condition.NearMint, price, 1),
            new SingleSold(listing, game, price, soldAt));
    }

    /// <summary>One sealed product stocked and sold. A sale needs a sealed listing stocked first, so both are appended.</summary>
    private static async Task SoldSealed(string game, string set, Kind kind, decimal price, DateTimeOffset soldAt)
    {
        var sealedListing = SealedListing.IdFor(game, set, kind);
        await SpecStore.Given(sealedListing,
            new SealedStocked(sealedListing, game, set, kind, price, 1),
            new SealedSold(sealedListing, game, kind, price, soldAt));
    }

    /// <summary>Runs the async projections up to the last event, then reads today's sales as a clerk would.</summary>
    private static async Task<TodaysSales> TheSales()
    {
        using var daemon = await SpecStore.Store.BuildProjectionDaemonAsync();
        await daemon.CatchUpAsync(CancellationToken.None);

        await using var session = SpecStore.Store.QuerySession();
        return await Sales.Today(session, new FixedClock(Now));
    }

    /// <summary>A clock stopped at one time, so a spec can say what today is.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Counts_todays_sales_only()
    {
        // Given SingleSold at $3.00 yesterday
        await Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening);

        // And SingleSold at $2.50 today
        await Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, ThisMorning);

        // And SingleSold at $4.00 today
        await Sold(Games.Emberhowl, "Cinder Wolf", "Ashfall", 4.00m, ThisAfternoon);

        // Then today's sales show 2 singles and a total of $6.50
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 2, 0, 6.50m));
    }

    [Test]
    public async Task Shows_none_sold_on_a_quiet_day()
    {
        // Given SingleSold at $3.00 yesterday only
        await Sold(Games.Thicket, "Fernback Toad", "Wildwood", 3.00m, YesterdayEvening);

        // Then today's sales show 0 singles and a total of $0.00
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 0, 0, 0m));
    }

    [Test]
    public async Task Counts_sealed_product_too()
    {
        // Given SingleSold at $2.50 today
        await Sold(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, ThisMorning);

        // And SealedSold at $110.00 today
        await SoldSealed(Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, ThisAfternoon);

        // And SealedSold at $4.50 yesterday
        await SoldSealed(Games.Emberhowl, "Ashfall", Kind.BoosterPack, 4.50m, YesterdayEvening);

        // Then today's sales show 1 single, 1 sealed product and a total of $112.50
        await Assert.That(await TheSales()).IsEqualTo(new TodaysSales(new DateOnly(2026, 12, 9), 1, 1, 112.50m));
    }
}
