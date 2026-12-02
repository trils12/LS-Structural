using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

[ValueConversion(typeof(bool), typeof(Visibility))]
public class TrueToCollapsedConverter : IValueConverter
{
	private static object iR5ZV3wkQ1gb2PimhWeX;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			return Visibility.Visible;
		}
		return ((bool)value) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool qQfU1twk6s0IEZPS7RUi()
	{
		return iR5ZV3wkQ1gb2PimhWeX == null;
	}
}
