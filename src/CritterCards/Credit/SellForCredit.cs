using CritterCards.Sealed;
using CritterCards.Singles;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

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

/// <summary>A sale of a single for store credit: the listing and the customer's store credit, each fetched for writing.</summary>
public sealed record SingleForCredit(IEventStream<Listing> Listing, IEventStream<StoreCredit> Credit);

/// <summary>A sale of sealed product for store credit: the sealed listing and the customer's store credit, each fetched for writing.</summary>
public sealed record SealedForCredit(IEventStream<SealedListing> Listing, IEventStream<StoreCredit> Credit);

/// <summary>What a sale for store credit does, whatever it sells.</summary>
public static class CreditSale
{
    /// <summary>Why the customer's store credit does not cover a price, or null if it does. A customer with none has $0.00.</summary>
    public static string? ShortfallOf(IEventStream<StoreCredit> credit, decimal price) =>
        (credit.Aggregate?.Balance ?? 0m) < price
            ? $"The customer's store credit does not cover the price, {price}."
            : null;

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Refuse(string? reason) =>
        reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
}

/// <summary>
/// Handles SellSingleForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/single-for-credit. Wolverine
/// runs Load, then Validate, then Handle, and saves once after Handle, so the sale and the credit spent are recorded
/// together or not at all, and the save checks the versions of both streams.
/// </summary>
public static class SellSingleForCreditHandler
{
    public static async Task<SingleForCredit> LoadAsync(
        SellSingleForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        new(await session.Events.FetchForWriting<Listing>(command.ListingId, cancellation),
            await session.Events.FetchForWriting<StoreCredit>(Customer.IdFor(command.Phone), cancellation));

    public static ProblemDetails Validate(SingleForCredit sale) =>
        CreditSale.Refuse(sale.Listing.Aggregate switch
        {
            null => "That listing was never stocked.",
            { OnHand: < 1 } => "None are left on that listing.",
            var listing => CreditSale.ShortfallOf(sale.Credit, listing.Price),
        });

    [WolverinePost("/sales/single-for-credit"), EmptyResponse]
    public static void Handle(SellSingleForCredit command, SingleForCredit sale, TimeProvider clock)
    {
        var listing = sale.Listing.Aggregate!;
        var now = clock.GetUtcNow();
        sale.Listing.AppendOne(new SingleSold(listing.Id, listing.Game, listing.Price, now));
        sale.Credit.AppendOne(new StoreCreditSpent(sale.Credit.Id, listing.Price, now));
    }
}

/// <summary>
/// Handles SellSealedForCredit as a Wolverine message and as an HTTP endpoint, POST /sales/sealed-for-credit, as
/// SellSingleForCreditHandler handles a single.
/// </summary>
public static class SellSealedForCreditHandler
{
    public static async Task<SealedForCredit> LoadAsync(
        SellSealedForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        new(await session.Events.FetchForWriting<SealedListing>(command.SealedListingId, cancellation),
            await session.Events.FetchForWriting<StoreCredit>(Customer.IdFor(command.Phone), cancellation));

    public static ProblemDetails Validate(SealedForCredit sale) =>
        CreditSale.Refuse(sale.Listing.Aggregate switch
        {
            null => "That sealed listing was never stocked.",
            { OnHand: < 1 } => "None are left on that sealed listing.",
            var listing => CreditSale.ShortfallOf(sale.Credit, listing.Price),
        });

    [WolverinePost("/sales/sealed-for-credit"), EmptyResponse]
    public static void Handle(SellSealedForCredit command, SealedForCredit sale, TimeProvider clock)
    {
        var listing = sale.Listing.Aggregate!;
        var now = clock.GetUtcNow();
        sale.Listing.AppendOne(new SealedSold(listing.Id, listing.Game, listing.Kind, listing.Price, now));
        sale.Credit.AppendOne(new StoreCreditSpent(sale.Credit.Id, listing.Price, now));
    }
}
