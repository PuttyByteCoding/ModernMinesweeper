using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Media;
using ModernMinesweeper.Helpers;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.ViewModels;

/// <summary>
/// Wraps a single <see cref="Cell"/> and exposes the bindable, presentation-ready
/// properties the tile template needs. State changes flow through <see cref="Refresh"/>,
/// which re-evaluates every computed property at once.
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

    /// <summary>Opacity of the unrevealed "cover" tile (1 hidden, 0 revealed).</summary>
    public double CoverOpacity => _cell.IsRevealed ? 0d : 1d;

    /// <summary>Opacity of the flag glyph shown on top of an unrevealed cover.</summary>
    public double FlagOpacity => !_cell.IsRevealed && _cell.IsFlagged ? 1d : 0d;

    /// <summary>Opacity of the bomb glyph (only on revealed mines).</summary>
    public double MineOpacity => _cell.IsRevealed && _cell.IsMine ? 1d : 0d;

    /// <summary>Opacity of the adjacent-mine number.</summary>
    public double NumberOpacity =>
        _cell.IsRevealed && !_cell.IsMine && _cell.AdjacentMines > 0 ? 1d : 0d;

    /// <summary>Opacity of the red "exploded" highlight under the clicked mine.</summary>
    public double ExplodedOpacity => _cell.IsExploded ? 1d : 0d;

    public string NumberText => _cell.AdjacentMines > 0 ? _cell.AdjacentMines.ToString() : string.Empty;

    public Brush NumberBrush => CellPalette.NumberBrush(_cell.AdjacentMines);

    /// <summary>Re-evaluates every bound property after the underlying cell mutates.</summary>
    public void Refresh() => OnPropertyChanged(string.Empty);
}
