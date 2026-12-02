using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

using Wall = Autodesk.Revit.DB.Wall;

public class WaterTankSelectionFilter : ISelectionFilter
{
	private static object fXqeliwYRuYrO0uCMrPW;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			if (!(element_0 is Wall))
			{
				if (element_0 is Floor)
				{
					return true;
				}
				if (element_0.Category != null)
				{
					int num = element_0.Category.Id.bqynAg4Pog4();
					if (num == -2000032L || num == -2001300L || num == -2000011L)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool acZ1DnwYJC4aW0yClcA7()
	{
		return fXqeliwYRuYrO0uCMrPW == null;
	}
}
