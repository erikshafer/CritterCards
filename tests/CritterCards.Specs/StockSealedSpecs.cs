using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;

namespace CritterCards.Specs;

[BobcatFeature("Stock sealed product"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(StockSealed), Chapter = "Sealed product")]
public class StockSealedSpecs
{
    [Test]
    public void Opens_a_sealed_listing()
    {
        // Given nothing
        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 2
        // Then SealedStocked for that sealed listing: Thicket, set Wildwood, booster box, $110.00, count 2
        // And that sealed listing has 2 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Adds_to_a_sealed_listing()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 1
        // Then SealedStocked for the same sealed listing, count 1
        // And that sealed listing has 3 on hand
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        // When StockSealed: Thicket, set Wildwood, booster box, $0.00, count 2
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_count_under_one()
    {
        // Given nothing
        // When StockSealed: Thicket, set Wildwood, booster box, $110.00, count 0
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        // When StockSealed: a game the shop does not sell, set Wildwood, booster box, $110.00, count 2
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_restock_at_another_price()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster box, $110.00, count 2
        // When StockSealed: Thicket, set Wildwood, booster box, $120.00, count 1
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
