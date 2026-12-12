using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Singles;

/// <summary>Slice 1: the clerk stocks singles, opening a listing or adding to its count.</summary>
public sealed record StockSingles(
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

public sealed record SinglesStocked(
    Guid ListingId,
    string Game,
    string Card,
    string Set,
    Finish Finish,
    Condition Condition,
    decimal Price,
    int Count);

/// <summary>
/// Handles StockSingles as a Wolverine message and as an HTTP endpoint, POST /stock/singles, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the listing for writing, by the id its game, card, set, finish and condition
/// give, runs Validate, then Handle, appends the event Handle returns, and saves. A listing not yet stocked is
/// fetched as none, and the event opens it.
/// </summary>
public static class StockSinglesHandler
{
    /// <summary>The listing's id, derived from the command: Wolverine fetches the listing by it.</summary>
    public static Guid ListingIdOf(StockSingles command) =>
        Listing.IdFor(command.Game, command.Card, command.Set, command.Finish, command.Condition);

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the stock go on.</summary>
    public static ProblemDetails Validate(StockSingles command, Listing? listing)
    {
        var reason = command switch
        {
            _ when !Games.All.Contains(command.Game) => $"The shop does not sell {command.Game}.",
            { Price: <= 0m } => "A price must be more than zero.",
            { Count: < 1 } => "A count must be at least one.",
            _ when listing is not null && listing.Price != command.Price =>
                $"This listing is priced at {listing.Price}; a restock must be too.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    [WolverinePost("/stock/singles"), EmptyResponse]
    public static SinglesStocked Handle(
        StockSingles command,
        [WriteAggregate(Required = false, FromMethod = nameof(ListingIdOf))] Listing? listing) =>
        new(ListingIdOf(command), command.Game, command.Card, command.Set, command.Finish, command.Condition,
            command.Price, command.Count);
}
