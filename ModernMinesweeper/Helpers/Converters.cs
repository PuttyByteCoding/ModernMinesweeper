using System;
using Microsoft.UI;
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

/// <summary>
/// Converts a "#RRGGBB" hex string (as produced by the shared
/// <c>CellColors</c> palette) into a <see cref="SolidColorBrush"/>. Empty or
/// invalid input yields a transparent brush.
/// </summary>
public sealed class HexToBrushConverter : IValueConverter
{
    private static readonly SolidColorBrush Transparent = new(Colors.Transparent);

    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is string hex && hex.Length == 7 && hex[0] == '#'
            && byte.TryParse(hex.AsSpan(1, 2), System.Globalization.NumberStyles.HexNumber, null, out byte r)
            && byte.TryParse(hex.AsSpan(3, 2), System.Globalization.NumberStyles.HexNumber, null, out byte g)
            && byte.TryParse(hex.AsSpan(5, 2), System.Globalization.NumberStyles.HexNumber, null, out byte b))
        {
            return new SolidColorBrush(Color.FromArgb(0xFF, r, g, b));
        }

        return Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}
