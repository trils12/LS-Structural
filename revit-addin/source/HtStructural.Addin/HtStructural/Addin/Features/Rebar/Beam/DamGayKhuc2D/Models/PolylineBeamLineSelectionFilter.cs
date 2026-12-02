using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

internal class PolylineBeamLineSelectionFilter : ISelectionFilter
{
	private static object Nqb7rqQmxAkElvdqgCM7;

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			if (!(element_0 is CurveElement))
			{
				return (element_0.Category?.Id.bqynAg4Pog4() ?? (-1)) == -2000051L;
			}
			return true;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool Dy0JoIQmmqlYG6jTUdwR()
	{
		return Nqb7rqQmxAkElvdqgCM7 == null;
	}
}
