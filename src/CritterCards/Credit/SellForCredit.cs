using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;
using ConcurrencyStyle = Wolverine.Marten.ConcurrencyStyle;

namespace CritterCards.Credit;

/// <summary>
/// Slice 11: the clerk sells one single at its listing's price, paid from the store credit of the customer whose
/// phone is given. It records the same SingleSold as a counter sale, plus StoreCreditSpent.
/// </summary>
public sealed record SellSingleForCredit(
    Guid ListingId,
    string Phone);

/// <summary>
/// Slice 11: the clerk sells one sealed product at its sealed listing's price, paid from the store credit of the
/// customer whose phone is given. It records the same SealedSold as a counter sale, plus StoreCreditSpent.
/// </summary>
public sealed record SellSealedForCredit(
    Guid SealedListingId,
    string Phone);

/// <summary>What a sale for store credit does, whatever it sells.</summary>
public static class CreditSale
{
    /// <summary>The customer whose phone a sale is for: the id of their store credit stream.</summary>
    public static Guid CustomerIdOf(string phone) => Customer.IdFor(phone);

    /// <summary>Why the customer's store credit does not cover a price, or null if it does. A customer with none has $0.00.</summary>
    public static string? ShortfallOf(StoreCredit? credit, decimal price) =>
        (credit?.Balance ?? 0m) < price
            ? $"The customer's store credit does not cover the price, {price}."
            : null;

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Refuse(string? reason) =>
        reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
}

/// <summary>
/// Handles SellSingleForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/single-for-credit, in
/// Wolverine's aggregate handler workflow. It fetches the listing, then the customer's store credit, each for exclusive
/// writing, so a second sale of either waits for this one to be saved and then decides on what it recorded. It saves
/// once, so the sale and the credit spent are recorded together or not at all.
/// </summary>
public static class SellSingleForCreditHandler
{
    public static Guid CustomerIdOf(SellSingleForCredit command) => CreditSale.CustomerIdOf(command.Phone);

    public static ProblemDetails Validate(Listing listing, StoreCredit? credit) =>
        CreditSale.Refuse(listing.OnHand < 1
            ? SellSingleHandler.NoneLeft
            : CreditSale.ShortfallOf(credit, listing.Price));

    [WolverinePost("/sales/single-for-credit"), EmptyResponse]
    public static void Handle(
        SellSingleForCredit command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = SellSingleHandler.NeverStocked)]
        IEventStream<Listing> listing,
        [WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive, FromMethod = nameof(CustomerIdOf))]
        IEventStream<StoreCredit> credit,
        TimeProvider clock)
    {
        var sold = listing.Aggregate!;
        var now = clock.GetUtcNow();
        listing.AppendOne(new SingleSold(sold.Id, sold.Game, sold.Price, now));
        credit.AppendOne(new StoreCreditSpent(credit.Id, sold.Price, now));
    }
}

/// <summary>
/// Handles SellSealedForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/sealed-for-credit, as
/// SellSingleForCreditHandler handles a single.
/// </summary>
public static class SellSealedForCreditHandler
{
    public const string NeverStocked = "That sealed listing was never stocked.";

    public static Guid CustomerIdOf(SellSealedForCredit command) => CreditSale.CustomerIdOf(command.Phone);

    public static ProblemDetails Validate(SealedListing listing, StoreCredit? credit) =>
        CreditSale.Refuse(listing.OnHand < 1
            ? "None are left on that sealed listing."
            : CreditSale.ShortfallOf(credit, listing.Price));

    [WolverinePost("/sales/sealed-for-credit"), EmptyResponse]
    public static void Handle(
        SellSealedForCredit command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverStocked)]
        IEventStream<SealedListing> listing,
        [WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive, FromMethod = nameof(CustomerIdOf))]
        IEventStream<StoreCredit> credit,
        TimeProvider clock)
    {
        var sold = listing.Aggregate!;
        var now = clock.GetUtcNow();
        listing.AppendOne(new SealedSold(sold.Id, sold.Game, sold.Kind, sold.Price, now));
        credit.AppendOne(new StoreCreditSpent(credit.Id, sold.Price, now));
    }
}
