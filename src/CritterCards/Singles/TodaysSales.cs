using System.Globalization;
using CritterCards.Sealed;
using Marten;
using Marten.Events.Projections;
using Wolverine.Http;

namespace CritterCards.Singles;

/// <summary>
/// Slice 4: the count of singles and the count of sealed product sold on one of the shop's days, and their total,
/// built from SingleSold and SealedSold.
/// </summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    int Sealed,
    decimal Total)
{
    /// <summary>The document's id: its day, written as yyyy-MM-dd, since Marten cannot key a document by a DateOnly.</summary>
    public string Id => IdFor(Day);

    public static string IdFor(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

/// <summary>
/// Keeps one TodaysSales for each of the shop's days, from the SingleSold of every listing and the SealedSold of
/// every sealed listing: a sale adds one item and its price to the day it was sold on, in the shop's time zone.
/// Marten's async daemon runs it after the save that appends the sale, so it can be a moment behind the till.
/// </summary>
public sealed class SalesByDayProjection : MultiStreamProjection<TodaysSales, string>
{
    public SalesByDayProjection()
    {
        Identity<SingleSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
        Identity<SealedSold>(sold => TodaysSales.IdFor(Shop.DayOf(sold.SoldAt)));
    }

    public static TodaysSales Create(SingleSold sold) => new(Shop.DayOf(sold.SoldAt), 1, 0, sold.Price);

    public static TodaysSales Create(SealedSold sold) => new(Shop.DayOf(sold.SoldAt), 0, 1, sold.Price);

    public static TodaysSales Apply(SingleSold sold, TodaysSales sales) =>
        sales with { Singles = sales.Singles + 1, Total = sales.Total + sold.Price };

    public static TodaysSales Apply(SealedSold sold, TodaysSales sales) =>
        sales with { Sealed = sales.Sealed + 1, Total = sales.Total + sold.Price };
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
            ?? new TodaysSales(today, 0, 0, 0m);
    }
}
