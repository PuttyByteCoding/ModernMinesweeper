using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.Services;

/// <summary>
/// Loads and persists game statistics as JSON under
/// %LocalAppData%\ModernMinesweeper\stats.json.
/// </summary>
public sealed class StatsService
{
    private const int MaxRecentGames = 50;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;

    /// <param name="filePath">
    /// Optional override for the stats file location. When null (the default,
    /// used by the app) stats are stored at
    /// %LocalAppData%\ModernMinesweeper\stats.json. Tests pass an explicit path
    /// to stay isolated from the real save file.
    /// </param>
    public StatsService(string? filePath = null)
    {
        if (filePath is not null)
        {
            _filePath = filePath;
        }
        else
        {
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ModernMinesweeper");
            Directory.CreateDirectory(directory);
            _filePath = Path.Combine(directory, "stats.json");
        }
    }

    public StatsData Data { get; private set; } = new();

    public string FilePath => _filePath;

    /// <summary>Loads stats from disk, tolerating a missing or corrupt file.</summary>
    public void Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                StatsData? loaded = JsonSerializer.Deserialize<StatsData>(json, SerializerOptions);
                Data = loaded ?? new StatsData();
            }
        }
        catch (Exception)
        {
            // Corrupt or unreadable stats should never block the game from starting.
            Data = new StatsData();
        }

        Data.ByDifficulty ??= new Dictionary<string, DifficultyStats>();
        Data.RecentGames ??= new List<GameRecord>();
    }

    public void Save()
    {
        try
        {
            string json = JsonSerializer.Serialize(Data, SerializerOptions);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception)
        {
            // Best-effort persistence; swallow IO failures so play is uninterrupted.
        }
    }

    public DifficultyStats GetStats(string key)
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
    /// aggregates, appends to the recent-games log, and persists to disk.
    /// </summary>
    public void RecordGame(GameDifficulty difficulty, GameResult result, double timeSeconds, int cellsRevealed)
    {
        if (result == GameResult.InProgress)
            return;

        bool won = result == GameResult.Won;
        DifficultyStats stats = GetStats(difficulty.StatsKey);

        stats.GamesPlayed++;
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
            PlayedAt = DateTimeOffset.Now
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
