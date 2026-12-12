using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Singles;

/// <summary>Slice 3: the clerk sells one copy from a listing, at the listing's price.</summary>
public sealed record SellSingle(Guid ListingId);

public sealed record SingleSold(
    Guid ListingId,
    string Game,
    decimal Price,
    DateTimeOffset SoldAt);

/// <summary>
/// Handles SellSingle as a Wolverine message and as an HTTP endpoint, POST /sales/single, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the listing for writing and holds it until the sale is saved, refuses a listing
/// never stocked, runs Validate, then Handle, appends the event Handle returns, and saves. A second sale of the same
/// listing waits for the first, then sees what the first left.
/// </summary>
public static class SellSingleHandler
{
    public const string NeverStocked = "That listing was never stocked.";

    public const string NoneLeft = "None are left on that listing.";

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Validate(Listing listing) =>
        listing.OnHand < 1
            ? new ProblemDetails { Detail = NoneLeft, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/sales/single"), EmptyResponse]
    public static SingleSold Handle(
        SellSingle command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverStocked)] Listing listing,
        TimeProvider clock) =>
        new(listing.Id, listing.Game, listing.Price, clock.GetUtcNow());
}
