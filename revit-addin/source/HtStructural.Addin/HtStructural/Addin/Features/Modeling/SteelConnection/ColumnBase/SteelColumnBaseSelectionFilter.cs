using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ColumnBase;

public class SteelColumnBaseSelectionFilter : ISelectionFilter
{
	internal static object mRWH09wDrUQSNrNemveB;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001330)
		{
			return false;
		}
		if (element_0 is FamilyInstance familyInstance)
		{
			return familyInstance.StructuralMaterialType != StructuralMaterialType.Concrete;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool AqnyFlwDXRsNPhlkxVvd()
	{
		return mRWH09wDrUQSNrNemveB == null;
	}
}
