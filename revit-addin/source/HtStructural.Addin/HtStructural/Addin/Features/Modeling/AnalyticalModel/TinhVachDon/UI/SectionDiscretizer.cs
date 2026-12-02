using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class SectionDiscretizer
{
	internal static object Ve31Ta6OphQMAavFBnQH;

	public static DiscretizedSection oP8NLHGeyi6(WallSectionModelInput wallSectionModelInput_0)
	{
		List<double[]> list = new List<double[]>();
		List<double[]> list2 = new List<double[]>();
		List<double[]> list3 = new List<double[]>();
		List<double[]> list4 = new List<double[]>();
		List<double[]> list5 = new List<double[]>();
		List<List<(double, double)>> list6 = new List<List<(double, double)>>();
		List<ISectionRegion> list7 = wallSectionModelInput_0.Regions.Where((ISectionRegion r) => r.IsHole).ToList();
		foreach (ISectionRegion region in wallSectionModelInput_0.Regions)
		{
			if (region.IsHole)
			{
				continue;
			}
			RegionFiberGrid regionFiberGrid2 = region.Grid(wallSectionModelInput_0.MeshDx, wallSectionModelInput_0.MeshDy, wallSectionModelInput_0.UseGauss2x2);
			double[] x = regionFiberGrid2.X;
			double[] y = regionFiberGrid2.Y;
			double[] a = regionFiberGrid2.A;
			double[] ix = regionFiberGrid2.Ix;
			double[] iy = regionFiberGrid2.Iy;
			if (wallSectionModelInput_0.DedupeOverlap && list6.Count > 0)
			{
				bool[] array = new bool[x.Length];
				for (int num = 0; num < x.Length; num++)
				{
					array[num] = true;
				}
				foreach (List<(double, double)> item in list6)
				{
					for (int num2 = 0; num2 < x.Length; num2++)
					{
						if (array[num2] && PointInPolygonHelper.VmnNU708KaI(x[num2], y[num2], item))
						{
							array[num2] = false;
						}
					}
				}
				Filter(array, ref x, ref y, ref a, ref ix, ref iy);
			}
			if (list7.Count > 0)
			{
				bool[] array2 = new bool[x.Length];
				for (int num3 = 0; num3 < x.Length; num3++)
				{
					array2[num3] = true;
				}
				foreach (ISectionRegion item2 in list7)
				{
					List<(double, double)> list_ = item2.Polygon();
					for (int num4 = 0; num4 < x.Length; num4++)
					{
						if (array2[num4] && PointInPolygonHelper.VmnNU708KaI(x[num4], y[num4], list_))
						{
							array2[num4] = false;
						}
					}
				}
				Filter(array2, ref x, ref y, ref a, ref ix, ref iy);
			}
			list6.Add(region.Polygon());
			list.Add(x);
			list2.Add(y);
			list3.Add(a);
			list4.Add(ix);
			list5.Add(iy);
		}
		if (list.Count != 0)
		{
			double[] array3 = list.SelectMany((double[] result) => result).ToArray();
			double[] array4 = list2.SelectMany((double[] result) => result).ToArray();
			double[] array5 = list3.SelectMany((double[] result) => result).ToArray();
			double[] cIx = list4.SelectMany((double[] result) => result).ToArray();
			double[] cIy = list5.SelectMany((double[] result) => result).ToArray();
			double[] array6 = wallSectionModelInput_0.Bars.Select((SectionBar b) => b.X).ToArray();
			double[] array7 = wallSectionModelInput_0.Bars.Select((SectionBar b) => b.Y).ToArray();
			double[] array8 = wallSectionModelInput_0.Bars.Select((SectionBar b) => b.Area).ToArray();
			double num5 = array5.Sum();
			if (num5 > 0.0)
			{
				double iQPBKFWhLrN = 0.0;
				double vrIBKYtyRHO = 0.0;
				for (int num6 = 0; num6 < array5.Length; num6++)
				{
					iQPBKFWhLrN += array5[num6] * array3[num6];
					vrIBKYtyRHO += array5[num6] * array4[num6];
				}
				iQPBKFWhLrN /= num5;
				vrIBKYtyRHO /= num5;
				for (int num7 = 0; num7 < array3.Length; num7++)
				{
					array3[num7] -= iQPBKFWhLrN;
					array4[num7] -= vrIBKYtyRHO;
				}
				for (int num8 = 0; num8 < array6.Length; num8++)
				{
					array6[num8] -= iQPBKFWhLrN;
					array7[num8] -= vrIBKYtyRHO;
				}
				List<List<(double, double)>> list8 = new List<List<(double, double)>>();
				foreach (ISectionRegion item3 in wallSectionModelInput_0.Regions.Where((ISectionRegion r) => !r.IsHole))
				{
					list8.Add((from pt in item3.Polygon()
						select (pt.X - iQPBKFWhLrN, pt.Y - vrIBKYtyRHO)).ToList());
				}
				List<List<(double, double)>> list9 = new List<List<(double, double)>>();
				foreach (ISectionRegion item4 in list7)
				{
					list9.Add((from pt in item4.Polygon()
						select (pt.X - iQPBKFWhLrN, pt.Y - vrIBKYtyRHO)).ToList());
				}
				return new DiscretizedSection
				{
					Cx = array3,
					Cy = array4,
					Ca = array5,
					CIx = cIx,
					CIy = cIy,
					Sx = array6,
					Sy = array7,
					Sa = array8,
					Xc = iQPBKFWhLrN,
					Yc = vrIBKYtyRHO,
					Ag = num5,
					As = array8.Sum(),
					Outlines = list8,
					Holes = list9,
					SpacingEdges = (wallSectionModelInput_0.Regions.All((ISectionRegion r) => r is RectangularRegion && !r.IsHole) ? (from e in EdgeRebarLayoutGenerator.eFPNibZH82w(wallSectionModelInput_0.Regions.Cast<RectangularRegion>().ToList())
						select new SectionEdge
						{
							A = new Vec2(e.A.X - iQPBKFWhLrN, e.A.Y - vrIBKYtyRHO),
							B = new Vec2(e.B.X - iQPBKFWhLrN, e.B.Y - vrIBKYtyRHO)
						}).ToList() : new List<SectionEdge>())
				};
			}
			throw new Exception("Tổng diện tích bê tông = 0");
		}
		throw new Exception("SectionModel không có vùng bê tông nào");
	}

	private static void Filter(bool[] keep, ref double[] x, ref double[] y, ref double[] a, ref double[] ix, ref double[] iy)
	{
		x = x.Where((double v, int i) => keep[i]).ToArray();
		y = y.Where((double v, int i) => keep[i]).ToArray();
		a = a.Where((double v, int i) => keep[i]).ToArray();
		ix = ix.Where((double v, int i) => keep[i]).ToArray();
		iy = iy.Where((double v, int i) => keep[i]).ToArray();
	}

	internal static bool CS7EPR6Otju67FiZvx4U()
	{
		return Ve31Ta6OphQMAavFBnQH == null;
	}
}
