using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Register for a tournament, pending until it is built. A buy-in is sold as at the counter, so registering with one
/// records on the tournament's stream and on the sealed listing's stream in one save.
/// </summary>
[BobcatFeature("Register for a tournament"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(RegisterForTournament), Chapter = "In-store events")]
public class RegisterForTournamentSpecs
{
    [Test]
    public void Registers_a_player()
    {
        // Given TournamentScheduled: Friday Thicket, 16 seats, a $10.00 cash fee
        // When RegisterForTournament: Friday Thicket, phone 555-0142, Robin
        // Then PlayerRegistered for Friday Thicket: the customer with phone 555-0142, Robin, a $10.00 cash fee paid
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Sells_the_buy_in()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $5.00, count 5
        // And TournamentScheduled: Wildwood Draft, 8 seats, a buy-in of 3 of those booster packs
        // When RegisterForTournament: Wildwood Draft, phone 555-0142, Robin
        // Then PlayerRegistered for Wildwood Draft: that customer, Robin, a buy-in of 3 Wildwood booster packs paid
        // And SealedSold 3 times on the Wildwood booster pack listing, each at $5.00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_no_seats_are_left()
    {
        // Given TournamentScheduled: Friday Thicket, 2 seats, a minimum of 2
        // And PlayerRegistered for Friday Thicket twice
        // When RegisterForTournament: Friday Thicket, phone 555-0142, Robin
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_when_too_few_of_the_buy_in_are_left()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack, $5.00, count 2
        // And TournamentScheduled: Wildwood Draft, a buy-in of 3 of those booster packs
        // When RegisterForTournament: Wildwood Draft, phone 555-0142, Robin
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_once_registration_has_closed()
    {
        // Given TournamentScheduled: Friday Thicket
        // And RegistrationClosed for Friday Thicket
        // When RegisterForTournament: Friday Thicket, phone 555-0142, Robin
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_player_already_registered_however_their_phone_is_written()
    {
        // Given TournamentScheduled: Friday Thicket
        // And PlayerRegistered for Friday Thicket: the customer with phone 555-0142, Robin
        // When RegisterForTournament: Friday Thicket, phone (555) 0142, Robin
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_registration_with_no_phone()
    {
        // Given TournamentScheduled: Friday Thicket
        // When RegisterForTournament: Friday Thicket, no phone, Robin
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_registration_with_no_name()
    {
        // Given TournamentScheduled: Friday Thicket
        // When RegisterForTournament: Friday Thicket, phone 555-0142, no name
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_never_scheduled()
    {
        // Given nothing
        // When RegisterForTournament for a tournament never scheduled, phone 555-0142, Robin
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Gives_the_last_seat_to_one_of_two_clerks()
    {
        // Given TournamentScheduled: Friday Thicket, 2 seats, a minimum of 2
        // And PlayerRegistered for Friday Thicket once
        // And another clerk registering phone 555-0177, Sam, for the last seat, holding the tournament until saved
        // When RegisterForTournament: Friday Thicket, phone 555-0142, Robin, while the other clerk's is open
        // Then it waits for the other clerk's, then is refused with its reason, and only Sam's PlayerRegistered is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_over_http()
    {
        // Given TournamentScheduled: Friday Thicket
        // When POST /tournaments/registrations with RegisterForTournament: Friday Thicket, phone 555-0142, Robin
        // Then the answer is 204 No Content, and PlayerRegistered is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_over_http_with_its_reason()
    {
        // Given TournamentScheduled: Friday Thicket
        // When POST /tournaments/registrations with RegisterForTournament: Friday Thicket, no phone, Robin
        // Then the answer is 400, with the reason as its detail, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
