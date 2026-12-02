using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Utility.SelectByCategory;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarOnlySelectionFilter : ISelectionFilter
{
	private static object stpP1Oh7mufVxWHf9DjL;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Rebar;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool dGXBCxh7jVRG8aNr0CtY()
	{
		return stpP1Oh7mufVxWHf9DjL == null;
	}
}
