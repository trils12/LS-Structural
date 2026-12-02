using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;

public class ShearSecondaryBeamSelectionFilter : ISelectionFilter
{
	private readonly ElementId EsKUbgc071o;

	internal static object iX2AinwbH3ASf9ZmhnWM;

	public ShearSecondaryBeamSelectionFilter(ElementId elementId_1)
	{
		EsKUbgc071o = elementId_1;
	}

	public bool AllowElement(Element element_0)
	{
		if (!(element_0.Id == EsKUbgc071o))
		{
			if (((element_0.Category != null) ? element_0.Category.Id.bqynAg4Pog4() : 0) != -2001320 || !(element_0 is FamilyInstance { StructuralMaterialType: not StructuralMaterialType.Concrete }))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool wwNt5fwbUTTfUCLmHGiF()
	{
		return iX2AinwbH3ASf9ZmhnWM == null;
	}
}
