using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ModernMinesweeper.ViewModels;

namespace ModernMinesweeper.Views;

public sealed partial class StatsDialog : ContentDialog
{
    public StatsViewModel ViewModel { get; }

    public StatsDialog(StatsViewModel viewModel)
    {
        ViewModel = viewModel;
        this.InitializeComponent();
    }

    private void OnResetConfirmed(object sender, RoutedEventArgs e)
    {
        ResetFlyout.Hide();
        ViewModel.ResetStats();
    }
}
