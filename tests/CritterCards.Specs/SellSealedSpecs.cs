using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

/// <summary>
/// Sell sealed product runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last three post it to the HTTP endpoint. Over the bus a refused sale records
/// nothing; over HTTP it is a 400 with its reason, the sale that loses the race for a sealed listing's last pack included.
/// </summary>
[BobcatFeature("Sell sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellSealedSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static SealedStocked Stocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedSold Sold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, ShopHost.Now);

    [Test]
    public async Task Sells_one_at_the_listings_price()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(3));

        await WhenInvoked(new SellSealed(WildwoodPack));

        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(1), Sold());

        await WhenInvoked(new SellSealed(WildwoodPack));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_sealed_listing_never_stocked()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodPack);

        await WhenInvoked(new SellSealed(WildwoodPack));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(3));

        await WhenPosted(new SellSealed(WildwoodPack), "/sales/sealed");

        ThenResponseIs(204);
        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodPack);

        await WhenPosted(new SellSealed(WildwoodPack), "/sales/sealed");

        ThenResponseIs(400);
        ThenRefusedWith("That sealed listing was never stocked.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_last_pack()
    {
        await GivenEvents<SealedListing>(WildwoodPack, Stocked(1));

        await using (await AnotherClerk.Records<SealedListing>(WildwoodPack, Sold()))
            await WhenPosted(new SellSealed(WildwoodPack), "/sales/sealed");

        ThenResponseIs(400);
        ThenRefusedWith("None are left on that sealed listing.");
        ThenNoEvents();
    }
}
