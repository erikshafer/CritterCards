using CritterCards.Sealed;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 12: the clerk schedules a tournament: its game, its name, when it starts, how many seats it has, the fewest
/// players it needs to fire, and its entry. The tournament id is minted by whoever sends the command, a new UUID for
/// each tournament, so the command carries it, as a trade-in's does.
/// </summary>
public sealed record ScheduleTournament(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry);

/// <summary>
/// A tournament scheduled, the first event on the tournament's own stream, under its tournament id. Scheduling it also
/// schedules CloseRegistration for its start.
/// </summary>
public sealed record TournamentScheduled(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry,
    DateTimeOffset ScheduledAt);

/// <summary>
/// Handles ScheduleTournament as a Wolverine message and as an HTTP endpoint, POST /tournaments, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for writing by the command's tournament id, as none if
/// the id is new, then runs Load, which reads the buy-in's sealed listing, if the entry is a buy-in, then Validate,
/// then Handle. Handle starts the tournament's stream and schedules CloseRegistration for its start, and Wolverine
/// saves once after it, so the tournament and its scheduled close are recorded together or not at all.
/// </summary>
public static class ScheduleTournamentHandler
{
    public static Task<SealedListing?> LoadAsync(
        ScheduleTournament command, IQuerySession session, CancellationToken cancellation) =>
        command.Entry.BuyIn is { } buyIn
            ? session.Events.AggregateStreamAsync<SealedListing>(buyIn.SealedListingId, token: cancellation)
            : Task.FromResult<SealedListing?>(null);

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the tournament go on.</summary>
    public static ProblemDetails Validate(
        ScheduleTournament command, Tournament? tournament, SealedListing? buyInListing, TimeProvider clock)
    {
        var reason = command switch
        {
            _ when !Games.All.Contains(command.Game) => $"The shop does not sell {command.Game}.",
            _ when string.IsNullOrWhiteSpace(command.Name) => "A tournament needs a name.",
            { Entry: { Fee: null, BuyIn: null } or { Fee: not null, BuyIn: not null } } =>
                "A tournament's entry is a cash fee or a buy-in, never both or neither.",
            { Entry.Fee: < 0m } => "An entry fee cannot be under zero.",
            { Entry.BuyIn: not null } when buyInListing is null => SellSealedHandler.NeverStocked,
            { Entry.BuyIn: not null } when buyInListing!.Game != command.Game =>
                $"A buy-in for a {command.Game} tournament must be {command.Game} sealed product.",
            { Entry.BuyIn.Count: < 1 } => "A buy-in count must be at least one.",
            { Seats: < 2 } => "A tournament needs at least two seats.",
            { MinimumToFire: < 2 } => "A tournament's minimum to fire must be at least two.",
            _ when command.MinimumToFire > command.Seats =>
                "A tournament's minimum to fire cannot be more than its seats.",
            _ when command.StartsAt <= clock.GetUtcNow() => "A tournament cannot start in the past.",
            _ when tournament is not null => "That tournament id is already used.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Schedules the tournament, and its close for registration at its start.</summary>
    [WolverinePost("/tournaments"), EmptyResponse]
    public static (TournamentScheduled, OutgoingMessages) Handle(
        ScheduleTournament command,
        [WriteAggregate(Required = false)] Tournament? tournament,
        TimeProvider clock)
    {
        var close = new OutgoingMessages();
        close.Schedule(new CloseRegistration(command.TournamentId), command.StartsAt);
        return (
            new TournamentScheduled(
                command.TournamentId, command.Game, command.Name, command.StartsAt, command.Seats,
                command.MinimumToFire, command.Entry, clock.GetUtcNow()),
            close);
    }
}
