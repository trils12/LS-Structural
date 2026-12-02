using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class StairPolygonHelper
{
	internal static object FkstvWrUWIWcQoiJ8J4X;

	public static List<StairPlanPoint> oKCcFDg8t1f(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 3)
		{
			return new List<StairPlanPoint>();
		}
		double double_1 = Math.Max(double_0, 2.5);
		List<StairPlanPoint> list = WoGcFb3x811(ireadOnlyList_0, double_1);
		if (list.Count >= 3)
		{
			double num = 0.6;
			for (int i = 0; i < 5; i++)
			{
				List<StairPlanPoint> list2 = knJcFvpK5CN(list, num);
				if (list2.Count >= 3)
				{
					list = list2;
				}
				if (list.Count <= 40)
				{
					break;
				}
				num *= 2.0;
			}
			list = WoGcFb3x811(list, double_1);
			if (list.Count >= 3)
			{
				return list;
			}
			return new List<StairPlanPoint>();
		}
		return new List<StairPlanPoint>();
	}

	private static List<StairPlanPoint> WoGcFb3x811(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>(ireadOnlyList_0.Count);
		foreach (StairPlanPoint item in ireadOnlyList_0)
		{
			if (list.Count <= 0 || !(Distance(list[list.Count - 1], item) <= double_0))
			{
				list.Add(item);
			}
		}
		while (list.Count > 3 && Distance(list[list.Count - 1], list[0]) <= double_0)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	private static List<StairPlanPoint> knJcFvpK5CN(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		List<int> list = plicFBrOPWv(ireadOnlyList_0);
		if (list.Count >= 2)
		{
			List<StairPlanPoint> list2 = new List<StairPlanPoint>();
			for (int i = 0; i < list.Count; i++)
			{
				int num = list[i];
				int num2 = list[(i + 1) % list.Count];
				List<StairPlanPoint> list3 = new List<StairPlanPoint>();
				int num3 = num;
				while (true)
				{
					list3.Add(ireadOnlyList_0[num3]);
					if (num3 == num2)
					{
						break;
					}
					num3 = (num3 + 1) % ireadOnlyList_0.Count;
				}
				List<StairPlanPoint> list4 = FgDcFGvZuDj(list3, double_0);
				for (int j = 0; j < list4.Count - 1; j++)
				{
					list2.Add(list4[j]);
				}
			}
			return list2;
		}
		List<StairPlanPoint> list5 = FgDcFGvZuDj(new List<StairPlanPoint>(ireadOnlyList_0) { ireadOnlyList_0[0] }, double_0);
		if (list5.Count > 1)
		{
			list5.RemoveAt(list5.Count - 1);
		}
		return list5;
	}

	private static List<int> plicFBrOPWv(IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		List<int> list = new List<int>();
		double num = Math.Cos(Math.PI / 9.0);
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			StairPlanPoint stairPlanPoint = ireadOnlyList_0[(i + ireadOnlyList_0.Count - 1) % ireadOnlyList_0.Count];
			StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[i];
			StairPlanPoint stairPlanPoint3 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
			double num2 = stairPlanPoint2.X - stairPlanPoint.X;
			double num3 = stairPlanPoint2.Y - stairPlanPoint.Y;
			double num4 = stairPlanPoint3.X - stairPlanPoint2.X;
			double num5 = stairPlanPoint3.Y - stairPlanPoint2.Y;
			double num6 = Math.Sqrt(num2 * num2 + num3 * num3);
			double num7 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 >= 1E-06 && !(num7 < 1E-06) && (num2 * num4 + num3 * num5) / (num6 * num7) < num)
			{
				list.Add(i);
			}
		}
		return list;
	}

	private static List<StairPlanPoint> FgDcFGvZuDj(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		if (ireadOnlyList_0.Count >= 3)
		{
			bool[] array = new bool[ireadOnlyList_0.Count];
			array[0] = true;
			array[ireadOnlyList_0.Count - 1] = true;
			WC9cFhrLn5w(ireadOnlyList_0, 0, ireadOnlyList_0.Count - 1, double_0, array);
			List<StairPlanPoint> list = new List<StairPlanPoint>();
			for (int i = 0; i < ireadOnlyList_0.Count; i++)
			{
				if (array[i])
				{
					list.Add(ireadOnlyList_0[i]);
				}
			}
			return list;
		}
		return new List<StairPlanPoint>(ireadOnlyList_0);
	}

	private static void WC9cFhrLn5w(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, int int_0, int int_1, double double_0, object object_1)
	{
		if (int_1 <= int_0 + 1)
		{
			return;
		}
		double num = -1.0;
		int num2 = -1;
		for (int i = int_0 + 1; i < int_1; i++)
		{
			double num3 = DC1cF8gc1OW(ireadOnlyList_0[i], ireadOnlyList_0[int_0], ireadOnlyList_0[int_1]);
			if (num3 > num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num2 >= 0 && num > double_0)
		{
			((sbyte[])object_1)[num2] = 1;
			WC9cFhrLn5w(ireadOnlyList_0, int_0, num2, double_0, object_1);
			WC9cFhrLn5w(ireadOnlyList_0, num2, int_1, double_0, object_1);
		}
	}

	public static bool H8ncFwboQjE(StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1, IReadOnlyList<StairPlanPoint> ireadOnlyList_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (stairPlanDivision_0 == null || stairPlanDivision_1 == null)
		{
			return false;
		}
		double num = stairPlanDivision_0.End.X - stairPlanDivision_0.Start.X;
		double num2 = stairPlanDivision_0.End.Y - stairPlanDivision_0.Start.Y;
		double num3 = stairPlanDivision_1.End.X - stairPlanDivision_1.Start.X;
		double num4 = stairPlanDivision_1.End.Y - stairPlanDivision_1.Start.Y;
		double num5 = num * num4 - num2 * num3;
		double num6 = Math.Sqrt((num * num + num2 * num2) * (num3 * num3 + num4 * num4));
		if (!(num6 >= 1E-09) || !(Math.Abs(num5) / num6 >= 0.02))
		{
			return false;
		}
		double num7 = ((stairPlanDivision_1.Start.X - stairPlanDivision_0.Start.X) * num4 - (stairPlanDivision_1.Start.Y - stairPlanDivision_0.Start.Y) * num3) / num5;
		double_0 = stairPlanDivision_0.Start.X + num * num7;
		double_1 = stairPlanDivision_0.Start.Y + num2 * num7;
		if (ireadOnlyList_0 != null && ireadOnlyList_0.Count >= 3)
		{
			StairPlanPoint h6PhxGbCw1B = new StairPlanPoint(double_0, double_1);
			double num8 = ireadOnlyList_0.Min((StairPlanPoint vertex) => Distance(vertex, h6PhxGbCw1B));
			double num9 = yK3cFS98Woq(ireadOnlyList_0);
			if (!(num8 <= Math.Max(10.0, 0.02 * num9)) && FS1cFWQ37Kr(h6PhxGbCw1B, ireadOnlyList_0))
			{
				return false;
			}
		}
		return true;
	}

	public static double amCcFQdW9uM(StairPlanPoint stairPlanPoint_0, StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1, IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		if (H8ncFwboQjE(stairPlanDivision_0, stairPlanDivision_1, ireadOnlyList_0, out var double_, out var double_2))
		{
			StairPlanPoint second = new StairPlanPoint(double_, double_2);
			double num = Math.Atan2(stairPlanDivision_0.MidPoint.Y - double_2, stairPlanDivision_0.MidPoint.X - double_);
			double num2 = dx6cFXNAfUZ(Math.Atan2(stairPlanDivision_1.MidPoint.Y - double_2, stairPlanDivision_1.MidPoint.X - double_) - num);
			double num3 = Math.Max(10.0, 0.02 * Math.Max(Distance(stairPlanDivision_0.MidPoint, second), Distance(stairPlanDivision_1.MidPoint, second)));
			if (Math.Abs(num2) > 1E-06 && Distance(stairPlanPoint_0, second) > num3)
			{
				return D2QcFrDcivc(dx6cFXNAfUZ(Math.Atan2(stairPlanPoint_0.Y - double_2, stairPlanPoint_0.X - double_) - num) / num2);
			}
		}
		return D2QcFrDcivc(IaOcF6p0ZRs(stairPlanPoint_0, stairPlanDivision_0, stairPlanDivision_1));
	}

	public static double IaOcF6p0ZRs(StairPlanPoint stairPlanPoint_0, StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1)
	{
		StairPlanPoint midPoint = stairPlanDivision_0.MidPoint;
		StairPlanPoint midPoint2 = stairPlanDivision_1.MidPoint;
		double num = midPoint2.X - midPoint.X;
		double num2 = midPoint2.Y - midPoint.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			return ((stairPlanPoint_0.X - midPoint.X) * num + (stairPlanPoint_0.Y - midPoint.Y) * num2) / num3;
		}
		return 0.5;
	}

	private static double D2QcFrDcivc(double double_0)
	{
		if (double.IsNaN(double_0))
		{
			return 0.0;
		}
		if (double_0 < 0.0)
		{
			return 0.0;
		}
		if (double_0 > 1.0)
		{
			return 1.0;
		}
		return double_0;
	}

	private static double dx6cFXNAfUZ(double double_0)
	{
		while (double_0 <= -Math.PI)
		{
			double_0 += Math.PI * 2.0;
		}
		while (double_0 > Math.PI)
		{
			double_0 -= Math.PI * 2.0;
		}
		return double_0;
	}

	public static bool th7cF0Ujlr7(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_1, double double_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 3)
		{
			return false;
		}
		if (ireadOnlyList_1 == null || ireadOnlyList_1.Count < 3)
		{
			return false;
		}
		double num = Math.Abs(NtecF26ws44(ireadOnlyList_0));
		double num2 = Math.Abs(NtecF26ws44(ireadOnlyList_1));
		if (!(num2 >= 1.0) || !(num >= 1.0))
		{
			return false;
		}
		double num3 = num / num2;
		if (!(num3 >= 0.35) || !(num3 <= 3.0))
		{
			return false;
		}
		if (VWCcFImgxNB(ireadOnlyList_0))
		{
			StairPlanPoint first = gT0cFflqqal(ireadOnlyList_0);
			StairPlanPoint second = gT0cFflqqal(ireadOnlyList_1);
			double num4 = Math.Max(50.0, 1.5 * double_0);
			return Distance(first, second) <= num4;
		}
		return false;
	}

	public static double NtecF26ws44(IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		double num = 0.0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			StairPlanPoint stairPlanPoint = ireadOnlyList_0[i];
			StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
			num += stairPlanPoint.X * stairPlanPoint2.Y - stairPlanPoint2.X * stairPlanPoint.Y;
		}
		return num / 2.0;
	}

	public static StairPlanPoint gT0cFflqqal(IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (StairPlanPoint item in ireadOnlyList_0)
		{
			num += item.X;
			num2 += item.Y;
		}
		return new StairPlanPoint(num / (double)ireadOnlyList_0.Count, num2 / (double)ireadOnlyList_0.Count);
	}

	public static bool VWCcFImgxNB(IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		int count = ireadOnlyList_0.Count;
		for (int i = 0; i < count; i++)
		{
			StairPlanPoint stairPlanPoint_ = ireadOnlyList_0[i];
			StairPlanPoint stairPlanPoint_2 = ireadOnlyList_0[(i + 1) % count];
			for (int j = i + 1; j < count; j++)
			{
				if (j != i && (j + 1) % count != i && (i + 1) % count != j)
				{
					StairPlanPoint stairPlanPoint_3 = ireadOnlyList_0[j];
					StairPlanPoint stairPlanPoint_4 = ireadOnlyList_0[(j + 1) % count];
					if (xMBcFyp1oxd(stairPlanPoint_, stairPlanPoint_2, stairPlanPoint_3, stairPlanPoint_4))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private static bool xMBcFyp1oxd(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, StairPlanPoint stairPlanPoint_2, StairPlanPoint stairPlanPoint_3)
	{
		double num = Cross(stairPlanPoint_2, stairPlanPoint_3, stairPlanPoint_0);
		double num2 = Cross(stairPlanPoint_2, stairPlanPoint_3, stairPlanPoint_1);
		double num3 = Cross(stairPlanPoint_0, stairPlanPoint_1, stairPlanPoint_2);
		double num4 = Cross(stairPlanPoint_0, stairPlanPoint_1, stairPlanPoint_3);
		if ((num <= 0.0 || !(num2 < 0.0)) && (num >= 0.0 || !(num2 > 0.0)))
		{
			return false;
		}
		if (!(num3 <= 0.0) && num4 < 0.0)
		{
			return true;
		}
		if (!(num3 < 0.0))
		{
			return false;
		}
		return num4 > 0.0;
	}

	private static double Cross(StairPlanPoint from, StairPlanPoint to, StairPlanPoint point)
	{
		return (to.X - from.X) * (point.Y - from.Y) - (to.Y - from.Y) * (point.X - from.X);
	}

	private static double yK3cFS98Woq(IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		double num = ireadOnlyList_0.Min((StairPlanPoint point) => point.X);
		double num2 = ireadOnlyList_0.Max((StairPlanPoint point) => point.X);
		double num3 = ireadOnlyList_0.Min((StairPlanPoint point) => point.Y);
		double num4 = ireadOnlyList_0.Max((StairPlanPoint point) => point.Y);
		return Math.Sqrt((num2 - num) * (num2 - num) + (num4 - num3) * (num4 - num3));
	}

	public static bool FS1cFWQ37Kr(StairPlanPoint stairPlanPoint_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		bool flag = false;
		int num = 0;
		int index = ireadOnlyList_0.Count - 1;
		while (num < ireadOnlyList_0.Count)
		{
			if (ireadOnlyList_0[num].Y > stairPlanPoint_0.Y != ireadOnlyList_0[index].Y > stairPlanPoint_0.Y)
			{
				double num2 = (ireadOnlyList_0[index].X - ireadOnlyList_0[num].X) * (stairPlanPoint_0.Y - ireadOnlyList_0[num].Y) / (ireadOnlyList_0[index].Y - ireadOnlyList_0[num].Y) + ireadOnlyList_0[num].X;
				if (stairPlanPoint_0.X < num2)
				{
					flag = !flag;
				}
			}
			index = num++;
		}
		return flag;
	}

	private static double Distance(StairPlanPoint first, StairPlanPoint second)
	{
		double num = second.X - first.X;
		double num2 = second.Y - first.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static double DC1cF8gc1OW(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, StairPlanPoint stairPlanPoint_2)
	{
		double num = stairPlanPoint_2.X - stairPlanPoint_1.X;
		double num2 = stairPlanPoint_2.Y - stairPlanPoint_1.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-09)
		{
			double val = ((stairPlanPoint_0.X - stairPlanPoint_1.X) * num + (stairPlanPoint_0.Y - stairPlanPoint_1.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			return Distance(stairPlanPoint_0, new StairPlanPoint(stairPlanPoint_1.X + num * val, stairPlanPoint_1.Y + num2 * val));
		}
		return Distance(stairPlanPoint_0, stairPlanPoint_1);
	}

	internal static bool kcohKbrU8jkFphGxwvcP()
	{
		return FkstvWrUWIWcQoiJ8J4X == null;
	}
}
