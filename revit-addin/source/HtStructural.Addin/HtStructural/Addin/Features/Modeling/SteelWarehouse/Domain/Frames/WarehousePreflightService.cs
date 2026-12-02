using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WarehousePreflightService
{
	private static object bP5B6QQ1OTIJPXSlihUc;

	public WarehousePreflightResult VMOMyxPDj0M(Document document_0, WarehouseRevitPayload warehouseRevitPayload_0)
	{
		if (document_0 != null)
		{
			if (warehouseRevitPayload_0 == null)
			{
				throw new ArgumentNullException("payload");
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (document_0.IsFamilyDocument)
			{
				list.Add("Không thể dựng nhà xưởng trong Family Document.");
			}
			if (document_0.IsModifiable)
			{
				list.Add("Document đang có transaction khác chưa kết thúc.");
			}
			if (FjfMyjwp706(document_0) == null && !warehouseRevitPayload_0.CreateReferenceGeometry)
			{
				list.Add("Không có Level tại cao độ 0. Bật tùy chọn tạo trục và cao độ.");
			}
			WeldedFamilyManifestService noaTOiMyBK8iktwKiQbR_;
			try
			{
				noaTOiMyBK8iktwKiQbR_ = WeldedFamilyManifestService.puGMyh6I5Ak();
			}
			catch (Exception ex)
			{
				list.Add("Không đọc được family manifest: " + ex.Message);
				return new WarehousePreflightResult(list, list2);
			}
			WeldedFamilyTypeResolver weldedFamilyTypeResolver2 = new WeldedFamilyTypeResolver(document_0, noaTOiMyBK8iktwKiQbR_);
			foreach (WarehouseMemberPayload Xu2DVBmqm7l in from @group in warehouseRevitPayload_0.Members.GroupBy((WarehouseMemberPayload value) => value.Role.ToString() + "|" + value.Section.Name, StringComparer.Ordinal)
				select @group.First())
			{
				NativeFamilyCheckResult kSohVcMyyUmRhxVGPO97 = weldedFamilyTypeResolver2.m02My12bskq(Xu2DVBmqm7l.Section, Xu2DVBmqm7l.Role);
				if (kSohVcMyyUmRhxVGPO97.Errors.Count > 0)
				{
					if (!warehouseRevitPayload_0.AllowDirectShapeFallback)
					{
						list.AddRange(kSohVcMyyUmRhxVGPO97.Errors.Select((string value) => Xu2DVBmqm7l.Section.Name + ": " + value));
					}
					else
					{
						list2.AddRange(kSohVcMyyUmRhxVGPO97.Errors.Select((string value) => "Fallback " + Xu2DVBmqm7l.Section.Name + ": " + value));
					}
				}
				list2.AddRange(kSohVcMyyUmRhxVGPO97.Warnings.Select((string value) => Xu2DVBmqm7l.Section.Name + ": " + value));
			}
			HashSet<string> hashSet = new HashSet<string>(warehouseRevitPayload_0.Members.Select((WarehouseMemberPayload item) => item.Section.MaterialName), StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet2 = new HashSet<string>(from Material item in new FilteredElementCollector(document_0).OfClass(typeof(Material))
				select item.Name, StringComparer.OrdinalIgnoreCase);
			foreach (string item in hashSet)
			{
				if (!hashSet2.Contains(item))
				{
					list.Add("Không tìm thấy Structural Material: " + item);
				}
			}
			List<ExistingOwnedElement> existing = OFZMymuKNA3(document_0, warehouseRevitPayload_0.ProjectId, list);
			IReadOnlyList<CommitAction> readOnlyList;
			if (list.Count == 0)
			{
				readOnlyList = CommitActionPlanner.Plan(warehouseRevitPayload_0, existing);
			}
			else
			{
				IReadOnlyList<CommitAction> readOnlyList2 = Array.Empty<CommitAction>();
				readOnlyList = readOnlyList2;
			}
			IReadOnlyList<CommitAction> source = readOnlyList;
			return new WarehousePreflightResult(list.Distinct().ToList(), list2.Distinct().ToList(), Enumerable.Count(source, (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.Create), Enumerable.Count(source, (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.Update), Enumerable.Count(source, (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.DeleteManaged), Enumerable.Count(source, (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.Skip));
		}
		throw new ArgumentNullException("document");
	}

	private static List<ExistingOwnedElement> OFZMymuKNA3(Document document_0, string string_0, ICollection<string> icollection_0)
	{
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new BuiltInCategory[2]
		{
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns
		});
		List<ExistingOwnedElement> list = new List<ExistingOwnedElement>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (Element item in new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType())
		{
			WarehouseOwnershipData warehouseOwnershipData2 = WarehouseOwnershipStorage.OLWMIao6HxO(item);
			if (warehouseOwnershipData2 != null && string.Equals(warehouseOwnershipData2.Kind, "Member", StringComparison.Ordinal) && string.Equals(warehouseOwnershipData2.ProjectId, string_0, StringComparison.Ordinal))
			{
				if (hashSet.Add(warehouseOwnershipData2.ElementKey))
				{
					list.Add(new ExistingOwnedElement(warehouseOwnershipData2.ElementKey, warehouseOwnershipData2.Signature));
				}
				else
				{
					icollection_0.Add("Ownership ElementKey bị trùng trong model: " + warehouseOwnershipData2.ElementKey);
				}
			}
		}
		return list;
	}

	internal static Level? FjfMyjwp706(Document document_0)
	{
		double mIkDVhKKCGU = UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters);
		return (from Level level in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			where Math.Abs(level.Elevation) <= mIkDVhKKCGU
			orderby Math.Abs(level.Elevation)
			select level).FirstOrDefault();
	}

	internal static bool xBakksQ1qlrq3MFsdpIR()
	{
		return bP5B6QQ1OTIJPXSlihUc == null;
	}
}
