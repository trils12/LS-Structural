using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

internal static class GridSnapHelper
{
	internal static object KfI6yg6XmxKvmh95Hnps;

	internal static Tuple<double, double> SLUjl3AfZrJ(double double_0, double double_1, IEnumerable<double[]> ienumerable_0, double double_2)
	{
		double item = double_0;
		double item2 = double_1;
		double num = double.PositiveInfinity;
		double num2 = double.PositiveInfinity;
		foreach (double[] item3 in ienumerable_0)
		{
			double num3 = item3[2] - item3[0];
			double num4 = item3[3] - item3[1];
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 < 1E-09)
			{
				continue;
			}
			if (Math.Abs(num3) <= num5 * 1E-08)
			{
				double num6 = Math.Abs(double_0 - item3[0]);
				if (num6 <= double_2 && num6 < num)
				{
					num = num6;
					item = item3[0];
				}
			}
			if (Math.Abs(num4) <= num5 * 1E-08)
			{
				double num7 = Math.Abs(double_1 - item3[1]);
				if (num7 <= double_2 && num7 < num2)
				{
					num2 = num7;
					item2 = item3[1];
				}
			}
		}
		if (!double.IsPositiveInfinity(num) || !double.IsPositiveInfinity(num2))
		{
			return Tuple.Create(item, item2);
		}
		return null;
	}

	internal static bool ek4jlZyYHql(double double_0, double double_1, double double_2)
	{
		return Math.Abs(double_0 - double_1) < double_2;
	}

	internal static List<double> LWVjlPt6XQ3(IEnumerable<double> ienumerable_0, IEnumerable<double> ienumerable_1, double double_0)
	{
		List<double> list = ienumerable_0.ToList();
		List<double> list2 = new List<double>();
		foreach (double erCvtfoULsQ in ienumerable_1.OrderBy((double z) => z))
		{
			if (!double.IsNaN(erCvtfoULsQ) && !double.IsInfinity(erCvtfoULsQ) && !list.Any((double level) => ek4jlZyYHql(level, erCvtfoULsQ, double_0)))
			{
				list.Add(erCvtfoULsQ);
				list2.Add(erCvtfoULsQ);
			}
		}
		return list2;
	}

	internal static Tuple<double, double> lCejlRMjLPn(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double num = double_3 * Math.PI / 180.0;
		double num2 = double_4 * Math.PI / 180.0;
		return Tuple.Create(double_0 * Math.Cos(num) - double_1 * Math.Sin(num), (double_0 * Math.Sin(num) + double_1 * Math.Cos(num)) * Math.Sin(num2) + double_2 * Math.Cos(num2));
	}

	internal static bool bQXjlJMTuJD(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, out double double_8, out double double_9)
	{
		double num = 0.0;
		double_9 = 0.0;
		double_8 = num;
		double num2 = double_2 - double_0;
		double num3 = double_3 - double_1;
		double num4 = double_6 - double_4;
		double num5 = double_7 - double_5;
		double num6 = num2 * num5 - num3 * num4;
		double num7 = Math.Sqrt((num2 * num2 + num3 * num3) * (num4 * num4 + num5 * num5));
		if (!(num7 >= 1E-12) || !(Math.Abs(num6) > 1E-10 * num7))
		{
			return false;
		}
		double num8 = ((double_4 - double_0) * num5 - (double_5 - double_1) * num4) / num6;
		double num9 = ((double_4 - double_0) * num3 - (double_5 - double_1) * num2) / num6;
		if (!(num8 >= -1E-09) || num8 > 1.000000001 || num9 < -1E-09 || num9 > 1.000000001)
		{
			return false;
		}
		double_8 = double_0 + num8 * num2;
		double_9 = double_1 + num8 * num3;
		return true;
	}

	internal static bool Sh7N5w6XjTiEJFBwxmTM()
	{
		return KfI6yg6XmxKvmh95Hnps == null;
	}
}
