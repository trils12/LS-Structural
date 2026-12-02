using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Utils;

public class InverseBoolToVisibilityConverter : IValueConverter
{
	internal static object ISqAkGwnWWqwJ8hER1Qv;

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
		return (((uint)num & (flag ? 1u : 0u)) != 0) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool vfnEM6wn8bsuHJ3hBdkj()
	{
		return ISqAkGwnWWqwJ8hER1Qv == null;
	}
}
