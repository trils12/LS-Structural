using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Unsorted;

public class AllowAllSelectionFilter : ISelectionFilter
{
	internal static object KNpI9xwniSkCyBoB7QBs;

	public bool AllowElement(Element element_0)
	{
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool hReIgTwnePL7caqaWhRK()
	{
		return KNpI9xwniSkCyBoB7QBs == null;
	}
}
