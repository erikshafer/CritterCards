using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Pair a round, pending until it is built. Round 1 is paired at random, so its specs claim what any fair pairing
/// holds, such as each player at one table, unless the build gives the specs a seam that fixes the draw.
/// </summary>
[BobcatFeature("Pair a round"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(PairRound), Chapter = "In-store events")]
public class PairRoundSpecs
{
    [Test]
    public void Pairs_round_1_at_random()
    {
        // Given TournamentScheduled: Friday Thicket
        // And PlayerRegistered for Robin, Sam, Alex and Jordan
        // And RegistrationClosed for Friday Thicket: 4 players
        // When PairRound: Friday Thicket, round 1
        // Then RoundPaired: round 1, two tables, each of the 4 players at one of them, and no bye
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Gives_the_bye_when_the_count_is_odd()
    {
        // Given TournamentScheduled: Friday Thicket
        // And PlayerRegistered for Robin, Sam, Alex, Jordan and Casey
        // And RegistrationClosed for Friday Thicket: 5 players
        // When PairRound: Friday Thicket, round 1
        // Then RoundPaired: round 1, two tables and a bye, each of the 5 players at one table or on the bye
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Pairs_later_rounds_by_match_points()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan
        // And MatchReported: round 1, table 1, Robin wins 2-0
        // And MatchReported: round 1, table 2, Alex wins 2-1
        // When PairRound: Friday Thicket, round 2
        // Then RoundPaired: round 2, Robin plays Alex, and Sam plays Jordan
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Never_pairs_two_players_a_second_time()
    {
        // Given Friday Thicket with Robin, Sam, Alex, Jordan, Casey and Morgan registered and registration closed
        // And round 1 reported: Robin beat Sam, Alex beat Jordan, Casey beat Morgan
        // And round 2 reported: Robin beat Alex, Casey beat Sam, Jordan beat Morgan
        // When PairRound: Friday Thicket, round 3
        // Then RoundPaired: round 3, Robin plays Casey, Alex plays Morgan, and Jordan plays Sam, so no two players meet again
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Never_gives_one_player_a_second_bye()
    {
        // Given Friday Thicket with Robin, Sam, Alex, Jordan and Casey registered and registration closed
        // And round 1 reported: Robin beat Sam, Alex beat Jordan, and Casey on the bye
        // When PairRound: Friday Thicket, round 2
        // Then RoundPaired: round 2, with the bye given to a player other than Casey
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_round_while_registration_is_still_open()
    {
        // Given TournamentScheduled: Friday Thicket
        // And PlayerRegistered for Robin, Sam, Alex and Jordan
        // When PairRound: Friday Thicket, round 1
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_round_with_fewer_than_two_players()
    {
        // Given Friday Thicket with Robin and Sam registered and registration closed
        // And round 1 reported: Robin beat Sam
        // And PlayerDropped: Sam, after round 1
        // When PairRound: Friday Thicket, round 2
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_round_while_a_match_of_the_round_before_is_unreported()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan
        // And MatchReported: round 1, table 1, Robin wins 2-0
        // When PairRound: Friday Thicket, round 2
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_round_already_paired()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And RoundPaired: round 1
        // When PairRound: Friday Thicket, round 1
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_round_past_the_last()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed, so it has 2 rounds
        // And rounds 1 and 2 paired and reported
        // When PairRound: Friday Thicket, round 3
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_never_scheduled()
    {
        // Given nothing
        // When PairRound for a tournament never scheduled, round 1
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_already_finished()
    {
        // Given Friday Thicket with 4 players, both rounds paired and reported
        // And TournamentFinished for Friday Thicket
        // When PairRound: Friday Thicket, round 3
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_over_http()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // When POST /tournaments/rounds with PairRound: Friday Thicket, round 1
        // Then the answer is 204 No Content, and RoundPaired is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_over_http_with_its_reason()
    {
        // Given TournamentScheduled: Friday Thicket, with registration still open
        // When POST /tournaments/rounds with PairRound: Friday Thicket, round 1
        // Then the answer is 400, with the reason as its detail, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
