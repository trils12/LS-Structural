using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public class BeamColumnSelectionFilter : ISelectionFilter
{
	private bool jd0UL45f2fA;

	private bool MbaULo9u6j1;

	private static object BtHfHCwTs2Ri20Ux1FbN;

	public BeamColumnSelectionFilter(bool bool_2, bool bool_3)
	{
		jd0UL45f2fA = bool_2;
		MbaULo9u6j1 = bool_3;
	}

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		if (!jd0UL45f2fA || element_0.Category.Id.bqynAg4Pog4() != -2001320)
		{
			if (!MbaULo9u6j1 || element_0.Category.Id.bqynAg4Pog4() != -2001330)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool N7Yn59wTHDdedVLHQTfe()
	{
		return BtHfHCwTs2Ri20Ux1FbN == null;
	}
}
