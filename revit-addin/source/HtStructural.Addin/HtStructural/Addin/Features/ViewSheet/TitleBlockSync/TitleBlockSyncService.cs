using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.TitleBlockSync;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public class TitleBlockSyncService
{
	internal static object JyiCTpwXkmDeWrf4eW1K;

	public static List<TitleBlockSheetItem> LJCLLY8PV32(Document document_0)
	{
		return (from tb in (from FamilyInstance tb in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
				where document_0.GetElement(tb.OwnerViewId) is ViewSheet
				select tb).ToList()
			select new TitleBlockSheetItem(tb) into tb
			orderby tb.SheetNumber, tb.DisplayName
			select tb).ToList();
	}

	public static void ajNLLdGZ88W(Document document_0, ElementId elementId_0)
	{
		if (!(document_0.GetElement(elementId_0) is FamilyInstance familyInstance) || (!(familyInstance.Location is LocationPoint) && ((Element)familyInstance).get_BoundingBox(document_0.ActiveView) == null))
		{
			return;
		}
		XYZ xYZ = oWeLLpYac0M(familyInstance, document_0.GetElement(familyInstance.OwnerViewId) as View);
		ElementId p9xPZu4ANTJ = familyInstance.Symbol.Id;
		ElementId pXuPZ1ZonSf = familyInstance.OwnerViewId;
		List<FamilyInstance> list = (from FamilyInstance tb in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
			where tb.Symbol.Id == p9xPZu4ANTJ && tb.OwnerViewId != pXuPZ1ZonSf
			select tb).ToList();
		if (!list.Any())
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "Đồng bộ vị trí Khung tên");
		transaction.Start();
		foreach (FamilyInstance item in list)
		{
			XYZ xYZ2 = oWeLLpYac0M(item, document_0.GetElement(item.OwnerViewId) as View);
			XYZ xYZ3 = xYZ - xYZ2;
			if (!xYZ3.IsAlmostEqualTo(XYZ.Zero))
			{
				ElementTransformUtils.MoveElement(document_0, item.Id, xYZ3);
			}
		}
		transaction.Commit();
	}

	public static XYZ oWeLLpYac0M(Element element_0, View view_0)
	{
		if (!(element_0.Location is LocationPoint locationPoint))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return XYZ.Zero;
			}
			return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		}
		return locationPoint.Point;
	}

	internal static bool g95bvswXA0uxptsVoAlg()
	{
		return JyiCTpwXkmDeWrf4eW1K == null;
	}
}
