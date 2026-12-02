using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Column;

public class ColumnSelectionFilter : ISelectionFilter
{
	private static object CO7t0Eh83H72fbriKwtU;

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

	internal static bool CdHLSgh8Z3ZJmeI7bLO1()
	{
		return CO7t0Eh83H72fbriKwtU == null;
	}
}
