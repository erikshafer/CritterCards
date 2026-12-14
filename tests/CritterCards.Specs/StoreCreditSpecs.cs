using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

/// <summary>
/// See store credit runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a customer's credit events
/// and reads their store credit as a clerk does, by phone, from the endpoint GET /store-credit/{phone}. Store credit is
/// kept by an inline projection, so it is up to date as soon as the events are saved.
/// </summary>
[BobcatFeature("See store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StoreCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StoreCreditSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid TheCustomer = Customer.IdFor("555-0142");

    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static readonly Guid AnotherTradeIn = new("1d9b4e7c-6a2f-4c8e-9b3d-5e0a7f1c2b84");

    private static StoreCreditIssued Issued(Guid tradeIn, decimal credit) => new(TheCustomer, tradeIn, credit, ShopHost.Now);

    private static StoreCreditSpent Spent(decimal amount) => new(TheCustomer, amount, ShopHost.Now);

    [Test]
    public async Task Shows_a_customers_balance()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m), Issued(AnotherTradeIn, 1.62m), Spent(2.50m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0142");

        ThenMatches(credit, new StoreCredit(TheCustomer, 4.32m));
    }

    [Test]
    public async Task Shows_none_for_a_customer_with_none()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0199");

        ThenMatches(credit, new StoreCredit(Customer.IdFor("555-0199"), 0.00m));
    }

    [Test]
    public async Task Finds_a_customer_however_their_phone_is_written()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m));

        var credit = await WhenReading<StoreCredit>("/store-credit/(555) 0142");

        ThenMatches(credit, new StoreCredit(TheCustomer, 5.20m));
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<StoreCredit>(TheCustomer, Issued(ATradeIn, 5.20m));

        var credit = await WhenReading<StoreCredit>("/store-credit/555-0142");

        ThenResponseIs(200);
        ThenMatches(credit, new StoreCredit(TheCustomer, 5.20m));
    }

    /// <summary>Slice 10's change for tournaments, pending until it is built: store credit counts prizes.</summary>
    [Test, BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
    public void Counts_prizes()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // And PrizeAwarded to that customer: $10.00
        // Then store credit for 555-0142 shows $15.20
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    /// <summary>Slice 10's change for tournaments, pending until it is built: prize credit is spent like any other.</summary>
    [Test, BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
    public void Spends_prize_credit_like_any_other()
    {
        // Given PrizeAwarded to the customer with phone 555-0142: $10.00
        // And StoreCreditSpent by that customer: $2.50
        // Then store credit for 555-0142 shows $7.50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
