using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Utils;

public class NotNullToBoolConverter : IValueConverter
{
	private static object tBPdnHwnOrMgtcKFNxBu;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value != null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool ugLgBAwnqR8xtoA2SfsV()
	{
		return tBPdnHwnOrMgtcKFNxBu == null;
	}
}
