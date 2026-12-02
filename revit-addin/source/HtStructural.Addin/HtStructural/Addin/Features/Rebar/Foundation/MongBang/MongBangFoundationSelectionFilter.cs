using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangFoundationSelectionFilter : ISelectionFilter
{
	private static object O9hnCXwppKJAhxcyYjRv;

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.HRlnAakAwKx();
		if (num != -2001300L)
		{
			return num == -2001320L;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool rBtYg5wptpPXN7K14e5R()
	{
		return O9hnCXwppKJAhxcyYjRv == null;
	}
}
