using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Floor = Autodesk.Revit.DB.Floor;

public class FoundationElementSelectionFilter : ISelectionFilter
{
	private readonly HashSet<string> YeJHMyv6vqG;

	private readonly HashSet<string> HGaHMSnYfEk;

	private static object s1W469wmZkdZ2mDBUCpK;

	public FoundationElementSelectionFilter(HashSet<string> hashSet_2 = null, HashSet<string> hashSet_3 = null)
	{
		YeJHMyv6vqG = hashSet_2;
		HGaHMSnYfEk = hashSet_3;
	}

	public bool AllowElement(Element element_0)
	{
		if (element_0 != null)
		{
			Category category = element_0.Category;
			if (category == null || category.Id.bqynAg4Pog4() != -2001300)
			{
				return false;
			}
			if ((YeJHMyv6vqG == null || YeJHMyv6vqG.Count == 0) & (HGaHMSnYfEk == null || HGaHMSnYfEk.Count == 0))
			{
				return true;
			}
			if (!(element_0 is FamilyInstance { Symbol: var symbol } familyInstance) || symbol?.Family == null)
			{
				if (!(element_0 is Floor { FloorType: not null } floor))
				{
					return false;
				}
				if (HGaHMSnYfEk == null)
				{
					return false;
				}
				return HGaHMSnYfEk.Contains(floor.FloorType.Name);
			}
			string item = familyInstance.Symbol.Family.Name + ":" + familyInstance.Symbol.Name;
			if (YeJHMyv6vqG != null)
			{
				return YeJHMyv6vqG.Contains(item);
			}
			return false;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool J6d4GpwmPEMMd51kbhZy()
	{
		return s1W469wmZkdZ2mDBUCpK == null;
	}
}
