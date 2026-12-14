namespace CritterCards.Tournaments;

/// <summary>
/// How the shop runs a Swiss tournament: the match points for a win and a draw, the floor on each opponent's match-win
/// share, how players are ranked, and how a round is paired. Pairing a round and reading the standings both rank by
/// it, so the standings a clerk reads are the ones the next round is paired by.
/// </summary>
public static class Swiss
{
    /// <summary>The match points for a match won, a bye included.</summary>
    public const int PointsForAWin = 3;

    /// <summary>The match points for a match drawn.</summary>
    public const int PointsForADraw = 1;

    /// <summary>The least an opponent's match-win share counts for in a player's tiebreaker: 33%.</summary>
    public const decimal OpponentsMatchWinFloor = 0.33m;

    /// <summary>Whether a match slip's score is one a best-of-three match ends on: 2-0, 2-1 or 1-0 either way, 1-1 or 0-0.</summary>
    public static bool IsBestOfThree(int firstPlayerGames, int secondPlayerGames) =>
        firstPlayerGames is >= 0 and <= 2 && secondPlayerGames is >= 0 and <= 2
        && !(firstPlayerGames == 2 && secondPlayerGames == 2);

    /// <summary>
    /// Every player registered, dropped or not, ranked: by match points, then opponents' match-win share, then
    /// game-win share, then opponents' game-win share, then earlier registration. Only the matches reported count, and
    /// a bye counts as a match won 2-0 with no opponent. Each share is rounded to four places, as the standings show
    /// it, before players are ranked by it.
    /// </summary>
    public static IReadOnlyList<SwissRecord> Rank(Tournament tournament)
    {
        var played = tournament.Players.ToDictionary(player => player, _ => new Played());
        foreach (var round in tournament.Rounds)
        {
            if (round.Bye is { } bye)
                played[bye].Add(gamesWon: 2, gamesLost: 0, opponent: null);

            foreach (var table in round.Tables)
            {
                if (!round.Results.TryGetValue(table.Number, out var result))
                    continue;

                played[table.FirstPlayer].Add(result.FirstPlayerGames, result.SecondPlayerGames, table.SecondPlayer);
                played[table.SecondPlayer].Add(result.SecondPlayerGames, result.FirstPlayerGames, table.FirstPlayer);
            }
        }

        return
        [
            .. tournament.Players
                .Select((player, registered) =>
                {
                    var record = played[player];
                    var opponents = record.Opponents.Select(opponent => played[opponent]).ToList();
                    return new SwissRecord(
                        player,
                        record.MatchPoints,
                        record.Wins,
                        record.Losses,
                        record.Draws,
                        Share(opponents.Count == 0 ? 0m
                            : opponents.Average(opponent => Math.Max(opponent.MatchWin, OpponentsMatchWinFloor))),
                        Share(record.GameWin),
                        Share(opponents.Count == 0 ? 0m : opponents.Average(opponent => opponent.GameWin)),
                        registered,
                        tournament.Dropped.Contains(player));
                })
                .OrderByDescending(record => record.MatchPoints)
                .ThenByDescending(record => record.OpponentsMatchWin)
                .ThenByDescending(record => record.GameWin)
                .ThenByDescending(record => record.OpponentsGameWin)
                .ThenBy(record => record.Registered),
        ];
    }

