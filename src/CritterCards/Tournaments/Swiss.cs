namespace CritterCards.Tournaments;

/// <summary>
/// How the shop scores a Swiss tournament: the match points for a win and a draw, and the floor on each opponent's
/// match-win share. Used by nothing yet.
/// </summary>
public static class Swiss
{
    /// <summary>The match points for a match won, a bye included.</summary>
    public const int PointsForAWin = 3;

    /// <summary>The match points for a match drawn.</summary>
    public const int PointsForADraw = 1;

    /// <summary>The least an opponent's match-win share counts for in a player's tiebreaker: 33%.</summary>
    public const decimal OpponentsMatchWinFloor = 0.33m;
}
