using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class GridSelectionFilter : ISelectionFilter
{
	private static object Ti8BFxwVtCc58gevm7Pv;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Grid;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool CbTXbFwVzx4LHRWYqoC9()
	{
		return Ti8BFxwVtCc58gevm7Pv == null;
	}
}
