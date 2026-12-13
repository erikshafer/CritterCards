using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Drop a player, pending until it is built. A player drops between rounds, by their phone, with no refund. In these
/// specs Robin's phone is 555-0142.
/// </summary>
[BobcatFeature("Drop a player"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(DropPlayer), Chapter = "In-store events")]
public class DropPlayerSpecs
{
    [Test]
    public void Drops_a_player_between_rounds()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And round 1 paired and reported
        // When DropPlayer: Friday Thicket, phone 555-0142
        // Then PlayerDropped: Robin, after round 1
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Leaves_a_dropped_player_out_of_later_rounds()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And round 1 paired and reported
        // And PlayerDropped: Robin, after round 1
        // When PairRound: Friday Thicket, round 2
        // Then RoundPaired: round 2, one table and a bye, with Robin at neither
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Keeps_a_dropped_player_in_the_standings()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And round 1 reported: Robin beat Sam 2-0, Alex beat Jordan 2-1
        // And PlayerDropped: Robin, after round 1
        // When GET /tournaments/{id}/standings for Friday Thicket
        // Then Robin is listed with 3 match points, a record of 1-0-0, dropped
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_drop_with_no_phone()
    {
        // Given Friday Thicket with round 1 paired and reported
        // When DropPlayer: Friday Thicket, no phone
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_player_not_registered()
    {
        // Given Friday Thicket with round 1 paired and reported
        // When DropPlayer: Friday Thicket, phone 555-0199, whom nobody registered
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_player_already_dropped()
    {
        // Given Friday Thicket with round 1 paired and reported
        // And PlayerDropped: Robin, after round 1
        // When DropPlayer: Friday Thicket, phone 555-0142
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_drop_while_a_round_is_paired_but_not_all_reported()
    {
        // Given Friday Thicket with round 1 paired, and only table 2 reported
        // When DropPlayer: Friday Thicket, phone 555-0142
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_drop_before_round_1_is_paired()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // When DropPlayer: Friday Thicket, phone 555-0142
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_already_finished()
    {
        // Given Friday Thicket with 4 players, both rounds paired and reported
        // And TournamentFinished for Friday Thicket
        // When DropPlayer: Friday Thicket, phone 555-0142
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_over_http()
    {
        // Given Friday Thicket with round 1 paired and reported
        // When POST /tournaments/drops with DropPlayer: Friday Thicket, phone 555-0142
        // Then the answer is 204 No Content, and PlayerDropped is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_over_http_with_its_reason()
    {
        // Given Friday Thicket with round 1 paired and reported
        // When POST /tournaments/drops with DropPlayer: Friday Thicket, no phone
        // Then the answer is 400, with the reason as its detail, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
