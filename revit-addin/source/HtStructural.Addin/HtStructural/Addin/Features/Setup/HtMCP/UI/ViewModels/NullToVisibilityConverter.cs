using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI.ViewModels;

public class NullToVisibilityConverter : IValueConverter
{
	private static object j91dPbwOd95YdIsYF9WW;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = parameter as string == "Inverse";
		if (value != null && (!(value is string value2) || !string.IsNullOrEmpty(value2)))
		{
			return flag ? Visibility.Collapsed : Visibility.Visible;
		}
		return (!flag) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool Fs9XWjwOp6UF96wxEbV7()
	{
		return j91dPbwOd95YdIsYF9WW == null;
	}
}
