using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class McdBeamSelectionFilter : ISelectionFilter
{
	internal static object K3YyE6wnmJK28sbZejW0;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			if (element_0.Category == null)
			{
				return false;
			}
			if (element_0.Category.Id.bqynAg4Pog4() != -2001320)
			{
				return element_0.Category.Id.bqynAg4Pog4() == -2001330;
			}
			return true;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool SYN886wnj9nfnvqNRQ60()
	{
		return K3YyE6wnmJK28sbZejW0 == null;
	}
}
