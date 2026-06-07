using System;
using System.Collections.Generic;
using System.Linq;
using ModernMinesweeper.Models;
using ModernMinesweeper.Services;
using ModernMinesweeper.ViewModels;
using Xunit;

namespace ModernMinesweeper.Tests;

/// <summary>Controllable <see cref="IGameTimer"/> for tests.</summary>
internal sealed class FakeGameTimer : IGameTimer
{
    public int StartCount { get; private set; }
    public int StopCount { get; private set; }
    public bool Running { get; private set; }

    public event EventHandler? Tick;

    public void Start() { StartCount++; Running = true; }
    public void Stop() { StopCount++; Running = false; }
    public void RaiseTick() => Tick?.Invoke(this, EventArgs.Empty);
}

public class GameViewModelTests
{
    private static (GameViewModel vm, FakeGameTimer timer, StatsService stats) NewSut(GameDifficulty? d = null)
    {
        var timer = new FakeGameTimer();
        var stats = new StatsService(new InMemoryStatsStore());
        stats.Load();
        var vm = new GameViewModel(stats, timer, d ?? GameDifficulty.Beginner);
        return (vm, timer, stats);
    }

    [Fact]
    public void NewGame_InitializesBoardAndState()
    {
        var (vm, _, _) = NewSut(GameDifficulty.Intermediate);

        Assert.Equal(GameDifficulty.Intermediate.CellCount, vm.Cells.Count);
        Assert.Equal(GameDifficulty.Intermediate.Columns, vm.Columns);
        Assert.Equal("40", vm.MinesRemainingText);
        Assert.Equal("🙂", vm.FaceGlyph);
        Assert.False(vm.ShowResult);
        Assert.Equal("00:00", vm.ElapsedText);
    }

    [Fact]
    public void FirstReveal_StartsTheTimer()
    {
        var (vm, timer, _) = NewSut();
        Assert.Equal(0, timer.StartCount);

        vm.RevealCell(vm.Cells[0]);

        Assert.Equal(1, timer.StartCount);
        Assert.True(timer.Running);
    }

    [Fact]
    public void Flagging_UpdatesMinesRemainingText()
    {
        var (vm, _, _) = NewSut();
        Assert.Equal("10", vm.MinesRemainingText);

        // Flag a corner cell (flagging happens before any reveal is fine).
        vm.FlagCell(vm.Cells[0]);

        Assert.Equal("9", vm.MinesRemainingText);
    }

    [Fact]
    public void RevealingEverySafeCell_WinsAndRecordsStats()
    {
        var (vm, timer, stats) = NewSut();

        // First click is always safe and places the mines.
        vm.RevealCell(vm.Cells[0]);

        // Reveal every remaining non-mine cell (CellViewModel exposes IsMine).
        foreach (CellViewModel cell in vm.Cells.ToList())
            if (!cell.IsMine && !cell.IsRevealed)
                vm.RevealCell(cell);

        Assert.True(vm.ShowResult);
        Assert.Equal("You win!", vm.ResultTitle);
        Assert.Equal("😎", vm.FaceGlyph);
        Assert.Equal("0", vm.MinesRemainingText);
        Assert.True(timer.StopCount >= 1);

        DifficultyStats beginner = stats.GetStats("Beginner");
        Assert.Equal(1, beginner.GamesPlayed);
        Assert.Equal(1, beginner.GamesWon);
    }

    [Fact]
    public void HittingAMine_LosesAndRecordsStats()
    {
        var (vm, _, stats) = NewSut();

        // First click places mines; the clicked cell is guaranteed safe.
        vm.RevealCell(vm.Cells[0]);

        CellViewModel mine = vm.Cells.First(c => c.IsMine);
        vm.RevealCell(mine);

        Assert.True(vm.ShowResult);
        Assert.Equal("Boom!", vm.ResultTitle);
        Assert.Equal("😵", vm.FaceGlyph);

        DifficultyStats beginner = stats.GetStats("Beginner");
        Assert.Equal(1, beginner.GamesPlayed);
        Assert.Equal(0, beginner.GamesWon);
    }

    [Fact]
    public void ActionsAfterGameOver_AreIgnored()
    {
        var (vm, _, _) = NewSut();
        vm.RevealCell(vm.Cells[0]);
        vm.RevealCell(vm.Cells.First(c => c.IsMine)); // lose

        string minesBefore = vm.MinesRemainingText;
        vm.FlagCell(vm.Cells.First(c => !c.IsRevealed));
        Assert.Equal(minesBefore, vm.MinesRemainingText);
    }

    [Fact]
    public void Restart_ResetsToAFreshBoard()
    {
        var (vm, _, _) = NewSut();
        vm.RevealCell(vm.Cells[0]);
        vm.RevealCell(vm.Cells.First(c => c.IsMine)); // lose
        Assert.True(vm.ShowResult);

        vm.Restart();

        Assert.False(vm.ShowResult);
        Assert.Equal("🙂", vm.FaceGlyph);
        Assert.Equal("10", vm.MinesRemainingText);
        Assert.All(vm.Cells, c => Assert.False(c.IsRevealed));
    }

    [Fact]
    public void TimerTick_RefreshesElapsedText()
    {
        var (vm, timer, _) = NewSut();
        vm.RevealCell(vm.Cells[0]);

        // Should not throw and keeps a valid mm:ss format.
        timer.RaiseTick();
        Assert.Matches(@"^\d\d:\d\d$", vm.ElapsedText);
    }
}
