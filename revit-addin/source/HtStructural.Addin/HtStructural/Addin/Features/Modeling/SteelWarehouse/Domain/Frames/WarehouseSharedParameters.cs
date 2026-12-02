using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

using Parameter = Autodesk.Revit.DB.Parameter;

internal static class WarehouseSharedParameters
{
	private static object CxCleLQ1a0kMNwNV8qBI;

	public static void tSjMyThM3xY(Document document_0)
	{
		if (document_0 != null)
		{
			if (document_0.IsModifiable)
			{
				BuiltInCategory[] ienumerable_ = new BuiltInCategory[2]
				{
					BuiltInCategory.OST_StructuralFraming,
					BuiltInCategory.OST_StructuralColumns
				};
				foreach (string item in oUuMyZ89trS())
				{
					SharedParameterHelper.stMntVMF4T7(document_0, item, ienumerable_, SpecTypeId.String.Text);
				}
				{
					foreach (string item2 in bWUMyPYNNfc())
					{
						SharedParameterHelper.stMntVMF4T7(document_0, item2, ienumerable_, SpecTypeId.Number);
					}
					return;
				}
			}
			throw new InvalidOperationException("Shared parameter phai duoc tao trong Transaction cua caller.");
		}
		throw new ArgumentNullException("document");
	}

	public static void GcoMy3cHdox(Element element_0, WarehouseRevitPayload warehouseRevitPayload_0, WarehouseMemberPayload warehouseMemberPayload_0)
	{
		SetText(element_0, "HT_SW_ProjectId", warehouseRevitPayload_0.ProjectId);
		SetText(element_0, "HT_SW_ElementKey", warehouseMemberPayload_0.ElementKey);
		SetText(element_0, "HT_SW_Signature", warehouseMemberPayload_0.Signature);
		SetText(element_0, "HT_SW_MemberId", warehouseMemberPayload_0.MemberId);
		SetText(element_0, "HT_SW_FrameId", warehouseMemberPayload_0.FrameKey);
		SetNumber(element_0, "HT_SW_NetWeightKg", warehouseMemberPayload_0.NetWeightKg);
		SetNumber(element_0, "HT_SW_WasteWeightKg", warehouseMemberPayload_0.WasteWeightKg);
		SetNumber(element_0, "HT_SW_PaintAreaM2", warehouseMemberPayload_0.PaintAreaM2);
	}

	private static IEnumerable<string> oUuMyZ89trS()
	{
		yield return "HT_SW_ProjectId";
		yield return "HT_SW_ElementKey";
		yield return "HT_SW_Signature";
		yield return "HT_SW_MemberId";
		yield return "HT_SW_FrameId";
	}

	private static IEnumerable<string> bWUMyPYNNfc()
	{
		yield return "HT_SW_NetWeightKg";
		yield return "HT_SW_WasteWeightKg";
		yield return "HT_SW_PaintAreaM2";
	}

	private static void SetText(Element element, string name, string value)
	{
		Parameter parameter = element.LookupParameter(name);
		if (parameter == null)
		{
			throw new InvalidOperationException("Khong tim thay shared parameter: " + name);
		}
		if (parameter.IsReadOnly || parameter.StorageType != StorageType.String)
		{
			throw new InvalidOperationException("Shared parameter khong ghi duoc: " + name);
		}
		parameter.Set(value);
	}

	private static void SetNumber(Element element, string name, double value)
	{
		Parameter parameter = element.LookupParameter(name);
		if (parameter == null)
		{
			throw new InvalidOperationException("Khong tim thay shared parameter: " + name);
		}
		if (parameter.IsReadOnly || parameter.StorageType != StorageType.Double)
		{
			throw new InvalidOperationException("Shared parameter khong ghi duoc: " + name);
		}
		parameter.Set(value);
	}

	internal static bool KDghvFQ1KIoka6LvwqWN()
	{
		return CxCleLQ1a0kMNwNV8qBI == null;
	}
}
