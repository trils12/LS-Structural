using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

using Wall = Autodesk.Revit.DB.Wall;

internal static class WallProfileSplitter
{
	private static object zivOwvQwhgJIJHO3XfHX;

	internal static bool xFKlbyIgsfk(object object_1)
	{
		if (object_1 is Wall wall)
		{
			return wall.SketchId != ElementId.InvalidElementId;
		}
		return false;
	}

	internal static bool rd4lbSnLZlT(Document document_0, object object_1, double double_0, double double_1, IFailuresPreprocessor ifailuresPreprocessor_0, out string? error)
	{
		error = null;
		List<List<Curve>> list;
		object obj;
		if (document_0.GetElement(((Wall)object_1).SketchId) is Sketch { SketchPlane: var sketchPlane } sketch)
		{
			if (sketchPlane == null)
			{
				error = "Sketch khong co SketchPlane";
				return false;
			}
			list = new List<List<Curve>>();
			foreach (CurveArray item in sketch.Profile)
			{
				List<Curve> list2 = m3HlbWuHGGU(item, double_0, double_1, out error);
				if (list2 == null)
				{
					return false;
				}
				if (list2.Count > 0)
				{
					list.Add(list2);
				}
			}
			if (list.Count == 0)
			{
				error = $"Bien dang khong giao voi dai cao do cua doan nay ({double_0 * 304.8:F0}..{double_1 * 304.8:F0} mm)";
				return false;
			}
			IList<ElementId> allElements = sketch.GetAllElements();
			if (allElements == null)
			{
				obj = null;
			}
			else
			{
				obj = allElements.ToList();
				if (obj != null)
				{
					goto IL_012f;
				}
			}
			obj = new List<ElementId>();
			goto IL_012f;
		}
		error = "Khong lay duoc sketch cua vach";
		return false;
		IL_012f:
		List<ElementId> list3 = (List<ElementId>)obj;
		try
		{
			using SketchEditScope sketchEditScope = new SketchEditScope(document_0, "Cat bien dang vach");
			sketchEditScope.Start(sketch.Id);
			using (Transaction transaction = new Transaction(document_0, "Ghi bien dang moi"))
			{
				transaction.Start();
				foreach (List<Curve> item2 in list)
				{
					foreach (Curve item3 in item2)
					{
						document_0.Create.NewModelCurve(item3, sketchPlane);
					}
				}
				foreach (ElementId item4 in list3)
				{
					try
					{
						document_0.Delete(item4);
					}
					catch
					{
					}
				}
				transaction.Commit();
			}
			sketchEditScope.Commit(ifailuresPreprocessor_0);
		}
		catch (Exception ex)
		{
			error = "Loi khi ghi sketch: " + ex.Message;
			return false;
		}
		Element element = document_0.GetElement(((Element)object_1).Id);
		if (element == null || !element.IsValidObject)
		{
			error = "Vach bien mat sau khi sua bien dang";
			return false;
		}
		return true;
	}

	private static List<Curve>? m3HlbWuHGGU(CurveArray curveArray_0, double double_0, double double_1, out string? error)
	{
		error = null;
		List<Curve> list = new List<Curve>();
		foreach (Curve item in curveArray_0)
		{
			List<double> list2 = new List<double>();
			list2.AddRange(TGvlb8QrXU1(item, double_0));
			list2.AddRange(TGvlb8QrXU1(item, double_1));
			foreach (Curve item2 in HZElb57057u(item, list2))
			{
				XYZ xYZ = item2.Evaluate(0.5, normalized: true);
				if (xYZ.Z >= double_0 - 1E-06 && xYZ.Z <= double_1 + 1E-06)
				{
					list.Add(item2);
				}
			}
		}
		if (list.Count != 0)
		{
			List<Curve> list3 = new List<Curve>();
			for (int i = 0; i < list.Count; i++)
			{
				list3.Add(list[i]);
				XYZ endPoint = list[i].GetEndPoint(1);
				XYZ endPoint2 = list[(i + 1) % list.Count].GetEndPoint(0);
				if (endPoint.DistanceTo(endPoint2) > 1E-06)
				{
					if (!(Math.Abs(endPoint.Z - endPoint2.Z) <= 1E-06))
					{
						error = "Bien dang co hinh dang phuc tap (vong ra vao dai cao do qua nhieu lan) - chua xu ly duoc, khong sua de tranh lam hong vach";
						return null;
					}
					list3.Add(Line.CreateBound(endPoint, endPoint2));
				}
			}
			return list3;
		}
		return new List<Curve>();
	}

	private static List<double> TGvlb8QrXU1(Curve curve_0, double double_0)
	{
		List<double> list = new List<double>();
		if (curve_0.IsBound)
		{
			double endParameter = curve_0.GetEndParameter(0);
			double endParameter2 = curve_0.GetEndParameter(1);
			if (endParameter2 - endParameter > 1E-07)
			{
				double num = endParameter;
				double num2 = curve_0.Evaluate(endParameter, normalized: false).Z - double_0;
				for (int i = 1; i <= 64; i++)
				{
					double num3 = endParameter + (endParameter2 - endParameter) * (double)i / 64.0;
					double num4 = curve_0.Evaluate(num3, normalized: false).Z - double_0;
					if ((!(num2 >= 0.0) && !(num4 <= 0.0)) || (!(num2 <= 0.0) && num4 < 0.0))
					{
						double num5 = num;
						double num6 = num3;
						double num7 = num2;
						for (int j = 0; j < 60; j++)
						{
							double num8 = 0.5 * (num5 + num6);
							double num9 = curve_0.Evaluate(num8, normalized: false).Z - double_0;
							if (num7 < 0.0 != num9 < 0.0)
							{
								num6 = num8;
								continue;
							}
							num5 = num8;
							num7 = num9;
						}
						list.Add(0.5 * (num5 + num6));
					}
					num = num3;
					num2 = num4;
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static List<Curve> HZElb57057u(Curve curve_0, List<double> list_0)
	{
		List<Curve> list = new List<Curve>();
		double cfNJBOTyvJo = curve_0.GetEndParameter(0);
		double oRSJBqUoPeY = curve_0.GetEndParameter(1);
		List<double> list2 = new List<double> { cfNJBOTyvJo };
		list2.AddRange(list_0.Where((double t) => !(t <= cfNJBOTyvJo + 1E-07) && t < oRSJBqUoPeY - 1E-07));
		list2.Add(oRSJBqUoPeY);
		list2.Sort();
		for (int num = 0; num + 1 < list2.Count; num++)
		{
			if (list2[num + 1] - list2[num] > 1E-07)
			{
				try
				{
					Curve curve = curve_0.Clone();
					curve.MakeBound(list2[num], list2[num + 1]);
					list.Add(curve);
				}
				catch
				{
				}
			}
		}
		return list;
	}

	internal static bool fi09v0Qww1erDRoCwsYr()
	{
		return zivOwvQwhgJIJHO3XfHX == null;
	}
}
