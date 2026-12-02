using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class InverseBoolConverter : IValueConverter
{
	private static object rSvF0AhylSl4IYnR0y9l;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			return !(bool)value;
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			return !(bool)value;
		}
		return value;
	}

	internal static bool qnJmidhyMKcVI0pTYIZA()
	{
		return rSvF0AhylSl4IYnR0y9l == null;
	}
}
