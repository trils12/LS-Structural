using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class CoreFoundationFoundationSelectionFilter : ISelectionFilter
{
	private static object T8boY8wP2pIR2uEqFkJ8;

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category != null)
		{
			long num = element_0.Category.Id.HRlnAakAwKx();
			if (num == -2001300L)
			{
				return true;
			}
			return num == -2001320L;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool i2tSh2wPfgPMhNmROlFe()
	{
		return T8boY8wP2pIR2uEqFkJ8 == null;
	}
}
