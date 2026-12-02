using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.MomentEndPlate;

public class MomentEndPlateMemberSelectionFilter : ISelectionFilter
{
	private static object Gsxehqhas9BGwEj8EvOg;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		int num = element_0.Category.Id.bqynAg4Pog4();
		if ((num != -2001330 && num != -2001320) || !(element_0 is FamilyInstance { StructuralMaterialType: StructuralMaterialType.Steel }))
		{
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool YcKJA7haHtJ5XW5NppNW()
	{
		return Gsxehqhas9BGwEj8EvOg == null;
	}
}
