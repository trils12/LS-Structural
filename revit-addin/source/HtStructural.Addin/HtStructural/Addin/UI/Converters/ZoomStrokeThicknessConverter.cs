using System;
using System.Globalization;
using System.Windows.Data;

namespace HtStructural.Addin.UI.Converters;

public class ZoomStrokeThicknessConverter : IMultiValueConverter
{
	private static object Tf5t1ahyfsla1WfRAMn2;

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values != null && values.Length >= 2)
		{
			double num = ((!(values[0] is double num2)) ? 1.0 : num2);
			double num3 = ((!(values[1] is double num4)) ? 1.0 : num4);
			if (!(num3 > 0.001) || double.IsNaN(num3) || double.IsInfinity(num3))
			{
				num3 = 1.0;
			}
			double val = num / Math.Sqrt(num3);
			return Math.Max(0.35, Math.Min(num, val));
		}
		return 1.0;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	internal static bool LpEU9jhyID1Wjcp8sOMV()
	{
		return Tf5t1ahyfsla1WfRAMn2 == null;
	}
}
