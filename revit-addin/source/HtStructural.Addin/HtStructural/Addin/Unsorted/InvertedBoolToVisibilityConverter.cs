using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

[ValueConversion(typeof(bool), typeof(Visibility))]
public class InvertedBoolToVisibilityConverter : IValueConverter
{
	internal static object z9fNBcwF1YUdm8h2036K;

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

	internal static bool PjhAMAwF7NWaXbqcAVdh()
	{
		return z9fNBcwF1YUdm8h2036K == null;
	}
}
