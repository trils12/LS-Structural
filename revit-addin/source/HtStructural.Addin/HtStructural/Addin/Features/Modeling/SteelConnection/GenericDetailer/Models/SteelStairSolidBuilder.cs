using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class SteelStairSolidBuilder
{
	public enum BentShape
	{
		LBottom,
		LTop,
		C
	}

	private static object dk6mShQPhGN8OUTZHXy4;

	public static double afMe4tVOKpm(MemberAxisFrame memberAxisFrame_0, V3 v3_0)
	{
		if (!(V3.Dot(memberAxisFrame_0.U, v3_0) < 0.0))
		{
			return 1.0;
		}
		return -1.0;
	}

	public static List<List<V2>> z3Fe4zgvk1U(SteelStairProfileReference steelStairProfileReference_0, double double_0, bool bool_0, double double_1 = 0.0)
	{
		ProfileOutline2D profileOutline2D2 = StairProfileSectionReader.Outline(steelStairProfileReference_0, double_0, double_1);
		double num = ((double_1 <= 0.0) ? Math.Max(1.0, steelStairProfileReference_0?.SectionHeightMm ?? 100.0) : double_1);
		double gHFJcmctNGo = ((!bool_0) ? 0.0 : ((0.0 - num) / 2.0));
		List<List<V2>> list = new List<List<V2>>();
		if (!profileOutline2D2.IsCircular)
		{
			foreach (List<Point> loop in profileOutline2D2.Loops)
			{
				list.Add(loop.Select((Point p) => new V2(p.X, p.Y + gHFJcmctNGo)).ToList());
			}
			return list;
		}
		list.Add((from p in SolidPrimitiveBuilder.Circle(profileOutline2D2.OuterRadius, 20)
			select new V2(p.X, p.Y + gHFJcmctNGo)).ToList());
		if (profileOutline2D2.InnerRadius > 1E-06)
		{
			list.Add((from p in SolidPrimitiveBuilder.Circle(profileOutline2D2.InnerRadius, 20)
				select new V2(p.X, p.Y + gHFJcmctNGo)).ToList());
		}
		return list;
	}

	public static PartSolid g44eoVptfPZ(MemberAxisFrame memberAxisFrame_0, SteelStairProfileReference steelStairProfileReference_0, double double_0, bool bool_0, double double_1, double double_2)
	{
		List<List<V2>> list_ = z3Fe4zgvk1U(steelStairProfileReference_0, double_0, bool_0);
		return DAfeonShYH1(memberAxisFrame_0.BGOe4FIcZe2(), list_, double_1, double_2);
	}

	public static PartSolid DAfeonShYH1(PlaneFrame planeFrame_0, List<List<V2>> list_0, double double_0, double double_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new PartSolid();
		}
		if (list_0.Count < 2 || list_0[0].Count != list_0[1].Count)
		{
			return SolidPrimitiveBuilder.seOTDVidMBm(planeFrame_0, list_0[0], double_0, double_1, (list_0[0].Count > 8) ? 1 : 0);
		}
		return SolidPrimitiveBuilder.MDlTDnj55w0(planeFrame_0, list_0[0], list_0[1], double_0, double_1, list_0[0].Count > 8);
	}

	public static List<PartSolid> yOfeosM9Wx7(MemberAxisFrame memberAxisFrame_0, SteelStairProfileReference steelStairProfileReference_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		List<PartSolid> list = new List<PartSolid>();
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = memberAxisFrame_0.BGOe4FIcZe2();
		SteelStairSectionKind steelStairSectionKind = steelStairProfileReference_0?.SectionKind ?? SteelStairSectionKind.Rectangle;
		double num = Math.Max(1.0, steelStairProfileReference_0?.SectionWidthMm ?? 100.0);
		double num2 = Math.Max(1.0, steelStairProfileReference_0?.SectionHeightMm ?? 100.0);
		double num3 = Math.Max(1.0, Math.Min((steelStairProfileReference_0 != null && !(steelStairProfileReference_0.WebThicknessMm <= 0.0)) ? steelStairProfileReference_0.WebThicknessMm : (num * 0.08), num * 0.45));
		double num4 = Math.Max(1.0, Math.Min((steelStairProfileReference_0 != null && !(steelStairProfileReference_0.FlangeThicknessMm <= 0.0)) ? steelStairProfileReference_0.FlangeThicknessMm : (num2 * 0.08), num2 * 0.45));
		if (steelStairSectionKind == SteelStairSectionKind.IShape || steelStairSectionKind == SteelStairSectionKind.Channel)
		{
			double double_5;
			double double_6;
			if (steelStairSectionKind != SteelStairSectionKind.IShape)
			{
				double num5 = (0.0 - num) / 2.0 * ((double_0 < 0.0) ? (-1.0) : 1.0);
				double val = num5 + num3 * ((double_0 < 0.0) ? (-1.0) : 1.0);
				double_5 = Math.Min(num5, val);
				double_6 = Math.Max(num5, val);
			}
			else
			{
				double_5 = (0.0 - num3) / 2.0;
				double_6 = num3 / 2.0;
			}
			list.Add(SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, r9xeolAS6Cv(double_5, 0.0 - num2 + num4, double_6, 0.0 - num4), double_1, double_2));
			double num6 = double_1 + Math.Max(0.0, double_3);
			double num7 = double_2 - Math.Max(0.0, double_4);
			if (!(num7 - num6 <= 1.0))
			{
				list.Add(SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, r9xeolAS6Cv((0.0 - num) / 2.0, 0.0 - num4, num / 2.0, 0.0), num6, num7));
				list.Add(SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, r9xeolAS6Cv((0.0 - num) / 2.0, 0.0 - num2, num / 2.0, 0.0 - num2 + num4), num6, num7));
			}
			return list;
		}
		list.Add(g44eoVptfPZ(memberAxisFrame_0, steelStairProfileReference_0, double_0, bool_0: true, double_1 + double_3, double_2 - double_4));
		return list;
	}

	public static List<V2> htteoHTZ6I8(BentShape bentShape_0, double double_0, double double_1, double double_2, double double_3, double double_4, out List<bool> list_0)
	{
		double s = ((double_4 < 0.0) ? (-1.0) : 1.0);
		double num = (0.0 - double_1) / 2.0 * s;
		double num2 = double_3 + double_2;
		List<V2> yklJcNIVJQg = new List<V2>();
		List<bool> FUKJccCVRXk = new List<bool>();
		bool num3 = bentShape_0 == BentShape.LBottom || bentShape_0 == BentShape.C;
		bool flag;
		if (!(flag = bentShape_0 == BentShape.LTop || bentShape_0 == BentShape.C))
		{
			wTFeojIWfck(new V2(num, 0.0), bool_0: false);
		}
		else
		{
			wTFeojIWfck(new V2(double_1 / 2.0 * s, 0.0), bool_0: false);
			kgaeoNZKnNW(num + num2 * s, 0.0 - num2, num2, Math.PI / 2.0, Math.PI, bool_0: false);
		}
		if (!num3)
		{
			wTFeojIWfck(new V2(num, 0.0 - double_0), bool_0: true);
			wTFeojIWfck(new V2(num + double_2 * s, 0.0 - double_0), bool_0: false);
		}
		else
		{
			kgaeoNZKnNW(num + num2 * s, 0.0 - double_0 + num2, num2, Math.PI, 4.71238898038469, bool_0: false);
			wTFeojIWfck(new V2(double_1 / 2.0 * s, 0.0 - double_0), bool_0: true);
			wTFeojIWfck(new V2(double_1 / 2.0 * s, 0.0 - double_0 + double_2), bool_0: false);
			kgaeoNZKnNW(num + num2 * s, 0.0 - double_0 + num2, double_3, 4.71238898038469, Math.PI, bool_0: false);
		}
		if (!flag)
		{
			wTFeojIWfck(new V2(num + double_2 * s, 0.0), bool_0: true);
		}
		else
		{
			kgaeoNZKnNW(num + num2 * s, 0.0 - num2, double_3, Math.PI, Math.PI / 2.0, bool_0: false);
			wTFeojIWfck(new V2(double_1 / 2.0 * s, 0.0 - double_2), bool_0: true);
		}
		List<V2> list = new List<V2>();
		List<bool> list2 = new List<bool>();
		for (int i = 0; i < yklJcNIVJQg.Count; i++)
		{
			if (list.Count > 0)
			{
				V2 v = list[list.Count - 1];
				if (Math.Abs(v.X - yklJcNIVJQg[i].X) < 1E-06 && Math.Abs(v.Y - yklJcNIVJQg[i].Y) < 1E-06)
				{
					list2[list2.Count - 1] = list2[list2.Count - 1] || FUKJccCVRXk[i];
					continue;
				}
			}
			list.Add(yklJcNIVJQg[i]);
			list2.Add(FUKJccCVRXk[i]);
		}
		list_0 = list2;
		return list;
		void kgaeoNZKnNW(double num7, double num9, double num8, double num5, double num6, bool bool_0)
		{
			for (int j = 0; j <= 4; j++)
			{
				double num4 = num5 + (num6 - num5) * (double)j / 4.0;
				wTFeojIWfck(new V2(num7 + num8 * Math.Cos(num4) * s, num9 + num8 * Math.Sin(num4)), (j == 4) & bool_0);
			}
		}
		void wTFeojIWfck(V2 v2_0, bool bool_0)
		{
			yklJcNIVJQg.Add(v2_0);
			FUKJccCVRXk.Add(bool_0);
		}
	}

	public static PartSolid GLZeoUxURno(PlaneFrame planeFrame_0, List<V2> list_0, List<bool> list_1, double double_0, double double_1)
	{
		PartSolid partSolid = new PartSolid();
		if (list_0 == null || list_0.Count < 3 || !(Math.Abs(double_1 - double_0) >= 1E-06))
		{
			return partSolid;
		}
		if (!(double_1 >= double_0))
		{
			double num = double_0;
			double_0 = double_1;
			double_1 = num;
		}
		List<V2> list = new List<V2>(list_0);
		List<bool> list2 = new List<bool>(list_1 ?? Enumerable.Repeat(element: true, list_0.Count));
		while (list2.Count < list.Count)
		{
			list2.Add(item: true);
		}
		if (!(Polygon2DUtils.n5STJxCdkEP(list) >= 0.0))
		{
			int count = list.Count;
			list.Reverse();
			List<bool> list3 = new List<bool>(new bool[count]);
			for (int i = 0; i < count; i++)
			{
				list3[(count - 2 - i + count) % count] = list2[i];
			}
			list2 = list3;
		}
		int count2 = list.Count;
		List<V3> list4 = list.Select((V2 p) => planeFrame_0.MI8TJL3O5W3(p, double_0)).ToList();
		List<V3> list5 = list.Select((V2 p) => planeFrame_0.MI8TJL3O5W3(p, double_1)).ToList();
		List<V3> list6 = new List<V3>(list4);
		list6.Reverse();
		partSolid.vMZTJ2S4Chp(list6);
		partSolid.vMZTJ2S4Chp(new List<V3>(list5));
		for (int num2 = 0; num2 < count2; num2++)
		{
			int index = (num2 + 1) % count2;
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list4[num2],
				list4[index],
				list5[index],
				list5[num2]
			}, (!list2[num2]) ? 1 : 0);
		}
		return partSolid;
	}

	public static List<V2> GK0eoLgYwRs(BentShape bentShape_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double num = ((double_4 < 0.0) ? (-1.0) : 1.0);
		double num2 = (0.0 - double_1) / 2.0 * num;
		double double_5 = ((bentShape_0 != BentShape.LTop && bentShape_0 != BentShape.C) ? 0.0 : (0.0 - (double_2 + double_3)));
		double double_6 = ((bentShape_0 != BentShape.LBottom && bentShape_0 != BentShape.C) ? (0.0 - double_0) : (0.0 - double_0 + double_2 + double_3));
		return r9xeolAS6Cv(Math.Min(num2, num2 + double_2 * num), double_6, Math.Max(num2, num2 + double_2 * num), double_5);
	}

	public static List<PartSolid> VkWeoCRxXna(MemberAxisFrame memberAxisFrame_0, BentShape bentShape_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		List<PartSolid> list = new List<PartSolid>();
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = memberAxisFrame_0.BGOe4FIcZe2();
		List<V2> list_ = htteoHTZ6I8(bentShape_0, double_0, double_1, double_2, double_3, double_4, out var list_2);
		double num = double_5 + Math.Max(0.0, double_7);
		double num2 = double_6 - Math.Max(0.0, double_8);
		if (!(num2 - num <= 1.0))
		{
			list.Add(GLZeoUxURno(gLyLilTJsDWwSNMTopQU_, list_, list_2, num, num2));
		}
		List<V2> ilist_ = GK0eoLgYwRs(bentShape_0, double_0, double_1, double_2, double_3, double_4);
		if (!(double_7 <= 0.5))
		{
			list.Add(SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, ilist_, double_5, Math.Min(num, double_6)));
		}
		if (double_8 > 0.5)
		{
			list.Add(SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, ilist_, Math.Max(num2, double_5), double_6));
		}
		return list;
	}

	public static List<V2> YD1eoiGFfNw(double double_0, double double_1, double double_2, double double_3, out List<bool> list_0)
	{
		double num = double_3 + double_2;
		List<V2> list = new List<V2>();
		list_0 = new List<bool>();
		list.Add(new V2(double_0, 0.0));
		list_0.Add(item: false);
		for (int i = 0; i <= 4; i++)
		{
			double num2 = -Math.PI / 2.0 - Math.PI / 2.0 * (double)i / 4.0;
			list.Add(new V2(num + num * Math.Cos(num2), num + num * Math.Sin(num2)));
			list_0.Add(item: false);
		}
		list.Add(new V2(0.0, double_1));
		list_0.Add(item: true);
		list.Add(new V2(double_2, double_1));
		list_0.Add(item: false);
		for (int j = 0; j <= 4; j++)
		{
			double num3 = Math.PI + Math.PI / 2.0 * (double)j / 4.0;
			list.Add(new V2(num + double_3 * Math.Cos(num3), num + double_3 * Math.Sin(num3)));
			list_0.Add(item: false);
		}
		list.Add(new V2(double_0, double_2));
		list_0.Add(item: true);
		return list;
	}

	public static PartSolid nUieoefo5SP(IList<PlaneFrame> ilist_0, IList<V2> ilist_1)
	{
		PartSolid partSolid = new PartSolid();
		if (ilist_0 == null || ilist_0.Count < 2 || ilist_1 == null || ilist_1.Count < 3)
		{
			return partSolid;
		}
		List<V2> WaeJcH6sNHU = ilist_1.ToList();
		if (!(Polygon2DUtils.n5STJxCdkEP(WaeJcH6sNHU) >= 0.0))
		{
			WaeJcH6sNHU.Reverse();
		}
		int count = WaeJcH6sNHU.Count;
		int count2 = ilist_0.Count;
		List<List<V3>> list = ilist_0.Select((PlaneFrame f) => WaeJcH6sNHU.Select((V2 p) => f.MI8TJL3O5W3(p, 0.0)).ToList()).ToList();
		List<V3> list2 = new List<V3>(list[0]);
		list2.Reverse();
		partSolid.vMZTJ2S4Chp(list2);
		partSolid.vMZTJ2S4Chp(new List<V3>(list[count2 - 1]));
		for (int num = 0; num + 1 < count2; num++)
		{
			for (int num2 = 0; num2 < count; num2++)
			{
				int index = (num2 + 1) % count;
				partSolid.vMZTJ2S4Chp(new List<V3>
				{
					list[num][num2],
					list[num][index],
					list[num + 1][index],
					list[num + 1][num2]
				}, 1 + num2);
			}
		}
		return partSolid;
	}

	public static List<V2> r9xeolAS6Cv(double double_0, double double_1, double double_2, double double_3)
	{
		return new List<V2>
		{
			new V2(double_0, double_1),
			new V2(double_2, double_1),
			new V2(double_2, double_3),
			new V2(double_0, double_3)
		};
	}

	public static PartSolid Cut(PartSolid solid, V3 normal, double c)
	{
		if (solid == null || solid.Faces.Count == 0)
		{
			return solid ?? new PartSolid();
		}
		double length = normal.Length;
		if (!(length >= 1E-12))
		{
			return solid;
		}
		return SolidPlaneCutter.zEyTD8wlV04(solid, normal / length, c / length, new List<List<V3>>()) ?? new PartSolid();
	}

	public static PartSolid zK4eoMMBFHv(PartSolid partSolid_0, V3 v3_0, V3 v3_1)
	{
		V3 v = v3_1.Normalize();
		return Cut(partSolid_0, v, V3.Dot(v3_0, v));
	}

	public static PartSolid Box(double minX, double minY, double minZ, double maxX, double maxY, double maxZ)
	{
		return SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitX, V3.UnitY), r9xeolAS6Cv(Math.Min(minX, maxX), Math.Min(minY, maxY), Math.Max(minX, maxX), Math.Max(minY, maxY)), Math.Min(minZ, maxZ), Math.Max(minZ, maxZ));
	}

	public static PartSolid Plate(V3 center, V3 dirA, V3 dirB, double a, double b, double t0, double t1)
	{
		return SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(center, dirA, dirB), r9xeolAS6Cv((0.0 - a) / 2.0, (0.0 - b) / 2.0, a / 2.0, b / 2.0), t0, t1);
	}

	public static List<PartSolid> Bolt(V3 bearing, V3 axis, double diameter, double grip)
	{
		V3 v3_ = axis.Normalize();
		SolidPrimitiveBuilder.Iy5TDxU5dOF(diameter, out var double_, out var double_2, out var double_3);
		return new List<PartSolid>
		{
			SolidPrimitiveBuilder.XgITDUWjPEK(bearing, v3_, double_, 0.0 - double_2, 0.0),
			SolidPrimitiveBuilder.FnxTDHwt3cN(bearing, v3_, diameter / 2.0, 0.0, grip + double_3 + Math.Max(3.0, diameter * 0.4), 12),
			SolidPrimitiveBuilder.XgITDUWjPEK(bearing, v3_, double_, grip, grip + double_3)
		};
	}

	public static List<PartSolid> g7teo9xve4E(V3 v3_0, double double_0, double double_1, double double_2)
	{
		SolidPrimitiveBuilder.Iy5TDxU5dOF(double_0, out var double_3, out var _, out var double_5);
		return new List<PartSolid>
		{
			SolidPrimitiveBuilder.FnxTDHwt3cN(v3_0, V3.UnitZ, double_0 / 2.0, 0.0 - double_2 - double_1, double_5 + double_0 * 0.6, 12),
			SolidPrimitiveBuilder.XgITDUWjPEK(v3_0, V3.UnitZ, double_3, 0.0, double_5)
		};
	}

	public static List<V2> ShpeoxyoBUt(double double_0, double double_1, double double_2, double double_3, IList<double[]> ilist_0)
	{
		SortedSet<double> sortedSet = new SortedSet<double> { double_0, double_2 };
		SortedSet<double> sortedSet2 = new SortedSet<double> { double_1, double_3 };
		List<double[]> list = new List<double[]>();
		foreach (double[] item in ilist_0 ?? new List<double[]>())
		{
			double num = Math.Max(double_0, item[0]);
			double num2 = Math.Max(double_1, item[1]);
			double num3 = Math.Min(double_2, item[2]);
			double num4 = Math.Min(double_3, item[3]);
			if (!(num3 - num < 0.5) && !(num4 - num2 < 0.5))
			{
				list.Add(new double[4] { num, num2, num3, num4 });
				sortedSet.Add(num);
				sortedSet.Add(num3);
				sortedSet2.Add(num2);
				sortedSet2.Add(num4);
			}
		}
		int nx;
		int ny;
		bool[,] dNoJcCi9qsW;
		if (list.Count != 0)
		{
			double[] array = sortedSet.ToArray();
			double[] array2 = sortedSet2.ToArray();
			nx = array.Length - 1;
			ny = array2.Length - 1;
			dNoJcCi9qsW = new bool[nx, ny];
			for (int i = 0; i < nx; i++)
			{
				for (int j = 0; j < ny; j++)
				{
					double He3Jce6u21k = (array[i] + array[i + 1]) / 2.0;
					double CCxJclgGmoU = (array2[j] + array2[j + 1]) / 2.0;
					dNoJcCi9qsW[i, j] = !list.Any((double[] c) => !(He3Jce6u21k <= c[0]) && He3Jce6u21k < c[2] && CCxJclgGmoU > c[1] && CCxJclgGmoU < c[3]);
				}
			}
			Dictionary<(int, int), (int, int)> dictionary = new Dictionary<(int, int), (int, int)>();
			for (int num5 = 0; num5 < nx; num5++)
			{
				for (int num6 = 0; num6 < ny; num6++)
				{
					if (dNoJcCi9qsW[num5, num6])
					{
						if (!rVjeocmHsLV(num5, num6 - 1))
						{
							dictionary[(num5, num6)] = (num5 + 1, num6);
						}
						if (!rVjeocmHsLV(num5 + 1, num6))
						{
							dictionary[(num5 + 1, num6)] = (num5 + 1, num6 + 1);
						}
						if (!rVjeocmHsLV(num5, num6 + 1))
						{
							dictionary[(num5 + 1, num6 + 1)] = (num5, num6 + 1);
						}
						if (!rVjeocmHsLV(num5 - 1, num6))
						{
							dictionary[(num5, num6 + 1)] = (num5, num6);
						}
					}
				}
			}
			if (dictionary.Count != 0)
			{
				(int, int) tuple = (from k in dictionary.Keys
					orderby k.Item1, k.Item2
					select k).First();
				List<V2> list2 = new List<V2>();
				(int, int) tuple2 = tuple;
				for (int num7 = 0; num7 < 10000; num7++)
				{
					list2.Add(new V2(array[tuple2.Item1], array2[tuple2.Item2]));
					if (!dictionary.TryGetValue(tuple2, out var value))
					{
						break;
					}
					tuple2 = value;
					(int, int) tuple3 = tuple2;
					(int, int) tuple4 = tuple;
					if (tuple3.Item1 == tuple4.Item1 && tuple3.Item2 == tuple4.Item2)
					{
						break;
					}
				}
				List<V2> list3 = new List<V2>();
				for (int num8 = 0; num8 < list2.Count; num8++)
				{
					V2 v = list2[(num8 - 1 + list2.Count) % list2.Count];
					V2 v2 = list2[num8];
					V2 v3 = list2[(num8 + 1) % list2.Count];
					if (!(Math.Abs(V2.Cross(v2 - v, v3 - v2)) <= 1E-06))
					{
						list3.Add(v2);
					}
				}
				return list3;
			}
			return new List<V2>();
		}
		return r9xeolAS6Cv(double_0, double_1, double_2, double_3);
		bool rVjeocmHsLV(int int_0, int int_1)
		{
			if (int_0 < 0 || int_1 < 0 || int_0 >= nx || int_1 >= ny)
			{
				return false;
			}
			return dNoJcCi9qsW[int_0, int_1];
		}
	}

	public static double EnueomWGrb7(IList<V2> ilist_0)
	{
		return Math.Abs(Polygon2DUtils.n5STJxCdkEP(ilist_0));
	}

	internal static bool jhDrhSQPwEKiaHZcfbYa()
	{
		return dk6mShQPhGN8OUTZHXy4 == null;
	}
}
