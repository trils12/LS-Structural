using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabSelectionFilter : ISelectionFilter
{
	internal static object uXTdYnwPKQMnkwpyma5C;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category != null)
		{
			int num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2000032 || num == -2001300 || num == -2000151)
			{
				return true;
			}
			return num == -2000180;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool Pm4B8twPEFVmJ6scetaT()
	{
		return uXTdYnwPKQMnkwpyma5C == null;
	}
}
