using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for cash runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last two post it to the HTTP endpoint. Over the bus a refused trade-in records
/// nothing; over HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Trade in for cash"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCash), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCashSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid TheTradeIn = new("5b0e7c1a-9d2f-4c6b-8e3a-1f4d7a2c9b60");

    private static TradeInLine MossbackBadgerLine(decimal price, int count) =>
        new(Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static TradeInLine CinderWolfLine(decimal price, int count) =>
        new(Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count);

    private static TradeInLine DriftmoorLine() =>
        new("Driftmoor", "Gullwing Heron", "Saltmarsh", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1);

    private static SinglesStocked MossbackBadgerStocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesTradedIn MossbackBadgerTradedIn(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count, TheTradeIn);

    private static SinglesTradedIn CinderWolfTradedIn(decimal price, int count) =>
        new(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count, TheTradeIn);

    private static TradeInPaidInCash Paid(int cards, decimal cash) => new(TheTradeIn, cards, cash, ShopHost.Now);

    private static TradeInForCash TradeIn(params TradeInLine[] lines) => new(TheTradeIn, lines);

    [Test]
    public async Task Buys_a_stack_for_cash()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 1)));

        ThenEvents(MossbackBadgerTradedIn(2.50m, 2), CinderWolfTradedIn(4.00m, 1), Paid(3, 4.50m));
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2.50m, 3));

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2)));

        ThenEvents(MossbackBadgerTradedIn(2.50m, 2), Paid(2, 2.50m));
        await ThenAggregate<Listing>(MossbackBadger, Specify<Listing>().With(listing => listing.OnHand, 5));
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.99m, 1)));

        ThenEvents(MossbackBadgerTradedIn(2.99m, 1), Paid(1, 1.49m));
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        await WhenInvoked(TradeIn());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(TradeIn(MossbackBadgerLine(2.50m, 2), DriftmoorLine()));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_that_is_not_its_listings()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2.50m, 3));
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenPosted(TradeIn(MossbackBadgerLine(2.50m, 2)), "/trade-ins/cash");

        ThenResponseIs(204);
        ThenEvents(MossbackBadgerTradedIn(2.50m, 2), Paid(2, 2.50m));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await WhenPosted(TradeIn(), "/trade-ins/cash");

        ThenResponseIs(400);
        ThenRefusedWith("A trade-in must have at least one line.");
        ThenNoEvents();
    }
}
