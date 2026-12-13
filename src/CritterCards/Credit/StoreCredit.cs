using Marten;
using Marten.Events.Aggregation;
using Wolverine.Http;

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
/// A tournament's prize, paid in store credit and appended to the player's credit stream, under their customer id: the
/// match points it pays for, and the credit, their share of the prize pool rounded down to the cent.
/// </summary>
public sealed record PrizeAwarded(
    Guid CustomerId,
    Guid TournamentId,
    int MatchPoints,
    decimal Credit,
    DateTimeOffset AwardedAt);

/// <summary>
/// Slice 10: one customer's store credit balance, built from StoreCreditIssued and StoreCreditSpent: credit issued
/// less credit spent. A clerk looks it up by the customer's phone.
/// </summary>
public sealed record StoreCredit(
    Guid CustomerId,
    decimal Balance);

/// <summary>
/// Keeps each customer's StoreCredit, updated inline, in the same save as the event that changes it. A sale for store
/// credit fetches it for writing, so it checks the balance a clerk sees, and its save checks the credit stream's version.
/// </summary>
public sealed class StoreCreditProjection : SingleStreamProjection<StoreCredit, Guid>
{
    public static StoreCredit Create(StoreCreditIssued issued) => new(issued.CustomerId, issued.Credit);

    public static StoreCredit Apply(StoreCreditIssued issued, StoreCredit credit) =>
        credit with { Balance = credit.Balance + issued.Credit };

    public static StoreCredit Apply(StoreCreditSpent spent, StoreCredit credit) =>
        credit with { Balance = credit.Balance - spent.Amount };
}

/// <summary>Slice 10's view as a clerk asks for it, and as the endpoint GET /store-credit/{phone} answers it.</summary>
public static class StoreCreditEndpoint
{
    /// <summary>The store credit of the customer whose phone is given: $0.00 for a customer with none.</summary>
    [WolverineGet("/store-credit/{phone}")]
    public static async Task<StoreCredit> Get(string phone, IQuerySession session, CancellationToken cancellation)
    {
        var customerId = Customer.IdFor(phone);
        return await session.LoadAsync<StoreCredit>(customerId, cancellation) ?? new StoreCredit(customerId, 0m);
    }
}
