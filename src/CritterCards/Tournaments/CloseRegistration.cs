using Wolverine.Marten;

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

/// <summary>
/// Handles CloseRegistration, a message only, in Wolverine's aggregate handler workflow. Wolverine fetches the
/// tournament for exclusive writing, so a registration being saved at the start finishes first and is counted, then
/// Handle decides, and Wolverine saves. A close that finds registration already closed, or the tournament called off,
/// records nothing, so a close delivered twice does no harm.
/// </summary>
public static class CloseRegistrationHandler
{
    public static IEnumerable<object> Handle(
        CloseRegistration command,
        [WriteAggregate(Required = false, LoadStyle = ConcurrencyStyle.Exclusive)] Tournament? tournament,
        TimeProvider clock)
    {
        if (tournament is not { Stage: TournamentStage.Open })
            yield break;

        var now = clock.GetUtcNow();
        if (tournament.Players.Count < tournament.MinimumToFire)
            yield return new TournamentDidNotFire(tournament.Id, tournament.Players.Count, tournament.CashFeesPaid, now);
        else
            yield return new RegistrationClosed(tournament.Id, tournament.Players.Count, now);
    }
}
