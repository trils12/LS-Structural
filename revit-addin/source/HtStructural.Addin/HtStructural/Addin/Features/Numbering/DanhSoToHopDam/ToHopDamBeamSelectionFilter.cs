using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

public class ToHopDamBeamSelectionFilter : ISelectionFilter
{
	internal static object qPh4STwBTrPTqvCDSgba;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001320)
		{
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool KMeqr8wB3e0rCyfcJSAQ()
	{
		return qPh4STwBTrPTqvCDSgba == null;
	}
}
