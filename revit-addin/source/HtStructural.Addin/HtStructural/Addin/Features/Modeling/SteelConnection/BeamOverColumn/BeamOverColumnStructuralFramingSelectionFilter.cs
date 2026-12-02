using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;

public class BeamOverColumnStructuralFramingSelectionFilter : ISelectionFilter
{
	private static object rMeUpOhar54OjCH5QZM4;

	public bool AllowElement(Element element_0)
	{
		if (!(element_0 is FamilyInstance { Category: not null } familyInstance))
		{
			return false;
		}
		return familyInstance.Category.Id.bqynAg4Pog4() == -2001320;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool ADcBqOhaXb5KQDXg6vno()
	{
		return rMeUpOhar54OjCH5QZM4 == null;
	}
}
