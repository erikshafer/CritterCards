using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Singles;

namespace CritterCards.Specs;

/// <summary>
/// Slice 11 takes two commands, SellSingleForCredit and SellSealedForCredit; the slice is bound by the first. It runs
/// on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine, as a message, and the
/// last four post it to the HTTP endpoints. Over the bus a refused sale records nothing; over HTTP it is a 400 with its
/// reason, the sale that loses a race included.
/// </summary>
[BobcatFeature("Sell for store credit"), BobcatScenario]
[BobcatSlice(SliceType = typeof(SellSingleForCredit), Chapter = "Trade-ins")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class SellForCreditSpecs(ShopHost shop) : ShopSpec(shop)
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

    [Test]
    public async Task Sells_a_single_for_store_credit()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenEventsOn<Listing>(MossbackBadger, MossbackBadgerSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(2.50m));
    }

    [Test]
    public async Task Sells_sealed_product_for_store_credit()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSealedForCredit(WildwoodPack, Phone));

        ThenEventsOn<SealedListing>(WildwoodPack, WildwoodPackSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(4.50m));
    }

    [Test]
    public async Task Refuses_when_the_credit_is_short()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(1.62m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_when_none_are_left()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(1), MossbackBadgerSold());
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_listing_never_stocked()
    {
        await GivenNoEventsFor<Listing>(MossbackBadger);
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSingleForCredit(MossbackBadger, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_sealed_product_when_the_credit_is_short()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(1.62m));

        await WhenInvoked(new SellSealedForCredit(WildwoodPack, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_sealed_product_when_none_are_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(1), WildwoodPackSold());
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenInvoked(new SellSealedForCredit(WildwoodPack, Phone));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http_for_a_single()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenPosted(new SellSingleForCredit(MossbackBadger, Phone), "/sales/single-for-credit");

        ThenResponseIs(204);
        ThenEventsOn<Listing>(MossbackBadger, MossbackBadgerSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(2.50m));
    }

    [Test]
    public async Task Refuses_a_single_over_http_with_its_reason()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(3));
        await GivenNoEventsFor<StoreCredit>(TheCustomer);

        await WhenPosted(new SellSingleForCredit(MossbackBadger, Phone), "/sales/single-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("The customer's store credit does not cover the price, 2.50.");
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http_for_sealed_product()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await WhenPosted(new SellSealedForCredit(WildwoodPack, Phone), "/sales/sealed-for-credit");

        ThenResponseIs(204);
        ThenEventsOn<SealedListing>(WildwoodPack, WildwoodPackSold());
        ThenEventsOn<StoreCredit>(TheCustomer, Spent(4.50m));
    }

    [Test]
    public async Task Refuses_sealed_product_over_http_with_its_reason()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m), Spent(4.50m));

        await WhenPosted(new SellSealedForCredit(WildwoodPack, Phone), "/sales/sealed-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("The customer's store credit does not cover the price, 4.50.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_last_copy()
    {
        await GivenEvents<Listing>(MossbackBadger, MossbackBadgerStocked(1));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await using (await AnotherClerk.Records<Listing>(MossbackBadger, MossbackBadgerSold()))
            await WhenPosted(new SellSingleForCredit(MossbackBadger, Phone), "/sales/single-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("None are left on that listing.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_the_sale_that_loses_the_race_for_the_customers_credit()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPackStocked(3));
        await GivenEventsOn<StoreCredit>(TheCustomer, Issued(5.20m));

        await using (await AnotherClerk.Records<StoreCredit>(TheCustomer, Spent(2.50m)))
            await WhenPosted(new SellSealedForCredit(WildwoodPack, Phone), "/sales/sealed-for-credit");

        ThenResponseIs(400);
        ThenRefusedWith("The customer's store credit does not cover the price, 4.50.");
        ThenNoEvents();
    }
}
