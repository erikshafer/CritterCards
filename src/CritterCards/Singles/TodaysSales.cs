using System.Globalization;
using CritterCards.Sealed;
using CritterCards.Tournaments;
using Marten;
using Marten.Events.Projections;
using Wolverine.Http;

namespace CritterCards.Singles;

/// <summary>
/// Slice 4: the count of singles, the count of sealed product and the count of tournament entries sold on one of the
/// shop's days, and their total, built from SingleSold, SealedSold, PlayerRegistered and TournamentDidNotFire. An entry
/// is a cash fee paid; a buy-in is counted once, as the sealed product it sells.
/// </summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    int Sealed,
    int Entries,
    decimal Total)
{
    /// <summary>The document's id: its day, written as yyyy-MM-dd, since Marten cannot key a document by a DateOnly.</summary>
    public string Id => IdFor(Day);

    public static string IdFor(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

/// <summary>
/// Keeps one TodaysSales for each of the shop's days, from the SingleSold of every listing, the SealedSold of every
/// sealed listing, and the PlayerRegistered and TournamentDidNotFire of every tournament: a sale adds one item and its
/// price to the day it was sold on, in the shop's time zone, and a registration with a cash fee adds one entry and the
/// fee. A tournament called off takes its players' entries and the fees refunded off the day it was called off, so a
/// day can show fewer entries than none when the fees were paid on an earlier day. Marten's async daemon runs it after
/// the save that appends the event, so it can be a moment behind the till.
/// </summary>
public sealed class SalesByDayProjection : MultiStreamProjection<TodaysSales, string>
{
    public SalesByDayProjection()
    {
        Identity<SingleSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<SealedSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<PlayerRegistered>(registered => TodaysSales.IdFor(Shop.DayOf(registered.RegisteredAt)));
        Identity<TournamentDidNotFire>(calledOff => TodaysSales.IdFor(Shop.DayOf(calledOff.CalledOffAt)));
    }

    public static TodaysSales Create(SingleSold sold) => new(Shop.DayOf(sold.SoldAt), 1, 0, 0, sold.Price);

    public static TodaysSales Create(SealedSold sold) => new(Shop.DayOf(sold.SoldAt), 0, 1, 0, sold.Price);

    public static TodaysSales Create(PlayerRegistered registered) =>
        Apply(registered, new TodaysSales(Shop.DayOf(registered.RegisteredAt), 0, 0, 0, 0m));

    public static TodaysSales Create(TournamentDidNotFire calledOff) =>
        Apply(calledOff, new TodaysSales(Shop.DayOf(calledOff.CalledOffAt), 0, 0, 0, 0m));

    public static TodaysSales Apply(SingleSold sold, TodaysSales sales) =>
        sales with { Singles = sales.Singles + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(SealedSold sold, TodaysSales sales) =>
        sales with { Sealed = sales.Sealed + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(PlayerRegistered registered, TodaysSales sales) =>
        registered.EntryPaid.Fee is decimal fee and > 0m
            ? sales with { Entries = sales.Entries + 1, Total = sales.Total + fee }
            : sales;

    public static TodaysSales Apply(TournamentDidNotFire calledOff, TodaysSales sales) =>
        calledOff.CashFeesRefunded > 0m
            ? sales with { Entries = sales.Entries - calledOff.Players, Total = sales.Total - calledOff.CashFeesRefunded }
            : sales;
}

/// <summary>Slice 4's view as a clerk asks for it, and as the endpoint GET /sales/today answers it.</summary>
public static class TodaysSalesEndpoint
{
    /// <summary>Today's sales: the shop's day the clock is on, with none sold if no sale has been counted on it.</summary>
    [WolverineGet("/sales/today")]
    public static async Task<TodaysSales> Get(IQuerySession session, TimeProvider clock, CancellationToken cancellation)
    {
        var today = Shop.DayOf(clock.GetUtcNow());
        return await session.LoadAsync<TodaysSales>(TodaysSales.IdFor(today), cancellation)
            ?? new TodaysSales(today, 0, 0, 0, 0m);
    }
}
