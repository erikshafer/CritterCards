using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("Sell sealed product"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(SellSealed), Chapter = "Sealed product")]
public class SellSealedSpecs
{
    [Test]
    public void Sells_one_at_the_listings_price()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        // When SellSealed for that sealed listing
        // Then SealedSold for that sealed listing, game Thicket, booster pack, at $4.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_none_are_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        // When SellSealed for that sealed listing
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_sealed_listing_never_stocked()
    {
        // Given no sealed listing was ever stocked
        // When SellSealed for a sealed listing id nothing has used
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
