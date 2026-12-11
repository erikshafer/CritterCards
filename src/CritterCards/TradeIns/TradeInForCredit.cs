using CritterCards.Credit;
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
/// Handles TradeInForCredit as a Wolverine message and as an HTTP endpoint, POST /trade-ins/credit. Wolverine runs
/// Load, then Validate, then Handle, and saves once after Handle, so the stack and the credit issued for it are
/// recorded together or not at all.
/// </summary>
public static class TradeInForCreditHandler
{
    public static Task<StackListings> LoadAsync(
        TradeInForCredit command, IDocumentSession session, CancellationToken cancellation) =>
        TradeIn.Fetch(command.Lines, session, cancellation);

    public static ProblemDetails Validate(TradeInForCredit command, StackListings listings) =>
        (Customer.DigitsOf(command.Phone).Length == 0
            ? "A trade-in for store credit needs the customer's phone."
            : TradeIn.RefusalOf(command.Lines, listings)) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/trade-ins/credit"), EmptyResponse]
    public static IMartenOp Handle(TradeInForCredit command, StackListings listings, TimeProvider clock)
    {
        TradeIn.Buy(command.TradeInId, command.Lines, listings);
        var customerId = Customer.IdFor(command.Phone);
        var issued = new StoreCreditIssued(
            customerId, command.TradeInId, TradeIn.Pays(command.Lines, Shop.CreditTradeInRate), clock.GetUtcNow());

        // The customer's credit stream: started by their first trade-in for store credit, appended to by the rest.
        return MartenOps.Append(customerId, issued);
    }
}
