namespace CritterCards;

/// <summary>The shop itself: the time zone its days are kept in, and the rates it pays for a trade-in.</summary>
public static class Shop
{
    /// <summary>The share of a single's price the shop pays in cash for each card it buys in a trade-in.</summary>
    public const decimal CashTradeInRate = 0.50m;

    /// <summary>The share of a single's price the shop pays in store credit for each card it buys in a trade-in.</summary>
    public const decimal CreditTradeInRate = 0.65m;

    /// <summary>The shop's time zone, US Central. Each of the shop's days runs from midnight to midnight in it.</summary>
    public static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Chicago");

    /// <summary>The shop's day that a moment falls on.</summary>
    public static DateOnly DayOf(DateTimeOffset moment) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, TimeZone).DateTime);
}
