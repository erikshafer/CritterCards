using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Finish a tournament, pending until it is built. A cash-fee tournament shares its whole prize pool in store credit,
/// in proportion to match points, each prize rounded down to the cent, as a PrizeAwarded on each paid player's credit
/// stream. The night in these specs is Friday Thicket, $10.00 a seat, 8 players registered, all three rounds
/// reported, ending one player 3-0, three 2-1, three 1-2 and one 0-3: 36 match points in all.
/// </summary>
[BobcatFeature("Finish a tournament"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(FinishTournament), Chapter = "In-store events")]
public class FinishTournamentSpecs
{
    [Test]
    public void Shares_the_pool_by_match_points()
    {
        // Given the night: Friday Thicket, 8 players at $10.00, three rounds reported
        // When FinishTournament: Friday Thicket
        // Then TournamentFinished for Friday Thicket: a prize pool of $80.00
        // And PrizeAwarded: 9 match points, $20.00 to the 3-0
        // And PrizeAwarded: 6 match points, $13.33 to each 2-1
        // And PrizeAwarded: 3 match points, $6.66 to each 1-2
        // And no PrizeAwarded to the 0-3
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Rounds_each_prize_down_to_the_cent()
    {
        // Given the night: Friday Thicket, 8 players at $10.00, three rounds reported
        // When FinishTournament: Friday Thicket
        // Then the PrizeAwarded credit adds up to $79.97 of the $80.00 pool; the $0.03 left stays with the shop
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Pays_equal_records_equally()
    {
        // Given the night: Friday Thicket, 8 players at $10.00, three rounds reported,
        //   with the three 2-1 players on different tiebreakers
        // When FinishTournament: Friday Thicket
        // Then each 2-1 player is awarded $13.33, whatever their tiebreakers
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Pays_a_player_who_dropped()
    {
        // Given Friday Thicket, 8 players at $10.00, three rounds reported,
        //   with one player who dropped after round 2 on 3 match points
        // When FinishTournament: Friday Thicket
        // Then the player who dropped is awarded their share of the pool for their 3 match points, as the others are for theirs
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Awards_no_credit_for_a_free_tournament()
    {
        // Given Friday Thicket with a $0.00 cash fee, 4 players, both rounds reported
        // When FinishTournament: Friday Thicket
        // Then TournamentFinished for Friday Thicket: a prize pool of $0.00
        // And no PrizeAwarded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Awards_no_credit_for_a_buy_in_tournament()
    {
        // Given Wildwood Draft with a buy-in of 3 Wildwood booster packs, 4 players, both rounds reported
        // When FinishTournament: Wildwood Draft
        // Then TournamentFinished for Wildwood Draft: a prize pool of $0.00
        // And no PrizeAwarded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_to_finish_with_a_round_still_to_pair()
    {
        // Given Friday Thicket with 8 players, rounds 1 and 2 reported, round 3 not paired
        // When FinishTournament: Friday Thicket
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_to_finish_with_a_match_unreported()
    {
        // Given Friday Thicket with 8 players, round 3 paired, one of its tables unreported
        // When FinishTournament: Friday Thicket
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_already_finished()
    {
        // Given the night: Friday Thicket, three rounds reported
        // And TournamentFinished for Friday Thicket
        // When FinishTournament: Friday Thicket
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_never_scheduled()
    {
        // Given nothing
        // When FinishTournament for a tournament never scheduled
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_that_did_not_fire()
    {
        // Given Friday Thicket with 3 players registered, short of its minimum of 4
        // And TournamentDidNotFire for Friday Thicket
        // When FinishTournament: Friday Thicket
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_over_http()
    {
        // Given the night: Friday Thicket, three rounds reported
        // When POST /tournaments/finish with FinishTournament: Friday Thicket
        // Then the answer is 204 No Content, and TournamentFinished is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_over_http_with_its_reason()
    {
        // Given Friday Thicket with 8 players, rounds 1 and 2 reported, round 3 not paired
        // When POST /tournaments/finish with FinishTournament: Friday Thicket
        // Then the answer is 400, with the reason as its detail, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
