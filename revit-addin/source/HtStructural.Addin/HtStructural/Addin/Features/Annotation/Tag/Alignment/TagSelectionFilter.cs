using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Annotation.Tag.Alignment;

internal class TagSelectionFilter : ISelectionFilter
{
	private readonly ElementId OmUD7KPSj2;

	private static object mtWUp3h5v1Jmeq4tcXWV;

	public TagSelectionFilter(ElementId elementId_1)
	{
		OmUD7KPSj2 = elementId_1;
	}

	public bool AllowElement(Element element_0)
	{
		try
		{
			return element_0?.Category != null && element_0.Category.Id == OmUD7KPSj2;
		}
		catch
		{
			return false;
		}
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool dUanVjh5ByxqOXFtjtEE()
	{
		return mtWUp3h5v1Jmeq4tcXWV == null;
	}
}
