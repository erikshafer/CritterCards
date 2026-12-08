namespace CritterCards;

/// <summary>The fictional games the shop sells. A game is named when a scenario first needs it.</summary>
public static class Games
{
    public const string Thicket = "Thicket";
    public const string Emberhowl = "Emberhowl";

    /// <summary>Every game the shop sells. A command naming any other game is refused.</summary>
    public static readonly IReadOnlySet<string> All = new HashSet<string> { Thicket, Emberhowl };
}
