using CritterCards.Singles;

namespace CritterCards.TradeIns;

/// <summary>
/// One line of a trade-in: copies of one single that the shop buys from a customer, given as Stock singles takes
/// them. The price is the shop's price for the single, the listing's own; the shop pays a share of it for each card.
/// </summary>
public sealed record TradeInLine(
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);
