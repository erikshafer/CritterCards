using JasperFx.Events;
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
/// Slice 10: one customer's store credit balance, built from StoreCreditIssued, PrizeAwarded and StoreCreditSpent:
/// credit issued and prizes awarded, less credit spent. A clerk looks it up by the customer's phone.
/// </summary>
public sealed record StoreCredit(
    Guid CustomerId,
    decimal Balance);

/// <summary>
/// Keeps each customer's StoreCredit, updated inline, in the same save as the event that changes it. A sale for store
/// credit, a trade-in for store credit and a tournament's finish each fetch it for writing, so a sale checks the
/// balance a clerk sees, and each save checks the credit stream's version.
/// </summary>
public sealed class StoreCreditProjection : SingleStreamProjection<StoreCredit, Guid>
{
    /// <summary>
    /// The events it folds, named for Marten, which cannot see them inside Evolve. A customer's credit stream holds
    /// no others. An event left off this list is left out of the stored balance when a handler saves through a fetch
    /// for writing, so each of the three has specs that fail without it.
    /// </summary>
    public StoreCreditProjection()
    {
        IncludeType<StoreCreditIssued>();
        IncludeType<PrizeAwarded>();
        IncludeType<StoreCreditSpent>();
    }

    /// <summary>
    /// The customer's credit after one more of their events, starting from none: credit issued and a prize awarded
    /// add to the balance, and credit spent takes from it.
    /// </summary>
    public override StoreCredit? Evolve(StoreCredit? snapshot, Guid id, IEvent e)
    {
        var credit = snapshot ?? new StoreCredit(id, 0m);
        return e.Data switch
        {
            StoreCreditIssued issued => credit with { Balance = credit.Balance + issued.Credit },
            PrizeAwarded prize => credit with { Balance = credit.Balance + prize.Credit },
            StoreCreditSpent spent => credit with { Balance = credit.Balance - spent.Amount },
            _ => snapshot,
        };
    }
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
