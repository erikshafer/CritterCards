using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.TradeIns;

/// <summary>
/// Slice 8: the clerk buys a customer's stack of singles for cash. The stack is bought together or refused together.
/// The trade-in id is minted by whoever sends the command, a new UUID for each trade-in, so the command carries it.
/// </summary>
public sealed record TradeInForCash(
    Guid TradeInId,
    IReadOnlyList<TradeInLine> Lines);

/// <summary>The cash paid for a trade-in, appended to the trade-in's own stream, under its trade-in id.</summary>
public sealed record TradeInPaidInCash(
    Guid TradeInId,
    int Cards,
    decimal CashPaid,
    DateTimeOffset PaidAt);

/// <summary>
/// Handles TradeInForCash as a Wolverine message and as an HTTP endpoint, POST /trade-ins/cash. Wolverine runs Load,
/// then Validate, then Handle, and saves once after Handle, so the stack and its payment are recorded together or
/// not at all.
/// </summary>
public static class TradeInForCashHandler
{
    public static Task<StackListings> LoadAsync(
        TradeInForCash command, IDocumentSession session, CancellationToken cancellation) =>
        TradeIn.Fetch(command.Lines, session, cancellation);

    public static ProblemDetails Validate(TradeInForCash command, StackListings listings) =>
        TradeIn.RefusalOf(command.Lines, listings) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/trade-ins/cash"), EmptyResponse]
    public static StartStreamWithoutAggregate Handle(TradeInForCash command, StackListings listings, TimeProvider clock)
    {
        var cards = TradeIn.Buy(command.TradeInId, command.Lines, listings);
        var paid = new TradeInPaidInCash(
            command.TradeInId, cards, TradeIn.Pays(command.Lines, Shop.CashTradeInRate), clock.GetUtcNow());

        // A new stream: a trade-in id used before fails the save, and nothing of this trade-in is recorded.
        return MartenOps.StartStream(command.TradeInId, paid);
    }
}
