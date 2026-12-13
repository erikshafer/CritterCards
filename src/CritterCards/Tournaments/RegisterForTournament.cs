namespace CritterCards.Tournaments;

/// <summary>
/// Slice 14: the clerk registers a player for a tournament, by the player's phone and the name they give. The clerk
/// takes the cash fee, or rings up the buy-in, which records the same SealedSold as a counter sale, one for each item.
/// </summary>
public sealed record RegisterForTournament(
    Guid TournamentId,
    string Phone,
    string PlayerName);

/// <summary>
/// A player registered, on the tournament's stream. The player is a customer, kept by their customer id, as store
/// credit keeps one; their phone stays out of the event. The name they gave is kept so pairings and standings can name
/// them. The entry paid is the tournament's own.
/// </summary>
public sealed record PlayerRegistered(
    Guid TournamentId,
    Guid CustomerId,
    string PlayerName,
    Entry EntryPaid,
    DateTimeOffset RegisteredAt);
