using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Wolverine.Http;
using Marten.AspNetCore;

namespace CritterCards.Tournaments;

/// <summary>
/// Slice 13: one tournament still open for registration, built from TournamentScheduled, PlayerRegistered,
/// RegistrationClosed and TournamentDidNotFire. A tournament leaves the calendar once its registration closes.
/// </summary>
public sealed record UpcomingTournament(
    Guid TournamentId,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    Entry Entry,
    int Seats,
    int SeatsTaken)
{
    /// <summary>The seats no player has taken yet.</summary>
    public int SeatsLeft => Seats - SeatsTaken;
}

/// <summary>
/// Keeps one UpcomingTournament for each tournament open for registration, updated inline, in the same save as the
/// event that changes it, and deleted when registration closes or the tournament is called off.
/// </summary>
public sealed class UpcomingTournamentProjection : SingleStreamProjection<UpcomingTournament, Guid>
{
    /// <summary>
    /// The events it folds, named for Marten, which cannot see them inside Evolve. Every one must be named: an event
    /// left out is left out of the stored calendar.
    /// </summary>
    public UpcomingTournamentProjection()
    {
        IncludeType<TournamentScheduled>();
        IncludeType<PlayerRegistered>();
        IncludeType<RegistrationClosed>();
        IncludeType<TournamentDidNotFire>();
    }

    /// <summary>
    /// The tournament's place on the calendar after one more of its events: scheduling puts it there, a registration
    /// takes a seat, and closing registration or calling the tournament off takes it off. An event for a tournament
    /// not on the calendar leaves it off.
    /// </summary>
    public override UpcomingTournament? Evolve(UpcomingTournament? snapshot, Guid id, IEvent e) => e.Data switch
    {
        TournamentScheduled scheduled => new UpcomingTournament(
            scheduled.TournamentId, scheduled.Game, scheduled.Name, scheduled.StartsAt, scheduled.Entry,
            scheduled.Seats, 0),
        PlayerRegistered when snapshot is not null => snapshot with { SeatsTaken = snapshot.SeatsTaken + 1 },
        RegistrationClosed or TournamentDidNotFire => null,
        _ => snapshot,
    };
}

/// <summary>Slice 13's view as a clerk asks for it, and as the endpoint GET /tournaments answers it.</summary>
public static class UpcomingTournamentsEndpoint
{
    /// <summary>Every tournament open for registration, by its start, streamed straight from the store.</summary>
    [WolverineGet("/tournaments")]
    public static StreamMany<UpcomingTournament> Get(IQuerySession session) =>
        new(session.Query<UpcomingTournament>().OrderBy(tournament => tournament.StartsAt));
}
