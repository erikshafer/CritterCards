using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

/// <summary>
/// Sell a single runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, and the last three post it to the HTTP endpoint. Over the bus a refused sale records nothing; over
/// HTTP it is a 400 with its reason, the sale that loses the race for a listing's last copy included.
/// </summary>
[BobcatFeature("Sell a single"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingle), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellSingleSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static SinglesStocked Stocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static SingleSold Sold() => new(MossbackBadger, Games.Thicket, 2.50m, ShopHost.Now);

    [Test]
    public async Task Sells_one_at_the_listings_price()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(3));

        await WhenInvoked(new SellSingle(MossbackBadger));

        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(1), Sold());

        await WhenInvoked(new SellSingle(MossbackBadger));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(new SellSingle(MossbackBadger));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(3));

        await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

        ThenResponseIs(204);
        ThenEvents(Sold());
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

        ThenResponseIs(400);
        ThenRefusedWith("That listing was never stocked.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_last_copy()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(1));

        await using (await AnotherClerk.Records<Listing>(MossbackBadger, Sold()))
            await WhenPosted(new SellSingle(MossbackBadger), "/sales/single");

        ThenResponseIs(400);
        ThenRefusedWith("None are left on that listing.");
        ThenNoEvents();
    }
}
