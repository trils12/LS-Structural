using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Unsorted;

public class FramingOrGridSelectionFilter : ISelectionFilter
{
	internal static object SVIMUrwxlEsyZqkvhBjS;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		int num = element_0.Category.Id.bqynAg4Pog4();
		if (num == -2001320 || num == -2000220)
		{
			return true;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool I2Hh1KwxM8rL3jVSbbiL()
	{
		return SVIMUrwxlEsyZqkvhBjS == null;
	}
}
