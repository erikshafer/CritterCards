using Bobcat;
using Bobcat.TUnit;
using CritterCards.Singles;

namespace CritterCards.Specs;

[BobcatFeature("See today's sales"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(TodaysSales), Chapter = "Shelf to counter sale")]
public class TodaysSalesSpecs
{
    [Test]
    public void Counts_todays_sales_only()
    {
        // Given SingleSold at $3.00 yesterday
        // And SingleSold at $2.50 today
        // And SingleSold at $4.00 today
        // Then today's sales show 2 singles and a total of $6.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
