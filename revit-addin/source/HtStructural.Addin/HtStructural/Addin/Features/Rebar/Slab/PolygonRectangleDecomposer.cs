using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab;

public static class PolygonRectangleDecomposer
{
	public class Rect
	{
		public double DtN3nFf0Y7O;

		public double Wcj3nY6hSu4;

		public double AtC3ndRtj4Y;

		public double fFM3npBvIlS;

		internal static object DrNNiSr8eOgFRhIfuMmJ;

		public double Width => Wcj3nY6hSu4 - DtN3nFf0Y7O;

		public double Height => fFM3npBvIlS - AtC3ndRtj4Y;

		public bool mJo3nAxvHI6(double double_4 = 0.5)
		{
			if (!(Width >= double_4))
			{
				return true;
			}
			return Height < double_4;
		}

		internal static bool jekkNDr8lg92S4JaWxZx()
		{
			return DrNNiSr8eOgFRhIfuMmJ == null;
		}
	}

	public static List<(double, double)> XcZnpIePf7k(List<List<(double, double)>> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<(double, double)>();
		}
		List<List<(double, double)>> list = new List<List<(double, double)>>();
		foreach (List<(double, double)> item7 in list_0)
		{
			List<(double, double)> list2 = aXCnpSs0l9l(item7);
			if (list2.Count >= 3)
			{
				list.Add(list2);
			}
		}
		if (list.Count != 0)
		{
			if (list.Count != 1)
			{
				try
				{
					List<Solid> list3 = new List<Solid>();
					foreach (List<(double, double)> item8 in list)
					{
						if (!O8enpyLpvD5(item8))
						{
							item8.Reverse();
						}
						List<Curve> list4 = new List<Curve>();
						for (int i = 0; i < item8.Count; i++)
						{
							XYZ xYZ = new XYZ(item8[i].Item1, item8[i].Item2, 0.0);
							XYZ xYZ2 = new XYZ(item8[(i + 1) % item8.Count].Item1, item8[(i + 1) % item8.Count].Item2, 0.0);
							if (!(xYZ.DistanceTo(xYZ2) <= 0.005))
							{
								list4.Add(Line.CreateBound(xYZ, xYZ2));
							}
						}
						if (list4.Count < 3)
						{
							continue;
						}
						bool flag = true;
						for (int j = 0; j < list4.Count; j++)
						{
							Curve curve = list4[j];
							Curve curve2 = list4[(j + 1) % list4.Count];
							if (!(curve.GetEndPoint(1).DistanceTo(curve2.GetEndPoint(0)) <= 0.001))
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							try
							{
								CurveLoop item = CurveLoop.Create(list4);
								Solid item2 = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, XYZ.BasisZ, 1.0);
								list3.Add(item2);
							}
							catch
							{
							}
						}
					}
					if (list3.Count == 0)
					{
						return new List<(double, double)>();
					}
					Solid solid = list3[0];
					for (int k = 1; k < list3.Count; k++)
					{
						try
						{
							solid = BooleanOperationsUtils.ExecuteBooleanOperation(solid, list3[k], BooleanOperationsType.Union);
						}
						catch
						{
						}
					}
					PlanarFace planarFace = null;
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace2 && planarFace2.FaceNormal.IsAlmostEqualTo(XYZ.BasisZ.Negate()))
						{
							planarFace = planarFace2;
							break;
						}
					}
					if (planarFace == null)
					{
						foreach (Face face2 in solid.Faces)
						{
							if (face2 is PlanarFace planarFace3 && planarFace3.FaceNormal.IsAlmostEqualTo(XYZ.BasisZ))
							{
								planarFace = planarFace3;
								break;
							}
						}
					}
					if (planarFace != null)
					{
						EdgeArray edgeArray = null;
						double num = -1.0;
						foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
						{
							double num2 = 0.0;
							foreach (Edge item9 in edgeLoop)
							{
								num2 += item9.ApproximateLength;
							}
							if (num2 > num)
							{
								num = num2;
								edgeArray = edgeLoop;
							}
						}
						if (edgeArray != null)
						{
							List<(double, double)> list5 = new List<(double, double)>();
							foreach (Edge item10 in edgeArray)
							{
								XYZ endPoint = item10.AsCurve().GetEndPoint(0);
								list5.Add((endPoint.X, endPoint.Y));
							}
							if (list5.Count > 0 && !(Math.Abs(list5[0].Item1 - list5.Last().Item1) > 0.001))
							{
								Math.Abs(list5[0].Item2 - list5.Last().Item2);
							}
							return aXCnpSs0l9l(list5);
						}
					}
				}
				catch (Exception)
				{
				}
				List<(double, double)> list6 = list.SelectMany((List<(double X, double Y)> l) => l).ToList();
				if (list6.Count != 0)
				{
					double item3 = list6.Min(((double X, double Y) p) => p.X);
					double item4 = list6.Max(((double X, double Y) p) => p.X);
					double item5 = list6.Min(((double X, double Y) p) => p.Y);
					double item6 = list6.Max(((double X, double Y) p) => p.Y);
					return new List<(double, double)>
					{
						(item3, item5),
						(item4, item5),
						(item4, item6),
						(item3, item6)
					};
				}
				return new List<(double, double)>();
			}
			return list[0];
		}
		return new List<(double, double)>();
	}

	private static bool O8enpyLpvD5(List<(double, double)> list_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			(double, double) tuple = list_0[i];
			(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
			num += (tuple2.Item1 - tuple.Item1) * (tuple2.Item2 + tuple.Item2);
		}
		return num < 0.0;
	}

	private static List<(double, double)> aXCnpSs0l9l(List<(double, double)> list_0)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (list_0 != null)
		{
			foreach (var item in list_0)
			{
				if (list.Count == 0 || Math.Abs(item.Item1 - list.Last().Item1) > 0.001 || Math.Abs(item.Item2 - list.Last().Item2) > 0.001)
				{
					list.Add(item);
				}
			}
			if (list.Count > 1 && Math.Abs(list[0].Item1 - list.Last().Item1) < 0.001 && Math.Abs(list[0].Item2 - list.Last().Item2) < 0.001)
			{
				list.RemoveAt(list.Count - 1);
			}
			return list;
		}
		return list;
	}

	public static List<Rect> C1cnpWjAnP2(List<(double, double)> list_0)
	{
		List<Rect> list = new List<Rect>();
		if (list_0 == null || list_0.Count < 3)
		{
			return list;
		}
		List<double> list2 = (from x in list_0.Select(((double X, double Y) p) => p.X).Distinct()
			orderby x
			select x).ToList();
		List<double> list3 = (from y in list_0.Select(((double X, double Y) p) => p.Y).Distinct()
			orderby y
			select y).ToList();
		if (list2.Count < 2 || list3.Count < 2)
		{
			return list;
		}
		List<Rect> list4 = new List<Rect>();
		for (int num = 0; num < list2.Count - 1; num++)
		{
			for (int num2 = 0; num2 < list3.Count - 1; num2++)
			{
				double num3 = list2[num];
				double num4 = list2[num + 1];
				double num5 = list3[num2];
				double num6 = list3[num2 + 1];
				double double_ = (num3 + num4) / 2.0;
				double double_2 = (num5 + num6) / 2.0;
				if (SlabGeometryHelper.mLLnF6i8R1h(double_, double_2, list_0))
				{
					list4.Add(new Rect
					{
						DtN3nFf0Y7O = num3,
						Wcj3nY6hSu4 = num4,
						AtC3ndRtj4Y = num5,
						fFM3npBvIlS = num6
					});
				}
			}
		}
		List<Rect> list5 = new List<Rect>();
		foreach (var item in (from c in list4
			group c by new
			{
				XMin = c.DtN3nFf0Y7O,
				XMax = c.Wcj3nY6hSu4
			}).ToList())
		{
			List<Rect> list6 = item.OrderBy((Rect c) => c.AtC3ndRtj4Y).ToList();
			if (list6.Count == 0)
			{
				continue;
			}
			Rect rect = list6[0];
			for (int num7 = 1; num7 < list6.Count; num7++)
			{
				Rect rect2 = list6[num7];
				if (Math.Abs(rect.fFM3npBvIlS - rect2.AtC3ndRtj4Y) >= 0.001)
				{
					list5.Add(rect);
					rect = rect2;
				}
				else
				{
					rect.fFM3npBvIlS = rect2.fFM3npBvIlS;
				}
			}
			list5.Add(rect);
		}
		foreach (var item2 in (from c in list5
			group c by new
			{
				YMin = c.AtC3ndRtj4Y,
				YMax = c.fFM3npBvIlS
			}).ToList())
		{
			List<Rect> list7 = item2.OrderBy((Rect c) => c.DtN3nFf0Y7O).ToList();
			if (list7.Count == 0)
			{
				continue;
			}
			Rect rect3 = list7[0];
			for (int num8 = 1; num8 < list7.Count; num8++)
			{
				Rect rect4 = list7[num8];
				if (Math.Abs(rect3.Wcj3nY6hSu4 - rect4.DtN3nFf0Y7O) >= 0.001)
				{
					list.Add(rect3);
					rect3 = rect4;
				}
				else
				{
					rect3.Wcj3nY6hSu4 = rect4.Wcj3nY6hSu4;
				}
			}
			list.Add(rect3);
		}
		return list;
	}

	public static List<(double, double)> mXBnp8eDZgN(double double_0, double double_1, double double_2, double double_3, List<(double, double)> list_0, double double_4 = 0.005)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (list_0 == null || list_0.Count < 2)
		{
			return list;
		}
		bool flag = Math.Abs(double_0 - double_2) < double_4;
		bool flag2 = Math.Abs(double_1 - double_3) < double_4;
		if (flag || flag2)
		{
			double val = ((!flag) ? Math.Min(double_0, double_2) : Math.Min(double_1, double_3));
			double val2 = ((!flag) ? Math.Max(double_0, double_2) : Math.Max(double_1, double_3));
			for (int i = 0; i < list_0.Count; i++)
			{
				(double, double) tuple = list_0[i];
				(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
				bool flag3 = Math.Abs(tuple.Item1 - tuple2.Item1) < double_4;
				bool flag4 = Math.Abs(tuple.Item2 - tuple2.Item2) < double_4;
				if (flag != flag3 || flag2 != flag4)
				{
					continue;
				}
				if (!flag)
				{
					if (!(Math.Abs(tuple.Item2 - double_1) > double_4))
					{
						double val3 = Math.Min(tuple.Item1, tuple2.Item1);
						double val4 = Math.Max(tuple.Item1, tuple2.Item1);
						double num = Math.Max(val, val3);
						double num2 = Math.Min(val2, val4);
						if (num2 - num > double_4)
						{
							list.Add((num, num2));
						}
					}
				}
				else if (!(Math.Abs(tuple.Item1 - double_0) > double_4))
				{
					double val5 = Math.Min(tuple.Item2, tuple2.Item2);
					double val6 = Math.Max(tuple.Item2, tuple2.Item2);
					double num3 = Math.Max(val, val5);
					double num4 = Math.Min(val2, val6);
					if (num4 - num3 > double_4)
					{
						list.Add((num3, num4));
					}
				}
			}
			if (list.Count <= 1)
			{
				return list;
			}
			list.Sort(((double Start, double End) a, (double Start, double End) b) => a.Start.CompareTo(b.Start));
			List<(double, double)> list2 = new List<(double, double)>();
			(double, double) item = list[0];
			for (int num5 = 1; num5 < list.Count; num5++)
			{
				if (list[num5].Item1 >= item.Item2 + double_4)
				{
					list2.Add(item);
					item = list[num5];
				}
				else
				{
					item.Item2 = Math.Max(item.Item2, list[num5].Item2);
				}
			}
			list2.Add(item);
			return list2;
		}
		return list;
	}
}
