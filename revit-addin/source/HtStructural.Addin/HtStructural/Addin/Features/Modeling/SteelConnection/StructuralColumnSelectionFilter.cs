using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public class StructuralColumnSelectionFilter : ISelectionFilter
{
	internal static object uKeKDyhawBZ9eARDn28d;

	public bool AllowElement(Element element_0)
	{
		if (!(element_0 is FamilyInstance { Category: not null } familyInstance))
		{
			return false;
		}
		return familyInstance.Category.Id.bqynAg4Pog4() == -2001330;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool CnaOyyhaQsa6cY9tmqnb()
	{
		return uKeKDyhawBZ9eARDn28d == null;
	}
}
