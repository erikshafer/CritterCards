using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Singles;
using CritterCards.TradeIns;
using Wolverine.Tracking;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for store credit runs on the shop's host. Each spec sends its command through Wolverine, as a message, and
/// the last one posts it to the HTTP endpoint with Alba. Over the bus a refused trade-in records nothing; over HTTP it
/// is a 400 with its reason.
/// </summary>
[BobcatFeature("Trade in for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCreditSpecs(ShopHost shop)
{
    private const string Phone = "555-0142";

    private static readonly Guid TheCustomer = Customer.IdFor(Phone);

    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid TheTradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static TradeInLine MossbackBadgerLine(decimal price, int count) =>
        new(Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static TradeInLine CinderWolfLine(decimal price, int count) =>
        new(Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count);

    private static SinglesStocked MossbackBadgerStocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesTradedIn CinderWolfTradedIn(decimal price, int count) =>
        new(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count, TheTradeIn);

    private static StoreCreditIssued Issued(decimal credit) => new(TheCustomer, TheTradeIn, credit, ShopHost.Now);

    /// <summary>Sends TradeInForCredit through Wolverine and waits until it is handled.</summary>
    private Task Send(string phone, params TradeInLine[] lines) =>
        shop.Host.InvokeMessageAndWaitAsync(new TradeInForCredit(TheTradeIn, phone, lines));

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Buys_a_stack_for_store_credit()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        await Send(Phone, CinderWolfLine(4.00m, 2));

        // Then SinglesTradedIn for the Cinder Wolf listing: $4.00, count 2, for that trade-in
        await Assert.That(await SpecStore.EventsOf(CinderWolf)).IsEquivalentTo(new object[] { CinderWolfTradedIn(4.00m, 2) });

        // And StoreCreditIssued to the customer with phone 555-0142, for that trade-in: $5.20
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m) });
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142,
        //   with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        await Send(Phone, MossbackBadgerLine(2.50m, 1));

        // Then StoreCreditIssued to that customer, for that trade-in: $1.62
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(1.62m) });
    }

    [Test]
    public async Task Refuses_a_trade_in_with_no_customers_phone()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit with no phone,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        await Send("", CinderWolfLine(4.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142, with no lines
        await Send(Phone);

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $0.00, count 1
        await Send(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 0
        await Send(Phone, MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   a game the shop does not sell, a card, a set, foil, lightly played, $4.00, count 1
        await Send(
            Phone,
            MossbackBadgerLine(2.50m, 2),
            new TradeInLine("Driftmoor", "Gullwing Heron", "Saltmarsh", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_price_that_is_not_its_listings()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2.50m, 3));

        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $3.00, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await Send(Phone, MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Answers_over_http()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When POST /trade-ins/credit for the customer with phone 555-0142,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCredit(TheTradeIn, Phone, [CinderWolfLine(4.00m, 2)])).ToUrl("/trade-ins/credit");
            x.StatusCodeShouldBe(204);
        });

        // And StoreCreditIssued to that customer, for that trade-in: $5.20
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m) });

        // When POST /trade-ins/credit for another trade-in, with no phone, with the same line
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCredit(Guid.NewGuid(), "", [CinderWolfLine(4.00m, 2)])).ToUrl("/trade-ins/credit");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("A trade-in for store credit needs the customer's phone.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }
}
