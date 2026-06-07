using System;
using System.Numerics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ModernMinesweeper.Models;
using ModernMinesweeper.ViewModels;
using ModernMinesweeper.Views;

namespace ModernMinesweeper;

public sealed partial class MainWindow : Window
{
    public GameViewModel ViewModel { get; }

    public MainWindow()
    {
        this.InitializeComponent();

        ViewModel = new GameViewModel(App.Stats);
        ViewModel.BoardReset += OnBoardReset;

        // Extend content into the title bar for a modern, seamless look.
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        if (AppWindow is not null)
            AppWindow.Resize(new Windows.Graphics.SizeInt32(760, 820));

        OnBoardReset();
    }

    /// <summary>Re-configures the grid layout to match the current board's columns.</summary>
    private void OnBoardReset()
    {
        BoardLayout.MaximumRowsOrColumns = ViewModel.Columns;
    }

    // ===================== Cell interaction =====================

    private void OnCellClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: CellViewModel cell })
            ViewModel.RevealCell(cell);
    }

    private void OnCellRightTapped(object sender, RightTappedRoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: CellViewModel cell })
            ViewModel.FlagCell(cell);

        e.Handled = true;
    }

    private void OnCellPointerEntered(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Button button)
            button.Scale = new Vector3(1.08f, 1.08f, 1f);
    }

    private void OnCellPointerExited(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Button button)
            button.Scale = Vector3.One;
    }

    // ===================== Commands =====================

    private void OnReset(object sender, RoutedEventArgs e) => ViewModel.Restart();

    private void OnDismissResult(object sender, RoutedEventArgs e) => ViewModel.ShowResult = false;

    private void OnBeginner(object sender, RoutedEventArgs e) => ViewModel.NewGame(GameDifficulty.Beginner);

    private void OnIntermediate(object sender, RoutedEventArgs e) => ViewModel.NewGame(GameDifficulty.Intermediate);

    private void OnExpert(object sender, RoutedEventArgs e) => ViewModel.NewGame(GameDifficulty.Expert);

    private async void OnCustom(object sender, RoutedEventArgs e)
    {
        var dialog = new CustomDifficultyDialog(ViewModel.Difficulty)
        {
            XamlRoot = RootGrid.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary && dialog.Result is { } difficulty)
            ViewModel.NewGame(difficulty);
    }

    private async void OnStats(object sender, RoutedEventArgs e)
    {
        var dialog = new StatsDialog(new StatsViewModel(App.Stats))
        {
            XamlRoot = RootGrid.XamlRoot
        };

        await dialog.ShowAsync();
    }

    private void OnToggleTheme(object sender, RoutedEventArgs e)
    {
        RootGrid.RequestedTheme = RootGrid.ActualTheme == ElementTheme.Dark
            ? ElementTheme.Light
            : ElementTheme.Dark;
    }
}
