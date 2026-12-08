using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("See the shelf"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(ShelfListing), Chapter = "Shelf to counter sale")]
public class ShelfListingSpecs
{
    [Test]
    public void Lists_each_listing_under_its_game()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SinglesStocked: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $6.00, count 1
        // Then the shelf shows Mossback Badger under Thicket with 3 on hand
        // And the shelf shows Cinder Wolf under Emberhowl with 1 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Counts_down_on_a_sale()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And SingleSold for that listing
        // Then the shelf shows Mossback Badger with 2 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Drops_a_listing_at_zero()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        // Then the shelf does not show Mossback Badger
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
