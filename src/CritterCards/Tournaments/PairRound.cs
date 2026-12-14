using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 16: the clerk pairs the tournament's next round, Swiss, worked out from the tournament's own events: round 1
/// at random, later rounds by match points, no rematch while any other pairing is left, and a bye for an odd player.
/// </summary>
public sealed record PairRound(
    Guid TournamentId,
    int Round);

/// <summary>A round paired, on the tournament's stream: its tables, and the player given the bye, if the count was odd.</summary>
public sealed record RoundPaired(
    Guid TournamentId,
    int Round,
    IReadOnlyList<Table> Tables,
    Guid? Bye,
    DateTimeOffset PairedAt);

/// <summary>One table of a round: its number, and the customer ids of the two players who meet there.</summary>
public sealed record Table(
    int Number,
    Guid FirstPlayer,
    Guid SecondPlayer);

/// <summary>
/// Handles PairRound as a Wolverine message and as an HTTP endpoint, POST /tournaments/rounds, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never scheduled,
/// then runs Validate, then Handle, and saves. A drop or a result being saved as the round is paired finishes first,
/// so the round is paired on it.
/// </summary>
public static class PairRoundHandler
{
    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the pairing go on.</summary>
    public static ProblemDetails Validate(PairRound command, Tournament tournament)
    {
        var next = tournament.Rounds.Count + 1;
        var reason = tournament switch
        {
            { Stage: TournamentStage.Open } => "Round 1 waits for registration to close.",
            { Stage: not TournamentStage.RegistrationClosed } => "That tournament is over.",
            _ when command.Round > tournament.RoundsToPlay =>
                $"That tournament plays {tournament.RoundsToPlay} rounds.",
            _ when command.Round != next => $"The next round to pair is round {next}.",
            { LastRound.AllReported: false } => $"Every match of round {next - 1} must be reported first.",
            { StillIn.Count: < 2 } => "A round needs at least two players still in.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Pairs the round, Swiss.</summary>
    [WolverinePost("/tournaments/rounds"), EmptyResponse]
    public static RoundPaired Handle(
        PairRound command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        Draw draw,
        TimeProvider clock)
    {
        var (tables, bye) = Swiss.Pair(tournament, draw);
        return new RoundPaired(tournament.Id, command.Round, tables, bye, clock.GetUtcNow());
    }
}
