using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class PlaneProjectionExtensions
{
	internal static object uyHjhCwVk2fbSIt6ZTpq;

	public static XYZ eHpndf32whA(this XYZ xyz_0, SimplePlane simplePlane_0)
	{
		if (simplePlane_0 == null)
		{
			return null;
		}
		double num = (xyz_0 - simplePlane_0.Origin).DotProduct(simplePlane_0.Normal);
		return xyz_0 - simplePlane_0.Normal * num;
	}

	internal static bool fUWbxJwVAUCYZtDnF2Zg()
	{
		return uyHjhCwVk2fbSIt6ZTpq == null;
	}
}
