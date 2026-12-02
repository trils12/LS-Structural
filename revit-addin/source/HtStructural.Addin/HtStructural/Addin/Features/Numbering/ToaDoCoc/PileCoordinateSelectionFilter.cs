using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

public class PileCoordinateSelectionFilter : ISelectionFilter
{
	internal static object OIIVdfwvMsnCXqtVfAOw;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		int num = element_0.Category.Id.bqynAg4Pog4();
		if (num != -2001300)
		{
			return num == -2001330;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool HIDeJZwv9Es6dFiRMR7c()
	{
		return OIIVdfwvMsnCXqtVfAOw == null;
	}
}
