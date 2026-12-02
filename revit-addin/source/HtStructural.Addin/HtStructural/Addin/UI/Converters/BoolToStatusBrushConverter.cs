using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using HtStructural.Addin.UI.Controls;

namespace HtStructural.Addin.UI.Converters;

public class BoolToStatusBrushConverter : IValueConverter
{
	private static object b5yUuJhybfc1qlReFJjm;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if ((bool)value)
			{
				return UiThemeManager.Kk5MBJhYXl<SolidColorBrush>("SuccessBrush") ?? Brushes.Green;
			}
			return UiThemeManager.Kk5MBJhYXl<SolidColorBrush>("ErrorBrush") ?? Brushes.Red;
		}
		return Brushes.Gray;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool LORXuBhyvPrGXQqc3Nen()
	{
		return b5yUuJhybfc1qlReFJjm == null;
	}
}
