using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class StringEqualsParameterConverter : IValueConverter
{
	private static object TuTwcShy3hZXAbTdXofE;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		return string.Equals(value.ToString(), parameter.ToString(), StringComparison.OrdinalIgnoreCase);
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
		if (((uint)num & (flag ? 1u : 0u)) != 0 && parameter != null)
		{
			if (!targetType.IsEnum)
			{
				return parameter.ToString();
			}
			try
			{
				return Enum.Parse(targetType, parameter.ToString(), ignoreCase: true);
			}
			catch
			{
				return parameter.ToString();
			}
		}
		return Binding.DoNothing;
	}

	internal static bool rpWpu3hyZSDsYlm7ptPx()
	{
		return TuTwcShy3hZXAbTdXofE == null;
	}
}
