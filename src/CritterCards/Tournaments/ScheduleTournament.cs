namespace CritterCards.Tournaments;

/// <summary>
/// Slice 12: the clerk schedules a tournament: its game, its name, when it starts, how many seats it has, the fewest
/// players it needs to fire, and its entry. The tournament id is minted by whoever sends the command, a new UUID for
/// each tournament, so the command carries it, as a trade-in's does.
/// </summary>
public sealed record ScheduleTournament(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry);

/// <summary>
/// A tournament scheduled, the first event on the tournament's own stream, under its tournament id. Scheduling it also
/// schedules CloseRegistration for its start.
/// </summary>
public sealed record TournamentScheduled(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry,
    DateTimeOffset ScheduledAt);
