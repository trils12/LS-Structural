using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Unsorted;

public class UnsortedStructuralFramingSelectionFilter : ISelectionFilter
{
	internal static object qfBoEdwxCMZIO7f9vMhY;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category != null)
		{
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool oaQGo8wxiMwcjIlqqiwm()
	{
		return qfBoEdwxCMZIO7f9vMhY == null;
	}
}
