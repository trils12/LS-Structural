using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using Parameter = Autodesk.Revit.DB.Parameter;

public class MongBangSupportSelectionFilter : ISelectionFilter
{
	private static object lG7VjTwpKOYEmFPoMfxe;

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category != null)
		{
			switch (element_0.Category.Id.HRlnAakAwKx())
			{
			case -2001330L:
			case -2000100L:
				return true;
			default:
				return false;
			case -2000011L:
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
				if (parameter != null)
				{
					return parameter.AsInteger() == 1;
				}
				return false;
			}
			}
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool URrhLwwpEcAi6lLZZfmj()
	{
		return lG7VjTwpKOYEmFPoMfxe == null;
	}
}
