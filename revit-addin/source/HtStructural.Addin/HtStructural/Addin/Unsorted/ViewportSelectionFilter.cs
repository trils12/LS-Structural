using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Unsorted;

public class ViewportSelectionFilter : ISelectionFilter
{
	private static object vNxOuBwJcAddmjI5WvIA;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Viewport;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool oOxKaOwJT3xI65DeneIn()
	{
		return vNxOuBwJcAddmjI5WvIA == null;
	}
}
