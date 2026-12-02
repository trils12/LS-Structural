using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

public class DimColumnSelectionFilter : ISelectionFilter
{
	private readonly bool USP34QkiTc;

	private readonly bool SEh3ooVPKF;

	private static object gqt3l0h8QHt4mIh5Gr0l;

	public DimColumnSelectionFilter(bool bool_2, bool bool_3)
	{
		USP34QkiTc = bool_2;
		SEh3ooVPKF = bool_3;
	}

	public bool AllowElement(Element element_0)
	{
		if (!USP34QkiTc || !(element_0 is FamilyInstance { Category: not null } familyInstance))
		{
			if (!SEh3ooVPKF || !(element_0 is Wall))
			{
				return false;
			}
			return true;
		}
		return familyInstance.Category.Id.bqynAg4Pog4() == -2001330;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool gYGx7dh86jD2MMDhIdE1()
	{
		return gqt3l0h8QHt4mIh5Gr0l == null;
	}
}
