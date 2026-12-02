using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

internal static class StairSegmentClipHelper
{
	private static bool mUdiFNHkYHJ(ref XYZ xyz_0, ref XYZ xyz_1, List<(double, double, double, double)> list_0, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_0.DistanceTo(xyz_1);
		if (num >= 1E-06)
		{
			XYZ xYZ = (xyz_1 - xyz_0) / num;
			double num2 = xYZ.DotProduct(xyz_2);
			if (Math.Abs(num2) >= 0.001)
			{
				double num3 = 0.0;
				double num4 = num;
				foreach (var item in list_0)
				{
					if (Q29iFTG9BrT(xyz_0 + xYZ * num3, item))
					{
						double num5 = (xyz_0 + xYZ * num3).DotProduct(xyz_2);
						double val = ((num2 <= 0.0) ? ((item.Item1 - 0.016404199475065617 - num5) / num2) : ((item.Item2 + 0.016404199475065617 - num5) / num2));
						num3 += Math.Max(0.0, val);
					}
					if (Q29iFTG9BrT(xyz_0 + xYZ * num4, item))
					{
						double num6 = (xyz_0 + xYZ * num4).DotProduct(xyz_2);
						double val2 = ((num2 <= 0.0) ? ((num6 - (item.Item2 + 0.016404199475065617)) / num2) : ((num6 - (item.Item1 - 0.016404199475065617)) / num2));
						num4 -= Math.Max(0.0, val2);
					}
				}
				if (num4 - num3 >= 0.09842519685039369)
				{
					XYZ xYZ2 = xyz_0 + xYZ * num3;
					xyz_1 = xyz_0 + xYZ * num4;
					xyz_0 = xYZ2;
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
		bool Q29iFTG9BrT(XYZ xYZ3, (double, double, double, double) valueTuple_0)
		{
			double num7 = xYZ3.DotProduct(xyz_2);
			double num8 = xYZ3.DotProduct(xyz_3);
			if (num7 < valueTuple_0.Item1 - 0.016404199475065617 || !(num7 <= valueTuple_0.Item2 + 0.016404199475065617) || !(num8 >= valueTuple_0.Item3 - 0.016404199475065617))
			{
				return false;
			}
			return num8 <= valueTuple_0.Item4 + 0.016404199475065617;
		}
	}

	public static List<StairRebarPathInfo> eJtiFcoKDyw(StairDetailingViewModel stairDetailingViewModel_0, IEnumerable<StairRebarLine> ienumerable_0, double double_0, double double_1, double double_2)
	{
		List<StairRebarPathInfo> list = new List<StairRebarPathInfo>();
		List<(StairRebarLine, Curve, string, bool, double)> list2 = new List<(StairRebarLine, Curve, string, bool, double)>();
		foreach (StairRebarLine item7 in ienumerable_0)
		{
			if (!item7.IsEnabled || item7.Curves == null || !item7.Curves.Any())
			{
				continue;
			}
			XYZ xYZ = item7.ViewUp ?? XYZ.BasisZ;
			XYZ source = item7.ViewNormal ?? XYZ.BasisY;
			XYZ source2 = xYZ.CrossProduct(source).Normalize();
			double num = 1.6404199475065615;
			double num2 = 125.0 / 381.0;
			foreach (Curve curf in item7.Curves)
			{
				bool flag = Math.Abs((curf.GetEndPoint(1) - curf.GetEndPoint(0)).Normalize().DotProduct(XYZ.BasisZ)) > 0.8;
				if (!(curf.Length < ((!flag) ? num : num2)))
				{
					string item = stairDetailingViewModel_0.voCHA6ZZHuF(item7.SectionIndex, curf);
					double item2 = curf.Evaluate(0.5, normalized: true).DotProduct(source2);
					list2.Add((item7, curf, item, flag, item2));
				}
			}
		}
		List<(StairRebarLine, Curve, string, bool, double)> list3 = list2.Where(((StairRebarLine item, Curve curve, string segType, bool isVertical, double xProj) c) => !c.isVertical).ToList();
		List<(StairRebarLine, Curve, string, double, double, double, double)> aaMR4dSrrmx = new List<(StairRebarLine, Curve, string, double, double, double, double)>();
		foreach (var item8 in list2.Where(((StairRebarLine item, Curve curve, string segType, bool isVertical, double xProj) c) => c.isVertical))
		{
			StairRebarSegment stairRebarSegment2 = stairDetailingViewModel_0.diYHA27aokA(item8.Item1.SectionIndex, item8.Item1.IsTop, item8.Item2);
			if (stairRebarSegment2 != null && stairRebarSegment2.IsEnabled)
			{
				XYZ xYZ2 = (item8.Item1.ViewUp ?? XYZ.BasisZ).Normalize();
				XYZ source3 = item8.Item1.ViewNormal ?? XYZ.BasisY;
				XYZ source4 = xYZ2.CrossProduct(source3).Normalize();
				XYZ xYZ3 = stairDetailingViewModel_0.znZHk6FxDje(item8.Item1, item8.Item2);
				XYZ xYZ4 = item8.Item2.GetEndPoint(0) + xYZ3;
				XYZ xYZ5 = item8.Item2.GetEndPoint(1) + xYZ3;
				XYZ xyz_ = (xYZ5 - xYZ4).Normalize();
				XYZ xYZ6 = stairDetailingViewModel_0.EqMHApY0xlp(item8.Item1.SectionIndex, (xYZ4 + xYZ5) / 2.0, xyz_);
				double item3 = ((xYZ6 == null) ? 0.0 : ((double)Math.Sign(xYZ6.DotProduct(source4))));
				aaMR4dSrrmx.Add((item8.Item1, item8.Item2, item8.Item3, ((xYZ4 + xYZ5) / 2.0).DotProduct(source4), item3, Math.Min(xYZ4.DotProduct(xYZ2), xYZ5.DotProduct(xYZ2)), Math.Max(xYZ4.DotProduct(xYZ2), xYZ5.DotProduct(xYZ2))));
			}
		}
		List<List<int>> list4 = new List<List<int>>();
		foreach (int item9 in from i in Enumerable.Range(0, aaMR4dSrrmx.Count)
			orderby aaMR4dSrrmx[i].Item4
			select i)
		{
			List<int> list5 = list4.LastOrDefault();
			if (list5 == null || !(aaMR4dSrrmx[item9].Item4 - aaMR4dSrrmx[list5[list5.Count - 1]].Item4 < 1.1482939632545932))
			{
				list4.Add(new List<int> { item9 });
			}
			else
			{
				list5.Add(item9);
			}
		}
		List<(double, double, double, double)> list6 = new List<(double, double, double, double)>();
		foreach (List<int> item10 in list4)
		{
			list6.Add((item10.Min((int i) => aaMR4dSrrmx[i].Item4), item10.Max((int i) => aaMR4dSrrmx[i].Item4), item10.Min((int i) => aaMR4dSrrmx[i].Item6), item10.Max((int i) => aaMR4dSrrmx[i].Item7)));
			double EqeRoefkqfM = item10.Average((int i) => aaMR4dSrrmx[i].Item4);
			List<int> list7 = item10.Where((int i) =>
			{
				if (!(aaMR4dSrrmx[i].Item5 <= 0.0))
				{
					return true;
				}
				return aaMR4dSrrmx[i].Item5 == 0.0 && aaMR4dSrrmx[i].Item4 <= EqeRoefkqfM;
			}).ToList();
			List<int> list8 = item10.Except(list7).ToList();
			List<int>[] array = new List<int>[2] { list7, list8 };
			foreach (List<int> list9 in array)
			{
				if (list9.Count != 0)
				{
					int index = ((list9 != list7) ? list9.OrderByDescending((int i) => aaMR4dSrrmx[i].Item4).First() : list9.OrderBy((int i) => aaMR4dSrrmx[i].Item4).First());
					(StairRebarLine, Curve, string, double, double, double, double) tuple = aaMR4dSrrmx[index];
					double num4 = list9.Min((int i) => aaMR4dSrrmx[i].Item6);
					double num5 = list9.Max((int i) => aaMR4dSrrmx[i].Item7);
					XYZ xYZ7 = (tuple.Item1.ViewUp ?? XYZ.BasisZ).Normalize();
					XYZ endPoint = tuple.Item2.GetEndPoint(0);
					XYZ xYZ8 = endPoint + xYZ7 * (num4 - endPoint.DotProduct(xYZ7));
					XYZ xYZ9 = endPoint + xYZ7 * (num5 - endPoint.DotProduct(xYZ7));
					if (!(xYZ8.DistanceTo(xYZ9) < 125.0 / 381.0))
					{
						Curve item4 = ((!((tuple.Item2.GetEndPoint(1) - endPoint).DotProduct(xYZ7) >= 0.0)) ? Line.CreateBound(xYZ9, xYZ8) : Line.CreateBound(xYZ8, xYZ9));
						list3.Add((tuple.Item1, item4, tuple.Item3, true, tuple.Item4));
					}
				}
			}
		}
		double num6 = ((aaMR4dSrrmx.Count <= 0) ? 0.0 : aaMR4dSrrmx.Average(((StairRebarLine item, Curve curve, string segType, double x, double side, double zMin, double zMax) v) => v.x));
		foreach (var item11 in list3)
		{
			StairRebarLine item5 = item11.Item1;
			Curve item6 = item11.Item2;
			StairRebarSegment stairRebarSegment3 = stairDetailingViewModel_0.diYHA27aokA(item5.SectionIndex, item5.IsTop, item6);
			if (stairRebarSegment3 == null || !stairRebarSegment3.IsEnabled)
			{
				continue;
			}
			try
			{
				XYZ xYZ10 = item5.ViewUp ?? XYZ.BasisZ;
				XYZ xYZ11 = item5.ViewNormal ?? XYZ.BasisY;
				XYZ xYZ12 = xYZ10.CrossProduct(xYZ11).Normalize();
				XYZ xYZ13;
				XYZ xYZ14;
				double num7;
				if (item5.WidthEdgeStart == null || item5.WidthEdgeEnd == null)
				{
					xYZ13 = xYZ11;
					xYZ14 = item6.Evaluate(0.5, normalized: true);
					num7 = item5.SectionWidth / 304.8 - 2.0 * double_0;
				}
				else
				{
					xYZ13 = (item5.WidthEdgeEnd - item5.WidthEdgeStart).Normalize();
					xYZ14 = (item5.WidthEdgeStart + item5.WidthEdgeEnd) / 2.0;
					num7 = item5.WidthEdgeStart.DistanceTo(item5.WidthEdgeEnd) - 2.0 * double_0;
				}
				XYZ xYZ15 = (item6.GetEndPoint(1) - item6.GetEndPoint(0)).Normalize();
				double num8 = 0.5 * double_1 + 0.5 * double_2;
				if (stairRebarSegment3.FcuHtfkOy1Y(item6, out var xyz_2, out var xyz_3))
				{
					XYZ xYZ16 = stairDetailingViewModel_0.znZHk6FxDje(item5, item6);
					xyz_2 += xYZ16;
					xyz_3 += xYZ16;
					if (item11.Item4 || list6.Count <= 0)
					{
						goto IL_09e1;
					}
					XYZ xYZ17 = (item5.ViewUp ?? XYZ.BasisZ).Normalize();
					XYZ xyz_4 = xYZ17.CrossProduct(item5.ViewNormal ?? XYZ.BasisY).Normalize();
					if (mUdiFNHkYHJ(ref xyz_2, ref xyz_3, list6, xyz_4, xYZ17))
					{
						goto IL_09e1;
					}
				}
				continue;
				IL_09e1:
				XYZ xYZ18 = stairDetailingViewModel_0.EqMHApY0xlp(item5.SectionIndex, (xyz_2 + xyz_3) / 2.0, xYZ15);
				XYZ xYZ20;
				if (xYZ18 == null)
				{
					if (!item11.Item4)
					{
						XYZ xYZ19 = xYZ15.CrossProduct(xYZ13).Normalize();
						if (!(xYZ19.DotProduct(XYZ.BasisZ) >= 0.0))
						{
							xYZ19 = -xYZ19;
						}
						xYZ20 = ((!item5.IsTop) ? 1.0 : (-1.0)) * xYZ19 * num8;
					}
					else
					{
						xYZ20 = ((!(item11.Item5 < num6)) ? (-1.0) : 1.0) * xYZ12 * num8;
					}
				}
				else
				{
					xYZ20 = xYZ18 * num8;
				}
				XYZ xYZ21 = xyz_2;
				XYZ xYZ22 = xYZ21 + xYZ20;
				double num9 = xYZ21.DotProduct(xYZ11);
				double num10 = xYZ14.DotProduct(xYZ11);
				xYZ22 += xYZ11 * (num10 - num9);
				XYZ xYZ23 = xYZ22 - xYZ13 * (num7 / 2.0);
				XYZ xYZ24 = xYZ22 + xYZ13 * (num7 / 2.0);
				bool isMerged = false;
				StairDirectionRange stairDirectionRange = stairDetailingViewModel_0.eCMHAWb8PX1(stairRebarSegment3);
				if (stairDirectionRange?.Dir != null && Math.Abs(stairDirectionRange.Dir.DotProduct(xYZ13)) > 0.9 && stairDirectionRange.SMax - stairDirectionRange.SMin > 2.0 * double_0 + 0.05)
				{
					double num11 = xYZ22.DotProduct(stairDirectionRange.Dir);
					xYZ23 = xYZ22 + stairDirectionRange.Dir * (stairDirectionRange.SMin + double_0 - num11);
					xYZ24 = xYZ22 + stairDirectionRange.Dir * (stairDirectionRange.SMax - double_0 - num11);
					isMerged = true;
				}
				XYZ xYZ25 = xYZ15;
				if (!(Math.Abs(xYZ15.DotProduct(xYZ13)) <= 0.7))
				{
					xYZ25 = xYZ11;
					if (Math.Abs(xYZ11.DotProduct(xYZ13)) > 0.7)
					{
						xYZ25 = xYZ15.CrossProduct(XYZ.BasisZ).Normalize();
						if (xYZ25.GetLength() < 0.01)
						{
							xYZ25 = XYZ.BasisX;
						}
					}
				}
				if (xYZ23.DistanceTo(xYZ24) >= 0.05)
				{
					list.Add(new StairRebarPathInfo
					{
						Source = item5,
						MainCurve = item6,
						SegType = item11.Item3,
						IsVertical = item11.Item4,
						P1 = xYZ23,
						P2 = xYZ24,
						PathDir = xYZ15,
						PathLength = xyz_2.DistanceTo(xyz_3),
						RebarNormal = xYZ25,
						IsMerged = isMerged,
						Segment = stairRebarSegment3
					});
				}
			}
			catch
			{
			}
		}
		return list;
	}
}
