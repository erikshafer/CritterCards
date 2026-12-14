using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using Marten;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Close registration runs on the shop's host, in Bobcat's step vocabulary. Nobody sends CloseRegistration but the
/// shop itself, as a message scheduled for the start, so it has no HTTP spec. Each spec but the last sends it through
/// Wolverine as a message; the last schedules a tournament and runs the message it scheduled, as the start would.
/// </summary>
[BobcatFeature("Close registration"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CloseRegistration), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class CloseRegistrationSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static CloseRegistration Close(Guid? tournamentId = null) => new(tournamentId ?? FridayThicketId);

    /// <summary>The calendar, as the store keeps it, no longer lists the tournament.</summary>
    [Then("the calendar no longer lists {tournamentId}")]
    internal async Task ThenTheCalendarNoLongerLists(Guid tournamentId)
    {
        await using var session = SpecStore.Store.QuerySession();
        SpecAssert.Check("the tournament on the calendar", await session.LoadAsync<UpcomingTournament>(tournamentId), null);
    }

    [Test]
    public async Task Closes_registration_at_the_start()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 4), .. RegisteredFirst(5)]);

        await WhenInvoked(Close());

        ThenEvents(new RegistrationClosed(FridayThicketId, 5, ShopHost.Now));
        await ThenTheCalendarNoLongerLists(FridayThicketId);
    }

    [Test]
    public async Task Calls_off_a_tournament_short_of_its_minimum()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(minimum: 4, entry: TenDollars), .. RegisteredFirst(3, entry: TenDollars)]);

        await WhenInvoked(Close());

        ThenEvents(new TournamentDidNotFire(FridayThicketId, 3, 30.00m, ShopHost.Now));
        await ThenTheCalendarNoLongerLists(FridayThicketId);
    }

    [Test]
    public async Task Refunds_nothing_for_a_buy_in()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));
        await GivenEventsOn<Tournament>(WildwoodDraftId,
            [WildwoodDraft(minimum: 4), .. RegisteredFirst(3, WildwoodDraftId, ThreePacks)]);

        await WhenInvoked(Close(WildwoodDraftId));

        ThenEvents(new TournamentDidNotFire(WildwoodDraftId, 3, 0.00m, ShopHost.Now));
        await ThenAggregate<SealedListing>(WildwoodPack, Specify<SealedListing>().With(listing => listing.OnHand, 5));
    }

    [Test]
    public async Task Does_nothing_the_second_time()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(), .. RegisteredFirst(5), new RegistrationClosed(FridayThicketId, 5, StartsAt)]);

        await WhenInvoked(Close());

        ThenTheActSucceeded();
        ThenNoEvents();
    }

    [Test]
    public async Task Does_nothing_after_a_tournament_did_not_fire()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(minimum: 4), .. RegisteredFirst(3), new TournamentDidNotFire(FridayThicketId, 3, 30.00m, StartsAt)]);

        await WhenInvoked(Close());

        ThenTheActSucceeded();
        ThenNoEvents();
    }

    [Test]
    public async Task Counts_a_registration_saved_as_registration_closes()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 4), .. RegisteredFirst(3)]);

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Registered(3)))
            await WhenInvoked(Close());

        ThenEvents(new RegistrationClosed(FridayThicketId, 4, ShopHost.Now));
    }

    [Test]
    public async Task Closes_when_the_scheduled_close_arrives()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);
        await WhenInvoked(Schedule(minimum: 2));

        await WhenScheduledMessagesAreExecuted();

        ThenEvents(new TournamentDidNotFire(FridayThicketId, 0, 0.00m, ShopHost.Now));
    }
}
