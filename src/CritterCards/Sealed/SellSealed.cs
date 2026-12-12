using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Sealed;

/// <summary>Slice 7: the clerk sells one sealed product from a sealed listing, at the listing's price.</summary>
public sealed record SellSealed(Guid SealedListingId);

public sealed record SealedSold(
    Guid SealedListingId,
    string Game,
    Kind Kind,
    decimal Price,
    DateTimeOffset SoldAt);

/// <summary>
/// Handles SellSealed as a Wolverine message and as an HTTP endpoint, POST /sales/sealed, in Wolverine's aggregate
/// handler workflow. Wolverine fetches the sealed listing for writing and holds it until the sale is saved, refuses a
/// sealed listing never stocked, runs Validate, then Handle, appends the event Handle returns, and saves. A second sale
/// of the same sealed listing, at the counter or for store credit, waits for the first, then sees what the first left.
/// </summary>
public static class SellSealedHandler
{
    public const string NeverStocked = "That sealed listing was never stocked.";

    public const string NoneLeft = "None are left on that sealed listing.";

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the sale go on.</summary>
    public static ProblemDetails Validate(SealedListing listing) =>
        listing.OnHand < 1
            ? new ProblemDetails { Detail = NoneLeft, Status = 400 }
            : WolverineContinue.NoProblems;

    [WolverinePost("/sales/sealed"), EmptyResponse]
    public static SealedSold Handle(
        SellSealed command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive, OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverStocked)] SealedListing listing,
        TimeProvider clock) =>
        new(listing.Id, listing.Game, listing.Kind, listing.Price, clock.GetUtcNow());
}
