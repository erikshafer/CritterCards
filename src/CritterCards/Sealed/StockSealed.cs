using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Sealed;

/// <summary>Slice 5: the clerk stocks sealed product, opening a sealed listing or adding to its count.</summary>
public sealed record StockSealed(
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

public sealed record SealedStocked(
    Guid SealedListingId,
    string Game,
    string Set,
    Kind Kind,
    decimal Price,
    int Count);

/// <summary>
/// Handles StockSealed as a Wolverine message and as an HTTP endpoint, POST /stock/sealed, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the sealed listing for writing, by the id its game, set and kind give, runs
/// Validate, then Handle, appends the event Handle returns, and saves. A sealed listing not yet stocked is fetched as
/// none, and the event opens it.
/// </summary>
public static class StockSealedHandler
{
    /// <summary>The sealed listing's id, derived from the command: Wolverine fetches the sealed listing by it.</summary>
    public static Guid SealedListingIdOf(StockSealed command) =>
        SealedListing.IdFor(command.Game, command.Set, command.Kind);

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the stock go on.</summary>
    public static ProblemDetails Validate(StockSealed command, SealedListing? listing)
    {
        var reason = command switch
        {
            _ when !Games.All.Contains(command.Game) => $"The shop does not sell {command.Game}.",
            { Price: <= 0m } => "A price must be more than zero.",
            { Count: < 1 } => "A count must be at least one.",
            _ when listing is not null && listing.Price != command.Price =>
                $"This sealed listing is priced at {listing.Price}; a restock must be too.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    [WolverinePost("/stock/sealed"), EmptyResponse]
    public static SealedStocked Handle(
        StockSealed command,
        [WriteAggregate(Required = false, FromMethod = nameof(SealedListingIdOf))] SealedListing? listing) =>
        new(SealedListingIdOf(command), command.Game, command.Set, command.Kind, command.Price, command.Count);
}
