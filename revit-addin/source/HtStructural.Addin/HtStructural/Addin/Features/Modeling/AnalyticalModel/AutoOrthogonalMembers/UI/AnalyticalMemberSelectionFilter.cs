using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.UI;

public class AnalyticalMemberSelectionFilter : ISelectionFilter
{
	private static object PO0rr9670Sw1uAAqp7qU;

	public bool AllowElement(Element element_0)
	{
		return element_0 is AnalyticalMember;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool fvnjJd672NJyj1Wb65h8()
	{
		return PO0rr9670Sw1uAAqp7qU == null;
	}
}
