using Bobcat;
using Bobcat.TUnit;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Schedule a tournament runs on the shop's host, in Bobcat's step vocabulary. Each spec sends its command through
/// Wolverine, as a message, and the last two post it to the HTTP endpoint. The tournament in these specs is Friday
/// Thicket, starting at 7:00 PM on Friday 18 December 2026 at the shop, which is 01:00 UTC on 19 December; the host's
/// clock is on 10 December. A tournament scheduled also schedules CloseRegistration for its start. A refused one
/// records nothing and schedules nothing.
/// </summary>
[BobcatFeature("Schedule a tournament"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ScheduleTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class ScheduleTournamentSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid AshfallPack = SealedListing.IdFor(Games.Emberhowl, "Ashfall", Kind.BoosterPack);

    /// <summary>The act was refused: nothing recorded, and no close scheduled.</summary>
    [Then("the tournament is refused, and nothing is recorded or scheduled")]
    internal void ThenRefusedAndNothingScheduled()
    {
        ThenCommandRefused();
        ThenNoEvents();
        ThenNoMessageScheduled<CloseRegistration>();
    }

    /// <summary>
    /// The close the act scheduled is due at the tournament's start. Bobcat's own step for a scheduled message's time
    /// counts its delay from the wall clock, not from the host's clock, so this one reads the time the act gave it.
    /// </summary>
    [Then("CloseRegistration is scheduled for the tournament's start")]
    internal void ThenTheCloseIsScheduledForTheStart()
    {
        var close = LastAct?.Session?.Scheduled.Envelopes().SingleOrDefault(envelope => envelope.Message is CloseRegistration);
        SpecAssert.Check("when CloseRegistration is due", close?.ScheduledTime, StartsAt);
    }

    [Test]
    public async Task Schedules_a_tournament()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 16, minimum: 4, entry: TenDollars));

        ThenEvents(Scheduled(seats: 16, minimum: 4, entry: TenDollars));
        ThenMessageScheduled(new CloseRegistration(FridayThicketId));
        ThenTheCloseIsScheduledForTheStart();
    }

    [Test]
    public async Task Schedules_one_with_a_buy_in()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));

        await WhenInvoked(Schedule(seats: 8, minimum: 4, entry: ThreePacks));

        ThenEvents(Scheduled(seats: 8, minimum: 4, entry: ThreePacks));
    }

    [Test]
    public async Task Allows_a_free_tournament()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(entry: Entry.CashFee(0.00m)));

        ThenEvents(Scheduled(entry: Entry.CashFee(0.00m)));
    }

    [Test]
    public async Task Refuses_a_game_the_shop_does_not_sell()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule() with { Game = "Driftmoor" });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_tournament_with_no_name()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule() with { Name = "" });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_an_entry_that_is_neither_a_fee_nor_a_buy_in()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(entry: new Entry(null, null)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_an_entry_fee_under_zero()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(entry: Entry.CashFee(-1.00m)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_buy_in_of_a_sealed_listing_never_stocked()
    {
        await GivenNoEventsFor<SealedListing>(WildwoodPack);

        await WhenInvoked(Schedule(entry: ThreePacks));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_buy_in_of_another_game()
    {
        await GivenEvents<SealedListing>(AshfallPack,
            new SealedStocked(AshfallPack, Games.Emberhowl, "Ashfall", Kind.BoosterPack, 4.50m, 9));

        await WhenInvoked(Schedule(entry: Entry.BuyInOf(AshfallPack, 3)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_buy_in_count_under_one()
    {
        await GivenEvents<SealedListing>(WildwoodPack, WildwoodPacksStocked(5));

        await WhenInvoked(Schedule(entry: Entry.BuyInOf(WildwoodPack, 0)));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_fewer_than_two_seats()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 1, minimum: 1));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_minimum_under_two()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 16, minimum: 1));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_minimum_above_the_seats()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule(seats: 8, minimum: 9));

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_start_that_has_passed()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Schedule() with { StartsAt = new DateTimeOffset(2026, 12, 10, 1, 0, 0, TimeSpan.Zero) });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Refuses_a_tournament_id_already_used()
    {
        await GivenEvents<Tournament>(FridayThicketId, Scheduled());

        await WhenInvoked(Schedule() with { Game = Games.Emberhowl, Name = "Emberhowl Sunday" });

        ThenRefusedAndNothingScheduled();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenPosted(Schedule(), "/tournaments");

        ThenResponseIs(204);
        ThenEvents(Scheduled());
        ThenMessageScheduled(new CloseRegistration(FridayThicketId));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenPosted(Schedule() with { Name = "" }, "/tournaments");

        ThenResponseIs(400);
        ThenRefusedWith("A tournament needs a name.");
        ThenNoEvents();
        ThenNoMessageScheduled<CloseRegistration>();
    }
}
