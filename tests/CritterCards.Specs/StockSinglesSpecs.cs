using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

/// <summary>
/// Stock singles runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, and the last two post it to the HTTP endpoint. Over the bus a refused stock records nothing; over
/// HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Stock singles"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSingles), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StockSinglesSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static StockSingles Stock(string game, string card, string set, decimal price, int count) =>
        new(game, card, set, Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesStocked Stocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    [Test]
    public async Task Opens_a_listing()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 3));

        ThenEvents(Stocked(2.50m, 3));
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(2.50m, 3));

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 2));

        ThenEvents(Stocked(2.50m, 2));
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(2.50m, 3));

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 3.00m, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 0.00m, 3));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await WhenInvoked(Stock("Driftmoor", "Salt Heron", "Shoals", 2.50m, 1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenPosted(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 3), "/stock/singles");

        ThenResponseIs(204);
        ThenEvents(Stocked(2.50m, 3));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Listing>(MossbackBadger, Stocked(2.50m, 3));

        await WhenPosted(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 3.00m, 2), "/stock/singles");

        ThenResponseIs(400);
        ThenRefusedWith("This listing is priced at 2.50; a restock must be too.");
        ThenNoEvents();
    }
}
