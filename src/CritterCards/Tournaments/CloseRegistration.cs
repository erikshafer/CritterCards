namespace CritterCards.Tournaments;

/// <summary>
/// Slice 15: an automation. Wolverine delivers it as a scheduled message at the tournament's start, scheduled when
/// slice 12 scheduled the tournament; no clerk sends it. It closes registration, or calls the tournament off if fewer
/// players registered than its minimum to fire.
/// </summary>
public sealed record CloseRegistration(Guid TournamentId);

/// <summary>Registration closed at the start, with at least the minimum to fire registered. Round 1 waits for it.</summary>
public sealed record RegistrationClosed(
    Guid TournamentId,
    int Players,
    DateTimeOffset ClosedAt);

/// <summary>
/// A tournament called off at its start, short of its minimum to fire. The cash fees its players paid are refunded;
/// a buy-in's player keeps the product.
/// </summary>
public sealed record TournamentDidNotFire(
    Guid TournamentId,
    int Players,
    decimal CashFeesRefunded,
    DateTimeOffset CalledOffAt);
