using ModernMinesweeper.Models;

namespace ModernMinesweeper.Services;

/// <summary>
/// Owns the in-memory <see cref="StatsData"/> and the aggregation logic
/// (per-difficulty rollups + recent-games log). Persistence is delegated to an
/// <see cref="IStatsStore"/>, so the exact same logic runs behind the desktop
/// (file) and web (localStorage) front ends.
/// </summary>
public sealed class StatsService
{
    private const int MaxRecentGames = 50;

    private readonly IStatsStore _store;

    public StatsService(IStatsStore store)
    {
        _store = store;
    }

    public StatsData Data { get; private set; } = new();

    public void Load() => Data = _store.Load();

    public void Save() => _store.Save(Data);

    /// <summary>
    /// Returns the aggregates for a difficulty bucket. This is a read-only lookup:
    /// missing buckets yield a fresh, empty <see cref="DifficultyStats"/> that is
    /// NOT stored, so display paths (e.g. the Stats dialog) never pollute the
    /// persisted data with empty buckets.
    /// </summary>
    public DifficultyStats GetStats(string key)
        => Data.ByDifficulty.TryGetValue(key, out DifficultyStats? stats)
            ? stats
            : new DifficultyStats();

    /// <summary>Like <see cref="GetStats"/> but creates and stores the bucket when missing.</summary>
    private DifficultyStats GetOrCreateStats(string key)
    {
        if (!Data.ByDifficulty.TryGetValue(key, out DifficultyStats? stats))
        {
            stats = new DifficultyStats();
            Data.ByDifficulty[key] = stats;
        }

        return stats;
    }

    /// <summary>
    /// Records the outcome of a finished game: updates the per-difficulty
    /// aggregates, appends to the recent-games log, and persists.
    /// </summary>
    public void RecordGame(GameDifficulty difficulty, GameResult result, double timeSeconds, int cellsRevealed)
    {
        if (result == GameResult.InProgress)
            return;

        bool won = result == GameResult.Won;
        DifficultyStats stats = GetOrCreateStats(difficulty.StatsKey);

        stats.GamesPlayed++;
        stats.TotalTimeSeconds += timeSeconds;
        if (won)
        {
            stats.GamesWon++;
            stats.TotalWinTimeSeconds += timeSeconds;
            if (stats.BestTimeSeconds <= 0 || timeSeconds < stats.BestTimeSeconds)
                stats.BestTimeSeconds = timeSeconds;
        }

        Data.RecentGames.Insert(0, new GameRecord
        {
            Difficulty = difficulty.DisplayName,
            Result = won ? "Won" : "Lost",
            TimeSeconds = timeSeconds,
            CellsRevealed = cellsRevealed,
            PlayedAt = System.DateTimeOffset.Now
        });

        if (Data.RecentGames.Count > MaxRecentGames)
            Data.RecentGames.RemoveRange(MaxRecentGames, Data.RecentGames.Count - MaxRecentGames);

        Save();
    }

    public void Reset()
    {
        Data = new StatsData();
        Save();
    }
}
