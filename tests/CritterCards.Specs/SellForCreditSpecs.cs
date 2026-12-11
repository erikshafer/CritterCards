using Alba;
using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;
using Wolverine.Tracking;

namespace CritterCards.Specs;

/// <summary>
/// Slice 11 takes two commands, SellSingleForCredit and SellSealedForCredit; the slice is bound by the first. Each spec
/// sends its command through Wolverine, as a message, and the last two post to the HTTP endpoints with Alba. Over the
/// bus a refused sale records nothing; over HTTP it is a 400 with its reason.
/// </summary>
[BobcatFeature("Sell for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingleForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellForCreditSpecs(ShopHost shop)
{
    private const string Phone = "555-0142";

    private static readonly Guid TheCustomer = Customer.IdFor(Phone);

    private static readonly Guid MossbackBadger = Listing.IdFor(
        Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint);

    private static readonly Guid WildwoodPack = SealedListing.IdFor(Games.Thicket, "Wildwood", Kind.BoosterPack);

    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static SinglesStocked MossbackBadgerStocked(int count) =>
        new(MossbackBadger, Games.Thicket, "Mossback Badger", "Wildwood", Finish.NonFoil, Condition.NearMint, 2.50m, count);

    private static SingleSold MossbackBadgerSold() => new(MossbackBadger, Games.Thicket, 2.50m, ShopHost.Now);

    private static SealedStocked WildwoodPackStocked(int count) =>
        new(WildwoodPack, Games.Thicket, "Wildwood", Kind.BoosterPack, 4.50m, count);

    private static SealedSold WildwoodPackSold() => new(WildwoodPack, Games.Thicket, Kind.BoosterPack, 4.50m, ShopHost.Now);

    private static StoreCreditIssued Issued(decimal credit) => new(TheCustomer, ATradeIn, credit, ShopHost.Now);

    private static StoreCreditSpent Spent(decimal amount) => new(TheCustomer, amount, ShopHost.Now);

    /// <summary>Sends a command through Wolverine and waits until it is handled.</summary>
    private Task Send(object command) => shop.Host.InvokeMessageAndWaitAsync(command);

    [Before(Test)]
    public Task EmptyTheStore() => SpecStore.Empty();

    [Test]
    public async Task Sells_a_single_for_store_credit()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSingleForCredit for that listing, for 555-0142
        await Send(new SellSingleForCredit(MossbackBadger, Phone));

        // Then SingleSold for that listing, game Thicket, at $2.50
        await Assert.That(await SpecStore.EventsOf(MossbackBadger)).IsEquivalentTo(
            new object[] { MossbackBadgerStocked(3), MossbackBadgerSold() });

        // And StoreCreditSpent by that customer: $2.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(2.50m) });
    }

    [Test]
    public async Task Sells_sealed_product_for_store_credit()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSealedForCredit for that sealed listing, for 555-0142
        await Send(new SellSealedForCredit(WildwoodPack, Phone));

        // Then SealedSold for that sealed listing, game Thicket, booster pack, at $4.50
        await Assert.That(await SpecStore.EventsOf(WildwoodPack)).IsEquivalentTo(
            new object[] { WildwoodPackStocked(3), WildwoodPackSold() });

        // And StoreCreditSpent by that customer: $4.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(4.50m) });
    }

    [Test]
    public async Task Refuses_when_the_credit_is_short()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $1.62
        await SpecStore.Given(TheCustomer, Issued(1.62m));

        // When SellSingleForCredit for that listing, for 555-0142
        await Send(new SellSingleForCredit(MossbackBadger, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 1
        // And SingleSold for that listing
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSingleForCredit for that listing, for 555-0142
        await Send(new SellSingleForCredit(MossbackBadger, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(3);
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        // Given StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSingleForCredit for a listing id nothing has used, for 555-0142
        await Send(new SellSingleForCredit(Guid.NewGuid(), Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(1);
    }

    [Test]
    public async Task Refuses_sealed_product_when_the_credit_is_short()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $1.62
        await SpecStore.Given(TheCustomer, Issued(1.62m));

        // When SellSealedForCredit for that sealed listing, for 555-0142
        await Send(new SellSealedForCredit(WildwoodPack, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(2);
    }

    [Test]
    public async Task Refuses_sealed_product_when_none_are_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 1
        // And SealedSold for that sealed listing
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When SellSealedForCredit for that sealed listing, for 555-0142
        await Send(new SellSealedForCredit(WildwoodPack, Phone));

        // Then the command is refused and no event is appended
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(3);
    }

    [Test]
    public async Task Answers_over_http_for_a_single()
    {
        // Given SinglesStocked: Thicket, Mossback Badger, set Wildwood, non-foil, near mint, $2.50, count 3
        await SpecStore.Given(MossbackBadger, MossbackBadgerStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When POST /sales/single-for-credit for that listing, for 555-0142
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSingleForCredit(MossbackBadger, Phone)).ToUrl("/sales/single-for-credit");
            x.StatusCodeShouldBe(204);
        });

        // And StoreCreditSpent by that customer: $2.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(2.50m) });

        // When POST /sales/single-for-credit for that listing, for 555-0199, a customer with no store credit
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSingleForCredit(MossbackBadger, "555-0199")).ToUrl("/sales/single-for-credit");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("The customer's store credit does not cover the price, 2.50.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(4);
    }

    [Test]
    public async Task Answers_over_http_for_sealed_product()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $4.50, count 3
        await SpecStore.Given(WildwoodPack, WildwoodPackStocked(3));

        // And StoreCreditIssued to the customer with phone 555-0142: $5.20
        await SpecStore.Given(TheCustomer, Issued(5.20m));

        // When POST /sales/sealed-for-credit for that sealed listing, for 555-0142
        // Then the answer is 204 No Content
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSealedForCredit(WildwoodPack, Phone)).ToUrl("/sales/sealed-for-credit");
            x.StatusCodeShouldBe(204);
        });

        // And StoreCreditSpent by that customer: $4.50
        await Assert.That(await SpecStore.EventsOf(TheCustomer)).IsEquivalentTo(new object[] { Issued(5.20m), Spent(4.50m) });

        // When POST /sales/sealed-for-credit for that sealed listing, for 555-0142 again, with $0.70 left
        // Then the answer is 400, a problem whose detail gives the reason, and no event is appended
        await shop.Host.Scenario(x =>
        {
            x.Post.Json(new SellSealedForCredit(WildwoodPack, Phone)).ToUrl("/sales/sealed-for-credit");
            x.StatusCodeShouldBe(400);
            x.ContentShouldContain("The customer's store credit does not cover the price, 4.50.");
        });
        await Assert.That(await SpecStore.EventCount()).IsEqualTo(4);
    }
}
