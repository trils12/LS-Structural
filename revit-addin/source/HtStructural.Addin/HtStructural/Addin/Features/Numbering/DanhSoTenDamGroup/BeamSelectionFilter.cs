using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;

public class BeamSelectionFilter : ISelectionFilter
{
	private static object gAKDduwBqwR7Hl6DyV7O;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001320)
		{
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool ST6ETWwBgpXhWDVhkBjF()
	{
		return gAKDduwBqwR7Hl6DyV7O == null;
	}
}
