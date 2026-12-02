using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

public class CrankHostSelectionFilter : ISelectionFilter
{
	private static object zItnajQiXVa8ej0o6Xiv;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		int num = element_0.Category.Id.bqynAg4Pog4();
		if (num == -2000032 || num == -2001320)
		{
			return true;
		}
		return num == -2001300;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool g3NIheQi0T1J0xipgcb5()
	{
		return zItnajQiXVa8ej0o6Xiv == null;
	}
}
