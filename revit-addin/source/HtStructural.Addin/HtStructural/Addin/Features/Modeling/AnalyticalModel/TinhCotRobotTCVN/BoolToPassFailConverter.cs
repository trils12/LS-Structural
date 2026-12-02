using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotRobotTCVN;

public class BoolToPassFailConverter : IValueConverter
{
	internal static object KSR5Qx6vLs8Iyi931ylu;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = default;
		int num;
		if (value is bool)
		{
			flag = (bool)value;
			num = 1;
		}
		else
		{
			num = 0;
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

	internal static bool EcUHuM6vCGV5ElSSMaUS()
	{
		return KSR5Qx6vLs8Iyi931ylu == null;
	}
}
