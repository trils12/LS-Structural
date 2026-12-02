using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class LevelSelectionFilter : ISelectionFilter
{
	private static object OsDqhMwnnTrKpnGReb3d;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Level;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool X5O0BmwnsFStrHRmyBbu()
	{
		return OsDqhMwnnTrKpnGReb3d == null;
	}
}
