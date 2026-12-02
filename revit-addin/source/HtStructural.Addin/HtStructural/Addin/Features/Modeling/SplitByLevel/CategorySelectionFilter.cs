using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

internal sealed class CategorySelectionFilter : ISelectionFilter
{
	private readonly int uwvlb6WSopO;

	internal static object Wq7DnrQwZZpiqRj3QEXe;

	public CategorySelectionFilter(BuiltInCategory builtInCategory_0)
	{
		uwvlb6WSopO = (int)builtInCategory_0;
	}

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category != null)
		{
			return element_0.Category.Id.bqynAg4Pog4() == uwvlb6WSopO;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool PKO4yXQwPHPvBTH5iWuP()
	{
		return Wq7DnrQwZZpiqRj3QEXe == null;
	}
}
