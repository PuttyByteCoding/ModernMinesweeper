using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using ModernMinesweeper.Models;
using ModernMinesweeper.Services;

namespace ModernMinesweeper.ViewModels;

/// <summary>
/// Drives a single game session: owns the engine, the flat collection of cell
/// view-models bound to the board, the timer, and the win/loss feedback. Fully
/// UI-framework-neutral — the periodic timer is supplied via <see cref="IGameTimer"/>
/// and persistence via the injected <see cref="StatsService"/>.
/// </summary>
public sealed partial class GameViewModel : ObservableObject
{
    private readonly StatsService _stats;
    private readonly IGameTimer _timer;
    private readonly Stopwatch _stopwatch = new();

    private GameEngine _engine;
    private CellViewModel[,] _cellGrid;
    private bool _timerRunning;

    public GameViewModel(StatsService stats, IGameTimer timer, GameDifficulty? difficulty = null)
    {
        _stats = stats;
        _timer = timer;
        _timer.Tick += (_, _) => UpdateElapsed();
        Difficulty = difficulty ?? GameDifficulty.Beginner;

        _engine = null!;
        _cellGrid = null!;
        NewGame(Difficulty);
    }

    /// <summary>Raised after a new board is built so the view can re-layout columns.</summary>
    public event Action? BoardReset;

    public ObservableCollection<CellViewModel> Cells { get; } = new();

    public GameDifficulty Difficulty { get; private set; }

    public int Columns => Difficulty.Columns;

    public int Rows => Difficulty.Rows;

    [ObservableProperty]
    private string _difficultyName = GameDifficulty.Beginner.DisplayName;

    [ObservableProperty]
    private int _minesRemaining;

    /// <summary>String form of <see cref="MinesRemaining"/> for direct binding.</summary>
    public string MinesRemainingText => MinesRemaining.ToString();

    partial void OnMinesRemainingChanged(int value) => OnPropertyChanged(nameof(MinesRemainingText));

    [ObservableProperty]
    private string _elapsedText = "00:00";

    [ObservableProperty]
    private string _faceGlyph = "🙂";

    [ObservableProperty]
    private bool _showResult;

    [ObservableProperty]
    private string _resultEmoji = string.Empty;

    [ObservableProperty]
    private string _resultTitle = string.Empty;

    [ObservableProperty]
    private string _resultDetail = string.Empty;

    /// <summary>Builds a fresh board for the given difficulty and resets all UI state.</summary>
    public void NewGame(GameDifficulty difficulty)
    {
        StopTimer();
        _stopwatch.Reset();
        _timerRunning = false;

        Difficulty = difficulty;
        _engine = new GameEngine(difficulty);
        _cellGrid = new CellViewModel[difficulty.Rows, difficulty.Columns];

        Cells.Clear();
        for (int r = 0; r < difficulty.Rows; r++)
        {
            for (int c = 0; c < difficulty.Columns; c++)
            {
                var vm = new CellViewModel(_engine.Grid[r, c]);
                _cellGrid[r, c] = vm;
                Cells.Add(vm);
            }
        }

        DifficultyName = difficulty.DisplayName;
        MinesRemaining = _engine.MinesRemaining;
        ElapsedText = "00:00";
        FaceGlyph = "🙂";
        ShowResult = false;

        OnPropertyChanged(nameof(Columns));
        OnPropertyChanged(nameof(Rows));
        BoardReset?.Invoke();
    }

    /// <summary>Restarts the current difficulty.</summary>
    public void Restart() => NewGame(Difficulty);

    public void RevealCell(CellViewModel cell)
    {
        if (_engine.IsOver)
            return;

        EnsureTimerStarted();
        IReadOnlyList<Cell> changed = _engine.Reveal(cell.Row, cell.Column);
        ApplyChanges(changed);
    }

    public void FlagCell(CellViewModel cell)
    {
        if (_engine.IsOver)
            return;

        EnsureTimerStarted();
        IReadOnlyList<Cell> changed = _engine.ToggleFlag(cell.Row, cell.Column);
        if (changed.Count == 0)
            return;

        ApplyChanges(changed);
        MinesRemaining = _engine.MinesRemaining;
    }

    private void ApplyChanges(IReadOnlyList<Cell> changed)
    {
        foreach (Cell model in changed)
            _cellGrid[model.Row, model.Column].Refresh();

        if (_engine.IsOver)
        {
            MinesRemaining = _engine.MinesRemaining;
            EndGame();
        }
    }

    private void EndGame()
    {
        StopTimer();
        double seconds = _stopwatch.Elapsed.TotalSeconds;
        UpdateElapsed();

        bool won = _engine.Result == GameResult.Won;
        FaceGlyph = won ? "😎" : "😵";

        _stats.RecordGame(Difficulty, _engine.Result, seconds, _engine.RevealedCount);

        ResultEmoji = won ? "😎" : "💥";
        ResultTitle = won ? "You win!" : "Boom!";
        ResultDetail = won
            ? $"Cleared in {FormatTime(seconds)} · {_engine.RevealedCount} cells"
            : $"{_engine.RevealedCount} cells revealed in {FormatTime(seconds)}";
        ShowResult = true;
    }

    private void EnsureTimerStarted()
    {
        if (_timerRunning)
            return;

        _timerRunning = true;
        _stopwatch.Restart();
        _timer.Start();
    }

    private void StopTimer()
    {
        _timer.Stop();
        _stopwatch.Stop();
    }

    private void UpdateElapsed()
    {
        ElapsedText = FormatClock(_stopwatch.Elapsed);
    }

    private static string FormatClock(TimeSpan elapsed)
    {
        int totalSeconds = (int)Math.Min(elapsed.TotalSeconds, 59 * 60 + 59);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private static string FormatTime(double seconds) => $"{seconds:0.0}s";
}
