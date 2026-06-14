using System;
using System.Collections.Generic;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.Services;

/// <summary>
/// Pure, UI-independent Minesweeper rules engine. Operates on a grid of
/// <see cref="Cell"/> models and reports which cells changed after each action
/// so the view layer can update efficiently.
/// </summary>
public sealed class GameEngine
{
    private readonly Random _random;

    public GameEngine(GameDifficulty difficulty, Random? random = null)
    {
        Difficulty = difficulty;
        Rows = difficulty.Rows;
        Columns = difficulty.Columns;
        MineCount = difficulty.Mines;
        _random = random ?? new Random();

        Grid = new Cell[Rows, Columns];
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                Grid[r, c] = new Cell(r, c);
    }

    public GameDifficulty Difficulty { get; }

    public Cell[,] Grid { get; }

    public int Rows { get; }

    public int Columns { get; }

    public int MineCount { get; }

    public bool MinesPlaced { get; private set; }

    public int FlagsPlaced { get; private set; }

    public int RevealedCount { get; private set; }

    public GameResult Result { get; private set; } = GameResult.InProgress;

    public bool IsOver => Result != GameResult.InProgress;

    /// <summary>Mines remaining = total mines minus flags placed (may go negative).</summary>
    public int MinesRemaining => MineCount - FlagsPlaced;

    /// <summary>
    /// Reveals the cell at (row, column), running the first-click-safe mine
    /// placement and flood-fill as needed.
    /// </summary>
    /// <returns>The cells whose state changed as a result of this action.</returns>
    public IReadOnlyList<Cell> Reveal(int row, int column)
    {
        var changed = new List<Cell>();
        if (IsOver)
            return changed;

        Cell cell = Grid[row, column];
        if (cell.IsRevealed || cell.IsFlagged)
            return changed;

        if (!MinesPlaced)
            PlaceMines(safeRow: row, safeColumn: column);

        if (cell.IsMine)
        {
            // The mine is shown but not counted: RevealedCount tracks safe cells
            // the player cleared (used for win detection and the recorded stat).
            cell.IsRevealed = true;
            cell.IsExploded = true;
            changed.Add(cell);
            Result = GameResult.Lost;
            RevealAllMines(changed);
            return changed;
        }

        FloodReveal(cell, changed);

        if (RevealedCount == Difficulty.SafeCellCount)
        {
            Result = GameResult.Won;
            FlagRemainingMines(changed);
        }

        return changed;
    }

    /// <summary>
    /// Toggles a flag on the cell at (row, column).
    /// </summary>
    /// <returns>The single changed cell, or an empty list when the action is a no-op.</returns>
    public IReadOnlyList<Cell> ToggleFlag(int row, int column)
    {
        var changed = new List<Cell>();
        if (IsOver)
            return changed;

        Cell cell = Grid[row, column];
        if (cell.IsRevealed)
            return changed;

        cell.IsFlagged = !cell.IsFlagged;
        FlagsPlaced += cell.IsFlagged ? 1 : -1;
        changed.Add(cell);
        return changed;
    }

    /// <summary>
    /// Places mines uniformly at random, guaranteeing the first-clicked cell and
    /// (where the board is large enough) its eight neighbours are mine-free, so
    /// the first click always opens an area.
    /// </summary>
    private void PlaceMines(int safeRow, int safeColumn)
    {
        var forbidden = new HashSet<int>();
        void Forbid(int r, int c)
        {
            if (r >= 0 && r < Rows && c >= 0 && c < Columns)
                forbidden.Add(r * Columns + c);
        }

        Forbid(safeRow, safeColumn);

        // Only carve out the neighbourhood when there is still room for every mine.
        int availableWithNeighbourhood = Difficulty.CellCount - 9;
        if (availableWithNeighbourhood >= MineCount)
        {
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                    Forbid(safeRow + dr, safeColumn + dc);
        }

        // Build the candidate index list and shuffle the first MineCount slots.
        var candidates = new List<int>(Difficulty.CellCount);
        for (int i = 0; i < Difficulty.CellCount; i++)
            if (!forbidden.Contains(i))
                candidates.Add(i);

        for (int i = 0; i < MineCount; i++)
        {
            int j = _random.Next(i, candidates.Count);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);

            int index = candidates[i];
            Grid[index / Columns, index % Columns].IsMine = true;
        }

        CalculateAdjacency();
        MinesPlaced = true;
    }

    private void CalculateAdjacency()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                if (Grid[r, c].IsMine)
                    continue;

                int count = 0;
                foreach (Cell neighbour in Neighbours(r, c))
                    if (neighbour.IsMine)
                        count++;

                Grid[r, c].AdjacentMines = count;
            }
        }
    }

    /// <summary>
    /// Iterative flood fill: reveals the starting cell and, for every revealed
    /// cell with zero adjacent mines, its (unflagged) neighbours.
    /// </summary>
    private void FloodReveal(Cell start, List<Cell> changed)
    {
        var stack = new Stack<Cell>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            Cell cell = stack.Pop();
            if (cell.IsRevealed || cell.IsFlagged || cell.IsMine)
                continue;

            cell.IsRevealed = true;
            RevealedCount++;
            changed.Add(cell);

            if (cell.AdjacentMines == 0)
                foreach (Cell neighbour in Neighbours(cell.Row, cell.Column))
                    if (!neighbour.IsRevealed && !neighbour.IsFlagged && !neighbour.IsMine)
                        stack.Push(neighbour);
        }
    }

    private void RevealAllMines(List<Cell> changed)
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                Cell cell = Grid[r, c];
                if (cell.IsMine && !cell.IsRevealed)
                {
                    cell.IsRevealed = true;
                    cell.IsFlagged = false;
                    changed.Add(cell);
                }
            }
        }
    }

    private void FlagRemainingMines(List<Cell> changed)
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                Cell cell = Grid[r, c];
                if (cell.IsMine && !cell.IsFlagged)
                {
                    cell.IsFlagged = true;
                    FlagsPlaced++;
                    changed.Add(cell);
                }
            }
        }
    }

    private IEnumerable<Cell> Neighbours(int row, int column)
    {
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0)
                    continue;

                int r = row + dr;
                int c = column + dc;
                if (r >= 0 && r < Rows && c >= 0 && c < Columns)
                    yield return Grid[r, c];
            }
        }
    }
}
