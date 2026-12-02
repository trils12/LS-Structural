using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

internal sealed class FloorSelectionFilter : ISelectionFilter
{
	private static object OigKioQedu4qfk2eVhnD;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Floor;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool CRfvulQepZq9vZCr9W8G()
	{
		return OigKioQedu4qfk2eVhnD == null;
	}
}
