using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class NullToVisibilityConverter : IValueConverter
{
	private static object vwhoqMhyxScGaoYu7x2a;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return Visibility.Collapsed;
		}
		if (value is string value2 && string.IsNullOrWhiteSpace(value2))
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool TYhrujhymoCMRFntShux()
	{
		return vwhoqMhyxScGaoYu7x2a == null;
	}
}
