using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Project;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Validation;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal static class WarehouseProjectValidator
{
	internal static object ElhNjBQ7TrIIKTp540cx;

	public static IReadOnlyList<WarehouseValidationIssue> Validate(WarehouseProject project)
	{
		if (project != null)
		{
			List<WarehouseValidationIssue> list = new List<WarehouseValidationIssue>();
			c9IMS1mA2NG(project.Levels.Count, "SW_LEVEL_EMPTY", "Du an phai co it nhat mot cao do.", list);
			c9IMS1mA2NG(project.Sections.Count, "SW_SECTION_EMPTY", "Du an phai co it nhat mot tiet dien.", list);
			c9IMS1mA2NG(project.FrameTypes.Count, "SW_FRAME_TYPE_EMPTY", "Du an phai co it nhat mot loai khung.", list);
			xB6MS8nIS4p(project.Levels, (WarehouseLevel item) => item.Id, (WarehouseLevel item) => item.Name, "SW_LEVEL_DUPLICATE", list);
			xB6MS8nIS4p(project.Grids, (WarehouseGrid item) => item.Id, (WarehouseGrid item) => item.Name, "SW_GRID_DUPLICATE", list);
			xB6MS8nIS4p(project.Sections, (SectionDefinition item) => item.Id, (SectionDefinition item) => item.Name, "SW_SECTION_DUPLICATE", list);
			xB6MS8nIS4p(project.FrameTypes, (WarehouseFrameType item) => item.Id, (WarehouseFrameType item) => item.Name, "SW_FRAME_TYPE_DUPLICATE", list);
			xB6MS8nIS4p(project.FrameInstances, (WarehouseFrameInstance item) => item.Id, (WarehouseFrameInstance item) => item.Id.ToString(), "SW_FRAME_INSTANCE_DUPLICATE", list);
			xB6MS8nIS4p(project.Zones, (FrameZone item) => item.Id, (FrameZone item) => item.Name, "SW_ZONE_DUPLICATE", list);
			HashSet<SectionId> hashSet_ = new HashSet<SectionId>(project.Sections.Select((SectionDefinition item) => item.Id));
			HashSet<FrameTypeId> hashSet = new HashSet<FrameTypeId>(project.FrameTypes.Select((WarehouseFrameType item) => item.Id));
			foreach (WarehouseFrameType frameType in project.FrameTypes)
			{
				BF7MSSNcGtE(frameType, hashSet_, list);
			}
			foreach (WarehouseFrameInstance frameInstance in project.FrameInstances)
			{
				if (!hashSet.Contains(frameInstance.FrameTypeId))
				{
					list.Add(Error("SW_FRAME_INSTANCE_TYPE", "Khung tham chieu loai khung khong ton tai.", frameInstance.Id.ToString()));
				}
			}
			foreach (FrameZone zone in project.Zones)
			{
				if (!hashSet.Contains(zone.FrameTypeId))
				{
					list.Add(Error("SW_ZONE_TYPE", "Vung khung tham chieu loai khung khong ton tai.", zone.Name));
				}
				if (!(zone.EndStationMm > zone.StartStationMm + 0.001))
				{
					list.Add(Error("SW_ZONE_RANGE", "Cuoi vung khung phai lon hon dau vung.", zone.Name));
				}
				if (zone.FrameSpacingMm <= 0.001)
				{
					list.Add(Error("SW_ZONE_SPACING", "Buoc khung phai lon hon khong.", zone.Name));
				}
			}
			u2FMSWKCXo0(project.Grids, WarehouseGridDirection.Transverse, list);
			u2FMSWKCXo0(project.Grids, WarehouseGridDirection.Longitudinal, list);
			return list;
		}
		throw new ArgumentNullException("project");
	}

	private static void BF7MSSNcGtE(WarehouseFrameType warehouseFrameType_0, HashSet<SectionId> hashSet_0, ICollection<WarehouseValidationIssue> icollection_0)
	{
		if (warehouseFrameType_0.Topology.Nodes.Count < 2)
		{
			icollection_0.Add(Error("SW_TOPOLOGY_NODE_COUNT", "Loai khung phai co it nhat hai nut.", warehouseFrameType_0.Name));
		}
		if (warehouseFrameType_0.Topology.Members.Count == 0)
		{
			icollection_0.Add(Error("SW_TOPOLOGY_MEMBER_EMPTY", "Loai khung phai co it nhat mot thanh.", warehouseFrameType_0.Name));
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<FrameMemberId> hashSet2 = new HashSet<FrameMemberId>(warehouseFrameType_0.Topology.Members.Select((FrameMember item) => item.Id));
		foreach (FrameMember member in warehouseFrameType_0.Topology.Members)
		{
			if (!hashSet_0.Contains(member.SectionId))
			{
				icollection_0.Add(Error("SW_MEMBER_SECTION", "Thanh tham chieu tiet dien khong ton tai.", member.Mark));
			}
			if (!hashSet.Add(member.Mark))
			{
				icollection_0.Add(Error("SW_MEMBER_MARK_DUPLICATE", "Ma thanh bi trung trong cung loai khung.", member.Mark));
			}
			if (!(warehouseFrameType_0.Topology.zE8M1JPt44N(member).Length > 0.001))
			{
				icollection_0.Add(Error("SW_MEMBER_ZERO_LENGTH", "Thanh co chieu dai bang khong.", member.Mark));
			}
			if (member.MirrorOfMemberId.HasValue && (!hashSet2.Contains(member.MirrorOfMemberId.Value) || member.MirrorOfMemberId.Value.Equals(member.Id)))
			{
				icollection_0.Add(Error("SW_MEMBER_MIRROR", "Thanh mirror tham chieu member khong hop le.", member.Mark));
			}
		}
	}

	private static void u2FMSWKCXo0(IReadOnlyList<WarehouseGrid> ireadOnlyList_0, WarehouseGridDirection warehouseGridDirection_0, ICollection<WarehouseValidationIssue> icollection_0)
	{
		List<WarehouseGrid> list = ireadOnlyList_0.Where((WarehouseGrid item) => item.Direction == warehouseGridDirection_0).ToList();
		for (int num = 1; num < list.Count; num++)
		{
			if (!(list[num].OffsetMm > list[num - 1].OffsetMm + 0.001))
			{
				icollection_0.Add(Error("SW_GRID_ORDER", "Toa do truc cung phuong phai tang dan theo thu tu khai bao.", list[num].Name));
			}
		}
	}

	private static void xB6MS8nIS4p<T, U>(IReadOnlyList<T> ireadOnlyList_0, Func<T, U> func_0, Func<T, string> func_1, string string_0, ICollection<WarehouseValidationIssue> icollection_0)
	{
		HashSet<U> hashSet = new HashSet<U>();
		foreach (T item in ireadOnlyList_0)
		{
			if (!hashSet.Add(func_0(item)))
			{
				icollection_0.Add(Error(string_0, "ID bi trung trong du an.", func_1(item)));
			}
		}
	}

	private static void c9IMS1mA2NG(int int_0, string string_0, string string_1, ICollection<WarehouseValidationIssue> icollection_0)
	{
		if (int_0 == 0)
		{
			icollection_0.Add(Error(string_0, string_1));
		}
	}

	private static WarehouseValidationIssue Error(string code, string message, string? target = null)
	{
		return new WarehouseValidationIssue(code, message, ValidationSeverity.Error, target);
	}

	internal static bool v6M9U4Q73WITo9X0ZAV6()
	{
		return ElhNjBQ7TrIIKTp540cx == null;
	}
}
