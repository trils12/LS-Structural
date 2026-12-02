using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class TrueToVisibleConverter : IValueConverter
{
	private static object tMJ8A6hOj3sDKPB6pqVD;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num;
		bool flag = default;
		if (!(value is bool))
		{
			num = 0;
		}
		else
		{
			flag = (bool)value;
			num = 1;
		}
		return (((uint)num & (flag ? 1u : 0u)) == 0) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value is Visibility visibility && visibility == Visibility.Visible;
	}

	internal static bool LT8bePhONSENcWdNGqR2()
	{
		return tMJ8A6hOj3sDKPB6pqVD == null;
	}
}
