using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

public class StructuralBeamSelectionFilter : ISelectionFilter
{
	internal static object AfvE0ZwnZtU1d7xbmjxH;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		if (element_0.Category != null)
		{
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool Jx5IOQwnPP0JHY97rEhh()
	{
		return AfvE0ZwnZtU1d7xbmjxH == null;
	}
}
