using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Drawing;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class WarehouseDrawingPackageBuilder
{
	internal static object ktuLBGQaG7qytaEkYsTw;

	public static WarehouseDrawingPackage ng4MqcbHFHs(WarehouseFrameDesign warehouseFrameDesign_0, IReadOnlyList<WarehouseConnection> ireadOnlyList_0, DrawingTypeSelection? typeSelection = null)
	{
		if (warehouseFrameDesign_0 != null)
		{
			ireadOnlyList_0 = ireadOnlyList_0 ?? Array.Empty<WarehouseConnection>();
			List<WarehouseDrawingView> list = new List<WarehouseDrawingView>
			{
				AoRMqTJkDem(warehouseFrameDesign_0),
				bdaMq3pUCyR(warehouseFrameDesign_0),
				O5gMqZnvFyG(warehouseFrameDesign_0),
				dBBMqPTUExb(warehouseFrameDesign_0),
				t0hMqbyuGKZ(warehouseFrameDesign_0)
			};
			if (warehouseFrameDesign_0.SpatialMembers.Any((SpatialMember item) => item.System == WarehouseSystemKind.Mezzanine))
			{
				list.Add(KEgMqRuDCaI(warehouseFrameDesign_0, WarehouseSystemKind.Mezzanine, WarehouseDrawingViewKind.MezzaninePlan, "Mặt bằng sàn lửng"));
			}
			if (warehouseFrameDesign_0.SpatialMembers.Any((SpatialMember item) => item.System == WarehouseSystemKind.Crane))
			{
				list.Add(KEgMqRuDCaI(warehouseFrameDesign_0, WarehouseSystemKind.Crane, WarehouseDrawingViewKind.CranePlan, "Mặt bằng dầm cầu trục"));
			}
			if (ireadOnlyList_0.Count > 0)
			{
				list.Add(q27MqD1GoMK(ireadOnlyList_0));
			}
			List<WarehouseDrawingSheet> ienumerable_ = new List<WarehouseDrawingSheet>
			{
				new WarehouseDrawingSheet("SHEET-GA", "SW-01", "Bố trí chung nhà xưởng", from item in list
					where item.Kind == WarehouseDrawingViewKind.ColumnPlan || item.Kind == WarehouseDrawingViewKind.RoofFramingPlan || item.Kind == WarehouseDrawingViewKind.LongitudinalElevation
					select item.Id),
				new WarehouseDrawingSheet("SHEET-FRAME", "SW-02", "Mặt cắt khung và cấu kiện", from item in list
					where item.Kind == WarehouseDrawingViewKind.FrameSection || item.Kind == WarehouseDrawingViewKind.MezzaninePlan || item.Kind == WarehouseDrawingViewKind.CranePlan
					select item.Id),
				new WarehouseDrawingSheet("SHEET-DETAIL", "SW-03", "Liên kết và bảng cắt", from item in list
					where item.Kind == WarehouseDrawingViewKind.ConnectionDetail || item.Kind == WarehouseDrawingViewKind.CutList
					select item.Id)
			};
			return new WarehouseDrawingPackage(list, ienumerable_, typeSelection);
		}
		throw new ArgumentNullException("state");
	}

	private static WarehouseDrawingView AoRMqTJkDem(WarehouseFrameDesign warehouseFrameDesign_0)
	{
		List<WarehouseDrawingLine> list = new List<WarehouseDrawingLine>();
		List<WarehouseDrawingAnnotation> list2 = new List<WarehouseDrawingAnnotation>();
		foreach (double item in warehouseFrameDesign_0.FrameStationsMm)
		{
			foreach (FrameMember item2 in warehouseFrameDesign_0.Topology.Members.Where((FrameMember item) => item.Role == FrameMemberRole.Column || item.Role == FrameMemberRole.MezzanineColumn))
			{
				FramePoint2 position = warehouseFrameDesign_0.Topology.pP5M1RKr3SJ(item2.StartNodeId).Position;
				string text = "COL:" + Number(item) + ":" + item2.Mark;
				list.Add(new WarehouseDrawingLine(text, new FramePoint3(position.X - 150.0, item, 0.0), new FramePoint3(position.X + 150.0, item, 0.0), "Column"));
				list2.Add(new WarehouseDrawingAnnotation("TAG:" + text, item2.Mark, new FramePoint3(position.X + 250.0, item + 250.0, 0.0), "MemberMark"));
			}
		}
		return new WarehouseDrawingView("VIEW-COLUMN-PLAN", "Mặt bằng định vị cột", WarehouseDrawingViewKind.ColumnPlan, list, list2);
	}

	private static WarehouseDrawingView bdaMq3pUCyR(WarehouseFrameDesign warehouseFrameDesign_0)
	{
		IEnumerable<SpatialMember> ienumerable_ = warehouseFrameDesign_0.SpatialMembers.Where((SpatialMember item) => item.System == WarehouseSystemKind.Purlin || item.System == WarehouseSystemKind.Bracing || item.System == WarehouseSystemKind.SagRod || item.System == WarehouseSystemKind.Skylight);
		return b97MqJp4Cid("VIEW-ROOF-PLAN", "Mặt bằng kèo, xà gồ và giằng mái", WarehouseDrawingViewKind.RoofFramingPlan, ienumerable_);
	}

	private static WarehouseDrawingView O5gMqZnvFyG(WarehouseFrameDesign warehouseFrameDesign_0)
	{
		double minX = warehouseFrameDesign_0.Snapshot.Bounds.MinX;
		List<WarehouseDrawingLine> list = new List<WarehouseDrawingLine>();
		foreach (double item in warehouseFrameDesign_0.FrameStationsMm)
		{
			list.Add(new WarehouseDrawingLine("FRAME:" + Number(item), new FramePoint3(minX, item, 0.0), new FramePoint3(minX, item, warehouseFrameDesign_0.Snapshot.Bounds.MaxY), "FrameAxis"));
		}
		list.AddRange(from item in warehouseFrameDesign_0.SpatialMembers
			where item.System == WarehouseSystemKind.Girt || item.System == WarehouseSystemKind.Crane
			select new WarehouseDrawingLine(item.Id, item.Start, item.End, item.System.ToString(), item.Mark));
		return new WarehouseDrawingView("VIEW-LONG-ELEV", "Mặt đứng dọc nhà xưởng", WarehouseDrawingViewKind.LongitudinalElevation, list, Array.Empty<WarehouseDrawingAnnotation>());
	}

	private static WarehouseDrawingView dBBMqPTUExb(WarehouseFrameDesign warehouseFrameDesign_0)
	{
		List<WarehouseDrawingLine> ienumerable_ = warehouseFrameDesign_0.Snapshot.Members.Select((FrameSnapshotMember item) => new WarehouseDrawingLine(item.MemberId.ToString(), new FramePoint3(item.Start.X, 0.0, item.Start.Y), new FramePoint3(item.End.X, 0.0, item.End.Y), item.Role.ToString(), item.Mark)).ToList();
		List<WarehouseDrawingAnnotation> ienumerable_2 = warehouseFrameDesign_0.Snapshot.Members.Select((FrameSnapshotMember item) => new WarehouseDrawingAnnotation("TAG:" + item.MemberId, item.Mark + " · " + item.LengthMm.ToString("N0") + " mm", new FramePoint3((item.Start.X + item.End.X) * 0.5, 0.0, (item.Start.Y + item.End.Y) * 0.5), "MemberMark")).ToList();
		return new WarehouseDrawingView("VIEW-FRAME-" + warehouseFrameDesign_0.Preset, "Mặt cắt " + warehouseFrameDesign_0.Preset, WarehouseDrawingViewKind.FrameSection, ienumerable_, ienumerable_2);
	}

	private static WarehouseDrawingView KEgMqRuDCaI(WarehouseFrameDesign warehouseFrameDesign_0, WarehouseSystemKind warehouseSystemKind_0, WarehouseDrawingViewKind warehouseDrawingViewKind_0, string string_0)
	{
		return b97MqJp4Cid("VIEW-" + warehouseSystemKind_0.ToString().ToUpperInvariant(), string_0, warehouseDrawingViewKind_0, warehouseFrameDesign_0.SpatialMembers.Where((SpatialMember item) => item.System == warehouseSystemKind_0));
	}

	private static WarehouseDrawingView b97MqJp4Cid(string string_0, string string_1, WarehouseDrawingViewKind warehouseDrawingViewKind_0, IEnumerable<SpatialMember> ienumerable_0)
	{
		List<SpatialMember> source = ienumerable_0.ToList();
		return new WarehouseDrawingView(string_0, string_1, warehouseDrawingViewKind_0, source.Select((SpatialMember item) => new WarehouseDrawingLine(item.Id, item.Start, item.End, item.System.ToString(), item.Mark)), source.Select((SpatialMember item) => new WarehouseDrawingAnnotation("TAG:" + item.Id, item.Mark, item.Start, "MemberMark")));
	}

	private static WarehouseDrawingView q27MqD1GoMK(IReadOnlyList<WarehouseConnection> ireadOnlyList_0)
	{
		List<WarehouseDrawingAnnotation> ienumerable_ = ireadOnlyList_0.Select((WarehouseConnection item, int index) => new WarehouseDrawingAnnotation(item.Id, item.Type.ToString() + " · " + item.AdapterKey, new FramePoint3(0.0, (double)index * 500.0, 0.0), "ConnectionDetail")).ToList();
		return new WarehouseDrawingView("VIEW-CONNECTIONS", "Chi tiết liên kết", WarehouseDrawingViewKind.ConnectionDetail, Array.Empty<WarehouseDrawingLine>(), ienumerable_);
	}

	private static WarehouseDrawingView t0hMqbyuGKZ(WarehouseFrameDesign warehouseFrameDesign_0)
	{
		List<WarehouseDrawingAnnotation> ienumerable_ = (from item in warehouseFrameDesign_0.Snapshot.Members
			group item by item.Mark).Select((IGrouping<string, FrameSnapshotMember> group, int index) => new WarehouseDrawingAnnotation("CUT:" + group.Key, group.Key + " · " + group.First().LengthMm.ToString("N0") + " mm", new FramePoint3(0.0, (double)index * 300.0, 0.0), "CutList")).ToList();
		return new WarehouseDrawingView("VIEW-CUT-LIST", "Bảng cắt cấu kiện", WarehouseDrawingViewKind.CutList, Array.Empty<WarehouseDrawingLine>(), ienumerable_);
	}

	private static string Number(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool bISB09QahmjxuBZ1xAhj()
	{
		return ktuLBGQaG7qytaEkYsTw == null;
	}
}
