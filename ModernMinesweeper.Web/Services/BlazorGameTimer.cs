using ModernMinesweeper.ViewModels;
using Timer = System.Timers.Timer;

namespace ModernMinesweeper.Web.Services;

/// <summary>
/// Web <see cref="IGameTimer"/> backed by a <see cref="System.Timers.Timer"/>.
/// In Blazor WebAssembly (single-threaded) the elapsed callback runs on the UI
/// context; components re-render by handling the view model's PropertyChanged
/// and calling StateHasChanged.
/// </summary>
public sealed class BlazorGameTimer : IGameTimer, IDisposable
{
    private readonly Timer _timer = new(200) { AutoReset = true };

    public BlazorGameTimer()
    {
        _timer.Elapsed += (_, _) => Tick?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? Tick;

    public void Start() => _timer.Start();

    public void Stop() => _timer.Stop();

    public void Dispose() => _timer.Dispose();
}
