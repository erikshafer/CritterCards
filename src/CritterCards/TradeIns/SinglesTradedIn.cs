using CritterCards.Singles;

namespace CritterCards.TradeIns;

/// <summary>
/// Copies of one single bought in a trade-in, appended to its listing's stream, one for each line of the trade-in.
/// A listing takes it as it takes SinglesStocked: it adds to the count on hand, or opens a listing never stocked.
/// </summary>
public sealed record SinglesTradedIn(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count,
    Guid TradeInId);
