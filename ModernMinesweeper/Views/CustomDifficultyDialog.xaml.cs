using System;
using Microsoft.UI.Xaml.Controls;
using ModernMinesweeper.Models;

namespace ModernMinesweeper.Views;

public sealed partial class CustomDifficultyDialog : ContentDialog
{
    public CustomDifficultyDialog(GameDifficulty current)
    {
        this.InitializeComponent();

        RowsBox.Value = current.Rows;
        ColumnsBox.Value = current.Columns;
        MinesBox.Value = current.Mines;
    }

    /// <summary>The validated custom difficulty, available after a "Start" result.</summary>
    public GameDifficulty? Result { get; private set; }

    private void OnPrimaryClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        int rows = ToInt(RowsBox.Value, 9);
        int columns = ToInt(ColumnsBox.Value, 9);
        int mines = ToInt(MinesBox.Value, 10);

        try
        {
            Result = GameDifficulty.CreateCustom(rows, columns, mines);
        }
        catch (ArgumentException ex)
        {
            // Keep the dialog open and explain what went wrong.
            args.Cancel = true;
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    private static int ToInt(double value, int fallback)
        => double.IsNaN(value) ? fallback : (int)Math.Round(value);
}
