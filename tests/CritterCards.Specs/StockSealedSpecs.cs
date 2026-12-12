using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

/// <summary>
/// Stock sealed product runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last two post it to the HTTP endpoint. Over the bus a refused stock records nothing;
/// over HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Stock sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StockSealedSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static StockSealed Stock(string game, decimal price, int count) =>
        new(game, "Wildwood", Kind.BoosterBox, price, count);

    private static SealedStocked Stocked(decimal price, int count) =>
        new(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, price, count);

    private static Specified<SealedListing> WithOnHand(int onHand) => Specify<SealedListing>().With(x => x.OnHand, onHand);

    [Test]
    public async Task Opens_a_sealed_listing()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenInvoked(Stock(Games.Thicket, 110.00m, 2));

        ThenEvents(Stocked(110.00m, 2));
        await ThenAggregate<SealedListing>(WildwoodBox, WithOnHand(2));
    }

    [Test]
    public async Task Adds_to_a_sealed_listing()
    {
        await GivenEvents<SealedListing>(WildwoodBox, Stocked(110.00m, 2));

        await WhenInvoked(Stock(Games.Thicket, 110.00m, 1));

        ThenEvents(Stocked(110.00m, 1));
        await ThenAggregate<SealedListing>(WildwoodBox, WithOnHand(3));
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenInvoked(Stock(Games.Thicket, 0.00m, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenInvoked(Stock(Games.Thicket, 110.00m, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await WhenInvoked(Stock("Driftmoor", 110.00m, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        await GivenEvents<SealedListing>(WildwoodBox, Stocked(110.00m, 2));

        await WhenInvoked(Stock(Games.Thicket, 120.00m, 1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodBox);

        await WhenPosted(Stock(Games.Thicket, 110.00m, 2), "/stock/sealed");

        ThenResponseIs(204);
        ThenEvents(Stocked(110.00m, 2));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<SealedListing>(WildwoodBox, Stocked(110.00m, 2));

        await WhenPosted(Stock(Games.Thicket, 120.00m, 1), "/stock/sealed");

        ThenResponseIs(400);
        ThenRefusedWith("This sealed listing is priced at 110.00; a restock must be too.");
        ThenNoEvents();
    }
}
