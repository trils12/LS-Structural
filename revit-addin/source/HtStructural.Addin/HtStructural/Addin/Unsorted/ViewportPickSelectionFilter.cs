using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Unsorted;

public class ViewportPickSelectionFilter : ISelectionFilter
{
	internal static object cWTbVUwnvu5jFV04Pxg9;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Viewport;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool GwlOxBwnBBA6Fqt0Y3b5()
	{
		return cWTbVUwnvu5jFV04Pxg9 == null;
	}
}
