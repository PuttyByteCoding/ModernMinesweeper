using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.Services;

/// <summary>
/// Abstracts where statistics are persisted. The desktop app uses a JSON file
/// (<see cref="FileStatsStore"/>); the web app uses browser localStorage; tests
/// use <see cref="InMemoryStatsStore"/>. This keeps <see cref="StatsService"/>'s
/// aggregation logic identical across every front end.
/// </summary>
public interface IStatsStore
{
    /// <summary>Loads persisted stats, returning an empty set when none exist.</summary>
    StatsData Load();

    /// <summary>Persists the given stats.</summary>
    void Save(StatsData data);
}

/// <summary>
/// Shared JSON (de)serialization for <see cref="StatsData"/>, used by every
/// <see cref="IStatsStore"/> implementation so the on-disk / in-browser format
/// stays consistent.
/// </summary>
public static class StatsSerializer
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Serialize(StatsData data) => JsonSerializer.Serialize(data, Options);

    /// <summary>Deserializes stats, tolerating null/empty/corrupt input.</summary>
    public static StatsData Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return Normalize(new StatsData());

        try
        {
            return Normalize(JsonSerializer.Deserialize<StatsData>(json, Options) ?? new StatsData());
        }
        catch (JsonException)
        {
            return Normalize(new StatsData());
        }
    }

    private static StatsData Normalize(StatsData data)
    {
        data.ByDifficulty ??= new Dictionary<string, DifficultyStats>();
        data.RecentGames ??= new List<GameRecord>();
        return data;
    }
}

/// <summary>Non-persistent store; useful for tests and as a safe fallback.</summary>
public sealed class InMemoryStatsStore : IStatsStore
{
    private string? _json;

    public StatsData Load() => StatsSerializer.Deserialize(_json);

    public void Save(StatsData data) => _json = StatsSerializer.Serialize(data);
}
