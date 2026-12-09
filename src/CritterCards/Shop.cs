namespace CritterCards;

/// <summary>The shop itself: the time zone its days are kept in.</summary>
public static class Shop
{
    /// <summary>The shop's time zone, US Central. Each of the shop's days runs from midnight to midnight in it.</summary>
    public static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Chicago");

    /// <summary>The shop's day that a moment falls on.</summary>
    public static DateOnly DayOf(DateTimeOffset moment) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, TimeZone).DateTime);
}
