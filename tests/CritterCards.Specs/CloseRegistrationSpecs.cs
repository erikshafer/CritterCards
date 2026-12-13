using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Close registration, pending until it is built. Nobody sends CloseRegistration but the shop itself, as a scheduled
/// message at the start, so it has no HTTP spec; that it is scheduled is slice 12's spec. How these specs deliver it
/// on the specs' host, which runs Wolverine as a mediator only, is the build's to settle.
/// </summary>
[BobcatFeature("Close registration"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CloseRegistration), Chapter = "In-store events")]
public class CloseRegistrationSpecs
{
    [Test]
    public void Closes_registration_at_the_start()
    {
        // Given TournamentScheduled: Friday Thicket, a minimum of 4 to fire
        // And PlayerRegistered for Friday Thicket 5 times
        // When CloseRegistration for Friday Thicket arrives
        // Then RegistrationClosed for Friday Thicket: 5 players
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Calls_off_a_tournament_short_of_its_minimum()
    {
        // Given TournamentScheduled: Friday Thicket, a minimum of 4 to fire, a $10.00 cash fee
        // And PlayerRegistered for Friday Thicket 3 times, each with a $10.00 cash fee paid
        // When CloseRegistration for Friday Thicket arrives
        // Then TournamentDidNotFire for Friday Thicket: 3 players, $30.00 in cash fees refunded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refunds_nothing_for_a_buy_in()
    {
        // Given TournamentScheduled: Wildwood Draft, a minimum of 4 to fire, a buy-in of 3 Wildwood booster packs
        // And PlayerRegistered for Wildwood Draft 3 times, each with that buy-in paid
        // When CloseRegistration for Wildwood Draft arrives
        // Then TournamentDidNotFire for Wildwood Draft: 3 players, $0.00 in cash fees refunded
        // And nothing is recorded on the Wildwood booster pack listing: each player keeps the product
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Does_nothing_the_second_time()
    {
        // Given TournamentScheduled: Friday Thicket
        // And PlayerRegistered for Friday Thicket 5 times
        // And RegistrationClosed for Friday Thicket: 5 players
        // When CloseRegistration for Friday Thicket arrives again
        // Then nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Does_nothing_after_a_tournament_did_not_fire()
    {
        // Given TournamentScheduled: Friday Thicket, a minimum of 4 to fire
        // And PlayerRegistered for Friday Thicket 3 times
        // And TournamentDidNotFire for Friday Thicket
        // When CloseRegistration for Friday Thicket arrives again
        // Then nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
