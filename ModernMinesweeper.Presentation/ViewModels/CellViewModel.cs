using CommunityToolkit.Mvvm.ComponentModel;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.ViewModels;

/// <summary>
/// Wraps a single <see cref="Cell"/> and exposes bindable, UI-neutral state.
/// State changes flow through <see cref="Refresh"/>, which re-evaluates every
/// computed property at once. Colors are hex strings so both the desktop and web
/// front ends can consume them.
/// </summary>
public sealed partial class CellViewModel : ObservableObject
{
    private readonly Cell _cell;

    public CellViewModel(Cell cell)
    {
        _cell = cell;
    }

    public int Row => _cell.Row;

    public int Column => _cell.Column;

    public bool IsRevealed => _cell.IsRevealed;

    public bool IsFlagged => _cell.IsFlagged;

    public bool IsMine => _cell.IsMine;

    public bool IsExploded => _cell.IsExploded;

    public int AdjacentMines => _cell.AdjacentMines;

    /// <summary>True when a revealed, non-mine cell has a number to show.</summary>
    public bool HasNumber => _cell.IsRevealed && !_cell.IsMine && _cell.AdjacentMines > 0;

    /// <summary>Opacity of the unrevealed "cover" tile (1 hidden, 0 revealed).</summary>
    public double CoverOpacity => _cell.IsRevealed ? 0d : 1d;

    /// <summary>Opacity of the flag glyph shown on top of an unrevealed cover.</summary>
    public double FlagOpacity => !_cell.IsRevealed && _cell.IsFlagged ? 1d : 0d;

    /// <summary>Opacity of the bomb glyph (only on revealed mines).</summary>
    public double MineOpacity => _cell.IsRevealed && _cell.IsMine ? 1d : 0d;

    /// <summary>Opacity of the adjacent-mine number.</summary>
    public double NumberOpacity => HasNumber ? 1d : 0d;

    /// <summary>Opacity of the red "exploded" highlight under the clicked mine.</summary>
    public double ExplodedOpacity => _cell.IsExploded ? 1d : 0d;

    public string NumberText => _cell.AdjacentMines > 0 ? _cell.AdjacentMines.ToString() : string.Empty;

    /// <summary>Hex color for the adjacent-mine number (e.g. "#3B82F6").</summary>
    public string NumberColorHex => CellColors.NumberColor(_cell.AdjacentMines);

    /// <summary>Re-evaluates every bound property after the underlying cell mutates.</summary>
    public void Refresh() => OnPropertyChanged(string.Empty);
}
