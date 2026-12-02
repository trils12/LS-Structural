using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

using Geometry = System.Windows.Media.Geometry;

public class StringToGeometryConverter : IValueConverter
{
	private static object DSbRPUwucwBIm5dIqVv5;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string text) || string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		try
		{
			return Geometry.Parse(text);
		}
		catch
		{
			return null;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool uiMu59wuTUrp8NBHv6B6()
	{
		return DSbRPUwucwBIm5dIqVv5 == null;
	}
}
