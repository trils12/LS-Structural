using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class RectZoneBarGenerator
{
	private static object T6JM6I6qkxupwAcg6Wcy;

	public static RectRebarZone Mirror(RectRebarZone source, List<SectionEdge> edges, bool x)
	{
		RectRebarZone rectRebarZone2 = source.UcVNi63ZdaZ();
		double num = ((!x) ? (edges.Min((SectionEdge e) => e.A.Y) + edges.Max((SectionEdge e) => e.A.Y)) : (edges.Min((SectionEdge e) => e.A.X) + edges.Max((SectionEdge e) => e.A.X)));
		if (!x)
		{
			double minY = num - rectRebarZone2.MaxY;
			rectRebarZone2.MaxY = num - rectRebarZone2.MinY;
			rectRebarZone2.MinY = minY;
		}
		else
		{
			double minX = num - rectRebarZone2.MaxX;
			rectRebarZone2.MaxX = num - rectRebarZone2.MinX;
			rectRebarZone2.MinX = minX;
		}
		if (x != rectRebarZone2.AlongY)
		{
			double leftLength = rectRebarZone2.LeftLength;
			double leftDiameter = rectRebarZone2.LeftDiameter;
			double leftSpacing = rectRebarZone2.LeftSpacing;
			rectRebarZone2.LeftLength = rectRebarZone2.RightLength;
			rectRebarZone2.LeftDiameter = rectRebarZone2.RightDiameter;
			rectRebarZone2.LeftSpacing = rectRebarZone2.RightSpacing;
			rectRebarZone2.RightLength = leftLength;
			rectRebarZone2.RightDiameter = leftDiameter;
			rectRebarZone2.RightSpacing = leftSpacing;
			rectRebarZone2.Sides = ((rectRebarZone2.Sides != 3) ? (3 - rectRebarZone2.Sides) : 3);
		}
		rectRebarZone2.Name += " đối xứng";
		return rectRebarZone2;
	}

	private static void sXtNikWK52h(double double_0, string string_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0) || !(double_0 > 0.0))
		{
			throw new InvalidOperationException(string_0 + " phải lớn hơn 0 và hữu hạn.");
		}
	}

	public static bool IwmNiAeGNp2(RectRebarZone rectRebarZone_0, List<RectangularRegion> list_0)
	{
		List<SectionEdge> list = EdgeRebarLayoutGenerator.eFPNibZH82w(list_0);
		List<List<(double, double)>> source = list_0.Select((RectangularRegion c) => c.Polygon()).ToList();
		Vec2[] array = new Vec2[5]
		{
			new Vec2(rectRebarZone_0.MinX, rectRebarZone_0.MinY),
			new Vec2(rectRebarZone_0.MaxX, rectRebarZone_0.MinY),
			new Vec2(rectRebarZone_0.MaxX, rectRebarZone_0.MaxY),
			new Vec2(rectRebarZone_0.MinX, rectRebarZone_0.MaxY),
			new Vec2((rectRebarZone_0.MinX + rectRebarZone_0.MaxX) / 2.0, (rectRebarZone_0.MinY + rectRebarZone_0.MaxY) / 2.0)
		};
		for (int num = 0; num < array.Length; num++)
		{
			Vec2 p = array[num];
			if (!source.Any((List<(double X, double Y)> poly) => PointInPolygonHelper.VmnNU708KaI(p.X, p.Y, poly)) && list.Min((SectionEdge e) => EdgeRebarLayoutGenerator.Distance(p, e)) > 0.0001)
			{
				return false;
			}
		}
		foreach (SectionEdge item in list)
		{
			Vec2 vec22 = item.B - item.A;
			List<double> list2 = new List<double> { 0.0, 1.0 };
			if (!(Math.Abs(vec22.X) <= 1E-08))
			{
				list2.Add((rectRebarZone_0.MinX - item.A.X) / vec22.X);
				list2.Add((rectRebarZone_0.MaxX - item.A.X) / vec22.X);
			}
			if (!(Math.Abs(vec22.Y) <= 1E-08))
			{
				list2.Add((rectRebarZone_0.MinY - item.A.Y) / vec22.Y);
				list2.Add((rectRebarZone_0.MaxY - item.A.Y) / vec22.Y);
			}
			list2 = (from t in list2
				where !(t < 0.0) && t <= 1.0
				orderby t
				select t).ToList();
			for (int num2 = 1; num2 < list2.Count; num2++)
			{
				Vec2 vec23 = item.A + vec22 * ((list2[num2 - 1] + list2[num2]) / 2.0);
				if (!(vec23.X <= rectRebarZone_0.MinX + 0.0001) && vec23.X < rectRebarZone_0.MaxX - 0.0001 && vec23.Y > rectRebarZone_0.MinY + 0.0001 && vec23.Y < rectRebarZone_0.MaxY - 0.0001)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static List<PlacedSectionBar> Generate(List<RectangularRegion> concrete, CanvasRebarLayout layout, double clearMin)
	{
		sXtNikWK52h(layout.Cover, "Lớp bảo vệ");
		if (layout.Rectangles.Count != 0)
		{
			List<PlacedSectionBar> C32B4ia3fwx = new List<PlacedSectionBar>();
			int tscB4eOdpR8;
			for (tscB4eOdpR8 = 0; tscB4eOdpR8 < layout.Rectangles.Count; tscB4eOdpR8++)
			{
				RectRebarZone oFGB49tkO5N = layout.Rectangles[tscB4eOdpR8];
				sXtNikWK52h(oFGB49tkO5N.MaxX - oFGB49tkO5N.MinX, "Chiều rộng vùng");
				sXtNikWK52h(oFGB49tkO5N.MaxY - oFGB49tkO5N.MinY, "Chiều cao vùng");
				double npNB4mOFbD0;
				double MGQB4xoQpi9;
				string AxhB4jEt7Sq;
				if (IwmNiAeGNp2(oFGB49tkO5N, concrete))
				{
					if (oFGB49tkO5N.Mode < 0 || oFGB49tkO5N.Mode > 2)
					{
						throw new InvalidOperationException("Chế độ bố trí không hợp lệ.");
					}
					C32B4ia3fwx.RemoveAll((PlacedSectionBar p) => !(p.Bar.X < oFGB49tkO5N.MinX - 1E-05) && p.Bar.X <= oFGB49tkO5N.MaxX + 1E-05 && p.Bar.Y >= oFGB49tkO5N.MinY - 1E-05 && p.Bar.Y <= oFGB49tkO5N.MaxY + 1E-05);
					double num = ((!oFGB49tkO5N.AlongY) ? oFGB49tkO5N.MinX : oFGB49tkO5N.MinY);
					double num2 = ((!oFGB49tkO5N.AlongY) ? oFGB49tkO5N.MaxX : oFGB49tkO5N.MaxY);
					npNB4mOFbD0 = ((!oFGB49tkO5N.AlongY) ? oFGB49tkO5N.MinY : oFGB49tkO5N.MinX);
					MGQB4xoQpi9 = ((!oFGB49tkO5N.AlongY) ? oFGB49tkO5N.MaxY : oFGB49tkO5N.MaxX);
					AxhB4jEt7Sq = "Chu vi";
					if (oFGB49tkO5N.Mode == 2)
					{
						if (oFGB49tkO5N.Sides < 1 || oFGB49tkO5N.Sides > 3)
						{
							throw new InvalidOperationException("Chọn biên trái, phải hoặc cả hai.");
						}
						bool flag = (oFGB49tkO5N.Sides & 1) != 0;
						bool flag2 = (oFGB49tkO5N.Sides & 2) != 0;
						double num3 = ((!flag) ? 0.0 : oFGB49tkO5N.LeftLength);
						double num4 = ((!flag2) ? 0.0 : oFGB49tkO5N.RightLength);
						if (flag)
						{
							sXtNikWK52h(num3, "Chiều dài biên trái");
						}
						if (flag2)
						{
							sXtNikWK52h(num4, "Chiều dài biên phải");
						}
						if (!(num3 + num4 < num2 - num))
						{
							throw new InvalidOperationException("Hai biên chiếm hết vùng. Cần chừa chiều dài mid dương.");
						}
						List<(double, double, double, double)> list = new List<(double, double, double, double)>();
						if (flag)
						{
							list.Add((num, num + num3, oFGB49tkO5N.LeftDiameter, oFGB49tkO5N.LeftSpacing));
						}
						list.Add((num + num3, num2 - num4, oFGB49tkO5N.MidDiameter, oFGB49tkO5N.MidSpacing));
						if (flag2)
						{
							list.Add((num2 - num4, num2, oFGB49tkO5N.RightDiameter, oFGB49tkO5N.RightSpacing));
						}
						for (int num5 = 0; num5 < list.Count; num5++)
						{
							(double, double, double, double) tuple = list[num5];
							sXtNikWK52h(tuple.Item3, "Đường kính vùng");
							if ((num5 == 0) & flag)
							{
								AxhB4jEt7Sq = "A";
							}
							else
							{
								AxhB4jEt7Sq = ((!((num5 == list.Count - 1) & flag2)) ? "mid" : "B");
							}
							double num6 = layout.Cover + tuple.Item3 / 2.0;
							double num7 = tuple.Item1 + ((num5 != 0) ? (clearMin / 2.0 + tuple.Item3 / 2.0) : num6);
							double num8 = tuple.Item2 - ((num5 != list.Count - 1) ? (clearMin / 2.0 + tuple.Item3 / 2.0) : num6);
							int count = Count(num8 - num7, tuple.Item4);
							T6yB4MOHDlb(num7, num8, npNB4mOFbD0 + num6, count, tuple.Item3, cross: false);
							T6yB4MOHDlb(num7, num8, MGQB4xoQpi9 - num6, count, tuple.Item3, cross: false);
							if (num5 == 0)
							{
								T6yB4MOHDlb(npNB4mOFbD0 + num6, MGQB4xoQpi9 - num6, num7, Count(MGQB4xoQpi9 - npNB4mOFbD0 - 2.0 * num6, tuple.Item4), tuple.Item3, cross: true);
							}
							if (num5 == list.Count - 1)
							{
								T6yB4MOHDlb(npNB4mOFbD0 + num6, MGQB4xoQpi9 - num6, num8, Count(MGQB4xoQpi9 - npNB4mOFbD0 - 2.0 * num6, tuple.Item4), tuple.Item3, cross: true);
							}
						}
					}
					else
					{
						sXtNikWK52h(oFGB49tkO5N.Diameter, "Đường kính");
						double num9 = layout.Cover + oFGB49tkO5N.Diameter / 2.0;
						int count2 = ((oFGB49tkO5N.Mode != 0) ? Count(num2 - num - 2.0 * num9, oFGB49tkO5N.Spacing) : oFGB49tkO5N.AlongCount);
						int count3 = ((oFGB49tkO5N.Mode != 0) ? Count(MGQB4xoQpi9 - npNB4mOFbD0 - 2.0 * num9, oFGB49tkO5N.Spacing) : oFGB49tkO5N.AcrossCount);
						T6yB4MOHDlb(num + num9, num2 - num9, npNB4mOFbD0 + num9, count2, oFGB49tkO5N.Diameter, cross: false);
						T6yB4MOHDlb(num + num9, num2 - num9, MGQB4xoQpi9 - num9, count2, oFGB49tkO5N.Diameter, cross: false);
						T6yB4MOHDlb(npNB4mOFbD0 + num9, MGQB4xoQpi9 - num9, num + num9, count3, oFGB49tkO5N.Diameter, cross: true);
						T6yB4MOHDlb(npNB4mOFbD0 + num9, MGQB4xoQpi9 - num9, num2 - num9, count3, oFGB49tkO5N.Diameter, cross: true);
					}
					continue;
				}
				throw new InvalidOperationException(oFGB49tkO5N.Name + ": khung vượt ra ngoài bê tông hoặc đi qua lỗ/góc lõm.");
				void T6yB4MOHDlb(double start, double end, double fixedCoord, int num10, double dia, bool cross)
				{
					if (!(end > start) || num10 < 2 || num10 > 2000)
					{
						throw new InvalidOperationException("Vùng quá hẹp hoặc số cây mỗi cạnh phải từ 2 đến 2000.");
					}
					if (MGQB4xoQpi9 - npNB4mOFbD0 <= 2.0 * layout.Cover + dia)
					{
						throw new InvalidOperationException("Bề rộng vùng không đủ lớp bảo vệ.");
					}
					for (int i = 0; i < num10; i++)
					{
						double num11 = start + (end - start) * (double)i / (double)(num10 - 1);
						double num12 = ((!cross) ? num11 : fixedCoord);
						double num13 = (cross ? num11 : fixedCoord);
						SectionBar ndNB4cEMZHh = new SectionBar((!oFGB49tkO5N.AlongY) ? num12 : num13, oFGB49tkO5N.AlongY ? num12 : num13, dia);
						if (!C32B4ia3fwx.Any((PlacedSectionBar p) => !(Math.Abs(p.Bar.X - ndNB4cEMZHh.X) >= 1E-05) && Math.Abs(p.Bar.Y - ndNB4cEMZHh.Y) < 1E-05))
						{
							C32B4ia3fwx.Add(new PlacedSectionBar
							{
								Bar = ndNB4cEMZHh,
								Group = tscB4eOdpR8,
								Zone = AxhB4jEt7Sq
							});
						}
					}
					if (C32B4ia3fwx.Count > 10000)
					{
						throw new InvalidOperationException("Quá nhiều thanh; tăng khoảng cách hoặc giảm số cây.");
					}
				}
			}
			return C32B4ia3fwx;
		}
		throw new InvalidOperationException("Pick hai góc và lưu ít nhất một vùng chữ nhật.");
	}

	private static int Count(double span, double spacing)
	{
		sXtNikWK52h(spacing, "Khoảng cách");
		sXtNikWK52h(span, "Chiều dài rải thép sau trừ bảo vệ/đoạn chuyển tiếp");
		double num = Math.Ceiling(span / spacing) + 1.0;
		if (num > 2000.0)
		{
			throw new InvalidOperationException("Khoảng cách quá nhỏ.");
		}
		return Math.Max(2, (int)num);
	}

	internal static bool QJ5pY56qAb7g715W5Gvm()
	{
		return T6JM6I6qkxupwAcg6Wcy == null;
	}
}
