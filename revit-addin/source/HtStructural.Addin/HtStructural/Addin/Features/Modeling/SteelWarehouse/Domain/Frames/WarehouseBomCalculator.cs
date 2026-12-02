using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Connections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class WarehouseBomCalculator
{
	private sealed class FMKa5cJzwLTtqdHW7U7M
	{
		[CompilerGenerated]
		private readonly string TaXJzQ8QBTO;

		[CompilerGenerated]
		private readonly string uU5Jz6qEI9Z;

		[CompilerGenerated]
		private readonly string e65JzrI8XLF;

		[CompilerGenerated]
		private readonly double rJIJzXjo0Wh;

		[CompilerGenerated]
		private readonly double dLbJz0HJ4RQ;

		[CompilerGenerated]
		private readonly double N9lJz2gIs1r;

		internal static object L6F2XXfQjoxQ07IVjgTD;

		public string System
		{
			[CompilerGenerated]
			get
			{
				return TaXJzQ8QBTO;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return uU5Jz6qEI9Z;
			}
		}

		public string Profile
		{
			[CompilerGenerated]
			get
			{
				return e65JzrI8XLF;
			}
		}

		public double LengthMm
		{
			[CompilerGenerated]
			get
			{
				return rJIJzXjo0Wh;
			}
		}

		public double NetWeightKg
		{
			[CompilerGenerated]
			get
			{
				return dLbJz0HJ4RQ;
			}
		}

		public double PaintAreaM2
		{
			[CompilerGenerated]
			get
			{
				return N9lJz2gIs1r;
			}
		}

		public FMKa5cJzwLTtqdHW7U7M(string string_3, string string_4, string string_5, double double_3, double double_4, double double_5)
		{
			TaXJzQ8QBTO = string_3;
			uU5Jz6qEI9Z = string_4;
			e65JzrI8XLF = string_5;
			rJIJzXjo0Wh = double_3;
			dLbJz0HJ4RQ = double_4;
			N9lJz2gIs1r = double_5;
		}

		internal static bool qrOlOafQNWYiAZcnJ6C5()
		{
			return L6F2XXfQjoxQ07IVjgTD == null;
		}
	}

	private static object j7cfy8Q1MQ37jl6H1APM;

	public static WarehouseBom eMLMfq7OMLy(WarehouseFrameDesign warehouseFrameDesign_0, IEnumerable<WarehouseConnection>? connectionAssignments = null, double double_0 = 3.0, double double_1 = 5.0)
	{
		if (warehouseFrameDesign_0 != null)
		{
			if (!(double_0 >= 0.0) || !(double_1 >= 0.0))
			{
				throw new ArgumentOutOfRangeException("memberWastePercent");
			}
			List<FMKa5cJzwLTtqdHW7U7M> list = new List<FMKa5cJzwLTtqdHW7U7M>();
			foreach (FrameSnapshotMember WlXJzW5DBL5 in warehouseFrameDesign_0.Snapshot.Members)
			{
				SectionDefinition w0iRSNMWF3aJ99uvM0B8_ = warehouseFrameDesign_0.Sections.Single((SectionDefinition item) => item.Id.Equals(WlXJzW5DBL5.SectionId));
				string string_ = SystemName(warehouseFrameDesign_0.Topology.Members.Single((FrameMember item) => item.Id.Equals(WlXJzW5DBL5.MemberId)));
				for (int num = 0; num < warehouseFrameDesign_0.FrameStationsMm.Count; num++)
				{
					list.Add(Q8DMfgBDMU2(string_, WlXJzW5DBL5.Mark, w0iRSNMWF3aJ99uvM0B8_, WlXJzW5DBL5.LengthMm));
				}
			}
			list.AddRange(warehouseFrameDesign_0.SpatialMembers.Select((SpatialMember item) => Q8DMfgBDMU2(item.System.ToString(), item.Mark, item.Section, item.LengthMm)));
			List<MemberBomItem> list2 = (from item in list
				group item by new
				{
					System = item.System,
					Mark = item.Mark,
					Profile = item.Profile,
					Length = Math.Round(item.LengthMm, 1)
				} into @group
				select new MemberBomItem(@group.Key.System, @group.Key.Mark, @group.Key.Profile, @group.Key.Length, @group.Count(), @group.Sum((FMKa5cJzwLTtqdHW7U7M item) => item.NetWeightKg), @group.Sum((FMKa5cJzwLTtqdHW7U7M item) => item.NetWeightKg) * double_0 / 100.0, @group.Sum((FMKa5cJzwLTtqdHW7U7M item) => item.PaintAreaM2))).OrderBy((MemberBomItem item) => item.System, StringComparer.Ordinal).ThenBy((MemberBomItem item) => item.Mark, StringComparer.Ordinal).ToList();
			List<ConnectionBomItem> list3 = c79MfaXBpHU(connectionAssignments ?? Array.Empty<WarehouseConnection>(), Math.Max(1, warehouseFrameDesign_0.FrameStationsMm.Count), double_1);
			List<BomSystemSummary> list4 = (from @group in list2.GroupBy((MemberBomItem item) => item.System, StringComparer.Ordinal)
				select new BomSystemSummary(@group.Key, @group.Sum((MemberBomItem item) => item.Quantity), @group.Sum((MemberBomItem item) => item.NetWeightKg), @group.Sum((MemberBomItem item) => item.WasteWeightKg), @group.Sum((MemberBomItem item) => item.PaintAreaM2))).OrderBy((BomSystemSummary item) => item.System, StringComparer.Ordinal).ToList();
			if (list3.Count > 0)
			{
				list4.Add(new BomSystemSummary("Liên kết", list3.Sum((ConnectionBomItem item) => item.Quantity), list3.Sum((ConnectionBomItem item) => item.NetWeightKg), list3.Sum((ConnectionBomItem item) => item.WasteWeightKg), 0.0));
			}
			return new WarehouseBom(list2, list3, list4);
		}
		throw new ArgumentNullException("state");
	}

	private static FMKa5cJzwLTtqdHW7U7M Q8DMfgBDMU2(string string_0, string string_1, SectionDefinition sectionDefinition_0, double double_0)
	{
		if (!(sectionDefinition_0 is WeldedSectionDefinition section))
		{
			return new FMKa5cJzwLTtqdHW7U7M(string_0, string_1, sectionDefinition_0.Name, double_0, sectionDefinition_0.EJEhhcbDJWS(double_0), 0.0);
		}
		SectionQuantity sectionQuantity2 = SectionQuantityCalculator.Calculate(section, double_0, includeEndFaces: true);
		return new FMKa5cJzwLTtqdHW7U7M(string_0, string_1, sectionDefinition_0.Name, double_0, sectionQuantity2.WeightKg, sectionQuantity2.PaintAreaM2);
	}

	private static string SystemName(FrameMember member)
	{
		if (!string.Equals(member.ContinuityGroup, "CRANE", StringComparison.Ordinal) && member.Role != FrameMemberRole.CraneBeam)
		{
			if (member.Role == FrameMemberRole.MezzanineBeam || member.Role == FrameMemberRole.MezzanineColumn)
			{
				return WarehouseSystemKind.Mezzanine.ToString();
			}
			if (member.Role == FrameMemberRole.TrussTopChord || member.Role == FrameMemberRole.TrussBottomChord || member.Role == FrameMemberRole.TrussWeb)
			{
				return "Truss";
			}
			return "Khung chính";
		}
		return WarehouseSystemKind.Crane.ToString();
	}

	private static List<ConnectionBomItem> c79MfaXBpHU(IEnumerable<WarehouseConnection> ienumerable_0, int int_0, double double_0)
	{
		List<ConnectionBomItem> list = new List<ConnectionBomItem>();
		foreach (IGrouping<WarehouseConnectionType, WarehouseConnection> item in from item in ienumerable_0
			group item by item.Type)
		{
			foreach (IGrouping<string, ConnectionPlate> item2 in item.SelectMany((WarehouseConnection item) => item.Plates).GroupBy((ConnectionPlate item) => item.Mark, StringComparer.Ordinal))
			{
				ConnectionPlate tPjvV7M7b0uxLok9wYe8 = item2.First();
				int int_1 = item2.Sum((ConnectionPlate item) => item.Quantity) * int_0;
				double num = item2.Sum((ConnectionPlate item) => item.NetWeightKg(7850.0)) * (double)int_0;
				list.Add(new ConnectionBomItem(item.Key.ToString(), "Plate", tPjvV7M7b0uxLok9wYe8.Mark + " " + Number(tPjvV7M7b0uxLok9wYe8.LengthMm) + "x" + Number(tPjvV7M7b0uxLok9wYe8.WidthMm) + "x" + Number(tPjvV7M7b0uxLok9wYe8.ThicknessMm), int_1, num, num * double_0 / 100.0, 0.0));
			}
			foreach (IGrouping<string, ConnectionBoltGroup> item3 in from b0 in item
				where b0.Bolts != null
				select b0.Bolts into b
				group b by b.Grade + "-" + b.DiameterMm)
			{
				ConnectionBoltGroup connectionBoltGroup = item3.First();
				list.Add(new ConnectionBomItem(item.Key.ToString(), "Bolt", connectionBoltGroup.Grade + " M" + Number(connectionBoltGroup.DiameterMm), item3.Sum((ConnectionBoltGroup item) => item.Quantity) * int_0, 0.0, 0.0, 0.0));
			}
			foreach (IGrouping<string, ConnectionWeld> item4 in from w in item.SelectMany((WarehouseConnection p) => p.Welds)
				group w by w.Type + "-" + w.SizeMm)
			{
				ConnectionWeld connectionWeld = item4.First();
				list.Add(new ConnectionBomItem(item.Key.ToString(), "Weld", connectionWeld.Type + " a" + Number(connectionWeld.SizeMm), item4.Count() * int_0, 0.0, 0.0, item4.Sum((ConnectionWeld item) => item.LengthMm) * (double)int_0));
			}
		}
		return list;
	}

	private static string Number(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool B5IE2WQ19xCcsQaIKHY9()
	{
		return j7cfy8Q1MQ37jl6H1APM == null;
	}
}
