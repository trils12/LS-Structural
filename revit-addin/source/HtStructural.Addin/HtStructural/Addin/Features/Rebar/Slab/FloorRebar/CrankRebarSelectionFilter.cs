using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class CrankRebarSelectionFilter : ISelectionFilter
{
	private static object bw0w8tQiQm4cNI1cjvGo;

	public bool AllowElement(Element element_0)
	{
		return element_0 is Rebar;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool lKngqkQi6dL4RMVoVMk2()
	{
		return bw0w8tQiQm4cNI1cjvGo == null;
	}
}
