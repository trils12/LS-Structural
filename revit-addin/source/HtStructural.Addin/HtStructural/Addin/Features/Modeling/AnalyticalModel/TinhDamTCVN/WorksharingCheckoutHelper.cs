using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class WorksharingCheckoutHelper
{
	internal static object MAf8M4wewtZgtFwxHB5X;

	public static bool N4psRo9oure(Document document_0, ElementId elementId_0)
	{
		if (document_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return false;
		}
		if (document_0.IsWorkshared)
		{
			try
			{
				return WorksharingUtils.GetCheckoutStatus(document_0, elementId_0) != CheckoutStatus.OwnedByOtherUser;
			}
			catch
			{
				return true;
			}
		}
		return true;
	}

	public static ISet<ElementId> wTwsRkNDNE8(Document document_0, IEnumerable<ElementId> ienumerable_0, out List<ElementId> list_0)
	{
		list_0 = new List<ElementId>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		if (document_0 == null || ienumerable_0 == null)
		{
			return hashSet;
		}
		List<ElementId> list = ienumerable_0.Where((ElementId id) => id != null && id != ElementId.InvalidElementId).Distinct().ToList();
		if (list.Count != 0)
		{
			if (document_0.IsWorkshared)
			{
				try
				{
					foreach (ElementId item in WorksharingUtils.CheckoutElements(document_0, list))
					{
						hashSet.Add(item);
					}
					foreach (ElementId item2 in list)
					{
						if (!hashSet.Contains(item2))
						{
							list_0.Add(item2);
						}
					}
				}
				catch
				{
					foreach (ElementId item3 in list)
					{
						if (!N4psRo9oure(document_0, item3))
						{
							list_0.Add(item3);
						}
						else
						{
							hashSet.Add(item3);
						}
					}
				}
				return hashSet;
			}
			{
				foreach (ElementId item4 in list)
				{
					hashSet.Add(item4);
				}
				return hashSet;
			}
		}
		return hashSet;
	}

	internal static bool bsorRTweQ5EaP19K7sSc()
	{
		return MAf8M4wewtZgtFwxHB5X == null;
	}
}
