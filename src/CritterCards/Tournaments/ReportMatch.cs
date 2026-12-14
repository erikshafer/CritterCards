using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 17: the clerk reports a match from its match slip: the round, the table, and the games each player won, the
/// table's first player first. A table reported again before the next round is paired corrects its result.
/// </summary>
public sealed record ReportMatch(
    Guid TournamentId,
    int Round,
    int Table,
    int FirstPlayerGames,
    int SecondPlayerGames);

/// <summary>A match reported, on the tournament's stream.</summary>
public sealed record MatchReported(
    Guid TournamentId,
    int Round,
    int Table,
    int FirstPlayerGames,
    int SecondPlayerGames,
    DateTimeOffset ReportedAt);

/// <summary>A match reported again before the next round was paired, on the tournament's stream. Its result stands in place of the first.</summary>
public sealed record MatchCorrected(
    Guid TournamentId,
    int Round,
    int Table,
    int FirstPlayerGames,
    int SecondPlayerGames,
    DateTimeOffset CorrectedAt);

/// <summary>
/// Handles ReportMatch as a Wolverine message and as an HTTP endpoint, POST /tournaments/matches, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing, refuses one never scheduled,
/// then runs Validate, then Handle, and saves. Two clerks reporting two tables at once are both recorded, one after
/// the other, and a result being saved as the next round is paired is either in that pairing or refused.
/// </summary>
public static class ReportMatchHandler
{
    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the report go on.</summary>
    public static ProblemDetails Validate(ReportMatch command, Tournament tournament)
    {
        var round = tournament.Rounds.FirstOrDefault(paired => paired.Number == command.Round);
        var reason = command switch
        {
            _ when !Swiss.IsBestOfThree(command.FirstPlayerGames, command.SecondPlayerGames) =>
                "A match slip's score is 2-0, 2-1 or 1-0 either way for a win, or 1-1 or 0-0 for a draw.",
            _ when round is null => $"Round {command.Round} is not paired.",
            _ when tournament.Stage != TournamentStage.RegistrationClosed => "That tournament is over.",
            _ when round.Tables.All(table => table.Number != command.Table) =>
                $"Round {command.Round} has no table {command.Table}.",
            _ when tournament.Rounds.Count > command.Round =>
                $"Round {command.Round}'s results stand, since round {command.Round + 1} is paired.",
            _ => null,
        };

        return reason is not null ? new ProblemDetails { Detail = reason, Status = 400 } : WolverineContinue.NoProblems;
    }

    /// <summary>Records the table's result, or corrects it if the table was reported before.</summary>
    [WolverinePost("/tournaments/matches"), EmptyResponse]
    public static IEnumerable<object> Handle(
        ReportMatch command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        if (tournament.Rounds[command.Round - 1].Results.ContainsKey(command.Table))
            yield return new MatchCorrected(tournament.Id, command.Round, command.Table,
                command.FirstPlayerGames, command.SecondPlayerGames, now);
        else
            yield return new MatchReported(tournament.Id, command.Round, command.Table,
                command.FirstPlayerGames, command.SecondPlayerGames, now);
    }
}
