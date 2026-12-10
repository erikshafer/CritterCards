using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

[BobcatFeature("See store credit"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(StoreCredit), Chapter = "Trade-ins")]
public class StoreCreditSpecs
{
    [Test]
    public void Shows_a_customers_balance()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // And StoreCreditIssued to that customer: $1.62
        // And StoreCreditSpent by that customer: $2.50
        // Then store credit for 555-0142 shows $4.32
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Shows_none_for_a_customer_with_none()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // Then store credit for 555-0199 shows $0.00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
