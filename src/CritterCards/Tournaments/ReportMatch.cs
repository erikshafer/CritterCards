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
