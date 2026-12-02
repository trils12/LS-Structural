using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Utility.ShowFirstLast;

internal class ShowFirstLastFramingSelectionFilter : ISelectionFilter
{
	private static object xCdpRgQlo0ohbenId3mw;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2001320L;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool Kfe4bPQlkLWRQGWGDJim()
	{
		return xCdpRgQlo0ohbenId3mw == null;
	}
}
