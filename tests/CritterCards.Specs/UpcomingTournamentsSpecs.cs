using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// See upcoming tournaments runs on the shop's host, in Bobcat's step vocabulary. Each spec arranges tournaments'
/// events and reads the calendar as a clerk does, from the endpoint GET /tournaments, which answers 200. The view is
/// kept by an inline projection, so it is up to date as soon as the events are saved. Its specs read it over its
/// endpoint with WhenReading, which, like ThenReadModel, first waits for the host's daemon to catch up on today's sales'
/// async projection, though this view does not need it.
/// </summary>
[BobcatFeature("See upcoming tournaments"), BobcatScenario]
[BobcatSlice(SliceType = typeof(UpcomingTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class UpcomingTournamentsSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid EmberhowlSundayId = new("b3e1f7a2-9c4d-4e58-a6b0-7d2f1c8e5a94");

    /// <summary>1:00 PM on Sunday 20 December 2026 at the shop.</summary>
    private static readonly DateTimeOffset SundayAfternoon = new(2026, 12, 20, 19, 0, 0, TimeSpan.Zero);

    private static TournamentScheduled EmberhowlSunday() =>
        new(EmberhowlSundayId, Games.Emberhowl, "Emberhowl Sunday", SundayAfternoon, 12, 4, TenDollars, ShopHost.Now);

    /// <summary>The calendar lists these tournaments, each by its name, in this order, and no others.</summary>
    [Then("the calendar lists, in this order, {names}")]
    internal void ThenTheCalendarListsInOrder(UpcomingTournament[]? calendar, params string[] names) =>
        SpecAssert.Check(
            "the tournaments, in order",
            string.Join(", ", (calendar ?? []).Select(tournament => tournament.Name)),
            string.Join(", ", names));

    [Test]
    public async Task Lists_each_tournament_open_for_registration()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            Scheduled(seats: 16, entry: TenDollars), Registered(0), Registered(1));

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenResponseIs(200);
        ThenMatches(calendar, new[]
        {
            new UpcomingTournament(FridayThicketId, Games.Thicket, "Friday Thicket", StartsAt, TenDollars, 16, 2),
        });
        ThenMatches(calendar?.Single().SeatsLeft, 14);
    }

    [Test]
    public async Task Lists_them_by_start()
    {
        await GivenEvents<Tournament>(EmberhowlSundayId, EmberhowlSunday());
        await GivenEventsOn<Tournament>(FridayThicketId, Scheduled());

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenTheCalendarListsInOrder(calendar, "Friday Thicket", "Emberhowl Sunday");
    }

    [Test]
    public async Task Leaves_out_a_tournament_once_registration_closes()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            Scheduled(minimum: 2), Registered(0), Registered(1), new RegistrationClosed(FridayThicketId, 2, StartsAt));

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenMatches(calendar, Array.Empty<UpcomingTournament>());
    }

    [Test]
    public async Task Leaves_out_a_tournament_called_off()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            Scheduled(minimum: 4), Registered(0), new TournamentDidNotFire(FridayThicketId, 1, 10.00m, StartsAt));

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenMatches(calendar, Array.Empty<UpcomingTournament>());
    }

    [Test]
    public async Task Lists_none_when_none_are_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        var calendar = await WhenReading<UpcomingTournament[]>("/tournaments");

        ThenResponseIs(200);
        ThenMatches(calendar, Array.Empty<UpcomingTournament>());
    }
}
