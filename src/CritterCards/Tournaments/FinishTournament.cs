using CritterCards.Credit;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Persistence;
using ConcurrencyStyle = Wolverine.Marten.ConcurrencyStyle;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 20: the clerk finishes a tournament once its last round is reported, or once drops leave fewer than two
/// players still in. A cash-fee tournament shares its prize pool in store credit, in proportion to match points; a
/// free or buy-in tournament pays none.
/// </summary>
public sealed record FinishTournament(Guid TournamentId);

/// <summary>
/// A tournament finished, on the tournament's stream, with its prize pool: every cash fee its players paid. Each
/// player's prize is a PrizeAwarded on their credit stream.
/// </summary>
public sealed record TournamentFinished(
    Guid TournamentId,
    decimal PrizePool,
    DateTimeOffset FinishedAt);

/// <summary>One player's prize: the match points it pays for, and the credit, their share of the pool.</summary>
public sealed record Prize(Guid CustomerId, int MatchPoints, decimal Credit);

/// <summary>The credit streams of the players a finish pays, by customer id, each fetched for exclusive writing.</summary>
public sealed record PrizeCredit(IReadOnlyDictionary<Guid, IEventStream<StoreCredit>> Streams);

/// <summary>
/// Handles FinishTournament as a Wolverine message and as an HTTP endpoint, POST /tournaments/finish, in Wolverine's
/// aggregate handler workflow. Wolverine fetches the tournament for exclusive writing and refuses one never scheduled.
/// Then LoadAsync fetches the credit stream of each player the finish pays, each for exclusive writing, in order of
/// customer id, then Validate refuses or lets it go on, then Handle records the finish and the prizes, and Wolverine
/// saves once. A finish so takes the tournament first and then the players' credit, always in the same order, so two
/// finishes that pay one player cannot each wait on the other, and a sale for store credit, which never takes a
/// tournament, can hold a player's credit only until it is saved: the finish waits for it, then pays on top.
/// </summary>
public static class FinishTournamentHandler
{
    /// <summary>Why the tournament cannot finish, or null if it can.</summary>
    public static string? RefusalOf(Tournament tournament) => tournament switch
    {
        { Stage: TournamentStage.Finished } => "That tournament is already finished.",
        { Stage: TournamentStage.DidNotFire } => "That tournament did not fire.",
        { Stage: not TournamentStage.RegistrationClosed } => "That tournament's registration is still open.",
        { LastRound.AllReported: false } => $"Every match of round {tournament.Rounds.Count} must be reported first.",
        _ when tournament.Rounds.Count < tournament.RoundsToPlay && tournament.StillIn.Count >= 2 =>
            $"Round {tournament.Rounds.Count + 1} is still to pair.",
        _ => null,
    };

    /// <summary>The credit stream of each player the finish pays, none if it is refused.</summary>
    public static async Task<PrizeCredit> LoadAsync(
        Tournament tournament, IDocumentSession session, CancellationToken cancellation)
    {
        var streams = new Dictionary<Guid, IEventStream<StoreCredit>>();
        if (RefusalOf(tournament) is null)
        {
            foreach (var prize in Prizes.Of(tournament))
                streams[prize.CustomerId] =
                    await session.Events.FetchForExclusiveWriting<StoreCredit>(prize.CustomerId, cancellation);
        }

        return new PrizeCredit(streams);
    }

    /// <summary>Refuses with problem details, a 400 over HTTP with the reason as its detail, or lets the finish go on.</summary>
    public static ProblemDetails Validate(Tournament tournament) =>
        RefusalOf(tournament) is { } reason
            ? new ProblemDetails { Detail = reason, Status = 400 }
            : WolverineContinue.NoProblems;

    /// <summary>Finishes the tournament, and awards each prize on its player's credit stream.</summary>
    [WolverinePost("/tournaments/finish"), EmptyResponse]
    public static TournamentFinished Handle(
        FinishTournament command,
        [WriteAggregate(LoadStyle = ConcurrencyStyle.Exclusive,
            OnMissing = OnMissing.ProblemDetailsWith400, MissingMessage = RegisterForTournamentHandler.NeverScheduled)]
        Tournament tournament,
        PrizeCredit credit,
        TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        foreach (var prize in Prizes.Of(tournament))
            credit.Streams[prize.CustomerId].AppendOne(
                new PrizeAwarded(prize.CustomerId, tournament.Id, prize.MatchPoints, prize.Credit, now));

        return new TournamentFinished(tournament.Id, tournament.CashFeesPaid, now);
    }
}

/// <summary>How a tournament's prize pool is shared.</summary>
public static class Prizes
{
    /// <summary>
    /// Each player's prize, dropped or not, in order of customer id: the whole pool of cash fees, shared in proportion
    /// to match points, so equal records get equal credit whatever their tiebreakers, each prize rounded down to the
    /// cent. What rounding leaves stays with the shop. A player with no match points, and every player of a free or
    /// buy-in tournament, is paid nothing.
    /// </summary>
    public static IReadOnlyList<Prize> Of(Tournament tournament)
    {
        var pool = tournament.CashFeesPaid;
        var records = Swiss.Rank(tournament);
        var matchPoints = records.Sum(record => record.MatchPoints);
        if (pool <= 0m || matchPoints == 0)
            return [];

        return
        [
            .. records
                .Where(record => record.MatchPoints > 0)
                .OrderBy(record => record.CustomerId)
                .Select(record => new Prize(
                    record.CustomerId,
                    record.MatchPoints,
                    Math.Floor(pool * record.MatchPoints * 100m / matchPoints) / 100m)),
        ];
    }
}