    /// <summary>
    /// Pairs the tournament's next round from the players still in, table 1 first, each table's first player the
    /// higher placed. Round 1 places them as the draw seats them; a later round places them as they rank. With an odd
    /// count, the bye goes to the lowest-placed player who has not had one, and the rest are paired down from the top,
    /// each with the highest-placed player they have not met. When no pairing avoids a rematch, as in a two-player
    /// tournament's second round, the players are paired down from the top as if none had met.
    /// </summary>
    public static (IReadOnlyList<Table> Tables, Guid? Bye) Pair(Tournament tournament, Draw draw)
    {
        var stillIn = tournament.StillIn;
        var placed = tournament.Rounds.IsEmpty
            ? draw.Seat(stillIn)
            : [.. Rank(tournament).Select(record => record.CustomerId).Where(stillIn.Contains)];

        var met = tournament.Rounds
            .SelectMany(round => round.Tables)
            .SelectMany(table => new[] { (table.FirstPlayer, table.SecondPlayer), (table.SecondPlayer, table.FirstPlayer) })
            .ToHashSet();
        var hadABye = tournament.Rounds.Select(round => round.Bye).OfType<Guid>().ToHashSet();

        IReadOnlyList<Guid?> byes = placed.Count % 2 == 0
            ? [null]
            : [.. placed.Reverse().Where(player => !hadABye.Contains(player)).Cast<Guid?>().DefaultIfEmpty(placed[^1])];

        foreach (var bye in byes)
        {
            if (PairDown([.. placed.Where(player => player != bye)], met) is { } pairs)
                return (Number(pairs), bye);
        }

        var lastResort = byes[0];
        return (Number(PairDown([.. placed.Where(player => player != lastResort)], new HashSet<(Guid, Guid)>())!), lastResort);
    }

    /// <summary>The players paired from the top, each with the highest-placed player they have not met, or none if no such pairing exists.</summary>
    private static List<(Guid, Guid)>? PairDown(IReadOnlyList<Guid> placed, IReadOnlySet<(Guid, Guid)> met)
    {
        if (placed.Count == 0)
            return [];

        var first = placed[0];
        for (var next = 1; next < placed.Count; next++)
        {
            if (met.Contains((first, placed[next])))
                continue;

            var rest = placed.Where((_, at) => at != 0 && at != next).ToList();
            if (PairDown(rest, met) is { } pairs)
                return [(first, placed[next]), .. pairs];
        }

        return null;
    }

    private static IReadOnlyList<Table> Number(List<(Guid First, Guid Second)> pairs) =>
        [.. pairs.Select((pair, at) => new Table(at + 1, pair.First, pair.Second))];

    private static decimal Share(decimal share) => Math.Round(share, 4, MidpointRounding.AwayFromZero);

    /// <summary>One player's matches so far.</summary>
    private sealed class Played
    {
        public int Wins { get; private set; }
        public int Losses { get; private set; }
        public int Draws { get; private set; }
        public List<Guid> Opponents { get; } = [];
        private int gamesWon;
        private int gamesPlayed;

        public int MatchPoints => Wins * PointsForAWin + Draws * PointsForADraw;

        public decimal MatchWin =>
            Wins + Losses + Draws == 0 ? 0m : MatchPoints / (decimal)(PointsForAWin * (Wins + Losses + Draws));

        public decimal GameWin => gamesPlayed == 0 ? 0m : gamesWon / (decimal)gamesPlayed;

        public void Add(int gamesWon, int gamesLost, Guid? opponent)
        {
            if (gamesWon > gamesLost)
                Wins++;
            else if (gamesWon < gamesLost)
                Losses++;
            else
                Draws++;

            this.gamesWon += gamesWon;
            gamesPlayed += gamesWon + gamesLost;
            if (opponent is { } met)
                Opponents.Add(met);
        }
    }
}

/// <summary>
/// One player's record as Swiss ranks it: match points, their record, the three tiebreakers, each a share from 0 to 1
/// rounded to four places, the place they registered in, from 0, and whether they dropped.
/// </summary>
public sealed record SwissRecord(
    Guid CustomerId,
    int MatchPoints,
    int Wins,
    int Losses,
    int Draws,
    decimal OpponentsMatchWin,
    decimal GameWin,
    decimal OpponentsGameWin,
    int Registered,
    bool Dropped);

/// <summary>
/// How round 1 seats a tournament's players before they are paired down, table by table: at random. The shop's host
/// provides one; the specs' host provides its own, so a spec can say what round 1's tables are.
/// </summary>
public class Draw
{
    /// <summary>The players in the order round 1 seats them.</summary>
    public virtual IReadOnlyList<Guid> Seat(IReadOnlyList<Guid> players)
    {
        var seated = players.ToArray();
        Random.Shared.Shuffle(seated);
        return seated;
    }
}
