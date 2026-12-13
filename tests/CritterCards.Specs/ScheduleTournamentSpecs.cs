using Bobcat;
using Bobcat.TUnit;
using CritterCards.Tournaments;

namespace CritterCards.Specs;

/// <summary>
/// Schedule a tournament, pending until it is built. The tournament in these specs is Friday Thicket, starting at
/// 7:00 PM on Friday 18 December 2026 at the shop, which is 01:00 UTC on 19 December. That a scheduled message is
/// checked on the specs' host, which runs Wolverine as a mediator only, is the build's to settle.
/// </summary>
[BobcatFeature("Schedule a tournament"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(ScheduleTournament), Chapter = "In-store events")]
public class ScheduleTournamentSpecs
{
    [Test]
    public void Schedules_a_tournament()
    {
        // Given nothing
        // When ScheduleTournament: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats,
        //   a minimum of 4 to fire, a $10.00 cash fee
        // Then TournamentScheduled: Thicket, Friday Thicket, starting 18 December 2026 at 7:00 PM, 16 seats,
        //   a minimum of 4, a $10.00 cash fee
        // And CloseRegistration for that tournament is scheduled for 7:00 PM on 18 December 2026
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Schedules_one_with_a_buy_in()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack
        // When ScheduleTournament: Thicket, Wildwood Draft, 8 seats, a minimum of 4, a buy-in of 3 of those booster packs
        // Then TournamentScheduled: Wildwood Draft, 8 seats, a buy-in of 3 Wildwood booster packs
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Allows_a_free_tournament()
    {
        // Given nothing
        // When ScheduleTournament: Friday Thicket, a $0.00 cash fee
        // Then TournamentScheduled: Friday Thicket, a $0.00 cash fee
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_game_the_shop_does_not_sell()
    {
        // Given nothing
        // When ScheduleTournament for the game Driftmoor
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_with_no_name()
    {
        // Given nothing
        // When ScheduleTournament with no name
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_an_entry_fee_under_zero()
    {
        // Given nothing
        // When ScheduleTournament with a cash fee of -$1.00
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_buy_in_of_a_sealed_listing_never_stocked()
    {
        // Given nothing
        // When ScheduleTournament with a buy-in of 3 Wildwood booster packs, a sealed listing never stocked
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_buy_in_of_another_game()
    {
        // Given SealedStocked: Emberhowl, set Ashfall, booster pack
        // When ScheduleTournament: Thicket, with a buy-in of 3 of those Emberhowl booster packs
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_buy_in_count_under_one()
    {
        // Given SealedStocked: Thicket, set Wildwood, booster pack
        // When ScheduleTournament with a buy-in of 0 of those booster packs
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_fewer_than_two_seats()
    {
        // Given nothing
        // When ScheduleTournament with 1 seat, and a minimum of 1
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_minimum_under_two()
    {
        // Given nothing
        // When ScheduleTournament with 16 seats, and a minimum of 1
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_minimum_above_the_seats()
    {
        // Given nothing
        // When ScheduleTournament with 8 seats, and a minimum of 9
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_start_that_has_passed()
    {
        // Given nothing, on the clock at 10 AM on 10 December 2026 at the shop
        // When ScheduleTournament starting at 7:00 PM on 9 December 2026
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_a_tournament_id_already_used()
    {
        // Given TournamentScheduled: Friday Thicket
        // When ScheduleTournament: Emberhowl Sunday, with Friday Thicket's tournament id
        // Then the command is refused, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Answers_over_http()
    {
        // Given nothing
        // When POST /tournaments with ScheduleTournament: Friday Thicket
        // Then the answer is 204 No Content, and TournamentScheduled is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void Refuses_over_http_with_its_reason()
    {
        // Given nothing
        // When POST /tournaments with ScheduleTournament with no name
        // Then the answer is 400, with the reason as its detail, and nothing is recorded or scheduled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
