using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

public class LeanConcreteHostSelectionFilter : ISelectionFilter
{
	private static object hcPPXTQNDed9goxiX3pR;

	public bool AllowElement(Element element_0)
	{
		return ModelBeTongLotCommand.LTMeXTQcvSa(element_0);
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool OL1vF0QNb0I8uTOTivb3()
	{
		return hcPPXTQNDed9goxiX3pR == null;
	}
}
