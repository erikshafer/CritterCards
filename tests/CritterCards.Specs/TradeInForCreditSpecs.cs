using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for store credit runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last three post it to the HTTP endpoint. Over the bus a refused trade-in records
/// nothing; over HTTP it is a 400 with its reason. A trade-in that another clerk beats to the customer's credit is a
/// 409 over HTTP and records nothing. One sent as a message that another clerk beats to the customer's first credit is
/// tried again. A trade-in writes to its listings and to the customer's credit, and the order of
/// events across those streams says nothing, so the specs name the events a trade-in records in any order.
/// </summary>
[BobcatFeature("Trade in for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCreditSpecs(ShopHost shop) : ShopSpec(shop)
{
    private const string Phone = "555-0142";

    private static readonly Guid TheCustomer = Customer.IdFor(Phone);

    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid TheTradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static readonly Guid AnotherTradeIn = new("3e9b7c21-5a4f-4d08-9c6e-1f2a8b7d4e60");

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

    private static StoreCreditIssued Issued(decimal credit) => new(TheCustomer, TheTradeIn, credit, ShopHost.Now);

    private static TradeInForCredit TradeIn(string phone, params TradeInLine[] lines) => new(TheTradeIn, phone, lines);

    [Test]
    public async Task Buys_a_stack_for_store_credit()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenInvoked(TradeIn(Phone, CinderWolfLine(4.00m, 2)));

        ThenEventsInAnyOrder(CinderWolfTradedIn(4.00m, 2), Issued(5.20m));
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 1)));

        ThenEventsInAnyOrder(MossbackBadgerTradedIn(2.50m, 1), Issued(1.62m));
    }

    [Test]
    public async Task Issues_credit_on_top_of_a_first_prize_awarded_as_it_is_made()
    {
        // The customer has no store credit yet, and a tournament's finish starts it as the trade-in is made.
        var prize = new PrizeAwarded(TheCustomer, FridayNight.FridayThicketId, 6, 13.33m, ShopHost.Now);
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await using (await AnotherClerk.Starts<StoreCredit>(TheCustomer, prize))
            await WhenInvoked(TradeIn(Phone, CinderWolfLine(4.00m, 2)));

        ThenEventsInAnyOrder(CinderWolfTradedIn(4.00m, 2), Issued(5.20m));
        await ThenAggregate<StoreCredit>(TheCustomer, Specify<StoreCredit>().With(credit => credit.Balance, 18.53m));
    }

    [Test]
    public async Task Refuses_a_trade_in_with_no_customers_phone()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn("", CinderWolfLine(4.00m, 2)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        await WhenInvoked(TradeIn(Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(2.50m, 2), DriftmoorLine()));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_price_that_is_not_its_listings()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2.50m, 3));
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenInvoked(TradeIn(Phone, MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1)));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenPosted(TradeIn(Phone, CinderWolfLine(4.00m, 2)), "/trade-ins/credit");

        ThenResponseIs(204);
        ThenEventsInAnyOrder(CinderWolfTradedIn(4.00m, 2), Issued(5.20m));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);

        await WhenPosted(TradeIn("", CinderWolfLine(4.00m, 2)), "/trade-ins/credit");

        ThenResponseIs(400);
        ThenRefusedWith("A trade-in for store credit needs the customer's phone.");
        ThenNoEvents();
    }

    [Test]
    public async Task Loses_the_race_for_the_customers_credit_with_a_409()
    {
        await GivenNoEventsFor<Listing>(CinderWolf);
        await GivenEvents<StoreCredit>(TheCustomer, new StoreCreditIssued(TheCustomer, AnotherTradeIn, 5.20m, ShopHost.Now));

        await using (await AnotherClerk.Records<StoreCredit>(TheCustomer, new StoreCreditSpent(TheCustomer, 2.50m, ShopHost.Now)))
            await WhenPosted(TradeIn(Phone, CinderWolfLine(4.00m, 2)), "/trade-ins/credit");

        ThenResponseIs(409);
        ThenNoEvents();
        await ThenAggregate<StoreCredit>(TheCustomer, Specify<StoreCredit>().With(credit => credit.Balance, 2.70m));
    }
}
