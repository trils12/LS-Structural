using System;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

public static class GeometryTolerance
{
	private static object o4en3RQXqvHlIpMTRMBv;

	public static bool G2algX6kZqh(double double_0)
	{
		if (double.IsNaN(double_0))
		{
			return false;
		}
		return !double.IsInfinity(double_0);
	}

	public static bool Ht7lg0XntfD(double double_0, double double_1, double double_2 = 0.1)
	{
		return Math.Abs(double_0 - double_1) <= double_2;
	}

	internal static bool X790LLQXgE1vRgdqCKJn()
	{
		return o4en3RQXqvHlIpMTRMBv == null;
	}
}
