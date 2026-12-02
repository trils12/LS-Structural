using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AnalyticalElementSelectionFilter : ISelectionFilter
{
	internal static object KM5CRtQYB65oYCuSyqfk;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			if (element_0 is LineLoad || element_0 is AreaLoad)
			{
				return true;
			}
			if (element_0.Category != null)
			{
				long num = element_0.Category.Id.bqynAg4Pog4();
				if (num == -2001320L || num == -2000032L || num == -2005202L || num == -2005203L || element_0.GetType().Name == "AnalyticalMember")
				{
					return true;
				}
				return element_0.GetType().Name == "AnalyticalPanel";
			}
			return false;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool GLDp33QYGd73f7i88NhQ()
	{
		return KM5CRtQYB65oYCuSyqfk == null;
	}
}
