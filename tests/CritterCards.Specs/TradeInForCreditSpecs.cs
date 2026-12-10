using Bobcat;
using Bobcat.TUnit;
using CritterCards.TradeIns;

namespace CritterCards.Specs;

[BobcatFeature("Trade in for store credit"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(TradeInForCredit), Chapter = "Trade-ins")]
public class TradeInForCreditSpecs
{
    [Test]
    public void Buys_a_stack_for_store_credit()
    {
        // Given nothing
        // When TradeInForCredit for the customer with phone 555-0142,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        // Then SinglesTradedIn for the Cinder Wolf listing: $4.00, count 2, for that trade-in
        // And StoreCreditIssued to the customer with phone 555-0142, for that trade-in: $5.20
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Rounds_each_card_down_to_the_cent()
    {
        // Given nothing
        // When TradeInForCredit for the customer with phone 555-0142,
        //   with one line: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // Then StoreCreditIssued to that customer, for that trade-in: $1.62
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_trade_in_with_no_customers_phone()
    {
        // Given nothing
        // When TradeInForCredit with no phone,
        //   with one line: Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 2
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_bad_line_as_a_trade_in_for_cash_does()
    {
        // Given nothing
        // When TradeInForCredit for the customer with phone 555-0142, with two lines:
        //   Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 2
        //   Emberhowl, Cinder Wolf, set Ashfall, foil, lightly played, $4.00, count 0
        // Then the command is refused and no event is appended, for either line
        // (A trade-in for store credit is refused for each reason TradeInForCashSpecs gives: an empty stack, a price of
        // zero or less, a count under one, a game the shop does not sell, or a price that is not its listing's.)
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
