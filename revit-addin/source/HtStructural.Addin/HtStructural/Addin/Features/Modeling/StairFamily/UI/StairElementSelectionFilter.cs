using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class StairElementSelectionFilter : ISelectionFilter
{
	private static object U2ehaTrUmbZOxMoGygM6;

	public bool AllowElement(Element element_0)
	{
		if (element_0 is Stairs || element_0 is StairsRun)
		{
			return true;
		}
		return element_0 is StairsLanding;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool GDbnoErUjNfncVRneb3h()
	{
		return U2ehaTrUmbZOxMoGygM6 == null;
	}
}
