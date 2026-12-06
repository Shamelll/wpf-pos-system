using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Assignment4Modified.Common;

// Non-null => Visible, null => Collapsed. ConverterParameter=Invert flips this.
// Used to switch between a hint ("Select a sale...") and the real content.
public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool visible = value != null;

        if (string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase))
            visible = !visible;

        return visible ? Visibility.Visible : Visibility.Collapsed;
    }

    // One-way only
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
