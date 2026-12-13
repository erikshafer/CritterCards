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
