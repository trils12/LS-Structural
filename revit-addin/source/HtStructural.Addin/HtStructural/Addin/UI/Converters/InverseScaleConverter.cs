using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class InverseScaleConverter : IValueConverter
{
	internal static object UHtCpVhyXYTxirHNEOWS;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is double num) || !(num > 0.001))
		{
			return 1.0;
		}
		double num2 = 1.0 / num;
		if (double.IsNaN(num2) || double.IsInfinity(num2) || num2 <= 0.0)
		{
			return 1.0;
		}
		return num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is double num) || !(num > 0.001))
		{
			return 1.0;
		}
		return 1.0 / num;
	}

	internal static bool Dr5V60hy0vyZil3lO28n()
	{
		return UHtCpVhyXYTxirHNEOWS == null;
	}
}
