using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("Stock singles"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(StockSingles), Chapter = "Shelf to counter sale")]
public class StockSinglesSpecs
{
    [Test]
    public void Opens_a_listing()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // Then SinglesStocked for a new listing with those fields and count 3
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When StockSingles: the same game, card, set, finish and condition, $2.50, count 2
        // Then SinglesStocked for the same listing with count 2
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_restock_at_another_price()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When StockSingles: the same game, card, set, finish and condition, $3.00, count 2
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_price_of_zero_or_less()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $0.00, count 3
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_count_under_one()
    {
        // Given no listing for Thicket, Mossback Badger, set Wildwood, non-foil, near mint
        // When StockSingles: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 0
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_game_the_shop_does_not_sell()
    {
        // Given the shop sells Thicket and Emberhowl
        // When StockSingles: Driftmoor, Salt Heron, set Shoals, non-foil, near mint, $2.50, count 1
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
