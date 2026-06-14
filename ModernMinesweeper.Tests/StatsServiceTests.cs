using System;
using System.IO;
using ModernMinesweeper.Models;
using ModernMinesweeper.Services;
using Xunit;

namespace ModernMinesweeper.Tests;

public class StatsServiceTests : IDisposable
{
    private readonly string _path;

    public StatsServiceTests()
    {
        _path = Path.Combine(Path.GetTempPath(), $"ms_stats_test_{Guid.NewGuid():N}.json");
    }

    public void Dispose()
    {
        if (File.Exists(_path))
            File.Delete(_path);
    }

    [Fact]
    public void RecordGame_Win_UpdatesAggregatesAndHistory()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();

        stats.RecordGame(GameDifficulty.Beginner, GameResult.Won, 12.5, 71);

        DifficultyStats beginner = stats.GetStats("Beginner");
        Assert.Equal(1, beginner.GamesPlayed);
        Assert.Equal(1, beginner.GamesWon);
        Assert.Equal(1.0, beginner.WinRate);
        Assert.Equal(12.5, beginner.BestTimeSeconds);
        Assert.Equal(12.5, beginner.AverageWinTimeSeconds);

        GameRecord record = Assert.Single(stats.Data.RecentGames);
        Assert.Equal("Beginner", record.Difficulty);
        Assert.True(record.Won);
        Assert.Equal(71, record.CellsRevealed);
    }

    [Fact]
    public void BestTime_KeepsTheFastestWin()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();

        stats.RecordGame(GameDifficulty.Beginner, GameResult.Won, 30.0, 71);
        stats.RecordGame(GameDifficulty.Beginner, GameResult.Won, 18.0, 71);
        stats.RecordGame(GameDifficulty.Beginner, GameResult.Won, 25.0, 71);

        DifficultyStats beginner = stats.GetStats("Beginner");
        Assert.Equal(18.0, beginner.BestTimeSeconds);
        Assert.Equal((30.0 + 18.0 + 25.0) / 3.0, beginner.AverageWinTimeSeconds, 5);
    }

    [Fact]
    public void Loss_CountsAsPlayedButNotWon_AndDoesNotSetBestTime()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();

        stats.RecordGame(GameDifficulty.Expert, GameResult.Lost, 5.0, 3);

        DifficultyStats expert = stats.GetStats("Expert");
        Assert.Equal(1, expert.GamesPlayed);
        Assert.Equal(0, expert.GamesWon);
        Assert.Equal(1, expert.GamesLost);
        Assert.Equal(0, expert.BestTimeSeconds);
        Assert.Equal(0, expert.WinRate);
    }

    [Fact]
    public void Stats_PersistAcrossReload()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();
        stats.RecordGame(GameDifficulty.Intermediate, GameResult.Won, 40.0, 216);

        var reloaded = new StatsService(new FileStatsStore(_path));
        reloaded.Load();

        Assert.Equal(1, reloaded.GetStats("Intermediate").GamesPlayed);
        Assert.Equal(40.0, reloaded.GetStats("Intermediate").BestTimeSeconds);
        Assert.Single(reloaded.Data.RecentGames);
    }

    [Fact]
    public void CustomGames_AggregateUnderCustomBucket()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();

        GameDifficulty custom = GameDifficulty.CreateCustom(12, 12, 20);
        stats.RecordGame(custom, GameResult.Won, 22.0, 124);

        Assert.Equal(1, stats.GetStats("Custom").GamesPlayed);
    }

    [Fact]
    public void Reset_ClearsEverything()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();
        stats.RecordGame(GameDifficulty.Beginner, GameResult.Won, 10.0, 71);

        stats.Reset();

        Assert.Equal(0, stats.GetStats("Beginner").GamesPlayed);
        Assert.Empty(stats.Data.RecentGames);
    }

    [Fact]
    public void GetStats_ForUnplayedDifficulty_DoesNotCreateAStoredBucket()
    {
        var stats = new StatsService(new FileStatsStore(_path));
        stats.Load();

        // Reading stats for difficulties that have never been played (as the
        // Stats dialog does) must not pollute the persisted data with empty buckets.
        DifficultyStats beginner = stats.GetStats("Beginner");

        Assert.Equal(0, beginner.GamesPlayed);
        Assert.Empty(stats.Data.ByDifficulty);
    }

    [Fact]
    public void Load_ToleratesMissingAndCorruptFiles()
    {
        // Missing file.
        var fresh = new StatsService(new FileStatsStore(_path));
        fresh.Load();
        Assert.Empty(fresh.Data.RecentGames);

        // Corrupt file.
        File.WriteAllText(_path, "{ this is not valid json");
        var corrupt = new StatsService(new FileStatsStore(_path));
        corrupt.Load();
        Assert.NotNull(corrupt.Data);
        Assert.Empty(corrupt.Data.RecentGames);
    }
}

public class GameDifficultyTests
{
    [Fact]
    public void Presets_HaveTheExpectedShape()
    {
        Assert.Equal((9, 9, 10), (GameDifficulty.Beginner.Rows, GameDifficulty.Beginner.Columns, GameDifficulty.Beginner.Mines));
        Assert.Equal((16, 16, 40), (GameDifficulty.Intermediate.Rows, GameDifficulty.Intermediate.Columns, GameDifficulty.Intermediate.Mines));
        Assert.Equal((16, 30, 99), (GameDifficulty.Expert.Rows, GameDifficulty.Expert.Columns, GameDifficulty.Expert.Mines));
    }

    [Fact]
    public void SafeCellCount_ExcludesMines()
    {
        Assert.Equal(81 - 10, GameDifficulty.Beginner.SafeCellCount);
    }

    [Theory]
    [InlineData(4, 9, 10)]    // rows too small
    [InlineData(41, 9, 10)]   // rows too large
    [InlineData(9, 9, 81)]    // mines fill the whole board
    [InlineData(9, 9, 0)]     // too few mines
    public void CreateCustom_RejectsInvalidConfigurations(int rows, int cols, int mines)
    {
        Assert.Throws<ArgumentException>(() => GameDifficulty.CreateCustom(rows, cols, mines));
    }

    [Fact]
    public void CreateCustom_AcceptsValidConfiguration()
    {
        GameDifficulty d = GameDifficulty.CreateCustom(20, 30, 120);
        Assert.Equal(DifficultyLevel.Custom, d.Level);
        Assert.Equal(20, d.Rows);
        Assert.Equal(30, d.Columns);
        Assert.Equal(120, d.Mines);
        Assert.Equal("Custom", d.StatsKey);
    }
}
