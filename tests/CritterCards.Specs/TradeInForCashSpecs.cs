using Bobcat;
using Bobcat.TUnit;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

[BobcatFeature("Trade in for cash"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(TradeInForCash), Chapter = "Trade-ins")]
public class TradeInForCashSpecs
{
    [Test]
    public void Buys_a_stack_for_cash()
    {
        // Given nothing
        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        // Then SinglesTradedIn for the Mossback Badger listing: $2.50, count 2, for that trade-in
        // And SinglesTradedIn for the Cinder Wolf listing: $4.00, count 1, for that trade-in
        // And TradeInPaidInCash for that trade-in: 3 cards, $4.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Adds_to_a_listing()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When TradeInForCash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        // Then SinglesTradedIn for the same listing, count 2
        // And that listing has 5 on hand
        // And TradeInPaidInCash for that trade-in: 2 cards, $2.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Rounds_each_card_down_to_the_cent()
    {
        // Given nothing
        // When TradeInForCash, with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.99, count 1
        // Then TradeInPaidInCash for that trade-in: 1 card, $1.49
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_an_empty_stack()
    {
        // Given nothing
        // When TradeInForCash, with no lines
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_price_of_zero_or_less()
    {
        // Given nothing
        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $0.00, count 1
        // Then the command is refused and no event is appended, for either line
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_count_under_one()
    {
        // Given nothing
        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 0
        // Then the command is refused and no event is appended, for either line
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   a game the shop does not sell, a card, a set, foil, lightly played, $4.00, count 1
        // Then the command is refused and no event is appended, for either line
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_price_that_is_not_its_listings()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // When TradeInForCash, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $3.00, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 1
        // Then the command is refused and no event is appended, for either line
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
