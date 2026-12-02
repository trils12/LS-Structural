using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class EqualityConverter : IValueConverter, IMultiValueConverter
{
	private static object gHXI4rhyN1JuiHFD5Usx;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && parameter != null)
		{
			return string.Equals(value.ToString(), parameter.ToString(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = default;
		int num;
		if (value is bool)
		{
			flag = (bool)value;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) == 0 || parameter == null)
		{
			return Binding.DoNothing;
		}
		if (targetType.IsEnum)
		{
			try
			{
				return Enum.Parse(targetType, parameter.ToString(), ignoreCase: true);
			}
			catch
			{
				return parameter.ToString();
			}
		}
		return parameter.ToString();
	}

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null || values.Length < 2)
		{
			return false;
		}
		return object.Equals(values[0]?.ToString(), values[1]?.ToString());
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return Array.Empty<object>();
	}

	internal static bool YoKEgPhycTRYvfm1i7jc()
	{
		return gHXI4rhyN1JuiHFD5Usx == null;
	}
}
