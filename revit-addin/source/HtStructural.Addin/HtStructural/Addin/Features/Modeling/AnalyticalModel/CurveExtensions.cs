using System;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class CurveExtensions
{
	private static object PnHRvIwV7eLsSIeSPOC3;

	public static XYZ SP(this Curve curve)
	{
		return curve.GetEndPoint(0);
	}

	public static XYZ EP(this Curve curve)
	{
		return curve.GetEndPoint(1);
	}

	public static XYZ Direction(this Curve curve)
	{
		if (curve is Line line)
		{
			return line.Direction;
		}
		XYZ endPoint = curve.GetEndPoint(0);
		return (curve.GetEndPoint(1) - endPoint).Normalize();
	}

	public static XYZ b5undjns5XM(this XYZ xyz_0, Plane plane_0)
	{
		if (plane_0 != null)
		{
			XYZ origin = plane_0.Origin;
			XYZ normal = plane_0.Normal;
			double num = (xyz_0 - origin).DotProduct(normal);
			return xyz_0 - normal * num;
		}
		return null;
	}

	public static Line JgmndNl868s(this XYZ xyz_0, XYZ xyz_1)
	{
		return Line.CreateBound(xyz_0, xyz_0 + xyz_1);
	}

	public static SimplePlane yLJndcTeV0Z(this View view_0)
	{
		if (view_0 != null)
		{
			XYZ origin = view_0.Origin;
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			return SimplePlane.SCTndQGubtk(rightDirection.CrossProduct(upDirection).Normalize(), origin);
		}
		return null;
	}

	public static double UkxndTOb2wG(this double double_0)
	{
		return double_0 / 304.8;
	}

	public static double swCnd3aqcXu(this double double_0)
	{
		return double_0 * 304.8;
	}

	public static bool qRLndZvBxFg(this XYZ xyz_0, XYZ xyz_1, double double_0 = 1E-09)
	{
		return xyz_0.CrossProduct(xyz_1).GetLength() < double_0;
	}

	public static bool IsPerpendicular(this XYZ v, XYZ w, double tolerance = 1E-09)
	{
		if (tolerance >= v.GetLength() || !(tolerance < w.GetLength()))
		{
			return false;
		}
		return tolerance > Math.Abs(v.DotProduct(w));
	}

	public static XYZ gNyndPZbfJc(this XYZ xyz_0, double double_0)
	{
		return new XYZ(double_0, xyz_0.Y, xyz_0.Z);
	}

	public static XYZ tenndR2IKY2(this XYZ xyz_0, double double_0)
	{
		return new XYZ(xyz_0.X, double_0, xyz_0.Z);
	}

	public static bool jfNndJSTVRl(this double double_0, double double_1, double double_2, double double_3 = 1E-09)
	{
		if (double_0 < double_1 - double_3)
		{
			return false;
		}
		return double_0 <= double_2 + double_3;
	}

	public static bool tBvndD8crWu(this double double_0, double double_1, double double_2 = 1E-09)
	{
		return Math.Abs(double_1 - double_0) < double_2;
	}

	public static double TgwndbiXbW1(this string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			if (double.TryParse(new string(string_0.Where((char c) => char.IsDigit(c) || c == '.' || c == ',').ToArray()).Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return 0.0;
		}
		return 0.0;
	}

	internal static bool ivUxqiwVOfl4x84xNv9W()
	{
		return PnHRvIwV7eLsSIeSPOC3 == null;
	}
}
