using System;
using System.Collections.ObjectModel;
using ModernMinesweeper.Models;
using ModernMinesweeper.Services;

namespace ModernMinesweeper.ViewModels;

/// <summary>Presentation row for one difficulty's aggregated statistics.</summary>
public sealed class DifficultyStatRow
{
    public required string Difficulty { get; init; }
    public required string Played { get; init; }
    public required string Won { get; init; }
    public required string WinRate { get; init; }
    public required string BestTime { get; init; }
    public required string AverageTime { get; init; }
}

/// <summary>Presentation row for one entry in the recent-games history log.</summary>
public sealed class RecentGameRow
{
    public required string Difficulty { get; init; }
    public required string Result { get; init; }
    public required string Time { get; init; }
    public required string Cells { get; init; }
    public required string PlayedAt { get; init; }
    public required bool Won { get; init; }
}

/// <summary>
/// Builds the display rows shown in the Stats dialog from the persisted data.
/// </summary>
public sealed class StatsViewModel
{
    private readonly StatsService _stats;

    public StatsViewModel(StatsService stats)
    {
        _stats = stats;
        Refresh();
    }

    public ObservableCollection<DifficultyStatRow> Difficulties { get; } = new();

    public ObservableCollection<RecentGameRow> RecentGames { get; } = new();

    public bool HasRecentGames => RecentGames.Count > 0;

    public void Refresh()
    {
        Difficulties.Clear();
        foreach (string key in new[] { "Beginner", "Intermediate", "Expert", "Custom" })
        {
            DifficultyStats s = _stats.GetStats(key);
            Difficulties.Add(new DifficultyStatRow
            {
                Difficulty = key,
                Played = s.GamesPlayed.ToString(),
                Won = s.GamesWon.ToString(),
                WinRate = s.GamesPlayed == 0 ? "—" : $"{s.WinRate * 100:0}%",
                BestTime = s.BestTimeSeconds > 0 ? FormatTime(s.BestTimeSeconds) : "—",
                AverageTime = s.GamesWon > 0 ? FormatTime(s.AverageWinTimeSeconds) : "—",
            });
        }

        RecentGames.Clear();
        foreach (GameRecord r in _stats.Data.RecentGames)
        {
            RecentGames.Add(new RecentGameRow
            {
                Difficulty = r.Difficulty,
                Result = r.Result,
                Time = FormatTime(r.TimeSeconds),
                Cells = r.CellsRevealed.ToString(),
                PlayedAt = FormatDate(r.PlayedAt),
                Won = r.Won,
            });
        }
    }

    public void ResetStats()
    {
        _stats.Reset();
        Refresh();
    }

    private static string FormatTime(double seconds) => $"{seconds:0.0}s";

    private static string FormatDate(DateTimeOffset when)
    {
        DateTimeOffset now = DateTimeOffset.Now;
        TimeSpan ago = now - when;
        if (ago.TotalMinutes < 1) return "just now";
        if (ago.TotalHours < 1) return $"{(int)ago.TotalMinutes}m ago";
        if (ago.TotalDays < 1) return $"{(int)ago.TotalHours}h ago";
        if (ago.TotalDays < 7) return $"{(int)ago.TotalDays}d ago";
        return when.LocalDateTime.ToString("MMM d");
    }
}
