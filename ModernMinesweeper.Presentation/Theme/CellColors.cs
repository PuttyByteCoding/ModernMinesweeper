namespace ModernMinesweeper.ViewModels;

/// <summary>
/// The clean, legible palette for the adjacent-mine numbers (1-8), expressed as
/// theme-independent hex strings so any UI can consume them: the web app drops
/// them straight into CSS <c>color</c>, while the desktop app converts them to a
/// brush. The colors are fixed (as is conventional for Minesweeper) and chosen
/// to read in both light and dark.
/// </summary>
public static class CellColors
{
    private static readonly string[] NumberHex =
    {
        "",         // 0 - unused
        "#3B82F6",  // 1 - blue
        "#22C55E",  // 2 - green
        "#EF4444",  // 3 - red
        "#A78BFA",  // 4 - violet
        "#F59E0B",  // 5 - amber
        "#06B6D4",  // 6 - cyan
        "#EC4899",  // 7 - pink
        "#94A3B8",  // 8 - slate
    };

    /// <summary>Hex color for the given adjacent-mine count, or "" when out of range.</summary>
    public static string NumberColor(int adjacentMines)
        => adjacentMines >= 1 && adjacentMines <= 8 ? NumberHex[adjacentMines] : "";
}
