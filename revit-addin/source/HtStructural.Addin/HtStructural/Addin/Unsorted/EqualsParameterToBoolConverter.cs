using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Unsorted;

public class EqualsParameterToBoolConverter : IValueConverter
{
	private static object qu04R0wnaLO3FcqTf2Xw;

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
		if (((uint)num & (flag ? 1u : 0u)) == 0 || parameter == null || !targetType.IsEnum)
		{
			return Binding.DoNothing;
		}
		return Enum.Parse(targetType, parameter.ToString());
	}

	internal static bool e17dEJwnKEC0ICe3e2RA()
	{
		return qu04R0wnaLO3FcqTf2Xw == null;
	}
}
