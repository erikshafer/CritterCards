using CritterCards.Credit;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.TradeIns;

/// <summary>
/// Slice 9: the clerk buys a customer's stack of singles for store credit, issued to the customer whose phone is
/// given. As for cash, the stack is bought together or refused together, and the command carries its trade-in id.
/// </summary>
public sealed record TradeInForCredit(
    Guid TradeInId,
    string Phone,
    IReadOnlyList<TradeInLine> Lines);

/// <summary>
/// Handles TradeInForCredit as a Wolverine message and as an HTTP endpoint, POST /trade-ins/credit, in Wolverine's
/// aggregate handler workflow. Wolverine runs Load, which fetches the stack's listings, then Validate, then Handle, and
/// fetches the customer's store credit for writing, by the id their phone gives: before Load over HTTP, and after
/// Validate, just before Handle, as a message. It saves once after Handle, so the stack and the credit issued for it are
/// recorded together or not at all. Neither fetch takes a lock: a trade-in that another clerk's sale or trade-in beats
/// to the customer's credit or to a listing fails at the save and records nothing: a 409 over HTTP, and a
/// ConcurrencyException as a message. One beaten to starting the customer's first credit, by a tournament's finish or
/// another trade-in, is tried again, as a message or over HTTP, and issues its credit on top. Over HTTP it is tried
/// again only within two seconds of the request's start, and is a 409 after that.
/// </summary>
public static class TradeInForCreditHandler
{
    /// <summary>The customer whose phone a trade-in is for: the id of their store credit stream.</summary>
    public static Guid CustomerIdOf(TradeInForCredit command) => Customer.IdFor(command.Phone);

    public static Task<StackListings> LoadAsync(
        TradeInForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        TradeIn.Fetch(command.Lines, session, cancellation);

    public static ProblemDetails Validate(TradeInForCredit command, StackListings listings) =>
        (Customer.DigitsOf(command.Phone).Length == 0
            ? "A trade-in for store credit needs the customer's phone."
            : TradeIn.RefusalOf(command.Lines, listings)) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    /// <summary>
    /// Buys the stack and issues its credit. The customer's credit stream is started by their first trade-in for store
    /// credit and appended to by the rest.
    /// </summary>
    [WolverinePost("/trade-ins/credit"), EmptyResponse]
    public static void Handle(
        TradeInForCredit command,
        StackListings listings,
        [WriteAggregate(Required = false, FromMethod = nameof(CustomerIdOf))] IEventStream<StoreCredit> credit,
        TimeProvider clock)
    {
        TradeIn.Buy(command.TradeInId, command.Lines, listings);
        credit.AppendOne(new StoreCreditIssued(
            credit.Id, command.TradeInId, TradeIn.Pays(command.Lines, Shop.CreditTradeInRate), clock.GetUtcNow()));
    }
}
