using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public class StringHashToBrushConverter : IValueConverter
{
	private static readonly SolidColorBrush[] pZgjIwcDebj;

	internal static object lIR65G68gwk6ZIZjEIGn;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is string text) || string.IsNullOrWhiteSpace(text))
		{
			if (parameter != null && parameter.ToString() == "Background")
			{
				return new SolidColorBrush(Colors.Transparent);
			}
			return new SolidColorBrush(Colors.Black);
		}
		int num = 0;
		string text2 = text;
		foreach (char c in text2)
		{
			num = num * 31 + c;
		}
		SolidColorBrush solidColorBrush = pZgjIwcDebj[Math.Abs(num) % pZgjIwcDebj.Length];
		if (parameter != null && parameter.ToString() == "Background")
		{
			Color color = solidColorBrush.Color;
			return new SolidColorBrush(Color.FromArgb(30, color.R, color.G, color.B));
		}
		return solidColorBrush;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	static StringHashToBrushConverter()
	{
		pZgjIwcDebj = new SolidColorBrush[2]
		{
			new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4A6274")),
			new SolidColorBrush((Color)ColorConverter.ConvertFromString("#388E3C"))
		};
	}

	internal static bool I2ZOhh68aSMRp2m8G6hC()
	{
		return lIR65G68gwk6ZIZjEIGn == null;
	}
}
