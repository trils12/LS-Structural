using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class PartPlaneHelper
{
	internal static object dON6rNr9qYYVhDukvboU;

	public static V3 bT8TZpUt0cK(PartPlane partPlane_0)
	{
		return partPlane_0 switch
		{
			PartPlane.YZ => V3.UnitX, 
			PartPlane.XZ => V3.UnitY, 
			_ => V3.UnitZ, 
		};
	}

	public static V3 yRxTZtIs2jy(PartPlane partPlane_0)
	{
		return partPlane_0 switch
		{
			PartPlane.YZ => V3.UnitY, 
			PartPlane.XZ => V3.UnitX, 
			_ => V3.UnitX, 
		};
	}

	public static V3 hgkTZzDFgQu(PartPlane partPlane_0)
	{
		return partPlane_0 switch
		{
			PartPlane.YZ => V3.UnitZ, 
			PartPlane.XZ => V3.UnitZ, 
			_ => V3.UnitY, 
		};
	}

	public static PlaneFrame Frame(PartPlane plane, double depth)
	{
		return new PlaneFrame(bT8TZpUt0cK(plane) * depth, yRxTZtIs2jy(plane), hgkTZzDFgQu(plane));
	}

	public static V3 CspTPVf2uGx(PartPlane partPlane_0, V2 v2_0, double double_0)
	{
		return yRxTZtIs2jy(partPlane_0) * v2_0.X + hgkTZzDFgQu(partPlane_0) * v2_0.Y + bT8TZpUt0cK(partPlane_0) * double_0;
	}

	public static V2 Project(PartPlane plane, V3 p)
	{
		return new V2(V3.Dot(p, yRxTZtIs2jy(plane)), V3.Dot(p, hgkTZzDFgQu(plane)));
	}

	public static double gK4TPnATRBh(PartPlane partPlane_0, V3 v3_0)
	{
		return V3.Dot(v3_0, bT8TZpUt0cK(partPlane_0));
	}

	public static void Fn4TPsYjE4Z(double double_0, double double_1, ThicknessSide thicknessSide_0, out double double_2, out double double_3)
	{
		switch (thicknessSide_0)
		{
		case ThicknessSide.Center:
			double_2 = double_0 - 0.5 * double_1;
			double_3 = double_0 + 0.5 * double_1;
			break;
		case ThicknessSide.Negative:
			double_2 = double_0 - double_1;
			double_3 = double_0;
			break;
		default:
			double_2 = double_0;
			double_3 = double_0 + double_1;
			break;
		}
	}

	public static string Label(PartPlane plane)
	{
		return plane switch
		{
			PartPlane.YZ => "Mặt cạnh (YZ)", 
			PartPlane.XZ => "Mặt đứng (XZ)", 
			_ => "Mặt bằng (XY)", 
		};
	}

	internal static bool EEJ5Pfr9gldWx8GPhd07()
	{
		return dON6rNr9qYYVhDukvboU == null;
	}
}
