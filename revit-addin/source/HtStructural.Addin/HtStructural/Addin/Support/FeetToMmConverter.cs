using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Support;

[ValueConversion(typeof(double), typeof(string))]
public class FeetToMmConverter : IValueConverter
{
	internal static object Pkh0dAhEvoC5f63g0fGk;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double num)
		{
			return (num * 304.8).ToString("F0");
		}
		return "0";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string s) || !double.TryParse(s, out var result))
		{
			return 0.0;
		}
		return result / 304.8;
	}

	internal static bool JKNk19hEB0QlHmvB4tsX()
	{
		return Pkh0dAhEvoC5f63g0fGk == null;
	}
}
