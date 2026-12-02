using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class WallSectionMesher
{
	internal static object btrPBo6a8sxLL4pILAOU;

	public static MeshedSectionData oZ8NmcayNkx(WallSectionGeometry wallSectionGeometry_0)
	{
		List<SectionTriangle> list = new List<SectionTriangle>();
		List<SectionRebarPoint> list2 = new List<SectionRebarPoint>();
		if (wallSectionGeometry_0.ShapeType == WallSectionShapeType.Shape401)
		{
			nYuNmTBE2yU(wallSectionGeometry_0, list, list2);
		}
		else
		{
			Ua0Nm3J4gTX(wallSectionGeometry_0, list, list2);
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (SectionTriangle item in list)
		{
			double area = item.Area;
			SectionPoint2D centroid = item.Centroid;
			num += area;
			num2 += area * centroid.X;
			num3 += area * centroid.Y;
		}
		double num4 = ((num <= 1E-06) ? 0.0 : (num2 / num));
		double num5 = ((num <= 1E-06) ? 0.0 : (num3 / num));
		SectionPoint2D centroid2 = new SectionPoint2D(num4, num5);
		List<SectionTriangle> list3 = new List<SectionTriangle>(list.Count);
		foreach (SectionTriangle item2 in list)
		{
			list3.Add(new SectionTriangle(new SectionPoint2D(item2.P1.X - num4, item2.P1.Y - num5), new SectionPoint2D(item2.P2.X - num4, item2.P2.Y - num5), new SectionPoint2D(item2.P3.X - num4, item2.P3.Y - num5)));
		}
		List<SectionRebarPoint> list4 = new List<SectionRebarPoint>(list2.Count);
		foreach (SectionRebarPoint item3 in list2)
		{
			list4.Add(new SectionRebarPoint(item3.Id, item3.Coordinate.X - num4, item3.Coordinate.Y - num5, item3.Diameter, item3.Group));
		}
		return new MeshedSectionData
		{
			Triangles = list3,
			Rebars = list4,
			TotalArea = num,
			Centroid = centroid2,
			BoundingWidth = ((wallSectionGeometry_0.ShapeType == WallSectionShapeType.Shape401) ? wallSectionGeometry_0.Lx : wallSectionGeometry_0.RectL),
			BoundingHeight = ((wallSectionGeometry_0.ShapeType == WallSectionShapeType.Shape401) ? wallSectionGeometry_0.Ly : wallSectionGeometry_0.RectT)
		};
	}

	private static void nYuNmTBE2yU(WallSectionGeometry wallSectionGeometry_0, List<SectionTriangle> list_0, List<SectionRebarPoint> list_1)
	{
		double lx = wallSectionGeometry_0.Lx;
		double ly = wallSectionGeometry_0.Ly;
		double t = wallSectionGeometry_0.T1;
		double t2 = wallSectionGeometry_0.T2;
		double t3 = wallSectionGeometry_0.T3;
		double t4 = wallSectionGeometry_0.T4;
		double l = wallSectionGeometry_0.L1;
		double l2 = wallSectionGeometry_0.L2;
		e2nNmZYgJ9b(list_0, 0.0, 0.0, t, ly);
		e2nNmZYgJ9b(list_0, lx - t2, 0.0, lx, ly);
		e2nNmZYgJ9b(list_0, t, ly - t3, lx - t2, ly);
		if (!(l <= 1.0))
		{
			e2nNmZYgJ9b(list_0, t, 0.0, t + l, t4);
		}
		if (!(l2 <= 1.0))
		{
			e2nNmZYgJ9b(list_0, lx - t2 - l2, 0.0, lx - t2, t4);
		}
		int num = 1;
		double cover = wallSectionGeometry_0.Cover;
		double diameterGroupA = wallSectionGeometry_0.DiameterGroupA;
		double diameterGroupB = wallSectionGeometry_0.DiameterGroupB;
		double num2 = cover + diameterGroupA / 2.0;
		num = 2;
		list_1.Add(new SectionRebarPoint(1, num2, num2, diameterGroupA, RebarGroupType.GroupA));
		num = 3;
		list_1.Add(new SectionRebarPoint(2, t - num2, num2, diameterGroupA, RebarGroupType.GroupA));
		num = 4;
		list_1.Add(new SectionRebarPoint(3, num2, num2 + 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 5;
		list_1.Add(new SectionRebarPoint(4, t - num2, num2 + 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 6;
		list_1.Add(new SectionRebarPoint(5, num2, num2 + 240.0, diameterGroupA, RebarGroupType.GroupA));
		num = 7;
		list_1.Add(new SectionRebarPoint(6, t - num2, num2 + 240.0, diameterGroupA, RebarGroupType.GroupA));
		num = 8;
		list_1.Add(new SectionRebarPoint(7, num2, ly - num2, diameterGroupA, RebarGroupType.GroupA));
		num = 9;
		list_1.Add(new SectionRebarPoint(8, t - num2, ly - num2, diameterGroupA, RebarGroupType.GroupA));
		num = 10;
		list_1.Add(new SectionRebarPoint(9, num2, ly - num2 - 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 11;
		list_1.Add(new SectionRebarPoint(10, t - num2, ly - num2 - 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 12;
		list_1.Add(new SectionRebarPoint(11, lx - num2, num2, diameterGroupA, RebarGroupType.GroupA));
		num = 13;
		list_1.Add(new SectionRebarPoint(12, lx - t2 + num2, num2, diameterGroupA, RebarGroupType.GroupA));
		num = 14;
		list_1.Add(new SectionRebarPoint(13, lx - num2, num2 + 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 15;
		list_1.Add(new SectionRebarPoint(14, lx - t2 + num2, num2 + 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 16;
		list_1.Add(new SectionRebarPoint(15, lx - num2, num2 + 240.0, diameterGroupA, RebarGroupType.GroupA));
		num = 17;
		list_1.Add(new SectionRebarPoint(16, lx - t2 + num2, num2 + 240.0, diameterGroupA, RebarGroupType.GroupA));
		num = 18;
		list_1.Add(new SectionRebarPoint(17, lx - num2, ly - num2, diameterGroupA, RebarGroupType.GroupA));
		num = 19;
		list_1.Add(new SectionRebarPoint(18, lx - t2 + num2, ly - num2, diameterGroupA, RebarGroupType.GroupA));
		num = 20;
		list_1.Add(new SectionRebarPoint(19, lx - num2, ly - num2 - 120.0, diameterGroupA, RebarGroupType.GroupA));
		num = 21;
		list_1.Add(new SectionRebarPoint(20, lx - t2 + num2, ly - num2 - 120.0, diameterGroupA, RebarGroupType.GroupA));
		if (!(l <= 1.0))
		{
			list_1.Add(new SectionRebarPoint(num++, t + l - num2, num2, diameterGroupA, RebarGroupType.GroupA));
			list_1.Add(new SectionRebarPoint(num++, t + l - num2, t4 - num2, diameterGroupA, RebarGroupType.GroupA));
		}
		if (!(l2 <= 1.0))
		{
			list_1.Add(new SectionRebarPoint(num++, lx - t2 - l2 + num2, num2, diameterGroupA, RebarGroupType.GroupA));
			list_1.Add(new SectionRebarPoint(num++, lx - t2 - l2 + num2, t4 - num2, diameterGroupA, RebarGroupType.GroupA));
		}
		double num3 = ((wallSectionGeometry_0.SpacingGroupB <= 50.0) ? 200.0 : wallSectionGeometry_0.SpacingGroupB);
		double num4 = cover + diameterGroupB / 2.0;
		for (double num5 = num2 + 360.0; num5 < ly - num2 - 240.0; num5 += num3)
		{
			list_1.Add(new SectionRebarPoint(num++, num4, num5, diameterGroupB, RebarGroupType.GroupB));
			list_1.Add(new SectionRebarPoint(num++, t - num4, num5, diameterGroupB, RebarGroupType.GroupB));
		}
		for (double num6 = num2 + 360.0; num6 < ly - num2 - 240.0; num6 += num3)
		{
			list_1.Add(new SectionRebarPoint(num++, lx - num4, num6, diameterGroupB, RebarGroupType.GroupB));
			list_1.Add(new SectionRebarPoint(num++, lx - t2 + num4, num6, diameterGroupB, RebarGroupType.GroupB));
		}
		for (double num7 = t + 180.0; num7 < lx - t2 - 160.0; num7 += num3)
		{
			list_1.Add(new SectionRebarPoint(num++, num7, ly - num4, diameterGroupB, RebarGroupType.GroupB));
			list_1.Add(new SectionRebarPoint(num++, num7, ly - t3 + num4, diameterGroupB, RebarGroupType.GroupB));
		}
	}

	private static void Ua0Nm3J4gTX(WallSectionGeometry wallSectionGeometry_0, List<SectionTriangle> list_0, List<SectionRebarPoint> list_1)
	{
		double rectL = wallSectionGeometry_0.RectL;
		double rectT = wallSectionGeometry_0.RectT;
		e2nNmZYgJ9b(list_0, 0.0, 0.0, rectL, rectT);
		int num = 1;
		double cover = wallSectionGeometry_0.Cover;
		double diameterGroupA = wallSectionGeometry_0.DiameterGroupA;
		double diameterGroupB = wallSectionGeometry_0.DiameterGroupB;
		double boundaryLengthLb = wallSectionGeometry_0.BoundaryLengthLb;
		double num2 = ((wallSectionGeometry_0.SpacingGroupB <= 50.0) ? 200.0 : wallSectionGeometry_0.SpacingGroupB);
		double num3 = cover + diameterGroupA / 2.0;
		double num4 = cover + diameterGroupB / 2.0;
		for (double num5 = num3; num5 <= boundaryLengthLb - num3; num5 += 120.0)
		{
			list_1.Add(new SectionRebarPoint(num++, num5, num3, diameterGroupA, RebarGroupType.GroupA));
			list_1.Add(new SectionRebarPoint(num++, num5, rectT - num3, diameterGroupA, RebarGroupType.GroupA));
		}
		for (double num6 = rectL - num3; num6 >= rectL - boundaryLengthLb + num3; num6 -= 120.0)
		{
			list_1.Add(new SectionRebarPoint(num++, num6, num3, diameterGroupA, RebarGroupType.GroupA));
			list_1.Add(new SectionRebarPoint(num++, num6, rectT - num3, diameterGroupA, RebarGroupType.GroupA));
		}
		for (double num7 = boundaryLengthLb + num2 / 2.0; num7 < rectL - boundaryLengthLb; num7 += num2)
		{
			list_1.Add(new SectionRebarPoint(num++, num7, num4, diameterGroupB, RebarGroupType.GroupB));
			list_1.Add(new SectionRebarPoint(num++, num7, rectT - num4, diameterGroupB, RebarGroupType.GroupB));
		}
	}

	private static void e2nNmZYgJ9b(List<SectionTriangle> list_0, double double_0, double double_1, double double_2, double double_3)
	{
		SectionPoint2D hqPoybNxU59pXWsFPJ4c_ = new SectionPoint2D(double_0, double_1);
		SectionPoint2D sectionPoint2D_2 = new SectionPoint2D(double_2, double_1);
		SectionPoint2D sectionPoint2D2 = new SectionPoint2D(double_2, double_3);
		SectionPoint2D sectionPoint2D_3 = new SectionPoint2D(double_0, double_3);
		list_0.Add(new SectionTriangle(hqPoybNxU59pXWsFPJ4c_, sectionPoint2D_2, sectionPoint2D2));
		list_0.Add(new SectionTriangle(hqPoybNxU59pXWsFPJ4c_, sectionPoint2D2, sectionPoint2D_3));
	}

	internal static bool eF6q8J6a53RH1N6FodTn()
	{
		return btrPBo6a8sxLL4pILAOU == null;
	}
}
