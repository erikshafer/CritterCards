using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// See the pairings and standings, pending until it is built. Each spec reads a tournament's standings as a clerk does,
/// from GET /tournaments/{id}/standings, which answers 200 unless it says otherwise. The view is kept inline, so its
/// specs read it over its endpoint with WhenReading, not with ThenReadModel, which on the specs' host waits on today's
/// sales' async projection.
/// </summary>
[BobcatFeature("See the pairings and standings"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(Standings), Chapter = "In-store events")]
public class StandingsSpecs
{
    [Test]
    public void Shows_this_rounds_tables()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan
        // When GET /tournaments/{id}/standings for Friday Thicket
        // Then it shows round 1: table 1 Robin and Sam, table 2 Alex and Jordan, by the players' names, none reported
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Ranks_players_by_match_points()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan
        // And MatchReported: round 1, table 1, Robin wins 2-0
        // And MatchReported: round 1, table 2, 1-1, a draw
        // When GET /tournaments/{id}/standings for Friday Thicket
        // Then it ranks Robin with 3 match points, then Alex and Jordan with 1 each, then Sam with 0
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Breaks_ties_by_opponents_match_win_then_game_win()
    {
        // Given Friday Thicket with two players level on match points after round 2,
        //   one of whom met opponents with a better match-win share
        // When GET /tournaments/{id}/standings for Friday Thicket
        // Then the player whose opponents won more comes first;
        //   and where opponents' match-win shares are level too, the player with the better game-win share comes first
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Counts_a_bye_as_a_match_won_2_0()
    {
        // Given Friday Thicket with Robin, Sam, Alex, Jordan and Casey registered and registration closed
        // And RoundPaired: round 1, two tables, and Casey on the bye
        // When GET /tournaments/{id}/standings for Friday Thicket
        // Then Casey shows 3 match points, a record of 1-0-0, and games won 2-0
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_404_for_a_tournament_never_scheduled()
    {
        // Given nothing
        // When GET /tournaments/{id}/standings for a tournament never scheduled
        // Then the answer is 404 Not Found
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
