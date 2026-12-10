using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("See sealed on the shelf"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(SealedShelfListing), Chapter = "Sealed product")]
public class SealedShelfSpecs
{
    [Test]
    public void Lists_each_sealed_listing_under_its_game()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        // And SealedStocked: Emberhowl, set Ashfall, starter deck, $15.00, count 4
        // Then the sealed shelf shows the Wildwood booster box under Thicket with 2 on hand
        // And the sealed shelf shows the Ashfall starter deck under Emberhowl with 4 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Counts_down_on_a_sale()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        // And SealedSold for that sealed listing
        // Then the sealed shelf shows the Wildwood booster pack with 2 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Drops_a_sealed_listing_at_zero()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        // Then the sealed shelf does not show the Wildwood booster pack
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
