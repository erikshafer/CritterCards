using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using Marten;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Register for a tournament runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last three post it to the HTTP endpoint. A buy-in is sold as at the counter, so
/// registering with one records on the tournament's stream and on the sealed listing's stream in one save. Robin's
/// phone is 555-0142 and Sam's 555-0177.
/// </summary>
[BobcatFeature("Register for a tournament"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RegisterForTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class RegisterForTournamentSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static RegisterForTournament Robin(Guid? tournamentId = null) =>
        new(tournamentId ?? FridayThicketId, "555-0142", "Robin");

    /// <summary>The calendar, as the store keeps it, shows this many of the tournament's seats taken.</summary>
    [Then("the calendar shows {seatsTaken} of {tournamentId}'s seats taken")]
    internal async Task ThenTheCalendarShowsSeatsTaken(Guid tournamentId, int seatsTaken)
    {
        await using var session = SpecStore.Store.QuerySession();
        SpecAssert.Check("the seats taken on the calendar",
            (await session.LoadAsync<UpcomingTournament>(tournamentId))?.SeatsTaken, seatsTaken);
    }

    private static PlayerRegistered RobinRegistered(Guid? tournamentId = null, Entry? entry = null) =>
        new(tournamentId ?? FridayThicketId, Customer.IdFor("555-0142"), "Robin", entry ?? TenDollars, ShopHost.Now);

    [Test]
    public async Task Registers_a_player()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled(seats: 16, entry: TenDollars));

        await WhenInvoked(Robin());

        ThenEvents(RobinRegistered(entry: TenDollars));
        await ThenTheCalendarShowsSeatsTaken(FridayThicketId, 1);
    }

    [Test]
    public async Task Sells_the_buy_in()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));
        await GivenEventsOn<Tournament>(WildwoodDraftId, WildwoodDraft(seats: 8));

        await WhenInvoked(Robin(WildwoodDraftId));

        ThenEventsInAnyOrder(
            RobinRegistered(WildwoodDraftId, ThreePacks),
            WildwoodPackSold(),
            WildwoodPackSold(),
            WildwoodPackSold());
        await ThenAggregate<SealedListing>(WildwoodPack, Specify<SealedListing>().With(listing => listing.OnHand, 2));
    }

    [Test]
    public async Task Refuses_when_no_seats_are_left()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(seats: 2, minimum: 2), Registered(1), Registered(2)]);

        await WhenInvoked(Robin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_when_too_few_of_the_buy_in_are_left()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(2));
        await GivenEventsOn<Tournament>(WildwoodDraftId, WildwoodDraft());

        await WhenInvoked(Robin(WildwoodDraftId));

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_once_registration_has_closed()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(), new RegistrationClosed(FridayThicketId, 0, StartsAt)]);

        await WhenInvoked(Robin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_player_already_registered_however_their_phone_is_written()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled(), RobinRegistered());

        await WhenInvoked(Robin() with { Phone = "(555) 0142" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_registration_with_no_phone()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenInvoked(Robin() with { Phone = "" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_registration_with_no_name()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenInvoked(Robin() with { PlayerName = "" });

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Robin());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Gives_the_last_seat_to_one_of_two_clerks()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled(seats: 2, minimum: 2), Registered(2));

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Registered(1)))
            await WhenPosted(Robin(), "/tournaments/registrations");

        ThenResponseIs(400);
        ThenRefusedWith("No seats are left in that tournament.");
        ThenNoEvents();
        await ThenAggregate<Tournament>(FridayThicketId,
            Specify<Tournament>().With(tournament => tournament.Players,
                Expect.Exactly(Customer.IdFor(Players[2].Phone), Customer.IdFor(Players[1].Phone))));
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenPosted(Robin(), "/tournaments/registrations");

        ThenResponseIs(204);
        ThenEvents(RobinRegistered());
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenPosted(Robin() with { Phone = "" }, "/tournaments/registrations");

        ThenResponseIs(400);
        ThenRefusedWith("A registration needs the player's phone.");
        ThenNoEvents();
    }
}
