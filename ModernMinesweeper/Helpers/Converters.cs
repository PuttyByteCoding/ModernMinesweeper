using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace ModernMinesweeper.Helpers;

/// <summary>Bool → Visibility. Pass "Invert" as parameter to reverse the mapping.</summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        bool flag = value is bool b && b;
        if (parameter is string s && s.Equals("Invert", StringComparison.OrdinalIgnoreCase))
            flag = !flag;

        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => value is Visibility v && v == Visibility.Visible;
}

/// <summary>
/// Maps a "Won"/"Lost" result string to a green/red accent brush for the
/// recent-games list.
/// </summary>
public sealed class ResultToBrushConverter : IValueConverter
{
    private static readonly SolidColorBrush WonBrush =
        new(Color.FromArgb(0xFF, 0x22, 0xC5, 0x5E));

    private static readonly SolidColorBrush LostBrush =
        new(Color.FromArgb(0xFF, 0xEF, 0x44, 0x44));

    public object Convert(object value, Type targetType, object parameter, string language)
    {
        bool won = value is bool b && b;
        return won ? WonBrush : LostBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}
