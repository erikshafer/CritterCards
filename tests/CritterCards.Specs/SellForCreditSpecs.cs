using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

/// <summary>Slice 11 takes two commands, SellSingleForCredit and SellSealedForCredit; the slice is bound by the first.</summary>
[BobcatFeature("Sell for store credit"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(SellSingleForCredit), Chapter = "Trade-ins")]
public class SellForCreditSpecs
{
    [Test]
    public void Sells_a_single_for_store_credit()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        // When SellSingleForCredit for that listing, for 555-0142
        // Then SingleSold for that listing, game Thicket, at $2.50
        // And StoreCreditSpent by that customer: $2.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Sells_sealed_product_for_store_credit()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        // When SellSealedForCredit for that sealed listing, for 555-0142
        // Then SealedSold for that sealed listing, game Thicket, booster pack, at $4.50
        // And StoreCreditSpent by that customer: $4.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_the_credit_is_short()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        // And StoreCreditIssued to the customer with phone 555-0142: $1.62
        // When SellSingleForCredit for that listing, for 555-0142
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        // When SellSingleForCredit for that listing, for 555-0142
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_listing_never_stocked()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // When SellSingleForCredit for a listing id nothing has used, for 555-0142
        // Then the command is refused and no event is appended
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
