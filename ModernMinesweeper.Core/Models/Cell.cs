namespace ModernMinesweeper.Models;

/// <summary>
/// Pure data model for a single board cell. Contains no UI concerns.
/// </summary>
public sealed class Cell
{
    public Cell(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public int Row { get; }

    public int Column { get; }

    /// <summary>True when this cell hides a mine.</summary>
    public bool IsMine { get; set; }

    /// <summary>True once the player has revealed this cell.</summary>
    public bool IsRevealed { get; set; }

    /// <summary>True while the player has placed a flag here.</summary>
    public bool IsFlagged { get; set; }

    /// <summary>The mine that was clicked to end the game (loss highlight).</summary>
    public bool IsExploded { get; set; }

    /// <summary>Number of mines in the eight surrounding cells (0-8).</summary>
    public int AdjacentMines { get; set; }
}
