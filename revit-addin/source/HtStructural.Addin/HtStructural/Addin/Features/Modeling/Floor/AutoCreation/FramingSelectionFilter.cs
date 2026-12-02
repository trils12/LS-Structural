using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Floor.AutoCreation;

public class FramingSelectionFilter : ISelectionFilter
{
	internal static object Rn93BnwZZq3YnWT7IIOi;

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

	internal static bool DEChhGwZP50TC5cjrGpB()
	{
		return Rn93BnwZZq3YnWT7IIOi == null;
	}
}
