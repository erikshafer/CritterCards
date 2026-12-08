using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Sell a single"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(SellSingle), Chapter = "Shelf to counter sale")]
public class SellSingleSpecs
{
    [Test]
    public void Sells_one_at_the_listings_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When SellSingle for that listing
        // Then SingleSold for that listing, game Thicket, at $2.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        // When SellSingle for that listing
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_listing_never_stocked()
    {
        // Given no listing was ever stocked
        // When SellSingle for a listing id nothing has used
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
