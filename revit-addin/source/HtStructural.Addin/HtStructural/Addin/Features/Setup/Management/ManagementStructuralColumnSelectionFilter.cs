using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Setup.Management;

public class ManagementStructuralColumnSelectionFilter : ISelectionFilter
{
	private static object J97sOawPjNFnwkfstf4s;

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2001330;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool AXYpW4wPNKP4nKnURWQF()
	{
		return J97sOawPjNFnwkfstf4s == null;
	}
}
