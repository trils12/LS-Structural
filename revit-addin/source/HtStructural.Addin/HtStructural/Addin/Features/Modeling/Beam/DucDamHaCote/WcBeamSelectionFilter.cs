using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Beam.DucDamHaCote;

public class WcBeamSelectionFilter : ISelectionFilter
{
	private static object PJxPYNQQoYnYmTlZPt5f;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001320L)
		{
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool Ngc4iWQQkdv09SEdfZ3S()
	{
		return PJxPYNQQoYnYmTlZPt5f == null;
	}
}
