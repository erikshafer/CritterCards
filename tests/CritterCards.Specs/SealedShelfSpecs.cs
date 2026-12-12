using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

/// <summary>
/// See sealed on the shelf runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a sealed listing's
/// events and reads the sealed shelf as a clerk does, from the endpoint GET /shelf/sealed. The sealed shelf is kept by
/// an inline projection, so it is up to date as soon as the events are saved.
/// </summary>
[BobcatFeature("See sealed on the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SealedShelfListing), Chapter = "Sealed product")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SealedShelfSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid WildwoodBox = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterBox);

    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly Guid AshfallDeck = SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.StarterDeck);

    private static SealedStocked WildwoodPackStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedShelfListing WildwoodPackOnTheShelf(int onHand) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, onHand);

    private static SealedSold WildwoodPackSold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, ShopHost.Now);

    /// <summary>The sealed shelf lists these sealed listings, each as its set and kind, in this order, and no others.</summary>
    [Then("the sealed shelf lists, in this order, {products}")]
    internal void ThenTheSealedShelfListsInOrder(SealedShelfListing[]? shelf, params string[] products) =>
        SpecAssert.Check(
            "the sealed listings, in order",
            string.Join(", ", (shelf ?? []).Select(listing => $"{listing.Set} {listing.Kind}")),
            string.Join(", ", products));

    [Test]
    public async Task Lists_each_sealed_listing_under_its_game()
    {
        await GivenEvents<SealedListing>(WildwoodBox, new SealedStocked(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2));
        await GivenEvents<SealedListing>(AshfallDeck, new SealedStocked(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4));
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(36));

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenResponseIs(200);
        ThenMatches(shelf, new[]
        {
            new SealedShelfListing(AshfallDeck, Games.Emberhowl, "Ashfall", Kind.StarterDeck, 15.00m, 4),
            WildwoodPackOnTheShelf(36),
            new SealedShelfListing(WildwoodBox, Games.Thicket, "Wildwood", Kind.BoosterBox, 110.00m, 2),
        });
        ThenTheSealedShelfListsInOrder(shelf, "Ashfall StarterDeck", "Wildwood BoosterPack", "Wildwood BoosterBox");
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3), WildwoodPackSold());

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenMatches(shelf, new[] { WildwoodPackOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_sealed_listing_with_one_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(2), WildwoodPackSold());

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenMatches(shelf, new[] { WildwoodPackOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_sealed_listing_at_zero()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());

        var shelf = await WhenReading<SealedShelfListing[]>("/shelf/sealed");

        ThenMatches(shelf, Array.Empty<SealedShelfListing>());
    }
}
