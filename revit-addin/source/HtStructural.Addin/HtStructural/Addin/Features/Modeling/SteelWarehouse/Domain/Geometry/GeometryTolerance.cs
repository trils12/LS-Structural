using System;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

internal static class GeometryTolerance
{
	public const double LengthMm = 0.001;

	internal static object jtNPGYQqZQxk1kNEmQU4;

	public static bool chsM5t7PJOV(double double_0)
	{
		if (!double.IsNaN(double_0))
		{
			return !double.IsInfinity(double_0);
		}
		return false;
	}

	public static void eLxM5zHxem3(double double_0, string string_0)
	{
		if (!chsM5t7PJOV(double_0))
		{
			throw new ArgumentOutOfRangeException(string_0, "Gia tri hinh hoc phai la so huu han.");
		}
	}

	internal static bool lxDweQQqPNnbU8Wt5tfM()
	{
		return jtNPGYQqZQxk1kNEmQU4 == null;
	}
}
