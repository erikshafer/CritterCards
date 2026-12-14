using JasperFx.Events;

namespace CritterCards.Tournaments;

/// <summary>Where a tournament is in its life, as its commands decide on it.</summary>
public enum TournamentStage
{
    /// <summary>No TournamentScheduled has opened its stream.</summary>
    NotScheduled,

    /// <summary>Scheduled, and open for registration until its start.</summary>
    Open,

    /// <summary>Registration closed at the start, with at least the minimum to fire registered.</summary>
    RegistrationClosed,

    /// <summary>Called off at the start, short of its minimum to fire.</summary>
    DidNotFire
}

/// <summary>
/// A tournament as its commands decide on it: what TournamentScheduled set, the customer ids of the players registered,
/// in the order they registered, the cash fees they paid, and its stage. Marten folds a tournament's stream with Evolve,
/// event by event, starting from a tournament not yet scheduled.
/// </summary>
public sealed record Tournament(
    Guid Id,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry,
    IReadOnlyList<Guid> Players,
    decimal CashFeesPaid,
    TournamentStage Stage)
{
    /// <summary>A tournament not yet scheduled, which Marten starts folding from.</summary>
    public Tournament() : this(Guid.Empty, "", "", default, 0, 0, Entry.CashFee(0m), [], 0m, TournamentStage.NotScheduled)
    {
    }

    /// <summary>The seats no player has taken yet.</summary>
    public int SeatsLeft => Seats - Players.Count;

    /// <summary>The tournament after one more of its events.</summary>
    public Tournament Evolve(IEvent e) => e.Data switch
    {
        TournamentScheduled scheduled => this with
        {
            Id = scheduled.TournamentId,
            Game = scheduled.Game,
            Name = scheduled.Name,
            StartsAt = scheduled.StartsAt,
            Seats = scheduled.Seats,
            MinimumToFire = scheduled.MinimumToFire,
            Entry = scheduled.Entry,
            Stage = TournamentStage.Open,
        },
        PlayerRegistered registered => this with
        {
            Players = [.. Players, registered.CustomerId],
            CashFeesPaid = CashFeesPaid + (registered.EntryPaid.Fee ?? 0m),
        },
        RegistrationClosed => this with { Stage = TournamentStage.RegistrationClosed },
        TournamentDidNotFire => this with { Stage = TournamentStage.DidNotFire },
        _ => this,
    };
}
