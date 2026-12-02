using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public class PointsStringToGeometryConverter : IValueConverter
{
	internal static object YplbibwnuXl0X0Y6o4lv;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string text) || string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		try
		{
			if (text.Contains(",") || text.Contains(" "))
			{
				try
				{
					return Geometry.Parse(text);
				}
				catch
				{
				}
			}
			return Geometry.Parse("M " + text.Trim().Replace(" ", " L ") + " Z");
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

	internal static bool jyfA8Wwn1HjySZUWck2x()
	{
		return YplbibwnuXl0X0Y6o4lv == null;
	}
}
