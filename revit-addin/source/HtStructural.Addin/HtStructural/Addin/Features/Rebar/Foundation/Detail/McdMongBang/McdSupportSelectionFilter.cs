using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

public class McdSupportSelectionFilter : ISelectionFilter
{
	internal static object USD1M7Qs48vTdudVRYa8;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		int num = element_0.Category.Id.bqynAg4Pog4();
		if (num == -2001330 || num == -2000100 || num == -2000011 || num == -2001300)
		{
			return true;
		}
		return num == -2001320;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool rc7qhRQsoPu0IGjoIyPN()
	{
		return USD1M7Qs48vTdudVRYa8 == null;
	}
}
