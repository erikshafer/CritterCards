using CritterCards.Credit;
using CritterCards.Sealed;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;
using ConcurrencyStyle = Wolverine.Marten.ConcurrencyStyle;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 14: the clerk registers a player for a tournament, by the player's phone and the name they give. The clerk
/// takes the cash fee, or rings up the buy-in, which records the same SealedSold as a counter sale, one for each item.
/// </summary>
public sealed record RegisterForTournament(
    Guid TournamentId,
    string Phone,
    string PlayerName);

/// <summary>
/// A player registered, on the tournament's stream. The player is a customer, kept by their customer id, as store
/// credit keeps one; their phone stays out of the event. The name they gave is kept so pairings and standings can name
/// them. The entry paid is the tournament's own.
/// </summary>
public sealed record PlayerRegistered(
    Guid TournamentId,
    Guid CustomerId,
    string PlayerName,
    Entry EntryPaid,
    DateTimeOffset RegisteredAt);

/// <summary>
/// Handles RegisterForTournament as a Wolverine message and as an HTTP endpoint, POST /tournaments/registrations, in
/// Wolverine's aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never
/// scheduled, then runs Load, which fetches the buy-in's sealed listing for exclusive writing, if the entry is a
/// buy-in, then Validate, then Handle, and saves once. A second registration for the same tournament waits for the
/// first to be saved, then decides on the seats it left, so of two clerks taking the last seat one is refused with its
/// reason. Every command that writes a tournament and a sealed listing takes the tournament first.
/// </summary>
public static class RegisterForTournamentHandler
{
    public const string NeverScheduled = "That tournament was never scheduled.";

    public static async Task<IEventStream<SealedListing>?> LoadAsync(
        Tournament tournament, IDocumentSession session, CancellationToken cancellation) =>
        tournament.Entry.BuyIn is { } buyIn
            ? await session.Events.FetchForExclusiveWriting<SealedListing>(buyIn.SealedListingId, cancellation)
            : null;

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the registration go on.</summary>
    public static ProblemDetails Validate(
        RegisterForTournament command, Tournament tournament, IEventStream<SealedListing>? buyInListing)
    {
        var reason = command switch
        {
            _ when Customer.DigitsOf(command.Phone).Length == 0 => "A registration needs the player's phone.",
            _ when string.IsNullOrWhiteSpace(command.PlayerName) => "A registration needs the player's name.",
            _ when tournament.Stage != TournamentStage.Open => "Registration for that tournament has closed.",
            _ when tournament.Players.Contains(Customer.IdFor(command.Phone)) => "That player is already registered.",
            _ when tournament.SeatsLeft < 1 => "No seats are left in that tournament.",
            _ when tournament.Entry.BuyIn is { } buyIn && (buyInListing?.Aggregate?.OnHand ?? 0) < buyIn.Count =>
                $"Too few are left on the buy-in's sealed listing: each player needs {buyIn.Count}.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Registers the player, and sells the buy-in, if the entry is one, as at the counter.</summary>
    [WolverinePost("/tournaments/registrations"), EmptyResponse]
    public static void Handle(
        RegisterForTournament command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = NeverScheduled)]
        IEventStream<Tournament> tournament,
        IEventStream<SealedListing>? buyInListing,
        TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        var entry = tournament.Aggregate!.Entry;
        tournament.AppendOne(new PlayerRegistered(tournament.Id, Customer.IdFor(command.Phone), command.PlayerName, entry, now));

        if (entry.BuyIn is { } buyIn && buyInListing?.Aggregate is { } listing)
        {
            for (var item = 0; item < buyIn.Count; item++)
                buyInListing.AppendOne(new SealedSold(listing.Id, listing.Game, listing.Kind, listing.Price, now));
        }
    }
}
