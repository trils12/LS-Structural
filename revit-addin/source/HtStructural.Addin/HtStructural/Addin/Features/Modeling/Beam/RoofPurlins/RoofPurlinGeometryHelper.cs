using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

public static class RoofPurlinGeometryHelper
{
	internal static object cSSiNQQ6C5GRQyGQKQb9;

	public static (XYZ, XYZ) eZolQl0yDeg(XYZ xyz_0)
	{
		if (Math.Abs(xyz_0.Z) <= 0.999)
		{
			XYZ xYZ = xyz_0.CrossProduct(XYZ.BasisZ).Normalize();
			XYZ xYZ2 = xYZ.CrossProduct(xyz_0).Normalize();
			if (!(xYZ2.Z >= 0.0))
			{
				xYZ2 = -xYZ2;
			}
			return (xYZ, xYZ2);
		}
		return (XYZ.BasisX, XYZ.BasisY);
	}

	public static List<double> PuIlQMP9g0N(double double_0, List<double> list_0, List<bool> list_1)
	{
		List<double> list = new List<double> { 0.0, 0.0, 0.0 };
		if (list_1 == null || list_1.Count == 0)
		{
			return list;
		}
		int num = -1;
		int num2 = list_1.Count - 1;
		while (num2 >= 0)
		{
			if (!list_1[num2])
			{
				num2--;
				continue;
			}
			num = num2;
			break;
		}
		if (num != -1)
		{
			list[num] = double_0;
			double num3 = double_0;
			int index = num;
			for (int num4 = num - 1; num4 >= 0; num4--)
			{
				if (list_1[num4])
				{
					num3 = (list[num4] = num3 + list_0[index]);
					index = num4;
				}
			}
			return list;
		}
		return list;
	}

	public static XYZ P5KlQ9eJaBI(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = (xyz_0 - xyz_1).DotProduct(xyz_2);
		return xyz_0 - xyz_2 * num;
	}

	public static List<PurlinSegment> tTilQxj6kks(List<XYZ> list_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		List<PurlinSegment> list = new List<PurlinSegment>();
		if (list_0 == null || list_0.Count < 3 || !(double_0 > 0.0))
		{
			return list;
		}
		XYZ xYZ = list_0[0];
		XYZ xYZ2 = xyz_1.Normalize();
		XYZ xYZ3 = xyz_0.CrossProduct(xYZ2).Normalize();
		List<Point> list2 = new List<Point>();
		foreach (XYZ item2 in list_0)
		{
			XYZ xYZ4 = item2 - xYZ;
			double num = xYZ4.DotProduct(xYZ2);
			double num2 = xYZ4.DotProduct(xYZ3);
			list2.Add(new Point(num, num2));
		}
		double num3 = list2.Min((Point p) => p.Y);
		double num4 = list2.Max((Point p) => p.Y);
		double num5 = 1E-05;
		for (double num6 = num3 + double_0; !(num6 >= num4); num6 += double_0)
		{
			List<double> list3 = new List<double>();
			for (int num7 = 0; num7 < list2.Count; num7++)
			{
				Point val = list2[num7];
				Point val2 = list2[(num7 + 1) % list2.Count];
				if ((!(val.Y > num6) && !(val2.Y <= num6)) || (!(val2.Y > num6) && val.Y > num6))
				{
					double num8 = val2.Y - val.Y;
					if (Math.Abs(num8) > num5)
					{
						double item = val.X + (num6 - val.Y) * (val2.X - val.X) / num8;
						list3.Add(item);
					}
				}
			}
			list3 = (from u in list3.Distinct()
				orderby u
				select u).ToList();
			for (int num9 = 0; num9 < list3.Count - 1; num9 += 2)
			{
				double num10 = list3[num9];
				double num11 = list3[num9 + 1];
				XYZ xyz_2 = xYZ + num10 * xYZ2 + num6 * xYZ3;
				XYZ xyz_3 = xYZ + num11 * xYZ2 + num6 * xYZ3;
				list.Add(new PurlinSegment(xyz_2, xyz_3));
			}
		}
		return list;
	}

	public static XYZ zErlQm0ivha(XYZ xyz_0, double double_0, double double_1)
	{
		double num = Math.Cos(double_0);
		double num2 = Math.Sin(double_0);
		double x = xyz_0.X * num - xyz_0.Y * num2;
		double num3 = xyz_0.X * num2 + xyz_0.Y * num;
		double z = xyz_0.Z;
		double num4 = Math.Cos(double_1);
		double num5 = Math.Sin(double_1);
		double y = num3 * num4 - z * num5;
		double z2 = num3 * num5 + z * num4;
		return new XYZ(x, y, z2);
	}

	public static Point FhwlQjmSku5(XYZ xyz_0, double double_0, double double_1, double double_2)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		double num = xyz_0.X * double_0 + double_1;
		double num2 = (0.0 - xyz_0.Z) * double_0 + double_2;
		return new Point(num, num2);
	}

	internal static bool vncKhHQ6if8FSKunbDS4()
	{
		return cSSiNQQ6C5GRQyGQKQb9 == null;
	}
}
