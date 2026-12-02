using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public class TinhmongbangGridSelectionFilter : ISelectionFilter
{
	private static object w62GS96LR9Y5Up365HSG;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Grid;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool Nc6oNX6LJaLYJYN9EksO()
	{
		return w62GS96LR9Y5Up365HSG == null;
	}
}
