using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;

public class MultiMcdSelectionFilter : ISelectionFilter
{
	internal static object RvWN7SwwK7qmJ9HJ3jtv;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Viewport;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool znhKR8wwEGyobae6TKZ7()
	{
		return RvWN7SwwK7qmJ9HJ3jtv == null;
	}
}
