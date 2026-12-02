using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

public class BooleanToSourceNameConverter : IValueConverter
{
	private static object KZRwx2w0vctUuNDiaf84;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			return "Ngoài";
		}
		return "Revit";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool jtbkM5w0B9l7jExVTo1X()
	{
		return KZRwx2w0vctUuNDiaf84 == null;
	}
}
