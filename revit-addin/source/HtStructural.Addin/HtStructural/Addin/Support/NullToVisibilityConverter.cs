using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Support;

[ValueConversion(typeof(object), typeof(Visibility))]
public class NullToVisibilityConverter : IValueConverter
{
	internal static object YFAOoUhEJoOaS8i5oIDi;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value != null) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool Qr4mXVhEDZ6YwMDxHm5H()
	{
		return YFAOoUhEJoOaS8i5oIDi == null;
	}
}
