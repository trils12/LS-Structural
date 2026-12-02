using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class SlabRebarSelectionFilter : ISelectionFilter
{
	private static object yg7T29Ql1n0kOytXkW5r;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			if (!(element_0 is Rebar rebar))
			{
				return false;
			}
			ElementId hostId = rebar.GetHostId();
			if (hostId == null || hostId == ElementId.InvalidElementId)
			{
				return false;
			}
			Element element = element_0.Document.GetElement(hostId);
			if (element == null || element.Category == null)
			{
				return false;
			}
			BuiltInCategory value = (BuiltInCategory)element.Category.Id.Value;
			if (value != BuiltInCategory.OST_Floors)
			{
				return value == BuiltInCategory.OST_StructuralFoundation;
			}
			return true;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool EipxcTQl7laVfUQfC5AE()
	{
		return yg7T29Ql1n0kOytXkW5r == null;
	}
}
