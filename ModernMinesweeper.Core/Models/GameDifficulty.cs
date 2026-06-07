namespace ModernMinesweeper.Models;

public enum DifficultyLevel
{
    Beginner,
    Intermediate,
    Expert,
    Custom
}

/// <summary>
/// Immutable description of a board configuration.
/// </summary>
public sealed record GameDifficulty(DifficultyLevel Level, int Rows, int Columns, int Mines)
{
    public static readonly GameDifficulty Beginner =
        new(DifficultyLevel.Beginner, 9, 9, 10);

    public static readonly GameDifficulty Intermediate =
        new(DifficultyLevel.Intermediate, 16, 16, 40);

    public static readonly GameDifficulty Expert =
        new(DifficultyLevel.Expert, 16, 30, 99);

    /// <summary>Total number of cells on the board.</summary>
    public int CellCount => Rows * Columns;

    /// <summary>Number of non-mine cells the player must reveal to win.</summary>
    public int SafeCellCount => CellCount - Mines;

    public string DisplayName => Level switch
    {
        DifficultyLevel.Beginner => "Beginner",
        DifficultyLevel.Intermediate => "Intermediate",
        DifficultyLevel.Expert => "Expert",
        _ => "Custom"
    };

    /// <summary>"9 × 9 · 10 mines" style description.</summary>
    public string Description => $"{Rows} × {Columns} · {Mines} mines";

    /// <summary>
    /// Stable key used to bucket statistics. Custom games are aggregated
    /// together under a single "Custom" bucket.
    /// </summary>
    public string StatsKey => Level == DifficultyLevel.Custom ? "Custom" : DisplayName;

    public static GameDifficulty FromLevel(DifficultyLevel level) => level switch
    {
        DifficultyLevel.Beginner => Beginner,
        DifficultyLevel.Intermediate => Intermediate,
        DifficultyLevel.Expert => Expert,
        _ => Beginner
    };

    /// <summary>
    /// Creates and validates a custom board. Throws <see cref="System.ArgumentException"/>
    /// when the parameters are outside the supported range.
    /// </summary>
    public static GameDifficulty CreateCustom(int rows, int columns, int mines)
    {
        if (rows is < MinDimension or > MaxDimension)
            throw new System.ArgumentException($"Rows must be between {MinDimension} and {MaxDimension}.");
        if (columns is < MinDimension or > MaxDimension)
            throw new System.ArgumentException($"Columns must be between {MinDimension} and {MaxDimension}.");

        // Leave at least one safe cell so the game is winnable.
        int maxMines = rows * columns - 1;
        if (mines < MinMines || mines > maxMines)
            throw new System.ArgumentException($"Mines must be between {MinMines} and {maxMines}.");

        return new GameDifficulty(DifficultyLevel.Custom, rows, columns, mines);
    }

    public const int MinDimension = 5;
    public const int MaxDimension = 40;
    public const int MinMines = 1;
}
