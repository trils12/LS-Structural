using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public class GridOrRefPlaneSelectionFilter : ISelectionFilter
{
	private static object hA2YJWwnJHb30yIhrRvh;

	public bool AllowElement(Element element_0)
	{
		if (element_0 is Grid)
		{
			return true;
		}
		return element_0 is ReferencePlane;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool HthkhAwnDCyVRrQCTPTH()
	{
		return hA2YJWwnJHb30yIhrRvh == null;
	}
}
