using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnAltColumnSelectionFilter : ISelectionFilter
{
	private readonly HashSet<ElementId> dP6HCj02tDW;

	internal static object jn0gQnwxHM9kEQHoamjZ;

	public ColumnAltColumnSelectionFilter(List<BuiltInCategory> list_0)
	{
		dP6HCj02tDW = new HashSet<ElementId>(list_0.Select((BuiltInCategory c) => ElementIdCompat.KSInAEUoaV8((int)c)));
	}

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category != null)
		{
			return dP6HCj02tDW.Contains(element_0.Category.Id);
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool YtkGn4wxUKXMwhgI5WNh()
	{
		return jn0gQnwxHM9kEQHoamjZ == null;
	}
}
