using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class DetailCurveSelectionFilter : ISelectionFilter
{
	private static object pGGkJ4rUiAPZO3H91vbk;

	public bool AllowElement(Element element_0)
	{
		return (element_0 as DetailCurve)?.GeometryCurve != null;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool MD112GrUe9s843EWVycV()
	{
		return pGGkJ4rUiAPZO3H91vbk == null;
	}
}
