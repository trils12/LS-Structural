using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Support;

[ValueConversion(typeof(object), typeof(string))]
public class DimensionDirectionConverter : IValueConverter
{
	internal static object whAay6hEhtULUZtAFrpm;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			string text = value.ToString();
			return text switch
			{
				"RightBottom" => (object)"Phải - Dưới", 
				"LeftBottom" => "Trái - Dưới", 
				"LeftRight" => "Trái - Phải", 
				"TopRight" => "Trên - Phải", 
				"All" => "Tất cả", 
				"TopLeft" => "Trên - Trái", 
				_ => text, 
			};
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool PyNlgVhEwx8K4boMXZMx()
	{
		return whAay6hEhtULUZtAFrpm == null;
	}
}
