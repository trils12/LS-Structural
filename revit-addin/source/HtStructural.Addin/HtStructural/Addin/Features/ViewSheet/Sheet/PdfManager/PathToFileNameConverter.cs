using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

public class PathToFileNameConverter : IValueConverter
{
	internal static object YyeXC3w0hOO7WYs0NJXt;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value as string;
		if (!string.IsNullOrEmpty(text))
		{
			return Path.GetFileName(text);
		}
		return "Tạm thời";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool BbTtuow0wBfxGjMcypDt()
	{
		return YyeXC3w0hOO7WYs0NJXt == null;
	}
}
