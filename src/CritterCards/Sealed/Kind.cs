namespace CritterCards.Sealed;

/// <summary>
/// What a sealed product is, as it came from the maker. Each kind is stored as its number, so a new kind goes last.
/// </summary>
public enum Kind
{
    BoosterPack,
    BoosterBox,
    StarterDeck,

    /// <summary>A kit sold for a prerelease, a tournament held before a set's release, as its buy-in.</summary>
    PrereleaseKit
}
