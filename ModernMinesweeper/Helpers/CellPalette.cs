using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace ModernMinesweeper.Helpers;

/// <summary>
/// A clean, legible color palette for the adjacent-mine numbers (1-8).
/// The colors are fixed (theme-independent), as is conventional for
/// Minesweeper, but are chosen with enough contrast to read in light or dark.
/// </summary>
public static class CellPalette
{
    private static readonly SolidColorBrush[] NumberBrushes =
    {
        new(Colors.Transparent),                    // 0 - unused
        new(Color.FromArgb(0xFF, 0x3B, 0x82, 0xF6)), // 1 - blue
        new(Color.FromArgb(0xFF, 0x22, 0xC5, 0x5E)), // 2 - green
        new(Color.FromArgb(0xFF, 0xEF, 0x44, 0x44)), // 3 - red
        new(Color.FromArgb(0xFF, 0xA7, 0x8B, 0xFA)), // 4 - violet
        new(Color.FromArgb(0xFF, 0xF5, 0x9E, 0x0B)), // 5 - amber
        new(Color.FromArgb(0xFF, 0x06, 0xB6, 0xD4)), // 6 - cyan
        new(Color.FromArgb(0xFF, 0xEC, 0x48, 0x99)), // 7 - pink
        new(Color.FromArgb(0xFF, 0x94, 0xA3, 0xB8)), // 8 - slate
    };

    public static SolidColorBrush NumberBrush(int adjacentMines)
    {
        if (adjacentMines < 1 || adjacentMines > 8)
            return NumberBrushes[0];

        return NumberBrushes[adjacentMines];
    }
}
