using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;

namespace CritterCards.Specs;

/// <summary>
/// See store credit reads the view an inline projection keeps in the event store, as a clerk asks for it by phone,
/// and the last spec reads it from the endpoint GET /store-credit/{phone} with Alba.
/// </summary>
[BobcatFeature("See store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StoreCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StoreCreditSpecs(ShopHost shop)
{
    private static readonly Guid TheCustomer = Customer.IdFor("555-0142");

    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static readonly Guid AnotherTradeIn = new("1d9b4e7c-6a2f-4c8e-9b3d-5e0a7f1c2b84");

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 30, 0, TimeSpan.Zero);

    private static async Task<StoreCredit> StoreCreditFor(string phone)
    {
        await using var session = SpecStore.Store.QuerySession();
        return await StoreCreditEndpoint.Get(phone, session, CancellationToken.None);
    }

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Shows_a_customers_balance()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        // And StoreCreditIssued to that customer: $1.62
        // And StoreCreditSpent by that customer: $2.50
        await SpecStore.Given(
            TheCustomer,
            new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now),
            new StoreCreditIssued(TheCustomer, AnotherTradeIn, 1.62m, Now),
            new StoreCreditSpent(TheCustomer, 2.50m, Now));

        // Then store credit for 555-0142 shows $4.32
        await Assert.That(await StoreCreditFor("555-0142")).IsEqualTo(new StoreCredit(TheCustomer, 4.32m));
    }

    [Test]
    public async Task Shows_none_for_a_customer_with_none()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now));

        // Then store credit for 555-0199 shows $0.00
        await Assert.That(await StoreCreditFor("555-0199")).IsEqualTo(new StoreCredit(Customer.IdFor("555-0199"), 0.00m));
    }

    [Test]
    public async Task Finds_a_customer_however_their_phone_is_written()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now));

        // Then store credit for (555) 0142 shows $5.20
        await Assert.That(await StoreCreditFor("(555) 0142")).IsEqualTo(new StoreCredit(TheCustomer, 5.20m));
    }

    [Test]
    public async Task Answers_over_http()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, new StoreCreditIssued(TheCustomer, ATradeIn, 5.20m, Now));

        // When GET /store-credit/555-0142
        // Then the answer is 200 OK, with store credit for that customer of $5.20
        var answer = await shop.Host.Scenario(x =>
        {
            x.Get.Url("/store-credit/555-0142");
            x.StatusCodeShouldBeOk();
        });
        await Assert.That(await answer.ReadAsJsonAsync<StoreCredit>()).IsEqualTo(new StoreCredit(TheCustomer, 5.20m));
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
