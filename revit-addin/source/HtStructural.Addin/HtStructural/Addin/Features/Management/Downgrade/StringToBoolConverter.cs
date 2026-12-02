using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Management.Downgrade;

public class StringToBoolConverter : IValueConverter
{
	private static object TPedEtwI0aE55mrMGR4W;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		return value.ToString().Equals(parameter.ToString(), StringComparison.OrdinalIgnoreCase);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || !(bool)value)
		{
			return Binding.DoNothing;
		}
		return parameter.ToString();
	}

	internal static bool NA1yLwwI2s3LY9kSmn8e()
	{
		return TPedEtwI0aE55mrMGR4W == null;
	}
}
