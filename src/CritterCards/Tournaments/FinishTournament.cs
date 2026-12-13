namespace CritterCards.Tournaments;

/// <summary>
/// Slice 20: the clerk finishes a tournament once its last round is reported. A cash-fee tournament shares its prize
/// pool in store credit, in proportion to match points; a free or buy-in tournament pays none.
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
