using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class AnalyticalOrFramingSelectionFilter : ISelectionFilter
{
	internal static object fn4JDbQYFCHcodvbA8vn;

	public bool AllowElement(Element element_0)
	{
		if (!(element_0 is AnalyticalMember))
		{
			if (element_0.Category != null)
			{
				long value = element_0.Category.Id.Value;
				if (value == -2001320L || value == -2001330L)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool yfjyT1QYYvO0ULGblxMt()
	{
		return fn4JDbQYFCHcodvbA8vn == null;
	}
}
