using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

public class StripFootingSelectionFilter : ISelectionFilter
{
	private static object Kyxvb8Qsap9rngx8xEiS;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null && element_0.Category != null)
		{
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001300)
			{
				return true;
			}
			return num == -2001320;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool wW6CkyQsKB03XftFck0u()
	{
		return Kyxvb8Qsap9rngx8xEiS == null;
	}
}
