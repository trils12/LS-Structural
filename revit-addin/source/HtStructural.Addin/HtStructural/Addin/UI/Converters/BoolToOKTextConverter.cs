using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class BoolToOKTextConverter : IValueConverter
{
	internal static object HQRJByhyRdoW0FWsLN1t;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if (!(bool)value)
			{
				return "NOT";
			}
			return "OK";
		}
		return "N/A";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool jdmuiohyJD0fCiBiYupM()
	{
		return HQRJByhyRdoW0FWsLN1t == null;
	}
}
