using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Windows;

public class InverseScaleConverter : IValueConverter
{
	internal static object jeIuUFh1YdoSji72lyRI;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is double num) || num == 0.0)
		{
			return 2.0;
		}
		double num2 = 2.0;
		if (parameter is string s && double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			num2 = result;
		}
		return num2 / Math.Abs(num);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool PDU5a8h1dttONdBwehvF()
	{
		return jeIuUFh1YdoSji72lyRI == null;
	}
}
