using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Pair a round runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine, as
/// a message, and the last two post it to the HTTP endpoint. Round 1 is seated by the draw, which on the specs' host
/// seats players in reverse order of registration, so a spec can name round 1's tables. A later round is paired by the
/// standings: each player, from the top, meets the highest-placed player they have not met, and the bye goes to the
/// lowest-placed player who has not had one.
/// </summary>
[BobcatFeature("Pair a round"), BobcatScenario]
[BobcatSlice(SliceType = typeof(PairRound), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class PairRoundSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static PairRound Round(int round) => new(FridayThicketId, round);

    [Test]
    public async Task Pairs_round_1_at_random()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(Round(1));

        ThenEvents(Paired(1, (Jordan, Alex), (Sam, Robin)));
    }

    [Test]
    public async Task Gives_the_bye_when_the_count_is_odd()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(5));

        await WhenInvoked(Round(1));

        ThenEvents(PairedWithBye(1, Robin, (Casey, Jordan), (Alex, Sam)));
    }

    [Test]
    public async Task Pairs_later_rounds_by_match_points()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        ]);

        await WhenInvoked(Round(2));

        ThenEvents(Paired(2, (Robin, Alex), (Jordan, Sam)));
    }

    [Test]
    public async Task Never_pairs_two_players_a_second_time()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(6),
            Paired(1, (Robin, Sam), (Alex, Jordan), (Casey, Morgan)),
            Reported(1, 1, 2, 0), Reported(1, 2, 2, 0), Reported(1, 3, 2, 0),
            Paired(2, (Robin, Alex), (Casey, Sam), (Jordan, Morgan)),
            Reported(2, 1, 2, 0), Reported(2, 2, 2, 0), Reported(2, 3, 2, 0),
        ]);

        await WhenInvoked(Round(3));

        ThenEvents(Paired(3, (Robin, Casey), (Alex, Morgan), (Jordan, Sam)));
    }

    [Test]
    public async Task Never_gives_one_player_a_second_bye()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(5),
            PairedWithBye(1, Casey, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 0),
            PairedWithBye(2, Jordan, (Robin, Alex), (Casey, Sam)), Reported(2, 1, 0, 2), Reported(2, 2, 0, 2),
        ]);

        await WhenInvoked(Round(3));

        ThenEvents(PairedWithBye(3, Sam, (Alex, Casey), (Jordan, Robin)));
    }

    [Test]
    public async Task Pairs_a_rematch_only_when_no_other_pairing_is_left()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. Underway(2), Paired(1, (Robin, Sam)), Reported(1, 1, 2, 0)]);

        await WhenInvoked(Round(2));

        ThenEvents(Paired(2, (Robin, Sam)));
    }

    [Test]
    public async Task Leaves_out_a_player_dropped_as_the_round_is_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        ]);

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Dropped(Robin, afterRound: 1)))
            await WhenInvoked(Round(2));

        ThenEvents(PairedWithBye(2, Jordan, (Alex, Sam)));
    }

    [Test]
    public async Task Refuses_a_round_while_registration_is_still_open()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 2), .. RegisteredFirst(4)]);

        await WhenInvoked(Round(1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_with_fewer_than_two_players()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(2), Paired(1, (Robin, Sam)), Reported(1, 1, 2, 0), Dropped(Sam, afterRound: 1)]);

        await WhenInvoked(Round(2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_while_a_match_of_the_round_before_is_unreported()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0)]);

        await WhenInvoked(Round(2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_already_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
        ]);

        await WhenInvoked(Round(1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_ahead_of_the_next()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(Round(2));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_round_past_the_last()
    {
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed());

        await WhenInvoked(Round(3));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Round(1));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. BothRoundsPlayed(), Finished()]);

        await WhenInvoked(Round(3));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenPosted(Round(1), "/tournaments/rounds");

        ThenResponseIs(204);
        ThenEvents(Paired(1, (Jordan, Alex), (Sam, Robin)));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 2), .. RegisteredFirst(4)]);

        await WhenPosted(Round(1), "/tournaments/rounds");

        ThenResponseIs(400);
        ThenRefusedWith("Round 1 waits for registration to close.");
        ThenNoEvents();
    }
}
