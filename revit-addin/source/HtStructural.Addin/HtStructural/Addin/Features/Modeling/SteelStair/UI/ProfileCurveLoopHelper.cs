using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class ProfileCurveLoopHelper
{
	internal static object hmMLYjQbTEXqaFJBb03W;

	public static List<ProfileCurveLoopDefinition> nUAlVzYnmSP(IList<Curve> ilist_0, out IList<Curve> ilist_1)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			throw new InvalidOperationException("Can chon Detail Line tao thanh bien dang kin.");
		}
		List<List<Curve>> list = Fo0lnUUYbso(ilist_0);
		List<XYZ> source = list.SelectMany((List<Curve> loop) => loop).SelectMany((Curve curve2) => new XYZ[2]
		{
			curve2.GetEndPoint(0),
			curve2.GetEndPoint(1)
		}).ToList();
		double num = (source.Min((XYZ point) => point.X) + source.Max((XYZ point) => point.X)) / 2.0;
		double num2 = (source.Min((XYZ point) => point.Y) + source.Max((XYZ point) => point.Y)) / 2.0;
		Transform transform = Transform.CreateTranslation(new XYZ(0.0 - num, 0.0 - num2, 0.0));
		List<ProfileCurveLoopDefinition> list2 = new List<ProfileCurveLoopDefinition>();
		List<Curve> list3 = new List<Curve>();
		foreach (List<Curve> item in list)
		{
			ProfileCurveLoopDefinition profileCurveLoopDefinition = new ProfileCurveLoopDefinition();
			foreach (Curve item2 in item)
			{
				Curve curve = item2.CreateTransformed(transform);
				list3.Add(curve);
				profileCurveLoopDefinition.Segments.Add(wkGlnLClap5(curve));
			}
			list2.Add(profileCurveLoopDefinition);
		}
		ilist_1 = list3;
		return list2;
	}

	public static IList<CurveLoop> E0HlnV2QBVm(ProfileDefinition profileDefinition_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		return tudlnn9lPCA(profileDefinition_0, xyz_0, xyz_1, xyz_2, 0.0, bool_0: false);
	}

	public static IList<CurveLoop> tudlnn9lPCA(ProfileDefinition profileDefinition_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, bool bool_0)
	{
		if (profileDefinition_0?.CurveLoops == null || profileDefinition_0.CurveLoops.Count == 0)
		{
			return new List<CurveLoop>();
		}
		double num = double_0 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = ((!bool_0) ? 1.0 : (-1.0));
		XYZ xyz_3 = (xyz_1 * num2 + xyz_2 * num3) * num4;
		XYZ xyz_4 = xyz_1 * (0.0 - num3) + xyz_2 * num2;
		List<CurveLoop> list = new List<CurveLoop>();
		foreach (ProfileCurveLoopDefinition curveLoop2 in profileDefinition_0.CurveLoops)
		{
			if (curveLoop2?.Segments == null || curveLoop2.Segments.Count == 0)
			{
				continue;
			}
			CurveLoop curveLoop = new CurveLoop();
			foreach (ProfileCurveSegmentDefinition segment in curveLoop2.Segments)
			{
				curveLoop.Append(umhlnCJoUcj(segment, xyz_0, xyz_3, xyz_4));
			}
			list.Add(curveLoop);
		}
		return list;
	}

	public static List<List<ProfilePointMm>> AmTlnsHvqOl(ProfileDefinition profileDefinition_0)
	{
		List<List<ProfilePointMm>> list = new List<List<ProfilePointMm>>();
		foreach (CurveLoop item in E0HlnV2QBVm(profileDefinition_0, XYZ.Zero, XYZ.BasisX, XYZ.BasisY))
		{
			List<ProfilePointMm> list2 = new List<ProfilePointMm>();
			foreach (Curve item2 in item)
			{
				IList<XYZ> list3 = item2.Tessellate();
				for (int i = 0; i < list3.Count - 1; i++)
				{
					XYZ xYZ = list3[i];
					list2.Add(new ProfilePointMm
					{
						Xmm = VlHlni3v89A(xYZ.X),
						Ymm = VlHlni3v89A(xYZ.Y)
					});
				}
			}
			if (list2.Count >= 3)
			{
				list.Add(list2);
			}
		}
		return list;
	}

	public static void qRblnHgW8Vb(ProfileDefinition profileDefinition_0, double double_0, bool bool_0, out double double_1, out double double_2, out double double_3, out double double_4)
	{
		double num = double.MaxValue;
		double_3 = double.MaxValue;
		double_1 = num;
		num = double.MinValue;
		double_4 = double.MinValue;
		double_2 = num;
		double num2 = double_0 * Math.PI / 180.0;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		double num5 = ((!bool_0) ? 1.0 : (-1.0));
		foreach (ProfilePointMm item in AmTlnsHvqOl(profileDefinition_0).SelectMany((List<ProfilePointMm> loop) => loop))
		{
			double num6 = num5 * item.Xmm;
			double val = num6 * num3 - item.Ymm * num4;
			double val2 = num6 * num4 + item.Ymm * num3;
			double_1 = Math.Min(double_1, val);
			double_2 = Math.Max(double_2, val);
			double_3 = Math.Min(double_3, val2);
			double_4 = Math.Max(double_4, val2);
		}
		if (double_1 == double.MaxValue)
		{
			num = 0.0;
			double_4 = 0.0;
			double num7 = num;
			num = 0.0;
			double_3 = num7;
			double num8 = num;
			num = 0.0;
			double_2 = num8;
			double_1 = num;
		}
	}

	private static List<List<Curve>> Fo0lnUUYbso(IList<Curve> ilist_0)
	{
		List<Curve> list = (from curve2 in ilist_0
			where curve2 != null && curve2.Length > 0.00032808398950131233
			select curve2.Clone()).ToList();
		if (list.Count == ilist_0.Count)
		{
			List<List<Curve>> list2 = new List<List<Curve>>();
			while (list.Count > 0)
			{
				List<Curve> list3 = new List<Curve> { list[0] };
				list.RemoveAt(0);
				XYZ endPoint = list3[0].GetEndPoint(0);
				XYZ xv5JR0Pv24D = list3[0].GetEndPoint(1);
				while (!UxKlnel5Xmh(xv5JR0Pv24D, endPoint))
				{
					int num = list.FindIndex((Curve curve2) => UxKlnel5Xmh(curve2.GetEndPoint(0), xv5JR0Pv24D) || UxKlnel5Xmh(curve2.GetEndPoint(1), xv5JR0Pv24D));
					if (num >= 0)
					{
						Curve curve = list[num];
						list.RemoveAt(num);
						if (!UxKlnel5Xmh(curve.GetEndPoint(0), xv5JR0Pv24D))
						{
							curve = curve.CreateReversed();
						}
						list3.Add(curve);
						xv5JR0Pv24D = curve.GetEndPoint(1);
						if (list3.Count > ilist_0.Count)
						{
							throw new InvalidOperationException("Khong the sap xep duong bao profile.");
						}
						continue;
					}
					throw new InvalidOperationException("Cac Detail Line chua noi thanh vong kin.");
				}
				list2.Add(list3);
			}
			return list2;
		}
		throw new InvalidOperationException("Bien dang co Detail Line rong hoac qua ngan.");
	}

	private static ProfileCurveSegmentDefinition wkGlnLClap5(Curve curve_0)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		XYZ xYZ = curve_0.Evaluate(0.5, normalized: true);
		return new ProfileCurveSegmentDefinition
		{
			Kind = ((curve_0 is Arc) ? "Arc" : "Line"),
			StartXmm = VlHlni3v89A(endPoint.X),
			StartYmm = VlHlni3v89A(endPoint.Y),
			MidXmm = VlHlni3v89A(xYZ.X),
			MidYmm = VlHlni3v89A(xYZ.Y),
			EndXmm = VlHlni3v89A(endPoint2.X),
			EndYmm = VlHlni3v89A(endPoint2.Y)
		};
	}

	private static Curve umhlnCJoUcj(ProfileCurveSegmentDefinition profileCurveSegmentDefinition_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = Point(profileCurveSegmentDefinition_0.StartXmm, profileCurveSegmentDefinition_0.StartYmm, xyz_0, xyz_1, xyz_2);
		XYZ xYZ2 = Point(profileCurveSegmentDefinition_0.EndXmm, profileCurveSegmentDefinition_0.EndYmm, xyz_0, xyz_1, xyz_2);
		if (!string.Equals(profileCurveSegmentDefinition_0.Kind, "Arc", StringComparison.OrdinalIgnoreCase))
		{
			return Line.CreateBound(xYZ, xYZ2);
		}
		XYZ pointOnArc = Point(profileCurveSegmentDefinition_0.MidXmm, profileCurveSegmentDefinition_0.MidYmm, xyz_0, xyz_1, xyz_2);
		return Arc.Create(xYZ, xYZ2, pointOnArc);
	}

	private static XYZ Point(double xMm, double yMm, XYZ origin, XYZ axisX, XYZ axisY)
	{
		double num = UnitUtils.ConvertToInternalUnits(xMm, UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(yMm, UnitTypeId.Millimeters);
		return origin + axisX * num + axisY * num2;
	}

	private static double VlHlni3v89A(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static bool UxKlnel5Xmh(XYZ xyz_0, XYZ xyz_1)
	{
		return xyz_0.DistanceTo(xyz_1) <= 0.00032808398950131233;
	}

	internal static bool hBEu5xQb3M2OiXkVhlD0()
	{
		return hmMLYjQbTEXqaFJBb03W == null;
	}
}
