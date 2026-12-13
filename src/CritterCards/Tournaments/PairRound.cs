namespace CritterCards.Tournaments;

/// <summary>
/// Slice 16: the clerk pairs the tournament's next round, Swiss, worked out from the tournament's own events: round 1
/// at random, later rounds by match points, no rematches, and a bye for an odd player.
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
