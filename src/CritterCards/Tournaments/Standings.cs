namespace CritterCards.Tournaments;

/// <summary>
/// Slice 19: one tournament's pairings and standings, built from its events: each player, ranked, and this round's
/// tables, as reported or corrected.
/// </summary>
public sealed record Standings(
    Guid TournamentId,
    int Round,
    IReadOnlyList<PlayerStanding> Players,
    IReadOnlyList<StandingsTable> Tables,
    string? Bye);

/// <summary>
/// One player's place in the standings, by the name they gave: match points, their record, and the tiebreakers they
/// are ranked by when tied on points, each a share from 0 to 1.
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
