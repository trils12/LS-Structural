using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class AnalyticalMemberHelper
{
	public const string Tag = "HT_NoneBeam";

	public static readonly double hA09vsjU0Iu;

	private static object FFnRuKQdRXoigcMyRuJq;

	public static bool fFN9bd1i2Km(Element? element_0)
	{
		Parameter parameter = element_0?.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		if (parameter != null)
		{
			return string.Equals(parameter.AsString()?.Trim(), "HT_NoneBeam", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static AnalyticalMember? c0D9bpcWEc5(Document document_0, object object_1, double double_1 = -1.0)
	{
		return i8b9btmnMs4(new FilteredElementCollector(document_0).OfClass(typeof(AnalyticalMember)).Cast<AnalyticalMember>(), object_1, double_1);
	}

	public static AnalyticalMember? i8b9btmnMs4(IEnumerable<AnalyticalMember> ienumerable_0, object object_1, double double_1 = -1.0)
	{
		if ((GeometryObject)object_1 == null || ienumerable_0 == null)
		{
			return null;
		}
		if (!(double_1 > 0.0))
		{
			double_1 = hA09vsjU0Iu;
		}
		XYZ endPoint = ((Curve)object_1).GetEndPoint(0);
		XYZ endPoint2 = ((Curve)object_1).GetEndPoint(1);
		double num = Math.Min(endPoint.X, endPoint2.X) - double_1;
		double num2 = Math.Max(endPoint.X, endPoint2.X) + double_1;
		double num3 = Math.Min(endPoint.Y, endPoint2.Y) - double_1;
		double num4 = Math.Max(endPoint.Y, endPoint2.Y) + double_1;
		double num5 = Math.Min(endPoint.Z, endPoint2.Z) - double_1;
		double num6 = Math.Max(endPoint.Z, endPoint2.Z) + double_1;
		AnalyticalMember result = null;
		double num7 = double.MaxValue;
		foreach (AnalyticalMember item in ienumerable_0)
		{
			try
			{
				if (item == null || !item.IsValidObject || item.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn || !(item.GetCurve() is Line line))
				{
					continue;
				}
				XYZ endPoint3 = line.GetEndPoint(0);
				XYZ endPoint4 = line.GetEndPoint(1);
				if (Math.Max(endPoint3.X, endPoint4.X) >= num && Math.Min(endPoint3.X, endPoint4.X) <= num2 && Math.Max(endPoint3.Y, endPoint4.Y) >= num3 && Math.Min(endPoint3.Y, endPoint4.Y) <= num4 && Math.Max(endPoint3.Z, endPoint4.Z) >= num5 && Math.Min(endPoint3.Z, endPoint4.Z) <= num6 && X2Z9bzOdykj(endPoint3, endPoint4, endPoint, endPoint2, double_1, out var double_2))
				{
					double num8 = double_2 + ((!fFN9bd1i2Km(item)) ? 0.0 : 1000.0);
					if (!(num8 >= num7))
					{
						num7 = num8;
						result = item;
					}
				}
			}
			catch
			{
			}
		}
		return result;
	}

	public static bool X2Z9bzOdykj(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_1, out double double_2)
	{
		double_2 = double.MaxValue;
		double num = xyz_0.DistanceTo(xyz_1);
		double num2 = xyz_2.DistanceTo(xyz_3);
		if (!(num >= 1E-06) || num2 < 1E-06)
		{
			return false;
		}
		XYZ xYZ = (xyz_1 - xyz_0) / num;
		XYZ source = (xyz_3 - xyz_2) / num2;
		if (Math.Abs(xYZ.DotProduct(source)) >= 0.999)
		{
			double num3 = (xyz_2 - xyz_0).DotProduct(xYZ);
			double num4 = (xyz_3 - xyz_0).DotProduct(xYZ);
			double length = (xyz_2 - xyz_0 - xYZ * num3).GetLength();
			double length2 = (xyz_3 - xyz_0 - xYZ * num4).GetLength();
			double_2 = Math.Max(length, length2);
			if (!(double_2 > double_1))
			{
				if (Math.Min(num3, num4) < 0.0 - double_1)
				{
					return false;
				}
				return Math.Max(num3, num4) <= num + double_1;
			}
			return false;
		}
		return false;
	}

	public static Line IXl9vVIl5A9(AnalyticalElement analyticalElement_0, Curve curve_0)
	{
		if (analyticalElement_0.GetCurve() is Line line)
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ endPoint2 = line.GetEndPoint(1);
			double num = endPoint.DistanceTo(endPoint2);
			if (num >= 1E-06)
			{
				XYZ xYZ = (endPoint2 - endPoint) / num;
				double num2 = Math.Max(0.0, Math.Min(num, (curve_0.GetEndPoint(0) - endPoint).DotProduct(xYZ)));
				double num3 = Math.Max(0.0, Math.Min(num, (curve_0.GetEndPoint(1) - endPoint).DotProduct(xYZ)));
				if (Math.Abs(num3 - num2) >= 0.01)
				{
					return Line.CreateBound(endPoint + xYZ * num2, endPoint + xYZ * num3);
				}
				return (Line)curve_0;
			}
			return (Line)curve_0;
		}
		return (Line)curve_0;
	}

	public static AnalyticalMember? tFS9vnTU3rX(Document document_0, ref Line line_0, out bool bool_0)
	{
		AnalyticalMember analyticalMember = c0D9bpcWEc5(document_0, line_0);
		if (analyticalMember != null)
		{
			bool_0 = true;
			line_0 = IXl9vVIl5A9(analyticalMember, line_0);
			return analyticalMember;
		}
		bool_0 = false;
		return AnalyticalMember.Create(document_0, line_0);
	}

	static AnalyticalMemberHelper()
	{
		hA09vsjU0Iu = 125.0 / 762.0;
	}

	internal static bool XpxfpeQdJJtArRAWYc3q()
	{
		return FFnRuKQdRXoigcMyRuJq == null;
	}
}
