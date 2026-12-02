using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

using Parameter = Autodesk.Revit.DB.Parameter;

internal static class BomReconciliationService
{
	private static object X3mAGnQ1hlC0oWdTFP8L;

	public static BomReconciliationResult ikvMITnTShN(Document document_0, string string_0)
	{
		if (document_0 != null)
		{
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new BuiltInCategory[2]
			{
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_StructuralColumns
			});
			List<Element> list = new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType().Where((Element item) =>
			{
				WarehouseOwnershipData warehouseOwnershipData2 = WarehouseOwnershipStorage.OLWMIao6HxO(item);
				return warehouseOwnershipData2 != null && warehouseOwnershipData2.Kind == "Member" && string.Equals(warehouseOwnershipData2.ProjectId, string_0, StringComparison.Ordinal);
			})
				.ToList();
			int num = 0;
			int num2 = 0;
			double num3 = 0.0;
			double num4 = 0.0;
			foreach (Element item in list)
			{
				Parameter parameter = item.LookupParameter("HT_SW_NetWeightKg");
				if (parameter != null && parameter.StorageType == StorageType.Double)
				{
					double num5 = h7RMI3aZHqf(item);
					if (num5 > 1E-12)
					{
						num3 += parameter.AsDouble();
						num4 += UnitUtils.ConvertFromInternalUnits(num5, UnitTypeId.CubicMeters) * 7850.0;
						num++;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return new BomReconciliationResult(num, num2, num3, num4);
		}
		throw new ArgumentNullException("document");
	}

	private static double h7RMI3aZHqf(Element element_0)
	{
		double num = 0.0;
		foreach (ElementId materialId in element_0.GetMaterialIds(returnPaintMaterials: false))
		{
			try
			{
				num += element_0.GetMaterialVolume(materialId);
			}
			catch
			{
			}
		}
		if (num <= 1E-12)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
			if (parameter == null || parameter.StorageType != StorageType.Double)
			{
				return 0.0;
			}
			return parameter.AsDouble();
		}
		return num;
	}

	internal static bool QlpcupQ1wRbUMqlMvg5x()
	{
		return X3mAGnQ1hlC0oWdTFP8L == null;
	}
}
