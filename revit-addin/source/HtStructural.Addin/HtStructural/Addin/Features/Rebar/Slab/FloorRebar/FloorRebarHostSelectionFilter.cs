using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Wall = Autodesk.Revit.DB.Wall;

public class FloorRebarHostSelectionFilter : ISelectionFilter
{
	private readonly FloorRebarHostMode oqlitZ1Lkgm;

	private static object AFqWyRQikVQ6g8vsG1Rj;

	public FloorRebarHostSelectionFilter(FloorRebarHostMode floorRebarHostMode_1)
	{
		oqlitZ1Lkgm = floorRebarHostMode_1;
	}

	public bool AllowElement(Element element_0)
	{
		if (oqlitZ1Lkgm != FloorRebarHostMode.VerticalWall)
		{
			if (!(element_0 is Floor))
			{
				if (oqlitZ1Lkgm != FloorRebarHostMode.HorizontalSlab || element_0.Category == null)
				{
					return false;
				}
				return element_0.Category.Id.bqynAg4Pog4() == -2001300;
			}
			return true;
		}
		return element_0 is Wall;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool BbfnRNQiAUsmjN6wyxgl()
	{
		return AFqWyRQikVQ6g8vsG1Rj == null;
	}
}
