using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// See the pairings and standings runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges a
/// tournament's events and reads its standings as a clerk does, from GET /tournaments/{id}/standings, which answers 200
/// unless it says otherwise. The standings are read from the tournament's events as they stand, ranked as the next
/// round is paired: by match points, then opponents' match-win share, each opponent's floored at 33%, then game-win
/// share, then opponents' game-win share, then earlier registration. Each share is shown, and ranked by, to four places.
/// </summary>
[BobcatFeature("See the pairings and standings"), BobcatScenario]
[BobcatSlice(SliceType = typeof(Standings), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class StandingsSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static PlayerStanding NoMatchesYet(int player) => new(Id(player), Players[player].Name, 0, 0, 0, 0, 0m, 0m, 0m, false);

    /// <summary>The standings rank these players, each by name and match points, in this order, and no others.</summary>
    [Then("the standings rank, in this order, {players}")]
    internal void ThenTheStandingsRank(Standings? standings, params string[] players) =>
        SpecAssert.Check(
            "the players, in order, with their match points",
            string.Join(", ", (standings?.Players ?? []).Select(player => $"{player.Name} {player.MatchPoints}")),
            string.Join(", ", players));

    [Test]
    public async Task Shows_this_rounds_tables()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan))]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenResponseIs(200);
        ThenMatches(standings, new Standings(
            FridayThicketId,
            1,
            [NoMatchesYet(Robin), NoMatchesYet(Sam), NoMatchesYet(Alex), NoMatchesYet(Jordan)],
            [new StandingsTable(1, "Robin", "Sam", null, null), new StandingsTable(2, "Alex", "Jordan", null, null)],
            null));
    }

    [Test]
    public async Task Shows_the_latest_rounds_tables()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Paired(2, (Robin, Alex), (Jordan, Sam)), Reported(2, 1, 2, 0),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenMatches(standings?.Round, 2);
        ThenMatches(standings?.Tables.ToArray(), new[]
        {
            new StandingsTable(1, "Robin", "Alex", 2, 0),
            new StandingsTable(2, "Jordan", "Sam", null, null),
        });
    }

    [Test]
    public async Task Shows_each_share_to_four_places()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(2), Paired(1, (Robin, Sam)), Reported(1, 1, 2, 1)]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenMatches(standings?.Players.ToArray(), new[]
        {
            new PlayerStanding(Id(Robin), "Robin", 3, 1, 0, 0, 0.33m, 0.6667m, 0.3333m, false),
            new PlayerStanding(Id(Sam), "Sam", 0, 0, 1, 0, 1m, 0.3333m, 0.6667m, false),
        });
    }

    [Test]
    public async Task Ranks_players_by_match_points()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 1, 1)]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Robin 3", "Alex 1", "Jordan 1", "Sam 0");
    }

    [Test]
    public async Task Ranks_on_a_corrected_result()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 1), Corrected(1, 1, 1, 2),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Sam 3", "Robin 0", "Alex 0", "Jordan 0");
        ThenMatches(standings?.Tables.FirstOrDefault(), new StandingsTable(1, "Robin", "Sam", 1, 2));
    }

    [Test]
    public async Task Breaks_ties_by_opponents_match_win_then_game_win()
    {
        // Jordan and Casey have 6 match points each: Jordan's opponents won more, though Casey won more of their
        // games. Sam and Alex have 3 each, and Morgan and Robin none, with opponents level on match-win share, so
        // game-win share ranks them, though Alex's and Robin's opponents won more of their games.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(6),
            Paired(1, (Robin, Sam), (Alex, Jordan), (Casey, Morgan)),
            Reported(1, 1, 0, 1), Reported(1, 2, 0, 2), Reported(1, 3, 1, 0),
            Paired(2, (Sam, Jordan), (Casey, Robin), (Alex, Morgan)),
            Reported(2, 1, 1, 2), Reported(2, 2, 1, 0), Reported(2, 3, 2, 1),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Jordan 6", "Casey 6", "Sam 3", "Alex 3", "Morgan 0", "Robin 0");
        ThenMatches(standings?.Players.ToArray(), new[]
        {
            new PlayerStanding(Id(Jordan), "Jordan", 6, 2, 0, 0, 0.5m, 0.8m, 0.45m, false),
            new PlayerStanding(Id(Casey), "Casey", 6, 2, 0, 0, 0.33m, 1m, 0.125m, false),
            new PlayerStanding(Id(Sam), "Sam", 3, 1, 1, 0, 0.665m, 0.5m, 0.4m, false),
            new PlayerStanding(Id(Alex), "Alex", 3, 1, 1, 0, 0.665m, 0.4m, 0.525m, false),
            new PlayerStanding(Id(Morgan), "Morgan", 0, 0, 2, 0, 0.75m, 0.25m, 0.7m, false),
            new PlayerStanding(Id(Robin), "Robin", 0, 0, 2, 0, 0.75m, 0m, 0.75m, false),
        });
    }

    [Test]
    public async Task Breaks_ties_by_opponents_game_win()
    {
        // Sam and Robin have 4 match points each, from a win and a 0-0 draw with each other, and are level on
        // opponents' match-win share and on game-win share; Sam's opponents won more of their games, so Sam ranks first,
        // though Robin registered earlier.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(5),
            PairedWithBye(1, Alex, (Jordan, Casey), (Sam, Robin)), Reported(1, 1, 2, 1), Reported(1, 2, 0, 0),
            PairedWithBye(2, Casey, (Jordan, Robin), (Alex, Sam)), Reported(2, 1, 1, 2), Reported(2, 2, 1, 2),
        ]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenTheStandingsRank(standings, "Sam 4", "Robin 4", "Alex 3", "Jordan 3", "Casey 3");
        ThenMatches(standings?.Players.Take(2).ToArray(), new[]
        {
            new PlayerStanding(Id(Sam), "Sam", 4, 1, 0, 1, 0.5833m, 0.6667m, 0.6333m, false),
            new PlayerStanding(Id(Robin), "Robin", 4, 1, 0, 1, 0.5833m, 0.6667m, 0.5833m, false),
        });
    }

    [Test]
    public async Task Counts_a_bye_as_a_match_won_2_0()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(5), PairedWithBye(1, Casey, (Robin, Sam), (Alex, Jordan))]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenMatches(standings?.Bye, "Casey");
        ThenMatches(standings?.Players.FirstOrDefault(), new PlayerStanding(Id(Casey), "Casey", 3, 1, 0, 0, 0m, 1m, 0m, false));
    }

    [Test]
    public async Task Answers_404_for_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenNotFound();
    }
}
