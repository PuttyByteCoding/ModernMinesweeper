using System;
using Microsoft.UI.Xaml;
using ModernMinesweeper.ViewModels;

namespace ModernMinesweeper;

/// <summary>
/// Desktop <see cref="IGameTimer"/> backed by a <see cref="DispatcherTimer"/>,
/// which raises <see cref="Tick"/> on the UI thread. Must be constructed on the
/// UI thread.
/// </summary>
public sealed class DispatcherGameTimer : IGameTimer
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(200) };

    public DispatcherGameTimer()
    {
        _timer.Tick += (_, _) => Tick?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? Tick;

    public void Start() => _timer.Start();

    public void Stop() => _timer.Stop();
}
