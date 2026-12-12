using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

/// <summary>
/// See the shelf runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a listing's events and reads
/// the shelf as a clerk does, from the endpoint GET /shelf. The shelf is kept by an inline projection, so it is up to
/// date as soon as the events are saved.
/// </summary>
[BobcatFeature("See the shelf"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class ShelfListingSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid FernbackToad = Listing.IdFor(
        Games.Thicket, "Fernback Toad", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid PyreFox = Listing.IdFor(
        Games.Emberhowl, "Pyre Fox", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid CinderWolf = Listing.IdFor(
        Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed);

    private static readonly Guid ATradeIn = new("5b0e7c1a-9d2f-4c6b-8e3a-1f4d7a2c9b60");

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static ShelfListing MossbackBadgerOnTheShelf(int onHand) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, onHand);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, ShopHost.Now);

    /// <summary>The shelf lists these cards, in this order, and no others.</summary>
    [Then("the shelf lists, in this order, {cards}")]
    internal void ThenTheShelfListsInOrder(ShelfListing[]? shelf, params string[] cards) =>
        SpecAssert.Check(
            "the cards, in order",
            string.Join(", ", (shelf ?? []).Select(listing => listing.Card)),
            string.Join(", ", cards));

    /// <summary>The answer names its fields in camel case, as the shop's other answers do.</summary>
    [Then("the answer names its fields in camel case")]
    internal async Task ThenTheAnswerNamesItsFieldsInCamelCase() =>
        SpecAssert.Fact(
            (await LastResponse!.ReadAsTextAsync()).Contains("\"onHand\""),
            "the answer names a listing's count on hand \"onHand\"");

    [Test]
    public async Task Lists_each_listing_under_its_game()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEvents<Listing>(PyreFox, new SinglesStocked(
            PyreFox, Games.Emberhowl, "Pyre Fox", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1));
        await GivenEvents<Listing>(FernbackToad, new SinglesStocked(
            FernbackToad, Games.Thicket, "Fernback Toad", "Wildwood", Finish.NonFoil, Condition.NearMint, 3.00m, 2));

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenResponseIs(200);
        ThenMatches(shelf, new[]
        {
            new ShelfListing(PyreFox, Games.Emberhowl, "Pyre Fox", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 6.00m, 1),
            new ShelfListing(FernbackToad, Games.Thicket, "Fernback Toad", "Wildwood", Finish.NonFoil, Condition.NearMint, 3.00m, 2),
            MossbackBadgerOnTheShelf(3),
        });
        ThenTheShelfListsInOrder(shelf, "Pyre Fox", "Fernback Toad", "Mossback Badger");
        await ThenTheAnswerNamesItsFieldsInCamelCase();
    }

    [Test]
    public async Task Counts_down_on_a_sale()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3), MossbackBadgerSold());

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[] { MossbackBadgerOnTheShelf(2) });
    }

    [Test]
    public async Task Keeps_a_listing_with_one_left()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(2), MossbackBadgerSold());

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[] { MossbackBadgerOnTheShelf(1) });
    }

    [Test]
    public async Task Drops_a_listing_at_zero()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, Array.Empty<ShelfListing>());
    }

    [Test]
    public async Task Counts_traded_in_copies()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3), new SinglesTradedIn(
            MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, 2, ATradeIn));

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[] { MossbackBadgerOnTheShelf(5) });
    }

    [Test]
    public async Task Shows_a_listing_a_trade_in_opened()
    {
        await GivenEvents<Listing>(CinderWolf, new SinglesTradedIn(
            CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1, ATradeIn));

        var shelf = await WhenReading<ShelfListing[]>("/shelf");

        ThenMatches(shelf, new[]
        {
            new ShelfListing(CinderWolf, Games.Emberhowl, "Cinder Wolf", "Ashfall", Finish.Foil, Condition.LightlyPlayed, 4.00m, 1)
        });
    }
}
