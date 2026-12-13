using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// See upcoming tournaments, pending until it is built. Each spec reads the calendar as a clerk does, from GET
/// /tournaments, which answers 200. The view is kept inline, so its specs read it over its endpoint with WhenReading,
/// not with ThenReadModel, which on the specs' host waits on today's sales' async projection.
/// </summary>
[BobcatFeature("See upcoming tournaments"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(UpcomingTournament), Chapter = "In-store events")]
public class UpcomingTournamentsSpecs
{
    [Test]
    public void Lists_each_tournament_open_for_registration()
    {
        // Given TournamentScheduled: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats, a $10.00 cash fee
        // And PlayerRegistered for Friday Thicket twice
        // When GET /tournaments
        // Then it lists Friday Thicket, 18 December at 7:00 PM, a $10.00 cash fee, 16 seats, 2 taken, 14 left
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Lists_them_by_start()
    {
        // Given TournamentScheduled: Emberhowl Sunday, starting 20 December 2026
        // And TournamentScheduled: Friday Thicket, starting 18 December 2026
        // When GET /tournaments
        // Then it lists Friday Thicket first, then Emberhowl Sunday
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Leaves_out_a_tournament_once_registration_closes()
    {
        // Given TournamentScheduled: Friday Thicket
        // And RegistrationClosed for Friday Thicket
        // When GET /tournaments
        // Then it lists none
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Lists_none_when_none_are_scheduled()
    {
        // Given nothing
        // When GET /tournaments
        // Then it answers an empty list
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
