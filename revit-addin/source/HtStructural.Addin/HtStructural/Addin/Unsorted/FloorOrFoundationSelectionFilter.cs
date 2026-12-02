using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Unsorted;

public class FloorOrFoundationSelectionFilter : ISelectionFilter
{
	internal static object T50nTGQiEZLR9g9VcinG;

	public bool AllowElement(Element element_0)
	{
		if (!(element_0 is Floor))
		{
			if (element_0.Category != null)
			{
				return element_0.Category.Id.bqynAg4Pog4() == -2001300;
			}
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool jo09YIQi4f4y4Fjuc15k()
	{
		return T50nTGQiEZLR9g9VcinG == null;
	}
}
