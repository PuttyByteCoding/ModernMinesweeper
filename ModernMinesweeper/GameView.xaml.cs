using System;
using System.Numerics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ModernMinesweeper.Models;
using ModernMinesweeper.ViewModels;
using ModernMinesweeper.Views;

namespace ModernMinesweeper;

/// <summary>
/// The whole game UI, hosted as the content of <see cref="MainWindow"/>. It is a
/// UserControl (a FrameworkElement) rather than living directly on the Window so
/// that compiled OneWay x:Bind works — the generated bindings hook the root's
/// FrameworkElement.Loading event, which a Window does not provide.
/// </summary>
public sealed partial class GameView : UserControl
{
    public GameViewModel ViewModel { get; }

    public GameView()
    {
        this.InitializeComponent();

        ViewModel = new GameViewModel(App.Stats, new DispatcherGameTimer());
        ViewModel.BoardReset += OnBoardReset;
        OnBoardReset();
    }

    /// <summary>The draggable title-bar region, surfaced so the Window can call SetTitleBar.</summary>
    public FrameworkElement TitleBarElement => AppTitleBar;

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
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary && dialog.Result is { } difficulty)
            ViewModel.NewGame(difficulty);
    }

    private async void OnStats(object sender, RoutedEventArgs e)
    {
        var dialog = new StatsDialog(new StatsViewModel(App.Stats))
        {
            XamlRoot = this.XamlRoot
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
