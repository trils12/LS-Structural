using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

public class PileSelectionFilter : ISelectionFilter
{
	internal static object xIfp5Twv6rG11GTFOsil;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category != null)
		{
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001300)
			{
				return true;
			}
			return num == -2001330;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool uUDbkxwvrkGSDqVqqf9f()
	{
		return xIfp5Twv6rG11GTFOsil == null;
	}
}
