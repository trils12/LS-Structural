using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public static class StairCurveHelper
{
	internal static object rfH6XVwchFBcPgCgvu11;

	public static XYZ K2xHtponyQG(XYZ xyz_0, object object_1, object object_2)
	{
		XYZ xYZ = ((XYZ)(object_2 ?? XYZ.BasisZ)).Normalize();
		XYZ xYZ2 = ((XYZ)(object_1 ?? XYZ.BasisY)).Normalize();
		XYZ xYZ3 = xYZ.CrossProduct(xYZ2);
		xYZ3 = ((xYZ3.GetLength() >= 1E-09) ? xYZ3.Normalize() : XYZ.BasisX);
		XYZ xYZ4 = xYZ2.CrossProduct(xyz_0);
		if (xYZ4.GetLength() >= 1E-09)
		{
			xYZ4 = xYZ4.Normalize();
			double num = xYZ4.DotProduct(xYZ);
			if (Math.Abs(num) <= 0.3)
			{
				if (!(xYZ4.DotProduct(xYZ3) >= 0.0))
				{
					xYZ4 = -xYZ4;
				}
			}
			else if (num < 0.0)
			{
				xYZ4 = -xYZ4;
			}
			return xYZ4;
		}
		return xYZ;
	}

	public static List<Curve> k6THttDdk6s(IList<Curve> ilist_0, IReadOnlyDictionary<int, double> ireadOnlyDictionary_0, object object_1, object object_2)
	{
		List<Curve> list = new List<Curve>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		bool flag = false;
		if (ireadOnlyDictionary_0 != null)
		{
			foreach (KeyValuePair<int, double> item in ireadOnlyDictionary_0)
			{
				if (item.Key >= 0 && item.Key < ilist_0.Count && !(Math.Abs(item.Value) <= 1E-06))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			int count = ilist_0.Count;
			XYZ[] array = new XYZ[count];
			XYZ[] array2 = new XYZ[count];
			XYZ[] array3 = new XYZ[count];
			bool[] array4 = new bool[count];
			for (int i = 0; i < count; i++)
			{
				XYZ endPoint = ilist_0[i].GetEndPoint(0);
				XYZ endPoint2 = ilist_0[i].GetEndPoint(1);
				XYZ xYZ = endPoint2 - endPoint;
				array3[i] = ((xYZ.GetLength() >= 1E-09) ? xYZ.Normalize() : XYZ.BasisX);
				double num = 0.0;
				if (ireadOnlyDictionary_0 != null && ireadOnlyDictionary_0.TryGetValue(i, out var value))
				{
					num = value / 304.8;
				}
				array4[i] = Math.Abs(num) > 1E-09;
				XYZ xYZ2 = ((!array4[i]) ? XYZ.Zero : (K2xHtponyQG(array3[i], object_1, object_2) * num));
				array[i] = endPoint + xYZ2;
				array2[i] = endPoint2 + xYZ2;
			}
			XYZ[] array5 = new XYZ[count];
			XYZ[] array6 = new XYZ[count];
			array5[0] = array[0];
			array6[count - 1] = array2[count - 1];
			XYZ[] array7 = new XYZ[count];
			for (int j = 0; j + 1 < count; j++)
			{
				if (array4[j] || array4[j + 1])
				{
					XYZ xYZ3 = array3[j].CrossProduct(array3[j + 1]);
					double num2 = xYZ3.DotProduct(xYZ3);
					if (num2 >= 1E-08)
					{
						double num3 = (array[j + 1] - array[j]).CrossProduct(array3[j + 1]).DotProduct(xYZ3) / num2;
						array5[j + 1] = (array6[j] = array[j] + array3[j] * num3);
						continue;
					}
					array6[j] = array2[j];
					array5[j + 1] = array[j + 1];
					if (array2[j].DistanceTo(array[j + 1]) > 0.003)
					{
						array7[j] = array2[j];
					}
				}
				else
				{
					array6[j] = array2[j];
					array5[j + 1] = array[j + 1];
				}
			}
			for (int k = 0; k < count; k++)
			{
				if (!(array5[k].DistanceTo(array6[k]) <= 0.003))
				{
					list.Add(Line.CreateBound(array5[k], array6[k]));
				}
				if (k + 1 < count && array7[k] != null && array7[k].DistanceTo(array5[k + 1]) > 0.003)
				{
					list.Add(Line.CreateBound(array7[k], array5[k + 1]));
				}
			}
			return list;
		}
		list.AddRange(ilist_0);
		return list;
	}

	public static Curve MBBHtzm6YOL(object object_1, XYZ xyz_0)
	{
		if ((GeometryObject)object_1 == null || xyz_0 == null || xyz_0.GetLength() < 1E-09)
		{
			return (Curve)object_1;
		}
		return ((Curve)object_1).CreateTransformed(Transform.CreateTranslation(xyz_0));
	}

	public static List<Curve> QQPHzVJThVG(IList<Curve> ilist_0, bool bool_0, bool bool_1, bool bool_2, double double_0, double double_1, double double_2, double double_3 = 0.0, double double_4 = 0.0, bool bool_3 = false, bool bool_4 = false, bool bool_5 = false, bool bool_6 = false)
	{
		List<Curve> list = new List<Curve>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Curve curve = ilist_0[i];
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			if (i == 0)
			{
				if (!(Math.Abs(double_3) <= 1E-06))
				{
					endPoint -= xYZ * double_3;
				}
				if (bool_0 && double_0 > 1E-06)
				{
					if (!bool_5)
					{
						endPoint -= xYZ * double_0;
					}
					flag = true;
				}
			}
			if (i == ilist_0.Count - 1)
			{
				if (!(Math.Abs(double_4) <= 1E-06))
				{
					endPoint2 += xYZ * double_4;
				}
				if (bool_1 && double_1 > 1E-06)
				{
					endPoint2 += xYZ * double_1;
					flag2 = true;
				}
			}
			if (!(endPoint.DistanceTo(endPoint2) <= 0.01))
			{
				list.Add(Line.CreateBound(endPoint, endPoint2));
			}
		}
		if (list.Count != 0)
		{
			bool flag3 = flag || double_3 > 1E-06;
			bool flag4 = flag2 || double_4 > 1E-06;
			if ((!(double_2 <= 0.01) || (bool_5 && double_0 > 0.01)) && (flag3 | flag4))
			{
				List<Curve> list2 = new List<Curve>();
				XYZ xYZ2 = ((!bool_2) ? XYZ.BasisZ : (-XYZ.BasisZ));
				if (flag3)
				{
					XYZ xYZ3;
					if (bool_5)
					{
						xYZ3 = -XYZ.BasisZ;
					}
					else
					{
						xYZ3 = ((!bool_3) ? xYZ2 : (-xYZ2));
					}
					XYZ endPoint3 = list[0].GetEndPoint(0);
					double num = ((!bool_5) ? double_2 : double_0);
					XYZ xYZ4 = endPoint3 + xYZ3 * num;
					if (endPoint3.DistanceTo(xYZ4) > 0.01)
					{
						list2.Add(Line.CreateBound(xYZ4, endPoint3));
					}
				}
				list2.AddRange(list);
				if (flag4)
				{
					XYZ xYZ5;
					if (bool_6)
					{
						xYZ5 = -XYZ.BasisZ;
					}
					else
					{
						xYZ5 = ((!bool_4) ? xYZ2 : (-xYZ2));
					}
					XYZ endPoint4 = list[list.Count - 1].GetEndPoint(1);
					XYZ xYZ6 = endPoint4 + xYZ5 * double_2;
					if (endPoint4.DistanceTo(xYZ6) > 0.01)
					{
						list2.Add(Line.CreateBound(endPoint4, xYZ6));
					}
				}
				list = list2;
			}
			return list;
		}
		return list;
	}

	internal static bool wWI7n5wcwssnr2Hymj3p()
	{
		return rfH6XVwchFBcPgCgvu11 == null;
	}
}
