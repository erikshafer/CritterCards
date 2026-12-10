using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("Sell sealed product"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSealed), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class SellSealedSpecs
{
    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static SealedStocked Stocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static async Task Handle(SellSealed command)
    {
        await using var session = SpecStore.Store.LightweightSession();
        await SellSealedHandler.Handle(command, session, new FixedClock(Now));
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
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, Stocked(3));

        // When SellSealed for that sealed listing
        await Handle(new SellSealed(WildwoodPack));

        // Then SealedSold for that sealed listing, game Thicket, booster pack, at $4.50
        await Assert.That(await SpecStore.EventsOf(WildwoodPack)).IsEquivalentTo(
            new object[] { Stocked(3), new SealedSold(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, Now) });
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, Stocked(1), new SealedSold(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, Now));

        // When SellSealed for that sealed listing
        var sale = Handle(new SellSealed(WildwoodPack));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_a_sealed_listing_never_stocked()
    {
        // Given no sealed listing was ever stocked
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);

        // When SellSealed for a sealed listing id nothing has used
        var sale = Handle(new SellSealed(Guid.NewGuid()));

        // Then the command is refused and no event is appended
        await Assert.That(async () => await sale).Throws<Refused>();
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(0);
    }
}
