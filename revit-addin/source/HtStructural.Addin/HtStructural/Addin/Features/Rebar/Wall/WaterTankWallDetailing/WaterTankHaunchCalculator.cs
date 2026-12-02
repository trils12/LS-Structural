using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public static class WaterTankHaunchCalculator
{
	private static object THP7LdwYNuR8e9dDn46I;

	public static List<WaterTankHaunchCorner> XuBCuZ7s6aT(WaterTankIntersectionNode waterTankIntersectionNode_0, IEnumerable<WaterTankWallItem> ienumerable_0, double double_0, double double_1, double double_2, double double_3, XYZ xyz_0, double double_4 = 0.0)
	{
		List<WaterTankHaunchCorner> list = new List<WaterTankHaunchCorner>();
		if (waterTankIntersectionNode_0 == null || waterTankIntersectionNode_0.IntersectionPoint == null || ienumerable_0 == null)
		{
			return list;
		}
		WaterTankWallItem w1 = waterTankIntersectionNode_0.Wall1 ?? ienumerable_0.FirstOrDefault((WaterTankWallItem waterTankWallItem5) => waterTankWallItem5.CornerNodes.Contains(waterTankIntersectionNode_0));
		WaterTankWallItem waterTankWallItem = waterTankIntersectionNode_0.Wall2 ?? ienumerable_0.FirstOrDefault((WaterTankWallItem waterTankWallItem5) => waterTankWallItem5 != w1 && waterTankWallItem5.CornerNodes.Contains(waterTankIntersectionNode_0));
		if (w1 == null || waterTankWallItem == null || w1.StartPoint == null || w1.EndPoint == null || waterTankWallItem.StartPoint == null || waterTankWallItem.EndPoint == null)
		{
			return list;
		}
		XYZ xYZ = new XYZ(waterTankIntersectionNode_0.IntersectionPoint.X, waterTankIntersectionNode_0.IntersectionPoint.Y, double_4);
		double double_5 = 0.08202099737532809;
		double double_6 = 5.0 / 254.0;
		double double_7 = 0.016404199475065617;
		double double_8 = 5.0 / 254.0;
		double num = w1.Thickness / 304.8;
		double num2 = waterTankWallItem.Thickness / 304.8;
		XYZ xYZ2;
		XYZ xYZ3;
		XYZ xYZ4;
		XYZ xYZ5;
		int num3;
		WaterTankWallItem waterTankWallItem2;
		if (waterTankIntersectionNode_0.CornerType != WaterTankCornerType.VG1_CornerL)
		{
			if (waterTankIntersectionNode_0.CornerType == WaterTankCornerType.VG2_Tee || waterTankIntersectionNode_0.CornerType == WaterTankCornerType.VG3_TeeOffset)
			{
				xYZ2 = new XYZ(w1.StartPoint.X, w1.StartPoint.Y, double_4);
				xYZ3 = new XYZ(w1.EndPoint.X, w1.EndPoint.Y, double_4);
				xYZ4 = new XYZ(waterTankWallItem.StartPoint.X, waterTankWallItem.StartPoint.Y, double_4);
				xYZ5 = new XYZ(waterTankWallItem.EndPoint.X, waterTankWallItem.EndPoint.Y, double_4);
				if (xYZ2.DistanceTo(xYZ) <= 1.0)
				{
					num3 = 0;
				}
				else
				{
					num3 = ((xYZ3.DistanceTo(xYZ) > 1.0) ? 1 : 0);
					if (num3 != 0)
					{
						waterTankWallItem2 = w1;
						goto IL_01fc;
					}
				}
				waterTankWallItem2 = waterTankWallItem;
				goto IL_01fc;
			}
			if (waterTankIntersectionNode_0.CornerType == WaterTankCornerType.VG4_Cross)
			{
				XYZ xYZ6 = new XYZ(w1.StartPoint.X, w1.StartPoint.Y, double_4);
				XYZ xYZ7 = (new XYZ(w1.EndPoint.X, w1.EndPoint.Y, double_4) - xYZ6).Normalize();
				XYZ xYZ8 = new XYZ(waterTankWallItem.StartPoint.X, waterTankWallItem.StartPoint.Y, double_4);
				XYZ xYZ9 = (new XYZ(waterTankWallItem.EndPoint.X, waterTankWallItem.EndPoint.Y, double_4) - xYZ8).Normalize();
				int[] array = new int[4] { 1, 1, -1, -1 };
				int[] array2 = new int[4] { 1, -1, 1, -1 };
				for (int num4 = 0; num4 < 4; num4++)
				{
					XYZ xYZ10 = xYZ7 * array[num4];
					XYZ xYZ11 = xYZ9 * array2[num4];
					XYZ xyz_1 = xYZ + xYZ10 * (num * 0.5) + xYZ11 * (num2 * 0.5);
					list.Add(kHvCuPwBjkL(xyz_1, xYZ10, xYZ11, num, num2, double_0, double_1, double_2, double_3, double_5, double_6, double_7, double_8, num4 + 1));
				}
			}
		}
		else
		{
			XYZ xYZ12 = new XYZ(w1.StartPoint.X, w1.StartPoint.Y, double_4);
			XYZ xYZ13 = new XYZ(w1.EndPoint.X, w1.EndPoint.Y, double_4);
			XYZ xYZ14 = (xYZ13 - xYZ12).Normalize();
			XYZ xYZ15 = ((xYZ12.DistanceTo(xYZ) >= xYZ13.DistanceTo(xYZ)) ? (-xYZ14) : xYZ14);
			XYZ xYZ16 = new XYZ(waterTankWallItem.StartPoint.X, waterTankWallItem.StartPoint.Y, double_4);
			XYZ xYZ17 = new XYZ(waterTankWallItem.EndPoint.X, waterTankWallItem.EndPoint.Y, double_4);
			XYZ xYZ18 = (xYZ17 - xYZ16).Normalize();
			XYZ xYZ19 = ((xYZ16.DistanceTo(xYZ) >= xYZ17.DistanceTo(xYZ)) ? (-xYZ18) : xYZ18);
			XYZ xYZ20 = (xYZ12 + xYZ13) * 0.5;
			XYZ xYZ21 = XYZ.BasisZ.CrossProduct(xYZ15).Normalize();
			XYZ xYZ22 = ((xYZ21.DotProduct(xyz_0 - xYZ20) < 0.0) ? (-xYZ21) : xYZ21);
			XYZ xYZ23 = (xYZ16 + xYZ17) * 0.5;
			XYZ xYZ24 = XYZ.BasisZ.CrossProduct(xYZ19).Normalize();
			XYZ xYZ25 = ((xYZ24.DotProduct(xyz_0 - xYZ23) < 0.0) ? (-xYZ24) : xYZ24);
			XYZ xyz_2 = xYZ + xYZ22 * (num * 0.5) + xYZ25 * (num2 * 0.5);
			list.Add(kHvCuPwBjkL(xyz_2, xYZ15, xYZ19, num, num2, double_0, double_1, double_2, double_3, double_5, double_6, double_7, double_8, 1));
		}
		goto IL_071a;
		IL_01fc:
		WaterTankWallItem waterTankWallItem3 = waterTankWallItem2;
		WaterTankWallItem waterTankWallItem4 = ((num3 == 0) ? w1 : waterTankWallItem);
		XYZ xYZ26 = ((num3 == 0) ? xYZ2 : xYZ4);
		XYZ xYZ27 = ((num3 == 0) ? xYZ3 : xYZ5);
		XYZ xYZ28 = (xYZ27 - xYZ26).Normalize();
		XYZ xYZ29 = ((xYZ26.DistanceTo(xYZ) >= xYZ27.DistanceTo(xYZ)) ? (-xYZ28) : xYZ28);
		XYZ xYZ30 = XYZ.BasisZ.CrossProduct(xYZ29).Normalize();
		double num5 = waterTankWallItem3.Thickness / 304.8;
		double num6 = waterTankWallItem4.Thickness / 304.8;
		XYZ xyz_3 = xYZ + xYZ29 * (num5 * 0.5) + xYZ30 * (num6 * 0.5);
		list.Add(kHvCuPwBjkL(xyz_3, xYZ30, xYZ29, num5, num6, double_0, double_1, double_2, double_3, double_5, double_6, double_7, double_8, 1));
		if (waterTankIntersectionNode_0.CornerType == WaterTankCornerType.VG2_Tee)
		{
			XYZ xyz_4 = xYZ + xYZ29 * (num5 * 0.5) - xYZ30 * (num6 * 0.5);
			list.Add(kHvCuPwBjkL(xyz_4, -xYZ30, xYZ29, num5, num6, double_0, double_1, double_2, double_3, double_5, double_6, double_7, double_8, 2));
		}
		goto IL_071a;
		IL_071a:
		return list;
	}

	private static WaterTankHaunchCorner kHvCuPwBjkL(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, int int_0)
	{
		XYZ xYZ = -xyz_2;
		XYZ xYZ2 = -xyz_1;
		double num = double_0 - double_6 - double_7 * 2.0 - double_8 * 2.0 - double_9;
		double num2 = double_1 - double_6 - double_7 * 2.0 - double_8 * 2.0 - double_9;
		XYZ xYZ3 = xyz_0 + xyz_1 * (double_2 + num * (double_2 / double_3)) + xYZ * num;
		XYZ xYZ4 = xyz_0 + xyz_2 * (double_3 + num2 * (double_3 / double_2)) + xYZ2 * num2;
		XYZ ptA_Ext = xYZ3 + xyz_1 * double_4;
		XYZ ptB_Ext = xYZ4 + xyz_2 * double_5;
		return new WaterTankHaunchCorner
		{
			CornerVertex = xyz_0,
			PtA = xYZ3,
			PtB = xYZ4,
			PtA_Ext = ptA_Ext,
			PtB_Ext = ptB_Ext,
			CornerIndex = int_0
		};
	}

	internal static bool FHl63IwYcRJ4PWj2e6dG()
	{
		return THP7LdwYNuR8e9dDn46I == null;
	}
}
