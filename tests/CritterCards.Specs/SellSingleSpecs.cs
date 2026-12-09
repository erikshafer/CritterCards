using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Sell a single"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingle), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class SellSingleSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly DateTimeOffset Now = new(2026, 12, 8, 15, 30, 0, TimeSpan.Zero);

    private static SinglesStocked Stocked(decimal price, int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, price, count);

    private static async Task Handle(SellSingle command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await SellSingleHandler.Handle(command, session, new FixedClock(Now));
    }

    /// <summary>A clock stopped at one time, so a spec can say when a sale happened.</summary>
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Sells_one_at_the_listings_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 3));

        // When SellSingle for that listing
        await Handle(new SellSingle(MossbackBadger));

        // Then SingleSold for that listing, game Thicket, at $2.50
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(
            new object[] { Stocked(2.50m, 3), new SingleSold(MossbackBadger, Games.Thicket, 2.50m, Now) });
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, Stocked(2.50m, 1), new SingleSold(MossbackBadger, Games.Thicket, 2.50m, Now));

        // When SellSingle for that listing
        var sale = Handle(new SellSingle(MossbackBadger));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        // Given no listing was ever stocked
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When SellSingle for a listing id nothing has used
        var sale = Handle(new SellSingle(Guid.NewGuid()));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }
}
