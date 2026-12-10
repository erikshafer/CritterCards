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
