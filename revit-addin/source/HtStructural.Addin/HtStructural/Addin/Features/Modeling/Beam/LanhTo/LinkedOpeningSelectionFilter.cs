using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

using Wall = Autodesk.Revit.DB.Wall;

public class LinkedOpeningSelectionFilter : ISelectionFilter
{
	private object n3ylraF9vrJ;

	private List<BuiltInCategory> puRlrK35lHK;

	private bool y8MlrE8R6UD;

	private bool gJHlr4NFUPT;

	private bool OtTlroZiyay;

	internal static object CEUxlhQ6YUWwsfW8m1pu;

	public LinkedOpeningSelectionFilter(RevitLinkInstance revitLinkInstance_0, List<BuiltInCategory> list_1, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true)
	{
		n3ylraF9vrJ = revitLinkInstance_0;
		puRlrK35lHK = list_1;
		y8MlrE8R6UD = bool_2;
		gJHlr4NFUPT = bool_3;
		OtTlroZiyay = bool_4;
	}

	public bool AllowElement(Element element_0)
	{
		return element_0.Id == ((Element)n3ylraF9vrJ).Id;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		Document linkDocument = ((RevitLinkInstance)n3ylraF9vrJ).GetLinkDocument();
		if (linkDocument == null)
		{
			return false;
		}
		Element KMlJGoHXkH5 = linkDocument.GetElement(reference_0.LinkedElementId);
		if (KMlJGoHXkH5 != null && KMlJGoHXkH5.Category != null)
		{
			if (!puRlrK35lHK.Any((BuiltInCategory c) => (int)c == KMlJGoHXkH5.Category.Id.bqynAg4Pog4()))
			{
				return false;
			}
			if (!(KMlJGoHXkH5 is FamilyInstance familyInstance))
			{
				if (KMlJGoHXkH5 is Wall wall)
				{
					if (wall.WallType.Kind != WallKind.Curtain)
					{
						return false;
					}
					return OtTlroZiyay;
				}
				return true;
			}
			bool flag = false;
			if (familyInstance.Host is Wall wall2)
			{
				flag = wall2.WallType.Kind == WallKind.Basic;
			}
			if (!flag || y8MlrE8R6UD)
			{
				if (flag || gJHlr4NFUPT)
				{
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static bool B67jQCQ6dn6mqvM4WMLi()
	{
		return CEUxlhQ6YUWwsfW8m1pu == null;
	}
}
