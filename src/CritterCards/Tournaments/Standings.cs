using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 19: one tournament's pairings and standings, read from its events: each player, ranked as the next round is
/// paired, and the last round's tables, as reported or corrected, with the player on its bye. Round is 0 before round 1
/// is paired.
/// </summary>
public sealed record Standings(
    Guid TournamentId,
    int Round,
    IReadOnlyList<PlayerStanding> Players,
    IReadOnlyList<StandingsTable> Tables,
    string? Bye)
{
    /// <summary>The standings of a tournament, as Swiss ranks its players.</summary>
    public static Standings Of(Tournament tournament)
    {
        var round = tournament.LastRound;
        return new Standings(
            tournament.Id,
            round?.Number ?? 0,
            [
                .. Swiss.Rank(tournament).Select(record => new PlayerStanding(
                    record.CustomerId, tournament.Names[record.CustomerId], record.MatchPoints, record.Wins,
                    record.Losses, record.Draws, record.OpponentsMatchWin, record.GameWin, record.OpponentsGameWin,
                    record.Dropped)),
            ],
            round is null
                ? []
                :
                [
                    .. round.Tables.Select(table => new StandingsTable(
                        table.Number,
                        tournament.Names[table.FirstPlayer],
                        tournament.Names[table.SecondPlayer],
                        round.Results.GetValueOrDefault(table.Number)?.FirstPlayerGames,
                        round.Results.GetValueOrDefault(table.Number)?.SecondPlayerGames)),
                ],
            round?.Bye is { } bye ? tournament.Names[bye] : null);
    }
}

/// <summary>
/// One player's place in the standings, by the name they gave: match points, their record, and the tiebreakers they
/// are ranked by when tied on points, each a share from 0 to 1, rounded to four places.
/// </summary>
public sealed record PlayerStanding(
    Guid CustomerId,
    string Name,
    int MatchPoints,
    int Wins,
    int Losses,
    int Draws,
    decimal OpponentsMatchWin,
    decimal GameWin,
    decimal OpponentsGameWin,
    bool Dropped);

/// <summary>One table of this round, by the players' names, with the games each won, or none until it is reported.</summary>
public sealed record StandingsTable(
    int Number,
    string FirstPlayer,
    string SecondPlayer,
    int? FirstPlayerGames,
    int? SecondPlayerGames);

/// <summary>Slice 19's view as a clerk asks for it, and as the endpoint GET /tournaments/{id}/standings answers it.</summary>
public static class StandingsEndpoint
{
    /// <summary>
    /// The tournament's standings. Wolverine reads the tournament, folded from its events as they stand, and answers
    /// 404 for a tournament never scheduled.
    /// </summary>
    [WolverineGet("/tournaments/{id}/standings")]
    public static Standings Get([ReadAggregate] Tournament tournament) => Standings.Of(tournament);
}
