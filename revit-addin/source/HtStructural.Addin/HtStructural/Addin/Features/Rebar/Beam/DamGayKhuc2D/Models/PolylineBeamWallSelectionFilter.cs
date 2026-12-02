using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

internal class PolylineBeamWallSelectionFilter : ISelectionFilter
{
	private static object eRMZqrQmNqiTnPTPw2PY;

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.bqynAg4Pog4();
		if (num == -2001320L || num == -2001330L)
		{
			return true;
		}
		return num == -2000011L;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool mk8prCQmc8EWEmCDkGKU()
	{
		return eRMZqrQmNqiTnPTPw2PY == null;
	}
}
