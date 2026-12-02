using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

public class McdFoundationSelectionFilter : ISelectionFilter
{
	internal static object HWeySRwnchGx6kpoQ4nR;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			if (element_0.Category != null)
			{
				return element_0.Category.Id.bqynAg4Pog4() == -2001300;
			}
			return false;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool lIs9xiwnTJjJBcJmIc46()
	{
		return HWeySRwnchGx6kpoQ4nR == null;
	}
}
