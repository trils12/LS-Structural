using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class BoolToPassFailConverter : IValueConverter
{
	private static object nJLqHr6bhR51y74RnC7S;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num;
		bool flag = default;
		if (!(value is bool))
		{
			num = 0;
		}
		else
		{
			flag = (bool)value;
			num = 1;
		}
		if (((uint)num & (flag ? 1u : 0u)) == 0)
		{
			return "✗";
		}
		return "✓";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool wQVMFN6bw9uWw6WJlfon()
	{
		return nJLqHr6bhR51y74RnC7S == null;
	}
}
