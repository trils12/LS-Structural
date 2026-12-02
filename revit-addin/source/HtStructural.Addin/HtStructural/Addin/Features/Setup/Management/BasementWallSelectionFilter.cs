using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Setup.Management;

public class BasementWallSelectionFilter : ISelectionFilter
{
	internal static object VcYXT1wRbvc155QtKs0I;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2000011;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool APlRLCwRvlPb13t9fTV4()
	{
		return VcYXT1wRbvc155QtKs0I == null;
	}
}
