using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Report a match runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, and the last two post it to the HTTP endpoint. A match slip carries a best-of-three score, the table's
/// first player first: 2-0, 2-1 or 1-0 for a win, 1-1 or 0-0 for a draw. In these specs, round 1's table 1 is Robin,
/// first, and Sam.
/// </summary>
[BobcatFeature("Report a match"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ReportMatch), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class ReportMatchSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static ReportMatch Report(int round, int table, int firstPlayerGames, int secondPlayerGames) =>
        new(FridayThicketId, round, table, firstPlayerGames, secondPlayerGames);

    private static object[] RoundOnePaired() => [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan))];

    /// <summary>The tournament, as its events stand, has a result for these tables of a round, and no others.</summary>
    [Then("round {round} of {tournamentId} has results for tables {tables}")]
    internal async Task ThenTheRoundHasResultsFor(Guid tournamentId, int round, params int[] tables)
    {
        await using var session = SpecStore.Store.QuerySession();
        var tournament = await session.Events.AggregateStreamAsync<Tournament>(tournamentId);
        SpecAssert.Check(
            "the tables with a result",
            string.Join(", ", tournament?.Rounds[round - 1].Results.Keys.Order() ?? Enumerable.Empty<int>()),
            string.Join(", ", tables));
    }

    [Test]
    public async Task Reports_a_win()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 2, 1));

        ThenEvents(Reported(1, 1, 2, 1));
    }

    [Test]
    public async Task Reports_a_draw()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 1, 1));

        ThenEvents(Reported(1, 1, 1, 1));
    }

    [Test]
    public async Task Corrects_a_result_before_the_next_round()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePaired(), Reported(1, 1, 2, 1)]);

        await WhenInvoked(Report(1, 1, 1, 2));

        ThenEvents(Corrected(1, 1, 1, 2));
    }

    [Test]
    public async Task Records_two_tables_reported_at_once()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Reported(1, 2, 2, 1)))
            await WhenInvoked(Report(1, 1, 2, 0));

        ThenEvents(Reported(1, 1, 2, 0));
        await ThenTheRoundHasResultsFor(FridayThicketId, 1, 1, 2);
    }

    [Test]
    public async Task Refuses_a_round_not_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(Report(1, 1, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_table_not_in_the_round()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 3, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_table_whose_next_round_is_already_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. RoundOnePaired(), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Paired(2, (Robin, Alex), (Jordan, Sam)),
        ]);

        await WhenInvoked(Report(1, 1, 0, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_score_no_best_of_three_match_ends_on()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 3, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_slip_of_2_2()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 2, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_negative_game_count()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, 2, -1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_negative_game_count_for_the_first_player()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenInvoked(Report(1, 1, -1, 2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. BothRoundsPlayed(), Finished()]);

        await WhenInvoked(Report(2, 1, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Report(1, 1, 2, 0));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenPosted(Report(1, 1, 2, 1), "/tournaments/matches");

        ThenResponseIs(204);
        ThenEvents(Reported(1, 1, 2, 1));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePaired());

        await WhenPosted(Report(1, 1, 3, 0), "/tournaments/matches");

        ThenResponseIs(400);
        ThenRefusedWith("A match slip's score is 2-0, 2-1 or 1-0 either way for a win, or 1-1 or 0-0 for a draw.");
        ThenNoEvents();
    }
}
