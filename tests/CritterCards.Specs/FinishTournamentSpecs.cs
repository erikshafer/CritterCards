using Bobcat;
using Bobcat.TUnit;
using CritterCards.Credit;
using CritterCards.Tournaments;
using Marten;
using static CritterCards.Specs.FridayNight;

namespace CritterCards.Specs;

/// <summary>
/// Finish a tournament runs on the shop's host, in Bobcat's step vocabulary. Most specs send the command through
/// Wolverine, as a message. Those that post it to the HTTP endpoint are the last two, and the three refusals of a
/// tournament not under way, which claim their reasons, since each of them would be refused anyway by the others'
/// catch-all. A cash-fee tournament shares its whole prize pool in store credit, in proportion to match points, each
/// prize rounded down to the cent, as a PrizeAwarded on each paid player's credit stream. The night in most of these
/// specs is Friday Thicket, $10.00 a seat, 8 players registered, all three rounds reported, ending Robin 3-0; Casey,
/// Alex and Riley 2-1; Sam, Morgan and Jordan 1-2; and Quinn 0-3: 36 match points in all. A finish writes to the
/// tournament and to each paid player's credit, and the order of events across those streams says nothing, so the
/// specs name them in any order.
/// </summary>
[BobcatFeature("Finish a tournament"), BobcatScenario]
[BobcatSlice(SliceType = typeof(FinishTournament), Chapter = "In-store events")]
[NotInParallel(SpecStore.NotInParallelKey)]
[ClassDataSource<ShopHost>(Shared = SharedType.PerTestSession)]
public class FinishTournamentSpecs(ShopHost shop) : ShopSpec(shop)
{
    private static readonly Guid ATradeIn = new("8c3f1a6e-2b7d-4e9a-b5c0-7d1e4f2a9c35");

    private static FinishTournament Finish() => new(FridayThicketId);

    /// <summary>The store credit kept for the customer with this phone shows this balance.</summary>
    [Then("the store credit of {phone} shows {balance}")]
    internal async Task ThenTheStoreCreditShows(string phone, decimal balance)
    {
        await using var session = SpecStore.Store.QuerySession();
        var credit = await session.LoadAsync<StoreCredit>(Customer.IdFor(phone));
        SpecAssert.Check("the balance kept", credit?.Balance, balance);
    }

    /// <summary>The store credit kept for every customer adds up to this.</summary>
    [Then("the store credit kept adds up to {total}")]
    internal async Task ThenTheStoreCreditAddsUpTo(decimal total)
    {
        await using var session = SpecStore.Store.QuerySession();
        var credit = await session.Query<StoreCredit>().ToListAsync();
        SpecAssert.Check("the balances kept, added up", credit.Sum(customer => customer.Balance), total);
    }

    [Test]
    public async Task Shares_the_pool_by_match_points()
    {
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await WhenInvoked(Finish());

        ThenEventsInAnyOrder(
            Finished(80.00m),
            Prize(Robin, 9, 20.00m),
            Prize(Casey, 6, 13.33m), Prize(Alex, 6, 13.33m), Prize(Riley, 6, 13.33m),
            Prize(Sam, 3, 6.66m), Prize(Morgan, 3, 6.66m), Prize(Jordan, 3, 6.66m));
    }

    [Test]
    public async Task Rounds_each_prize_down_to_the_cent()
    {
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await WhenInvoked(Finish());

        // The $0.03 rounding leaves of the $80.00 pool stays with the shop.
        await ThenTheStoreCreditAddsUpTo(79.97m);
    }

