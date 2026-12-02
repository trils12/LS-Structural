using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Connections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class WarehouseConnectionPlanner
{
	private static object F1lbl2QgocKshH2R3cNL;

	public static IReadOnlyList<WarehouseConnection> bteM7dvk3hk(FrameTopology frameTopology_0, ConnectionDetailLevel connectionDetailLevel_0)
	{
		if (frameTopology_0 != null)
		{
			List<WarehouseConnection> list = new List<WarehouseConnection>();
			foreach (FramesFrameNode k3YDnhxJgUJ in frameTopology_0.Nodes)
			{
				List<FrameMember> list2 = frameTopology_0.Members.Where((FrameMember item) => item.StartNodeId.Equals(k3YDnhxJgUJ.Id) || item.EndNodeId.Equals(k3YDnhxJgUJ.Id)).ToList();
				if (list2.Count != 0)
				{
					WarehouseConnectionType? warehouseConnectionType = hM1M7pSkP9q(k3YDnhxJgUJ, list2);
					if (warehouseConnectionType.HasValue)
					{
						string signature = Signature(k3YDnhxJgUJ.Position, list2);
						list.Add(Create(warehouseConnectionType.Value, signature, list2, connectionDetailLevel_0));
					}
				}
			}
			return new ReadOnlyCollection<WarehouseConnection>((from @group in list.GroupBy((WarehouseConnection item) => item.NodeSignature, StringComparer.Ordinal)
				select @group.First()).OrderBy((WarehouseConnection item) => item.Id, StringComparer.Ordinal).ToList());
		}
		throw new ArgumentNullException("topology");
	}

	private static WarehouseConnectionType? hM1M7pSkP9q(FramesFrameNode framesFrameNode_0, IReadOnlyList<FrameMember> ireadOnlyList_0)
	{
		if (framesFrameNode_0.Constraint == FrameNodeConstraint.FixedBase || framesFrameNode_0.Constraint == FrameNodeConstraint.PinnedBase)
		{
			return WarehouseConnectionType.ColumnBase;
		}
		if (!(ireadOnlyList_0.Any((FrameMember item) => item.Role == FrameMemberRole.Column) & ireadOnlyList_0.Any((FrameMember item) => item.Role == FrameMemberRole.Rafter)))
		{
			if (Enumerable.Count(ireadOnlyList_0, (FrameMember item) => item.Role == FrameMemberRole.Rafter) < 2)
			{
				if (!ireadOnlyList_0.Any((FrameMember item) => item.Role == FrameMemberRole.MezzanineBeam))
				{
					if (!ireadOnlyList_0.Any((FrameMember item) => item.Role == FrameMemberRole.CraneBeam || item.ContinuityGroup == "CRANE"))
					{
						if (!ireadOnlyList_0.Any((FrameMember item) => item.Role == FrameMemberRole.TrussTopChord || item.Role == FrameMemberRole.TrussBottomChord || item.Role == FrameMemberRole.TrussWeb))
						{
							return null;
						}
						return WarehouseConnectionType.TrussNode;
					}
					return WarehouseConnectionType.CraneBracket;
				}
				return WarehouseConnectionType.MezzanineBeam;
			}
			return WarehouseConnectionType.RidgeSplice;
		}
		return WarehouseConnectionType.EaveMoment;
	}

	private static WarehouseConnection Create(WarehouseConnectionType type, string signature, IReadOnlyList<FrameMember> members, ConnectionDetailLevel level)
	{
		List<ConnectionPlate> list = new List<ConnectionPlate>();
		ConnectionBoltGroup bolts = null;
		List<ConnectionWeld> list2 = new List<ConnectionWeld>();
		string string_;
		switch (type)
		{
		case WarehouseConnectionType.CraneBracket:
			list.Add(new ConnectionPlate("CBP", 500.0, 300.0, 16.0, 2));
			list2.Add(new ConnectionWeld("Fillet", 10.0, 1400.0));
			string_ = "CraneBracketData";
			break;
		case WarehouseConnectionType.ColumnBase:
			list.Add(new ConnectionPlate("BP", 550.0, 450.0, 25.0, 1));
			bolts = new ConnectionBoltGroup("8.8", 24.0, 2, 2, 300.0, 250.0);
			list2.Add(new ConnectionWeld("Fillet", 8.0, 1200.0));
			string_ = "SteelColumnBase";
			break;
		case WarehouseConnectionType.EaveMoment:
			list.Add(new ConnectionPlate("EP", 700.0, 320.0, 16.0, 1));
			bolts = new ConnectionBoltGroup("10.9", 22.0, 4, 2, 120.0, 180.0);
			list2.Add(new ConnectionWeld("Fillet", 8.0, 1500.0));
			string_ = "SteelMomentEndPlate";
			break;
		case WarehouseConnectionType.RidgeSplice:
			list.Add(new ConnectionPlate("FP", 650.0, 300.0, 14.0, 2));
			bolts = new ConnectionBoltGroup("10.9", 20.0, 3, 2, 120.0, 170.0);
			list2.Add(new ConnectionWeld("Fillet", 6.0, 1100.0));
			string_ = "SteelFrontPlateSplice";
			break;
		case WarehouseConnectionType.MezzanineBeam:
			list.Add(new ConnectionPlate("SP", 300.0, 180.0, 10.0, 1));
			bolts = new ConnectionBoltGroup("8.8", 18.0, 2, 2, 90.0, 100.0);
			string_ = "SteelShearConnection";
			break;
		default:
			list.Add(new ConnectionPlate("GP", 300.0, 250.0, 10.0, (level != ConnectionDetailLevel.Fabrication) ? 1 : 2));
			bolts = ((level != ConnectionDetailLevel.Fabrication) ? null : new ConnectionBoltGroup("8.8", 16.0, 2, 2, 80.0, 100.0));
			list2.Add(new ConnectionWeld("Fillet", 6.0, 600.0));
			string_ = "WarehouseGenericConnection";
			break;
		}
		return new WarehouseConnection("CONN-" + type.ToString() + "-" + LFwM7trbqyT(signature).ToString("X8", CultureInfo.InvariantCulture), signature, type, level, members.Select((FrameMember item) => item.Mark), list, bolts, list2, string_);
	}

	private static string Signature(FramePoint2 point, IEnumerable<FrameMember> members)
	{
		return point.X.ToString("0.###", CultureInfo.InvariantCulture) + "," + point.Y.ToString("0.###", CultureInfo.InvariantCulture) + "|" + string.Join(",", members.Select((FrameMember item) => item.Mark).OrderBy((string item) => item, StringComparer.Ordinal));
	}

	private static uint LFwM7trbqyT(string string_0)
	{
		uint num = 2166136261u;
		foreach (char c in string_0)
		{
			num ^= c;
			num *= 16777619;
		}
		return num;
	}

	internal static bool HKxnKxQgkFndW05q7GCT()
	{
		return F1lbl2QgocKshH2R3cNL == null;
	}
}
