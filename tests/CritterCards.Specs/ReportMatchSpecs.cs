using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Report a match, pending until it is built. A match slip carries a best-of-three score, the table's first player
/// first: 2-0, 2-1 or 1-0 for a win, 1-1 or 0-0 for a draw. In these specs, round 1's table 1 is Robin, first, and Sam.
/// </summary>
[BobcatFeature("Report a match"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(ReportMatch), Chapter = "In-store events")]
public class ReportMatchSpecs
{
    [Test]
    public void Reports_a_win()
    {
        // Given Friday Thicket with Robin, Sam, Alex and Jordan registered and registration closed
        // And RoundPaired: round 1, table 1 Robin and Sam, table 2 Alex and Jordan
        // When ReportMatch: Friday Thicket, round 1, table 1, 2-1
        // Then MatchReported: round 1, table 1, 2-1, so Robin wins
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Reports_a_draw()
    {
        // Given Friday Thicket with round 1 paired, table 1 Robin and Sam
        // When ReportMatch: Friday Thicket, round 1, table 1, 1-1
        // Then MatchReported: round 1, table 1, 1-1, a draw
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Corrects_a_result_before_the_next_round()
    {
        // Given Friday Thicket with round 1 paired, table 1 Robin and Sam
        // And MatchReported: round 1, table 1, 2-1, so Robin wins
        // When ReportMatch: Friday Thicket, round 1, table 1, 1-2
        // Then MatchCorrected: round 1, table 1, 1-2, so Sam wins
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_round_not_paired()
    {
        // Given Friday Thicket with 4 players registered and registration closed, no round paired
        // When ReportMatch: Friday Thicket, round 1, table 1, 2-0
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_table_not_in_the_round()
    {
        // Given Friday Thicket with round 1 paired, two tables
        // When ReportMatch: Friday Thicket, round 1, table 3, 2-0
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_table_whose_next_round_is_already_paired()
    {
        // Given Friday Thicket with round 1 paired and reported
        // And RoundPaired: round 2
        // When ReportMatch: Friday Thicket, round 1, table 1, 0-2
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_score_no_best_of_three_match_ends_on()
    {
        // Given Friday Thicket with round 1 paired, table 1 Robin and Sam
        // When ReportMatch: Friday Thicket, round 1, table 1, 3-0
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_already_finished()
    {
        // Given Friday Thicket with 4 players, both rounds paired and reported
        // And TournamentFinished for Friday Thicket
        // When ReportMatch: Friday Thicket, round 2, table 1, 2-0
        // Then the command is refused, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_over_http()
    {
        // Given Friday Thicket with round 1 paired, table 1 Robin and Sam
        // When POST /tournaments/matches with ReportMatch: Friday Thicket, round 1, table 1, 2-1
        // Then the answer is 204 No Content, and MatchReported is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_over_http_with_its_reason()
    {
        // Given Friday Thicket with round 1 paired, table 1 Robin and Sam
        // When POST /tournaments/matches with ReportMatch: Friday Thicket, round 1, table 1, 3-0
        // Then the answer is 400, with the reason as its detail, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
