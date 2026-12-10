using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("See sealed on the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SealedShelfListing), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class SealedShelfSpecs
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly Guid AshfallDeck = SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.StarterDeck);

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static SealedStocked WildwoodPackStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedShelfListing WildwoodPackOnTheShelf(int onHand) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, onHand);

    private static SealedSold WildwoodPackSold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, Now);

    private static async Task<ILookup<string, SealedShelfListing>> TheSealedShelf()
    {
        await using var session = SpecStore.Store.QuerySession();
        return await SealedShelf.ByGame(session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Lists_each_sealed_listing_under_its_game()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        await SpecStore.Given(WildwoodBox, new SealedStocked(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2));

        // And SealedStocked: Emberhowl, set Ashfall, starter deck, $15.00, count 4
        await SpecStore.Given(AshfallDeck, new SealedStocked(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4));

        // Then the sealed shelf shows the Wildwood booster box under Thicket with 2 on hand
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[]
        {
            new SealedShelfListing(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2)
        });

        // And the sealed shelf shows the Ashfall starter deck under Emberhowl with 4 on hand
        await Assert.That(shelf[Games.Emberhowl]).IsEquivalentTo(new[]
        {
            new SealedShelfListing(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4)
        });
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3), WildwoodPackSold());

        // Then the sealed shelf shows the Wildwood booster pack with 2 on hand
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { WildwoodPackOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_sealed_listing_with_one_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 2
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(2), WildwoodPackSold());

        // Then the sealed shelf shows the Wildwood booster pack with 1 on hand
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { WildwoodPackOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_sealed_listing_at_zero()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());

        // Then the sealed shelf does not show the Wildwood booster pack
        var shelf = await TheSealedShelf();
        await Assert.That(shelf[Games.Thicket]).IsEmpty();
    }
}
