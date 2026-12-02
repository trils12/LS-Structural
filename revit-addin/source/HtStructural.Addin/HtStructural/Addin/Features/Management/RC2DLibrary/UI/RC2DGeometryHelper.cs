using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public static class RC2DGeometryHelper
{
	internal static object LZRgXqw5tSMRGxCWdCuq;

	private static RC2DPointExpr M3aLyUgLxWb(RC2DPointExpr rC2DPointExpr_0, RC2DLengthExpr rC2DLengthExpr_0, double double_0)
	{
		double num = double_0 * Math.PI / 180.0;
		return new RC2DPointExpr(rC2DPointExpr_0.X + rC2DLengthExpr_0 * Math.Cos(num), rC2DPointExpr_0.Y + rC2DLengthExpr_0 * Math.Sin(num));
	}

	public static RC2DCurveSpec Line(RC2DPointExpr a, RC2DPointExpr b, string visibility = "HT_Show_Component")
	{
		return new RC2DCurveSpec
		{
			Start = a,
			End = b,
			Visibility = visibility
		};
	}

	public static RC2DCurveSpec Arc(RC2DPointExpr center, RC2DLengthExpr radius, double start, double sweep, string visibility = "HT_Show_Component")
	{
		return new RC2DCurveSpec
		{
			Start = M3aLyUgLxWb(center, radius, start),
			End = M3aLyUgLxWb(center, radius, start + sweep),
			Middle = M3aLyUgLxWb(center, radius, start + sweep / 2.0),
			Radius = radius,
			Visibility = visibility
		};
	}

	public static List<RC2DCurveSpec> Rectangle(RC2DLengthExpr width, RC2DLengthExpr height)
	{
		RC2DLengthExpr rC2DLengthExpr = RC2DLengthExpr.Length(0.0);
		RC2DPointExpr rC2DPointExpr2 = new RC2DPointExpr(rC2DLengthExpr, rC2DLengthExpr);
		RC2DPointExpr rC2DPointExpr3 = new RC2DPointExpr(width, rC2DLengthExpr);
		RC2DPointExpr rC2DPointExpr4 = new RC2DPointExpr(width, height);
		RC2DPointExpr rC2DPointExpr5 = new RC2DPointExpr(rC2DLengthExpr, height);
		return new List<RC2DCurveSpec>
		{
			Line(rC2DPointExpr2, rC2DPointExpr3),
			Line(rC2DPointExpr3, rC2DPointExpr4),
			Line(rC2DPointExpr4, rC2DPointExpr5),
			Line(rC2DPointExpr5, rC2DPointExpr2)
		};
	}

	public static List<RC2DCurveSpec> Circle(RC2DLengthExpr dia)
	{
		RC2DPointExpr center = new RC2DPointExpr(RC2DLengthExpr.Length(0.0), RC2DLengthExpr.Length(0.0));
		return new List<RC2DCurveSpec>
		{
			Arc(center, dia * 0.5, 0.0, 180.0),
			Arc(center, dia * 0.5, 180.0, 180.0)
		};
	}

	public static List<RC2DCurveSpec> Stirrup(RC2DLengthExpr w, RC2DLengthExpr h, RC2DLengthExpr r, RC2DLengthExpr startLength, RC2DLengthExpr endLength)
	{
		RC2DLengthExpr rC2DLengthExpr = RC2DLengthExpr.Length(0.0);
		List<RC2DCurveSpec> list = new List<RC2DCurveSpec>
		{
			Line(new RC2DPointExpr(r, rC2DLengthExpr), new RC2DPointExpr(w - r, rC2DLengthExpr)),
			Line(new RC2DPointExpr(w, r), new RC2DPointExpr(w, h - r)),
			Line(new RC2DPointExpr(r, h), new RC2DPointExpr(w - r, h)),
			Line(new RC2DPointExpr(rC2DLengthExpr, r), new RC2DPointExpr(rC2DLengthExpr, h - r)),
			Arc(new RC2DPointExpr(r, r), r, 180.0, 90.0),
			Arc(new RC2DPointExpr(w - r, r), r, 270.0, 90.0),
			Arc(new RC2DPointExpr(r, h - r), r, 90.0, 90.0)
		};
		cNyLyCstrDd(list, new RC2DPointExpr(w - r, h - r), r, 90.0, -1, startLength, "Start");
		cNyLyCstrDd(list, new RC2DPointExpr(w - r, h - r), r, 0.0, 1, endLength, "End");
		return list;
	}

	public static List<RC2DCurveSpec> oumLyLOm1BO(RC2DLengthExpr rC2DLengthExpr_0, RC2DLengthExpr rC2DLengthExpr_1, RC2DLengthExpr rC2DLengthExpr_2, RC2DLengthExpr rC2DLengthExpr_3)
	{
		RC2DLengthExpr rC2DLengthExpr_4 = RC2DLengthExpr.Length(0.0);
		List<RC2DCurveSpec> list = new List<RC2DCurveSpec> { Line(new RC2DPointExpr(rC2DLengthExpr_4, rC2DLengthExpr_1), new RC2DPointExpr(rC2DLengthExpr_4, rC2DLengthExpr_0 - rC2DLengthExpr_1)) };
		cNyLyCstrDd(list, new RC2DPointExpr(rC2DLengthExpr_1, rC2DLengthExpr_1), rC2DLengthExpr_1, 180.0, 1, rC2DLengthExpr_2, "Start");
		cNyLyCstrDd(list, new RC2DPointExpr(rC2DLengthExpr_1, rC2DLengthExpr_0 - rC2DLengthExpr_1), rC2DLengthExpr_1, 180.0, -1, rC2DLengthExpr_3, "End");
		return list;
	}

	private static void cNyLyCstrDd(List<RC2DCurveSpec> list_0, RC2DPointExpr rC2DPointExpr_0, RC2DLengthExpr rC2DLengthExpr_0, double double_0, int int_0, RC2DLengthExpr rC2DLengthExpr_1, string string_0)
	{
		int[] array = new int[3] { 90, 135, 180 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			string visibility = "HT_Show_" + string_0 + "Hook" + num;
			list_0.Add(Arc(rC2DPointExpr_0, rC2DLengthExpr_0, double_0, int_0 * num, visibility));
			RC2DPointExpr rC2DPointExpr2 = M3aLyUgLxWb(rC2DPointExpr_0, rC2DLengthExpr_0, double_0 + (double)(int_0 * num));
			double num2 = (double_0 + (double)(int_0 * num) + (double)(int_0 * 90)) * Math.PI / 180.0;
			list_0.Add(Line(rC2DPointExpr2, new RC2DPointExpr(rC2DPointExpr2.X + rC2DLengthExpr_1 * Math.Cos(num2), rC2DPointExpr2.Y + rC2DLengthExpr_1 * Math.Sin(num2)), visibility));
		}
	}

	internal static bool pkeytmw5z1lwigLx5SfU()
	{
		return LZRgXqw5tSMRGxCWdCuq == null;
	}
}
