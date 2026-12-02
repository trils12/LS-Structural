using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

public class StringToBoolConverter : IValueConverter
{
	private static object ySHiJSQeOs8Fhx8drF8S;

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
		if (value != null && (bool)value)
		{
			return parameter.ToString();
		}
		return Binding.DoNothing;
	}

	internal static bool gvDmu1QeqpwP2hZKVl2W()
	{
		return ySHiJSQeOs8Fhx8drF8S == null;
	}
}
