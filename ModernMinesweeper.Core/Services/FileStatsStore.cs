using System;
using System.IO;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.Services;

/// <summary>
/// Persists statistics as JSON on disk. By default this is
/// %LocalAppData%\ModernMinesweeper\stats.json (used by the desktop app); tests
/// pass an explicit path to stay isolated from the real save file.
/// </summary>
public sealed class FileStatsStore : IStatsStore
{
    private readonly string _filePath;

    public FileStatsStore(string? filePath = null)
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

    public string FilePath => _filePath;

    public StatsData Load()
    {
        try
        {
            return File.Exists(_filePath)
                ? StatsSerializer.Deserialize(File.ReadAllText(_filePath))
                : StatsSerializer.Deserialize(null);
        }
        catch (IOException)
        {
            return StatsSerializer.Deserialize(null);
        }
        catch (UnauthorizedAccessException)
        {
            return StatsSerializer.Deserialize(null);
        }
    }

    public void Save(StatsData data)
    {
        try
        {
            File.WriteAllText(_filePath, StatsSerializer.Serialize(data));
        }
        catch (IOException)
        {
            // Best-effort persistence; never interrupt play on an IO failure.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
