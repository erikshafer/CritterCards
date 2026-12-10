using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("Stock sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class StockSealedSpecs
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static StockSealed Stock(string game, decimal price, int count) =>
        new(game, "Wildwood", Kind.BoosterBox, price, count);

    private static SealedStocked Stocked(decimal price, int count) =>
        new(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, price, count);

    private static async Task Handle(StockSealed command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await StockSealedHandler.Handle(command, session);
    }

    private static async Task<int> OnHand(Guid sealedListingId)
    {
        await using var session = SpecStore.Store.QuerySession();
        var listing = await session.Events.AggregateStreamAsync<SealedListing>(sealedListingId);
        return listing!.OnHand;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Opens_a_sealed_listing()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 2
        await Handle(Stock(Games.Thicket, 110.00m, 2));

        // Then SealedStocked for that sealed listing: Thicket, set Wildwood, booster box, $110.00, count 2
        await Assert.That(await SpecStore.EventsOf(WildwoodBox)).IsEquivalentTo(new object[] { Stocked(110.00m, 2) });

        // And that sealed listing has 2 on hand
        await Assert.That(await OnHand(WildwoodBox)).IsEqualTo(2);
    }

    [Test]
    public async Task Adds_to_a_sealed_listing()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        await SpecStore.Given(WildwoodBox, Stocked(110.00m, 2));

        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 1
        await Handle(Stock(Games.Thicket, 110.00m, 1));

        // Then SealedStocked for the same sealed listing, count 1
        await Assert.That(await SpecStore.EventsOf(WildwoodBox)).IsEquivalentTo(new object[] { Stocked(110.00m, 2), Stocked(110.00m, 1) });

        // And that sealed listing has 3 on hand
        await Assert.That(await OnHand(WildwoodBox)).IsEqualTo(3);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When StockSealed: Thicket, set Wildwood, booster box, $0.00, count 2
        var stock = Handle(Stock(Games.Thicket, 0.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 0
        var stock = Handle(Stock(Games.Thicket, 110.00m, 0));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When StockSealed: a game the shop does not sell, set Wildwood, booster box, $110.00, count 2
        var stock = Handle(Stock("Driftmoor", 110.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        await SpecStore.Given(WildwoodBox, Stocked(110.00m, 2));

        // When StockSealed: Thicket, set Wildwood, booster box, $120.00, count 1
        var restock = Handle(Stock(Games.Thicket, 120.00m, 1));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await restock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }
}
