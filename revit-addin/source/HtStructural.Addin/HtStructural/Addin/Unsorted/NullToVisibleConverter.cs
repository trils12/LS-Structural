using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class NullToVisibleConverter : IValueConverter
{
	private static object DrhBLNhOTsJxptKJSJ3t;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value != null) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool zhatoUhO3gJP2EEWq0Nv()
	{
		return DrhBLNhOTsJxptKJSJ3t == null;
	}
}
