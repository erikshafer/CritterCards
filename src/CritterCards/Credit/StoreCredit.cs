namespace CritterCards.Credit;

/// <summary>
/// Store credit issued to a customer for a trade-in, appended to the customer's credit stream, under their customer id.
/// </summary>
public sealed record StoreCreditIssued(
    Guid CustomerId,
    Guid TradeInId,
    decimal Credit,
    DateTimeOffset IssuedAt);

/// <summary>Store credit a customer spent at the counter, appended to the customer's credit stream.</summary>
public sealed record StoreCreditSpent(
    Guid CustomerId,
    decimal Amount,
    DateTimeOffset SpentAt);

/// <summary>
/// Slice 10: one customer's store credit balance, built from StoreCreditIssued and StoreCreditSpent: credit issued
/// less credit spent. A clerk looks it up by the customer's phone.
/// </summary>
public sealed record StoreCredit(
    Guid CustomerId,
    decimal Balance);
