using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class BoolToVisibilityConverter : IValueConverter
{
	internal static object awk4QShyH7dbK2TeO9xy;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			return Visibility.Collapsed;
		}
		return (!(bool)value) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Visibility visibility)
		{
			return visibility == Visibility.Visible;
		}
		return false;
	}

	internal static bool NK7TU8hyUEstS4EFieSX()
	{
		return awk4QShyH7dbK2TeO9xy == null;
	}
}
