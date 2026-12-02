using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

public class MongGroupSelectionFilter : ISelectionFilter
{
	private static object NaBCyvwvdwbUsrUI8QZ1;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category != null)
		{
			return element_0.Category.Id.bqynAg4Pog4() == -2001300;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool nRGWlVwvpEft2m5jwetp()
	{
		return NaBCyvwvdwbUsrUI8QZ1 == null;
	}
}
