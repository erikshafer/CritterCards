using System.Collections.Immutable;
using JasperFx.Events;

namespace CritterCards.Tournaments;

/// <summary>Where a tournament is in its life, as its commands decide on it.</summary>
public enum TournamentStage
{
    /// <summary>No TournamentScheduled has opened its stream.</summary>
    NotScheduled,

    /// <summary>Scheduled, and open for registration until its start.</summary>
    Open,

    /// <summary>Registration closed at the start, with at least the minimum to fire registered: its rounds are played.</summary>
    RegistrationClosed,

    /// <summary>Called off at the start, short of its minimum to fire.</summary>
    DidNotFire,

    /// <summary>Finished, with its prizes paid.</summary>
    Finished
}

/// <summary>
/// A tournament as its commands decide on it, and as its standings are read: what TournamentScheduled set, the
/// customer ids of the players registered, in the order they registered, and the names they gave, the cash fees they
/// paid, its stage, its rounds as paired with each result reported, and the players who dropped. Marten folds a
/// tournament's stream with Evolve, event by event, starting from a tournament not yet scheduled.
/// </summary>
public sealed record Tournament(
    Guid Id,
    string Game,
    string Name,
    DateTimeOffset StartsAt,
    int Seats,
    int MinimumToFire,
    Entry Entry,
    IReadOnlyList<Guid> Players,
    decimal CashFeesPaid,
    TournamentStage Stage)
{
    /// <summary>A tournament not yet scheduled, which Marten starts folding from.</summary>
    public Tournament() : this(Guid.Empty, "", "", default, 0, 0, Entry.CashFee(0m), [], 0m, TournamentStage.NotScheduled)
    {
    }

    /// <summary>The name each player gave, by their customer id.</summary>
    public ImmutableDictionary<Guid, string> Names { get; init; } = ImmutableDictionary<Guid, string>.Empty;

    /// <summary>The rounds paired so far, round 1 first.</summary>
    public ImmutableList<PairedRound> Rounds { get; init; } = [];

    /// <summary>The customer ids of the players who dropped.</summary>
    public ImmutableHashSet<Guid> Dropped { get; init; } = [];

    /// <summary>The seats no player has taken yet.</summary>
    public int SeatsLeft => Seats - Players.Count;

    /// <summary>
    /// The rounds the tournament plays, enough to leave one player unbeaten: 2 for up to 4 players, 3 for up to 8,
    /// 4 for up to 16, and one more each time the players double.
    /// </summary>
    public int RoundsToPlay
    {
        get
        {
            var rounds = 2;
            while (1 << rounds < Players.Count)
                rounds++;
            return rounds;
        }
    }

    /// <summary>The round paired last, or none before round 1.</summary>
    public PairedRound? LastRound => Rounds.IsEmpty ? null : Rounds[^1];

    /// <summary>The players who have not dropped, in the order they registered.</summary>
    public IReadOnlyList<Guid> StillIn => [.. Players.Where(player => !Dropped.Contains(player))];

    /// <summary>The tournament after one more of its events.</summary>
    public Tournament Evolve(IEvent e) => e.Data switch
    {
        TournamentScheduled scheduled => this with
        {
            Id = scheduled.TournamentId,
            Game = scheduled.Game,
            Name = scheduled.Name,
            StartsAt = scheduled.StartsAt,
            Seats = scheduled.Seats,
            MinimumToFire = scheduled.MinimumToFire,
            Entry = scheduled.Entry,
            Stage = TournamentStage.Open,
        },
        PlayerRegistered registered => this with
        {
            Players = [.. Players, registered.CustomerId],
            Names = Names.SetItem(registered.CustomerId, registered.PlayerName),
            CashFeesPaid = CashFeesPaid + (registered.EntryPaid.Fee ?? 0m),
        },
        RegistrationClosed => this with { Stage = TournamentStage.RegistrationClosed },
        TournamentDidNotFire => this with { Stage = TournamentStage.DidNotFire },
        RoundPaired paired => this with
        {
            Rounds = Rounds.Add(new PairedRound(paired.Round, paired.Tables, paired.Bye, ImmutableDictionary<int, MatchResult>.Empty)),
        },
        MatchReported reported => WithResult(reported.Round, reported.Table,
            new MatchResult(reported.FirstPlayerGames, reported.SecondPlayerGames)),
        MatchCorrected corrected => WithResult(corrected.Round, corrected.Table,
            new MatchResult(corrected.FirstPlayerGames, corrected.SecondPlayerGames)),
        PlayerDropped dropped => this with { Dropped = Dropped.Add(dropped.CustomerId) },
        TournamentFinished => this with { Stage = TournamentStage.Finished },
        _ => this,
    };

    /// <summary>The tournament with a table's result, reported or corrected, standing in its round.</summary>
    private Tournament WithResult(int round, int table, MatchResult result) =>
        Rounds.FirstOrDefault(paired => paired.Number == round) is { } paired
            ? this with { Rounds = Rounds.Replace(paired, paired with { Results = paired.Results.SetItem(table, result) }) }
            : this;
}

/// <summary>A round as paired, with the result of each of its tables reported so far, by table number.</summary>
public sealed record PairedRound(
    int Number,
    IReadOnlyList<Table> Tables,
    Guid? Bye,
    ImmutableDictionary<int, MatchResult> Results)
{
    /// <summary>Whether every table of the round has a result.</summary>
    public bool AllReported => Tables.All(table => Results.ContainsKey(table.Number));
}

/// <summary>A match's result from its slip: the games each player won, the table's first player first.</summary>
public sealed record MatchResult(int FirstPlayerGames, int SecondPlayerGames);
