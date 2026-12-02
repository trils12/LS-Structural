using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class BoolToDatKdConverter : IValueConverter
{
	private static object DEKV0P6ROheVy5jV4Yyr;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			return "";
		}
		if (!(bool)value)
		{
			return "KD";
		}
		return "Dat";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool GVokZr6RqSFYvmDvyQNE()
	{
		return DEKV0P6ROheVy5jV4Yyr == null;
	}
}
