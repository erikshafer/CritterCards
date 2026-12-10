using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("See the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
public class ShelfListingSpecs
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly DateTimeOffset Now = new(2026, 12, 9, 15, 30, 0, TimeSpan.Zero);

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static ShelfListing MossbackBadgerOnTheShelf(int onHand) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, onHand);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, Now);

    private static async Task<ILookup<string, ShelfListing>> TheShelf()
    {
        await using var session = SpecStore.Store.QuerySession();
        return await Shelf.ByGame(session);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Lists_each_listing_under_its_game()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And SinglesStocked: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $6.00, count 1
        await SpecStore.Given(CinderWolf, new SinglesStocked(
            CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1));

        // Then the shelf shows Mossback Badger under Thicket with 3 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(3) });

        // And the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        await Assert.That(shelf[Games.Emberhowl]).IsEquivalentTo(new[]
        {
            new ShelfListing(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1)
        });
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3), MossbackBadgerSold());

        // Then the shelf shows Mossback Badger with 2 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_listing_with_one_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(2), MossbackBadgerSold());

        // Then the shelf shows Mossback Badger with 1 on hand
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEquivalentTo(new[] { MossbackBadgerOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_listing_at_zero()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        // Then the shelf does not show Mossback Badger
        var shelf = await TheShelf();
        await Assert.That(shelf[Games.Thicket]).IsEmpty();
    }

    /// <summary>Slice 2's change for trade-ins, pending until it is built: the shelf counts copies traded in.</summary>
    [Test, BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
    public void Counts_traded_in_copies()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SinglesTradedIn for that listing: $2.50, count 2
        // Then the shelf shows Mossback Badger with 5 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    /// <summary>Slice 2's change for trade-ins, pending until it is built: a trade-in can open a listing.</summary>
    [Test, BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
    public void Shows_a_listing_a_trade_in_opened()
    {
        // Given SinglesTradedIn: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        // Then the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
