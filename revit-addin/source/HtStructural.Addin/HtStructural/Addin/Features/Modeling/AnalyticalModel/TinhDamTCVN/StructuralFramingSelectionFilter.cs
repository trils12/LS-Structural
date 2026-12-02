using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class StructuralFramingSelectionFilter : ISelectionFilter
{
	private static object WPFJIm6uep55RvHt1x10;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2001320;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool vk17En6ule7IKDXXco5x()
	{
		return WPFJIm6uep55RvHt1x10 == null;
	}
}
