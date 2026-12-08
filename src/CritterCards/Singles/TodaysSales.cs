namespace CritterCards.Singles;

/// <summary>Slice 4: the count and total of singles sold today, built from SingleSold.</summary>
public sealed record TodaysSales(
    DateOnly Day,
    int Singles,
    decimal Total);
