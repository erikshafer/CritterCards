using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Stock singles"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StockSingles), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class StockSinglesSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static StockSingles Stock(string game, string card, string set, decimal price, int count) =>
        new(game, card, set, Finish.NonFoil, Condition.NearMint, price, count);

    private static SinglesStocked Stocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static async Task Handle(StockSingles command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await StockSinglesHandler.Handle(command, session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Opens_a_listing()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEmpty();

        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 3));

        // Then SinglesStocked for a new listing with those fields and count 3
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(new object[] { Stocked(2.50m, 3) });
    }

    [Test]
    public async Task Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 3));

        // When StockSingles: the same game, card, set, finish and condition, $2.50, count 2
        await Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 2));

        // Then SinglesStocked for the same listing with count 2
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(new object[] { Stocked(2.50m, 3), Stocked(2.50m, 2) });
    }

    [Test]
    public async Task Refuses_a_restock_at_another_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 3));

        // When StockSingles: the same game, card, set, finish and condition, $3.00, count 2
        var restock = Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 3.00m, 2));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await restock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Refuses_a_price_of_zero_or_less()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEmpty();

        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $0.00, count 3
        var stock = Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 0.00m, 3));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_count_under_one()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEmpty();

        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 0
        var stock = Handle(Stock(Games.Thicket, "Mossback Badger", "Wildwood", 2.50m, 0));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        // Given the shop sells Thicket and Emberhowl
        await Assert.That(Games.All).Contains(Games.Thicket);
        await Assert.That(Games.All).Contains(Games.Emberhowl);
        await Assert.That(Games.All).DoesNotContain("Driftmoor");

        // When StockSingles: Driftmoor, Salt Heron, set Shoals, non-foil, near mint, $2.50, count 1
        var stock = Handle(Stock("Driftmoor", "Salt Heron", "Shoals", 2.50m, 1));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await stock).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }
}
