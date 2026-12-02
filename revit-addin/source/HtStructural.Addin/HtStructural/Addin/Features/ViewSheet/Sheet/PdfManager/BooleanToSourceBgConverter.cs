using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

public class BooleanToSourceBgConverter : IValueConverter
{
	internal static object BkpPd3w0JLQJvtPiDAWQ;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			return new SolidColorBrush(Color.FromRgb(245, 124, 0));
		}
		return new SolidColorBrush(Color.FromRgb(0, 151, 167));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool PHSJ7Aw0D2NTksws0sSx()
	{
		return BkpPd3w0JLQJvtPiDAWQ == null;
	}
}
