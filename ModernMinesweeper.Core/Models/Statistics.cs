using System;
using System.Collections.Generic;

namespace ModernMinesweeper.Models;

/// <summary>
/// A single completed game, kept in the recent-games history log.
/// </summary>
public sealed class GameRecord
{
    public string Difficulty { get; set; } = string.Empty;

    /// <summary>"Won" or "Lost".</summary>
    public string Result { get; set; } = string.Empty;

    /// <summary>Total elapsed time for the game, in seconds.</summary>
    public double TimeSeconds { get; set; }

    /// <summary>
    /// Number of cells the player revealed before the game ended
    /// (i.e. the number of "moves" made before hitting a mine or winning).
    /// </summary>
    public int CellsRevealed { get; set; }

    public DateTimeOffset PlayedAt { get; set; }

    public bool Won => string.Equals(Result, "Won", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Aggregated statistics for a single difficulty bucket.
/// </summary>
public sealed class DifficultyStats
{
    public int GamesPlayed { get; set; }

    public int GamesWon { get; set; }

    /// <summary>Fastest winning time in seconds (0 when no wins yet).</summary>
    public double BestTimeSeconds { get; set; }

    /// <summary>Sum of all winning times, used to derive the average.</summary>
    public double TotalWinTimeSeconds { get; set; }

    /// <summary>Sum of every game's elapsed time (won and lost), i.e. total play time.</summary>
    public double TotalTimeSeconds { get; set; }

    public int GamesLost => GamesPlayed - GamesWon;

    public double WinRate => GamesPlayed == 0 ? 0 : (double)GamesWon / GamesPlayed;

    public double AverageWinTimeSeconds => GamesWon == 0 ? 0 : TotalWinTimeSeconds / GamesWon;
}

/// <summary>
/// Root object serialized to disk as JSON.
/// </summary>
public sealed class StatsData
{
    /// <summary>Aggregated stats keyed by <see cref="GameDifficulty.StatsKey"/>.</summary>
    public Dictionary<string, DifficultyStats> ByDifficulty { get; set; } = new();

    /// <summary>Most-recent-first history log of completed games.</summary>
    public List<GameRecord> RecentGames { get; set; } = new();
}
