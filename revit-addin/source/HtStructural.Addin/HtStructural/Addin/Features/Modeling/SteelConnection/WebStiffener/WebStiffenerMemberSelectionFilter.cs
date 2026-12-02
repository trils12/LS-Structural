using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.WebStiffener;

public class WebStiffenerMemberSelectionFilter : ISelectionFilter
{
	private static object VYi0cmwbNhZNXwB3TpLZ;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category != null)
		{
			int num = element_0.Category.Id.bqynAg4Pog4();
			if ((num == -2001330 || num == -2001320) && element_0 is FamilyInstance { StructuralMaterialType: not StructuralMaterialType.Concrete })
			{
				return true;
			}
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool OLCSEXwbcEyZpdubu5xj()
	{
		return VYi0cmwbNhZNXwB3TpLZ == null;
	}
}
