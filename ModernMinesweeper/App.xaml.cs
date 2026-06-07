using Microsoft.UI.Xaml;
using ModernMinesweeper.Services;

namespace ModernMinesweeper;

public partial class App : Application
{
    /// <summary>Process-wide statistics service, loaded once at startup.</summary>
    public static StatsService Stats { get; } = new();

    public static Window? MainWindow { get; private set; }

    public App()
    {
        this.InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Stats.Load();
        MainWindow = new MainWindow();
        MainWindow.Activate();
    }
}
