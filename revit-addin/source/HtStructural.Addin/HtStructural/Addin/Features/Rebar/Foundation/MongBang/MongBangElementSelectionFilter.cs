using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangElementSelectionFilter : ISelectionFilter
{
	private readonly Document MQ5iVltw0sD;

	internal static object HLNyVcwtVvSIYmU2K1eL;

	public MongBangElementSelectionFilter(Document document_1)
	{
		MQ5iVltw0sD = document_1;
	}

	public bool AllowElement(Element element_0)
	{
		return MongBangRevitHelper.pFriHlEbXYT(MQ5iVltw0sD, element_0);
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool abfldnwtnyFngrt7o0dr()
	{
		return HLNyVcwtVvSIYmU2K1eL == null;
	}
}
