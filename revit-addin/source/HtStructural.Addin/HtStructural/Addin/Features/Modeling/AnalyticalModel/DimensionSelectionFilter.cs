using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class DimensionSelectionFilter : ISelectionFilter
{
	private static object JcnlvIwRC1fYNaBA4SoY;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		if (element_0 is Rebar)
		{
			return false;
		}
		BuiltInCategory value = (BuiltInCategory)element_0.Category.Id.Value;
		if (value == BuiltInCategory.OST_StructuralFraming || value == BuiltInCategory.OST_StructuralColumns || value == BuiltInCategory.OST_Floors || value == BuiltInCategory.OST_Walls || value == BuiltInCategory.OST_StructuralFoundation || value == BuiltInCategory.OST_EdgeSlab)
		{
			return true;
		}
		return value == BuiltInCategory.OST_Parts;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool Cvck7twRiPVMVUg0QlkC()
	{
		return JcnlvIwRC1fYNaBA4SoY == null;
	}
}
