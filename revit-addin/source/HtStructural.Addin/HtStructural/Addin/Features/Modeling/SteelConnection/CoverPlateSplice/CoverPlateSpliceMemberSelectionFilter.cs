using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;

public class CoverPlateSpliceMemberSelectionFilter : ISelectionFilter
{
	internal static object TJMDZehg6jbibeE7uACX;

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		int num = element_0.Category.Id.bqynAg4Pog4();
		if (num == -2001320)
		{
			return true;
		}
		return num == -2001330;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool r8q6URhgrbahLyxbHqnm()
	{
		return TJMDZehg6jbibeE7uACX == null;
	}
}
