using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;
using Wolverine.Tracking;

namespace CritterCards.Specs;

/// <summary>
/// Trade in for cash runs on the shop's host. Each spec sends its command through Wolverine, as a message, and the
/// last one posts it to the HTTP endpoint with Alba. Over the bus a refused trade-in records nothing; over HTTP it is
/// a 400 with its reason.
/// </summary>
[BobcatFeature("Trade in for cash"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TradeInForCash), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class TradeInForCashSpecs(ShopHost shop)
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

    private static SinglesStocked MossbackBadgerStocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesTradedIn MossbackBadgerTradedIn(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count, TheTradeIn);

    private static SinglesTradedIn CinderWolfTradedIn(decimal price, int count) =>
        new(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, price, count, TheTradeIn);

    private static TradeInPaidInCash Paid(int cards, decimal cash) => new(TheTradeIn, cards, cash, ShopHost.Now);

    /// <summary>Sends TradeInForCash through Wolverine and waits until it is handled.</summary>
    private Task Send(params TradeInLine[] lines) =>
        shop.Host.InvokeMessageAndWaitAsync(new TradeInForCash(TheTradeIn, lines));

    private static async Task<int> OnHand(Guid listingId)
    {
        await using var session = SpecStore.Store.QuerySession();
        var listing = await session.Events.AggregateStreamAsync<Listing>(listingId);
        return listing!.OnHand;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Buys_a_stack_for_cash()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await Send(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 1));

        // Then SinglesTradedIn for the Mossback Badger listing: $2.50, count 2, for that trade-in
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(new object[] { MossbackBadgerTradedIn(2.50m, 2) });

        // And SinglesTradedIn for the Cinder Wolf listing: $4.00, count 1, for that trade-in
        await Assert.That(await SpecStore.EventsOf(CinderWolf)).IsEquivalentTo(new object[] { CinderWolfTradedIn(4.00m, 1) });

        // And TradeInPaidInCash for that trade-in: 3 cards, $4.50
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(3, 4.50m) });
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2.50m, 3));

        // When TradeInForCash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        await Send(MossbackBadgerLine(2.50m, 2));

        // Then SinglesTradedIn for the same listing, count 2
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(
            new object[] { MossbackBadgerStocked(2.50m, 3), MossbackBadgerTradedIn(2.50m, 2) });

        // And that listing has 5 on hand
        await Assert.That(await OnHand(MossbackBadger)).IsEqualTo(5);

        // And TradeInPaidInCash for that trade-in: 2 cards, $2.50
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(2, 2.50m) });
    }

    [Test]
    public async Task Rounds_each_card_down_to_the_cent()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.99, count 1
        await Send(MossbackBadgerLine(2.99m, 1));

        // Then TradeInPaidInCash for that trade-in: 1 card, $1.49
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(1, 1.49m) });
    }

    [Test]
    public async Task Refuses_an_empty_stack()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with no lines
        await Send();

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $0.00, count 1
        await Send(MossbackBadgerLine(2.50m, 2), CinderWolfLine(0.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 0
        await Send(MossbackBadgerLine(2.50m, 2), CinderWolfLine(4.00m, 0));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   a game the shop does not sell, a card, a set, foil, lightly played, $4.00, count 1
        await Send(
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

        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $3.00, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        await Send(MossbackBadgerLine(3.00m, 2), CinderWolfLine(4.00m, 1));

        // Then the command is refused and no event is appended, for either line
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Answers_over_http()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When POST /trade-ins/cash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCash(TheTradeIn, [MossbackBadgerLine(2.50m, 2)])).ToUrl("/trade-ins/cash");
            x.StatusCodeShouldBe(204);
        });

        // And TradeInPaidInCash for that trade-in: 2 cards, $2.50
        await Assert.That(await SpecStore.EventsOf(TheTradeIn)).IsEquivalentTo(new object[] { Paid(2, 2.50m) });

        // When POST /trade-ins/cash for another trade-in, with no lines
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new TradeInForCash(Guid.NewGuid(), [])).ToUrl("/trade-ins/cash");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("A trade-in must have at least one line.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }
}
