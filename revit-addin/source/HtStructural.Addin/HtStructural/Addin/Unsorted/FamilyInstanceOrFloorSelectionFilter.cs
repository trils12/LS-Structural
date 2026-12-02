using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Unsorted;

public class FamilyInstanceOrFloorSelectionFilter : ISelectionFilter
{
	internal static object Y7fFqcwnU8o3inIXbgt7;

	public bool AllowElement(Element element_0)
	{
		if (element_0 is FamilyInstance)
		{
			return true;
		}
		return element_0 is Floor;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool u5cw2rwnLAnw6HT8m64N()
	{
		return Y7fFqcwnU8o3inIXbgt7 == null;
	}
}
