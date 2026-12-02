using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class AnalyticalPanelSelectionFilter : ISelectionFilter
{
	internal static object TVFDse62RwxWfJ6GwBgT;

	public bool AllowElement(Element element_0)
	{
		return element_0 is AnalyticalPanel;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool OI2YNH62JgYDbbrjSxCI()
	{
		return TVFDse62RwxWfJ6GwBgT == null;
	}
}
