using CritterCards.Credit;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 18: the clerk drops a player between rounds, by their phone. There is no refund; the player is left out of
/// later pairings and still ranked on the results they played.
/// </summary>
public sealed record DropPlayer(
    Guid TournamentId,
    string Phone);

/// <summary>A player dropped, on the tournament's stream, after the round they last played.</summary>
public sealed record PlayerDropped(
    Guid TournamentId,
    Guid CustomerId,
    int AfterRound,
    DateTimeOffset DroppedAt);

/// <summary>
/// Handles DropPlayer as a Wolverine message and as an HTTP endpoint, POST /tournaments/drops, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never scheduled,
/// then runs Validate, then Handle, and saves. A drop made as the next round is being paired waits for the pairing,
/// and is then refused, since that round is under way.
/// </summary>
public static class DropPlayerHandler
{
    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the drop go on.</summary>
    public static ProblemDetails Validate(DropPlayer command, Tournament tournament)
    {
        var player = Customer.IdFor(command.Phone);
        var round = tournament.LastRound;
        var reason = command switch
        {
            _ when Customer.DigitsOf(command.Phone).Length == 0 => "A drop needs the player's phone.",
            _ when !tournament.Players.Contains(player) => "That player is not registered.",
            _ when tournament.Dropped.Contains(player) => "That player has already dropped.",
            _ when round is null => "A player drops between rounds, once round 1 is paired.",
            _ when tournament.Stage != TournamentStage.RegistrationClosed => "That tournament is over.",
            _ when !round.AllReported => $"A player drops between rounds, and round {round.Number} is under way.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Drops the player after the round they last played.</summary>
    [WolverinePost("/tournaments/drops"), EmptyResponse]
    public static PlayerDropped Handle(
        DropPlayer command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        TimeProvider clock) =>
        new(tournament.Id, Customer.IdFor(command.Phone), tournament.Rounds.Count, clock.GetUtcNow());
}
