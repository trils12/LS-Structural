using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class InverseBoolToVisibilityConverter : IValueConverter
{
	internal static object Wl893hhyCZcw0NPDXWAH;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			return ((bool)value) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Visibility visibility))
		{
			return true;
		}
		return visibility != Visibility.Visible;
	}

	internal static bool L8OyrahyimY6h5j9pC5d()
	{
		return Wl893hhyCZcw0NPDXWAH == null;
	}
}
