using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Column.SectionDetail;

public class ColumnSectionSelectionFilter : ISelectionFilter
{
	internal static object oDQDHthSzXZilRTP9OMk;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001330)
		{
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool QuhO49hWVssJryPw24CN()
	{
		return oDQDHthSzXZilRTP9OMk == null;
	}
}
