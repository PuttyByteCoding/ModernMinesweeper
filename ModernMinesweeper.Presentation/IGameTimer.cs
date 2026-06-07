using System;

namespace ModernMinesweeper.ViewModels;

/// <summary>
/// A platform-neutral periodic timer used to drive the elapsed-time display.
/// Each front end supplies its own implementation: the desktop app wraps a
/// <c>DispatcherTimer</c>; the web app wraps a <c>System.Timers.Timer</c>.
/// Implementations should raise <see cref="Tick"/> on the UI thread.
/// </summary>
public interface IGameTimer
{
    event EventHandler? Tick;

    void Start();

    void Stop();
}
