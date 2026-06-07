using Microsoft.UI.Xaml;

namespace ModernMinesweeper;

/// <summary>
/// Thin host window: applies the Mica backdrop (in XAML), extends content into
/// the title bar, and hosts the <see cref="GameView"/> UserControl which holds
/// all of the game UI and bindings.
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(GameViewRoot.TitleBarElement);

        if (AppWindow is not null)
            AppWindow.Resize(new Windows.Graphics.SizeInt32(760, 820));
    }
}
