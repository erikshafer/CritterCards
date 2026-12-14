using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Drop a player runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through Wolverine,
/// as a message, but those that read the standings or post to the HTTP endpoint. A player drops between rounds, by
/// their phone, with no refund. In these specs Robin's phone is 555-0142, and round 1 is Robin beating Sam 2-0 and
/// Alex beating Jordan 2-1.
/// </summary>
[BobcatFeature("Drop a player"), BobcatScenario]
[BobcatSlice(SliceType = typeof(DropPlayer), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class DropPlayerSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static DropPlayer DropRobin() => new(FridayThicketId, "555-0142");

    private static object[] RoundOnePlayed() =>
    [
        .. Underway(4),
        Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
    ];

    [Test]
    public async Task Drops_a_player_between_rounds()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenInvoked(DropRobin());

        ThenEvents(Dropped(Robin, afterRound: 1));
    }

    [Test]
    public async Task Leaves_a_dropped_player_out_of_later_rounds()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePlayed(), Dropped(Robin, afterRound: 1)]);

        await WhenInvoked(new PairRound(FridayThicketId, 2));

        ThenEvents(PairedWithBye(2, Jordan, (Alex, Sam)));
    }

    [Test]
    public async Task Keeps_a_dropped_player_in_the_standings()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePlayed(), Dropped(Robin, afterRound: 1)]);

        var standings = await WhenReading<Standings>("/tournaments/{id}/standings", FridayThicketId);

        ThenResponseIs(200);
        ThenMatches(standings?.Players.FirstOrDefault(),
            new PlayerStanding(Id(Robin), "Robin", 3, 1, 0, 0, 0.33m, 1m, 0m, Dropped: true));
    }

    [Test]
    public async Task Refuses_a_drop_with_no_phone()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenInvoked(DropRobin() with { Phone = "" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_player_not_registered()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenInvoked(DropRobin() with { Phone = "555-0199" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_player_already_dropped()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. RoundOnePlayed(), Dropped(Robin, afterRound: 1)]);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_drop_while_a_round_is_paired_but_not_all_reported()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [.. Underway(4), Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 2, 2, 1)]);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_drop_before_round_1_is_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId, Underway(4));

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. BothRoundsPlayed(), Finished()]);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(DropRobin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_drop_made_as_the_next_round_is_paired()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Paired(2, (Robin, Alex), (Jordan, Sam))))
            await WhenPosted(DropRobin(), "/tournaments/drops");

        ThenResponseIs(400);
        ThenRefusedWith("A player drops between rounds, and round 2 is under way.");
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenPosted(DropRobin(), "/tournaments/drops");

        ThenResponseIs(204);
        ThenEvents(Dropped(Robin, afterRound: 1));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, RoundOnePlayed());

        await WhenPosted(DropRobin() with { Phone = "" }, "/tournaments/drops");

        ThenResponseIs(400);
        ThenRefusedWith("A drop needs the player's phone.");
        ThenNoEvents();
    }
}
