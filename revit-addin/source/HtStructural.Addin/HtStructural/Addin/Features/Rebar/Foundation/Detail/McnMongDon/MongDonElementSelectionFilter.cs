using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class MongDonElementSelectionFilter : ISelectionFilter
{
	internal static object g3sYUWQVqkxHPtM1y6qx;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		if (element_0 is Floor)
		{
			return false;
		}
		long num = element_0.Category.Id.bqynAg4Pog4();
		if (num != -2001300L && num != -2001330L)
		{
			return num == -2001320L;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool xQQxNSQVgKuyIlWtHItW()
	{
		return g3sYUWQVqkxHPtM1y6qx == null;
	}
}