    [Test]
    public async Task Pays_equal_records_equally()
    {
        // Casey, Alex and Riley are each 2-1, and their opponents won 66.67%, 55.56% and 44.33% of their matches.
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Casey), Prize(Casey, 6, 13.33m));
        ThenEventsOn<StoreCredit>(Id(Alex), Prize(Alex, 6, 13.33m));
        ThenEventsOn<StoreCredit>(Id(Riley), Prize(Riley, 6, 13.33m));
    }

    [Test]
    public async Task Pays_a_player_who_dropped()
    {
        // Morgan, 1-1, drops after round 2, and Quinn takes round 3's bye: Robin ends on 9 match points; Casey, Alex
        // and Riley on 6; Sam, Morgan and Quinn on 3; and Jordan on none, 36 in all.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. TwoOfThreeRoundsPlayed(), Dropped(Morgan, afterRound: 2),
            PairedWithBye(3, Quinn, (Robin, Casey), (Alex, Sam), (Riley, Jordan)),
            Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1),
        ]);

        await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Morgan), Prize(Morgan, 3, 6.66m));
        ThenNoEventsOn<StoreCredit>(Id(Jordan));
    }

    [Test]
    public async Task Pays_the_last_ranked_player_on_the_points_they_earned()
    {
        // Round 1 is Robin beating Sam 2-0, and Alex and Jordan drawing; round 2 is Robin beating Alex 2-0 and Sam
        // beating Jordan 2-0. Robin ends on 6 match points, Sam on 3, and Alex and Jordan on 1 each, 11 in all, so
        // whoever ranks last is paid.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 1, 1),
            Paired(2, (Robin, Alex), (Sam, Jordan)), Reported(2, 1, 2, 0), Reported(2, 2, 2, 0),
        ]);

        await WhenInvoked(Finish());

        ThenEventsInAnyOrder(
            Finished(40.00m),
            Prize(Robin, 6, 21.81m), Prize(Sam, 3, 10.90m), Prize(Alex, 1, 3.63m), Prize(Jordan, 1, 3.63m));
    }

    [Test]
    public async Task Pays_on_points_earned_once_drops_leave_fewer_than_two_players()
    {
        // Round 1 is Robin beating Sam 2-0 and Alex beating Jordan 2-1; then Sam, Alex and Jordan drop, so round 2
        // cannot be paired, and the tournament finishes on the points earned.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Dropped(Sam, afterRound: 1), Dropped(Alex, afterRound: 1), Dropped(Jordan, afterRound: 1),
        ]);

        await WhenInvoked(Finish());

        ThenEventsInAnyOrder(Finished(40.00m), Prize(Robin, 3, 20.00m), Prize(Alex, 3, 20.00m));
    }

    [Test]
    public async Task Pays_a_prize_on_top_of_a_sale_for_credit_made_as_it_finishes()
    {
        await GivenEvents<Tournament>(FridayThicketId, TheNight());
        await GivenEventsOn<StoreCredit>(Id(Casey), new StoreCreditIssued(Id(Casey), ATradeIn, 5.20m, ShopHost.Now));

        await using (await AnotherClerk.Records<StoreCredit>(Id(Casey), new StoreCreditSpent(Id(Casey), 2.50m, ShopHost.Now)))
            await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Casey), Prize(Casey, 6, 13.33m));
        await ThenTheStoreCreditShows(Players[Casey].Phone, 16.03m);
    }

    [Test]
    public async Task Pays_a_prize_on_top_of_a_first_store_credit_issued_as_it_finishes()
    {
        // Casey has no store credit yet, so there is no stream for the finish to hold: a trade-in starts it first, and
        // the finish collides with it at the save and is tried again.
        await GivenEvents<Tournament>(FridayThicketId, TheNight());

        await using (await AnotherClerk.Starts<StoreCredit>(Id(Casey), new StoreCreditIssued(Id(Casey), ATradeIn, 5.20m, ShopHost.Now)))
            await WhenInvoked(Finish());

        ThenEventsOn<StoreCredit>(Id(Casey), Prize(Casey, 6, 13.33m));
        await ThenTheStoreCreditShows(Players[Casey].Phone, 18.53m);
    }

    [Test]
    public async Task Pays_on_a_result_reported_as_it_finishes()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. TwoOfThreeRoundsPlayed(),
            Paired(3, (Robin, Casey), (Alex, Sam), (Riley, Morgan), (Jordan, Quinn)),
            Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1),
        ]);

        await using (await AnotherClerk.Records<Tournament>(FridayThicketId, Reported(3, 4, 2, 0)))
            await WhenInvoked(Finish());

        ThenEventsInAnyOrder(
            Finished(80.00m),
            Prize(Robin, 9, 20.00m),
            Prize(Casey, 6, 13.33m), Prize(Alex, 6, 13.33m), Prize(Riley, 6, 13.33m),
            Prize(Sam, 3, 6.66m), Prize(Morgan, 3, 6.66m), Prize(Jordan, 3, 6.66m));
    }

    [Test]
    public async Task Awards_no_credit_for_a_free_tournament()
    {
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed(Entry.CashFee(0.00m)));

        await WhenInvoked(Finish());

        ThenEvents(Finished(0.00m));
    }

    [Test]
    public async Task Awards_no_credit_for_a_buy_in_tournament()
    {
        // Friday Thicket here takes a buy-in of 3 Wildwood booster packs in place of its fee.
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed(ThreePacks));

        await WhenInvoked(Finish());

        ThenEvents(Finished(0.00m));
    }

    [Test]
    public async Task Refuses_to_finish_with_a_round_still_to_pair()
    {
        await GivenEvents<Tournament>(FridayThicketId, TwoOfThreeRoundsPlayed());

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_to_finish_with_two_players_still_in_and_a_round_to_pair()
    {
        // Robin and Alex win round 1, and Sam and Jordan drop: two players are still in, enough to pair round 2.
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. Underway(4),
            Paired(1, (Robin, Sam), (Alex, Jordan)), Reported(1, 1, 2, 0), Reported(1, 2, 2, 1),
            Dropped(Sam, afterRound: 1), Dropped(Jordan, afterRound: 1),
        ]);

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_to_finish_with_a_match_unreported()
    {
        await GivenEvents<Tournament>(FridayThicketId,
        [
            .. TwoOfThreeRoundsPlayed(),
            Paired(3, (Robin, Casey), (Alex, Sam), (Riley, Morgan), (Jordan, Quinn)),
            Reported(3, 1, 2, 1), Reported(3, 2, 2, 0), Reported(3, 3, 2, 1),
        ]);

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_already_finished()
    {
        await GivenEvents<Tournament>(FridayThicketId, [.. TheNight(), Finished(80.00m)]);

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("That tournament is already finished.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_never_scheduled()
    {
        await GivenNoEventsFor<Tournament>(FridayThicketId);

        await WhenInvoked(Finish());

        ThenCommandRefused();
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_that_did_not_fire()
    {
        await GivenEvents<Tournament>(FridayThicketId,
            [Scheduled(), .. RegisteredFirst(3), new TournamentDidNotFire(FridayThicketId, 3, 30.00m, ShopHost.Now)]);

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("That tournament did not fire.");
        ThenNoEvents();
    }

    [Test]
    public async Task Refuses_a_tournament_still_open_for_registration()
    {
        await GivenEvents<Tournament>(FridayThicketId, [Scheduled(minimum: 2), .. RegisteredFirst(4)]);

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("That tournament's registration is still open.");
        ThenNoEvents();
    }

    [Test]
    public async Task Answers_over_http()
    {
        await GivenEvents<Tournament>(FridayThicketId, BothRoundsPlayed());

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(204);
        ThenEventsInAnyOrder(Finished(40.00m), Prize(Robin, 6, 20.00m), Prize(Alex, 3, 10.00m), Prize(Jordan, 3, 10.00m));
    }

    [Test]
    public async Task Refuses_over_http_with_its_reason()
    {
        await GivenEvents<Tournament>(FridayThicketId, TwoOfThreeRoundsPlayed());

        await WhenPosted(Finish(), "/tournaments/finish");

        ThenResponseIs(400);
        ThenRefusedWith("Round 3 is still to pair.");
        ThenNoEvents();
    }
}
