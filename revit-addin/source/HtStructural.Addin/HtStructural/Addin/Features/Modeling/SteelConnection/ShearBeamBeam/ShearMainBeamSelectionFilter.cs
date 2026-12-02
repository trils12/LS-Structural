using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;

public class ShearMainBeamSelectionFilter : ISelectionFilter
{
	internal static object h24ntGwDFUK9yoLlTogv;

	public bool AllowElement(Element element_0)
	{
		if (((element_0.Category != null) ? element_0.Category.Id.bqynAg4Pog4() : 0) != -2001320 || !(element_0 is FamilyInstance { StructuralMaterialType: not StructuralMaterialType.Concrete }))
		{
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool nnUkKuwDYreA7vwkgXvH()
	{
		return h24ntGwDFUK9yoLlTogv == null;
	}
}
