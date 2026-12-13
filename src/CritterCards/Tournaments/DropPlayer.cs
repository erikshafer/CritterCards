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
