using System;
using System.Collections.Generic;
using ModernMinesweeper.Models;
using ModernMinesweeper.Services;
using Xunit;

namespace ModernMinesweeper.Tests;

public class GameEngineTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(42)]
    [InlineData(99)]
    [InlineData(123)]
    public void FirstClick_IsAlwaysSafe_AcrossManySeeds(int baseSeed)
    {
        // Sweep a block of seeds per case so we cover a wide range cheaply.
        for (int seed = baseSeed; seed < baseSeed + 40; seed++)
        {
            var engine = new GameEngine(GameDifficulty.Beginner, new Random(seed));
            IReadOnlyList<Cell> changed = engine.Reveal(4, 4);

            Assert.False(engine.Grid[4, 4].IsMine);
            Assert.NotEqual(GameResult.Lost, engine.Result);
            Assert.NotEmpty(changed);
        }
    }

    [Fact]
    public void FirstClick_ClearsClickedCellNeighbourhood_WhenRoomAllows()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(7));
        engine.Reveal(4, 4);

        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
                Assert.False(engine.Grid[4 + dr, 4 + dc].IsMine);
    }

    [Theory]
    [InlineData(9, 9, 10)]
    [InlineData(16, 16, 40)]
    [InlineData(16, 30, 99)]
    public void MinePlacement_HonoursTheRequestedCount(int rows, int cols, int mines)
    {
        var difficulty = GameDifficulty.CreateCustom(rows, cols, mines);
        var engine = new GameEngine(difficulty, new Random(3));
        engine.Reveal(0, 0);

        int placed = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (engine.Grid[r, c].IsMine)
                    placed++;

        Assert.Equal(mines, placed);
    }

    [Fact]
    public void AdjacencyCounts_MatchSurroundingMines()
    {
        var engine = new GameEngine(GameDifficulty.Intermediate, new Random(13));
        engine.Reveal(8, 8);

        for (int r = 0; r < engine.Rows; r++)
        {
            for (int c = 0; c < engine.Columns; c++)
            {
                if (engine.Grid[r, c].IsMine)
                    continue;

                int expected = 0;
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0)
                            continue;
                        int nr = r + dr, nc = c + dc;
                        if (nr >= 0 && nr < engine.Rows && nc >= 0 && nc < engine.Columns && engine.Grid[nr, nc].IsMine)
                            expected++;
                    }
                }

                Assert.Equal(expected, engine.Grid[r, c].AdjacentMines);
            }
        }
    }

    [Fact]
    public void Flagging_TogglesAndAdjustsMinesRemaining()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(2));
        engine.Reveal(4, 4);
        int before = engine.MinesRemaining;

        engine.ToggleFlag(0, 0);
        Assert.True(engine.Grid[0, 0].IsFlagged);
        Assert.Equal(before - 1, engine.MinesRemaining);

        engine.ToggleFlag(0, 0);
        Assert.False(engine.Grid[0, 0].IsFlagged);
        Assert.Equal(before, engine.MinesRemaining);
    }

    [Fact]
    public void RevealingAFlaggedCell_IsANoOp()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(3));
        engine.Reveal(4, 4);

        (int fr, int fc) = FindFirstHidden(engine);
        engine.ToggleFlag(fr, fc);
        IReadOnlyList<Cell> changed = engine.Reveal(fr, fc);

        Assert.Empty(changed);
        Assert.False(engine.Grid[fr, fc].IsRevealed);
    }

    [Fact]
    public void HittingAMine_LosesAndRevealsEveryMine()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(7));
        engine.Reveal(4, 4);

        (int mr, int mc) = FindFirstMine(engine);
        engine.Reveal(mr, mc);

        Assert.Equal(GameResult.Lost, engine.Result);
        Assert.True(engine.Grid[mr, mc].IsExploded);

        for (int r = 0; r < engine.Rows; r++)
            for (int c = 0; c < engine.Columns; c++)
                if (engine.Grid[r, c].IsMine)
                    Assert.True(engine.Grid[r, c].IsRevealed);
    }

    [Fact]
    public void HittingAMine_DoesNotCountTheMineAsARevealedCell()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(7));
        engine.Reveal(4, 4);
        int safeRevealed = engine.RevealedCount;

        (int mr, int mc) = FindFirstMine(engine);
        engine.Reveal(mr, mc);

        // RevealedCount tracks safe cells cleared; the exploded mine must not inflate it.
        Assert.Equal(safeRevealed, engine.RevealedCount);
    }

    [Fact]
    public void RevealingEverySafeCell_WinsAndAutoFlagsMines()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(11));
        engine.Reveal(4, 4);

        for (int r = 0; r < engine.Rows; r++)
            for (int c = 0; c < engine.Columns; c++)
                if (!engine.Grid[r, c].IsMine && !engine.Grid[r, c].IsRevealed)
                    engine.Reveal(r, c);

        Assert.Equal(GameResult.Won, engine.Result);
        Assert.Equal(GameDifficulty.Beginner.SafeCellCount, engine.RevealedCount);
        Assert.Equal(0, engine.MinesRemaining);

        int flags = 0;
        for (int r = 0; r < engine.Rows; r++)
            for (int c = 0; c < engine.Columns; c++)
                if (engine.Grid[r, c].IsFlagged)
                    flags++;
        Assert.Equal(GameDifficulty.Beginner.Mines, flags);
    }

    [Fact]
    public void RevealingAZeroCell_FloodsAConnectedRegion()
    {
        var engine = new GameEngine(GameDifficulty.Expert, new Random(5));
        IReadOnlyList<Cell> changed = engine.Reveal(8, 15);

        Assert.True(changed.Count > 1);
        Assert.All(changed, cell => Assert.False(cell.IsMine));
    }

    [Fact]
    public void ActionsAfterGameOver_AreIgnored()
    {
        var engine = new GameEngine(GameDifficulty.Beginner, new Random(7));
        engine.Reveal(4, 4);
        (int mr, int mc) = FindFirstMine(engine);
        engine.Reveal(mr, mc);

        Assert.True(engine.IsOver);
        (int fr, int fc) = FindFirstHidden(engine);
        Assert.Empty(engine.Reveal(fr, fc));
        Assert.Empty(engine.ToggleFlag(fr, fc));
    }

    private static (int, int) FindFirstMine(GameEngine engine)
    {
        for (int r = 0; r < engine.Rows; r++)
            for (int c = 0; c < engine.Columns; c++)
                if (engine.Grid[r, c].IsMine)
                    return (r, c);
        throw new InvalidOperationException("No mine found.");
    }

    private static (int, int) FindFirstHidden(GameEngine engine)
    {
        for (int r = 0; r < engine.Rows; r++)
            for (int c = 0; c < engine.Columns; c++)
                if (!engine.Grid[r, c].IsRevealed)
                    return (r, c);
        throw new InvalidOperationException("No hidden cell found.");
    }
}
