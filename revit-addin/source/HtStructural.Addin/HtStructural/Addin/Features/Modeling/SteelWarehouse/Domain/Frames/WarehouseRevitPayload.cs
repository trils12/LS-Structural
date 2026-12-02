using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Connections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WarehouseRevitPayload
{
	[CompilerGenerated]
	private readonly string XQLMgDKhJQH;

	[CompilerGenerated]
	private readonly FramePresetType Rs8MgbGsmef;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseMemberPayload> oWwMgvIjoMi;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseGridLine> XavMgBZ8KP3;

	[CompilerGenerated]
	private readonly bool TWhMgG3qaRM;

	[CompilerGenerated]
	private readonly bool O5sMghpAoIT;

	[CompilerGenerated]
	private readonly bool kAGMgwEkVV8;

	[CompilerGenerated]
	private readonly WarehouseDrawingPackage? Gp1MgQJYtwW;

	[CompilerGenerated]
	private readonly WarehouseBom? IWTMg6uHqur;

	internal static object cVJkihQaE9JaOa6wmGAD;

	public string ProjectId
	{
		[CompilerGenerated]
		get
		{
			return XQLMgDKhJQH;
		}
	}

	public FramePresetType Preset
	{
		[CompilerGenerated]
		get
		{
			return Rs8MgbGsmef;
		}
	}

	public IReadOnlyList<WarehouseMemberPayload> Members
	{
		[CompilerGenerated]
		get
		{
			return oWwMgvIjoMi;
		}
	}

	public IReadOnlyList<WarehouseGridLine> Grids
	{
		[CompilerGenerated]
		get
		{
			return XavMgBZ8KP3;
		}
	}

	public bool CreateReferenceGeometry
	{
		[CompilerGenerated]
		get
		{
			return TWhMgG3qaRM;
		}
	}

	public bool AllowDirectShapeFallback
	{
		[CompilerGenerated]
		get
		{
			return O5sMghpAoIT;
		}
	}

	public bool DeleteStaleManaged
	{
		[CompilerGenerated]
		get
		{
			return kAGMgwEkVV8;
		}
	}

	public WarehouseDrawingPackage? DrawingPackage
	{
		[CompilerGenerated]
		get
		{
			return Gp1MgQJYtwW;
		}
	}

	public WarehouseBom? Bom
	{
		[CompilerGenerated]
		get
		{
			return IWTMg6uHqur;
		}
	}

	public string BaseLevelName => "HT-SW ±0.000";

	public WarehouseRevitPayload(string string_1, FramePresetType framePresetType_1, IEnumerable<WarehouseMemberPayload> ienumerable_0, IEnumerable<WarehouseGridLine> ienumerable_1, bool bool_3, bool bool_4, bool bool_5, WarehouseDrawingPackage? drawingPackage = null, WarehouseBom? bom = null)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			XQLMgDKhJQH = string_1.Trim();
			Rs8MgbGsmef = framePresetType_1;
			oWwMgvIjoMi = Copy(ienumerable_0, "members");
			XavMgBZ8KP3 = Copy(ienumerable_1, "grids");
			TWhMgG3qaRM = bool_3;
			O5sMghpAoIT = bool_4;
			kAGMgwEkVV8 = bool_5;
			Gp1MgQJYtwW = drawingPackage;
			IWTMg6uHqur = bom;
			if (Members.Count != 0)
			{
				if (Members.Select((WarehouseMemberPayload item) => item.ElementKey).Distinct(StringComparer.Ordinal).Count() != Members.Count)
				{
					throw new ArgumentException("Payload co ElementKey bi trung.", "members");
				}
				return;
			}
			throw new ArgumentException("Payload khong co member.", "members");
		}
		throw new ArgumentException("ProjectId khong duoc rong.", "projectId");
	}

	public static WarehouseRevitPayload y7YMgPTVmbI(string string_1, WarehouseFrameDesign warehouseFrameDesign_0, bool bool_3, bool bool_4, bool bool_5, DrawingTypeSelection? drawingTypeSelection = null)
	{
		if (warehouseFrameDesign_0 != null)
		{
			Dictionary<SectionId, WeldedSectionDefinition> dictionary = warehouseFrameDesign_0.Sections.OfType<WeldedSectionDefinition>().ToDictionary((WeldedSectionDefinition item) => item.Id);
			List<WarehouseMemberPayload> list = new List<WarehouseMemberPayload>();
			for (int num = 0; num < warehouseFrameDesign_0.FrameStationsMm.Count; num++)
			{
				double double_ = warehouseFrameDesign_0.FrameStationsMm[num];
				string text = warehouseFrameDesign_0.Preset.ToString() + ":F" + (num + 1).ToString("D3", CultureInfo.InvariantCulture);
				foreach (FrameMember member in warehouseFrameDesign_0.Topology.Members)
				{
					if (dictionary.TryGetValue(member.SectionId, out var value))
					{
						FramePoint2 position = warehouseFrameDesign_0.Topology.pP5M1RKr3SJ(member.StartNodeId).Position;
						FramePoint2 position2 = warehouseFrameDesign_0.Topology.pP5M1RKr3SJ(member.EndNodeId).Position;
						list.Add(new WarehouseMemberPayload(text + ":" + member.Mark, text, member.Id.ToString(), member.Mark, member.Role, value, new FramePoint3(position.X, double_, position.Y), new FramePoint3(position2.X, double_, position2.Y), member.SectionAnchor, member.RotationDegrees, member.MirrorSection));
						continue;
					}
					throw new InvalidOperationException("Member khong tham chieu WeldedSectionDefinition: " + member.Mark);
				}
			}
			foreach (SpatialMember spatialMember in warehouseFrameDesign_0.SpatialMembers)
			{
				if (!(spatialMember.Section is WeldedSectionDefinition ctDNO4M832Jh17xK5FGK_))
				{
					throw new InvalidOperationException("Spatial member chua dung WeldedSectionDefinition: " + spatialMember.Mark);
				}
				list.Add(new WarehouseMemberPayload("SYS:" + spatialMember.Id, "SYS:" + spatialMember.System, spatialMember.Id, spatialMember.Mark, spatialMember.Role, ctDNO4M832Jh17xK5FGK_, spatialMember.Start, spatialMember.End, SectionAnchor.Center, spatialMember.RotationDegrees, spatialMember.MirrorSection));
			}
			IReadOnlyList<WarehouseConnection> readOnlyList = WarehouseConnectionPlanner.bteM7dvk3hk(warehouseFrameDesign_0.Topology, ConnectionDetailLevel.Design);
			WarehouseDrawingPackage drawingPackage = WarehouseDrawingPackageBuilder.ng4MqcbHFHs(warehouseFrameDesign_0, readOnlyList, drawingTypeSelection);
			WarehouseBom bom = WarehouseBomCalculator.eMLMfq7OMLy(warehouseFrameDesign_0, readOnlyList);
			return new WarehouseRevitPayload(string_1, warehouseFrameDesign_0.Preset, list, yVVMgRvAGHV(warehouseFrameDesign_0), bool_3, bool_4, bool_5, drawingPackage, bom);
		}
		throw new ArgumentNullException("state");
	}

	private static IReadOnlyList<WarehouseGridLine> yVVMgRvAGHV(WarehouseFrameDesign warehouseFrameDesign_0)
	{
		double double_ = warehouseFrameDesign_0.Snapshot.Bounds.MinX - 3000.0;
		double double_2 = warehouseFrameDesign_0.Snapshot.Bounds.MaxX + 3000.0;
		double double_3 = warehouseFrameDesign_0.FrameStationsMm.Min() - 3000.0;
		double double_4 = warehouseFrameDesign_0.FrameStationsMm.Max() + 3000.0;
		List<WarehouseGridLine> list = new List<WarehouseGridLine>();
		for (int i = 0; i < warehouseFrameDesign_0.FrameStationsMm.Count; i++)
		{
			double double_5 = warehouseFrameDesign_0.FrameStationsMm[i];
			string text = (i + 1).ToString(CultureInfo.InvariantCulture);
			list.Add(new WarehouseGridLine("GRID-FRAME:" + text, text, new FramePoint3(double_, double_5, 0.0), new FramePoint3(double_2, double_5, 0.0)));
		}
		double[] array = (from item in warehouseFrameDesign_0.Topology.Members.Where((FrameMember item) => item.Role == FrameMemberRole.Column || item.Role == FrameMemberRole.MezzanineColumn).SelectMany((FrameMember item) => new double[2]
			{
				warehouseFrameDesign_0.Topology.pP5M1RKr3SJ(item.StartNodeId).Position.X,
				warehouseFrameDesign_0.Topology.pP5M1RKr3SJ(item.EndNodeId).Position.X
			}).Distinct()
			orderby item
			select item).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			string text2 = CUHMgJRG46R(num);
			list.Add(new WarehouseGridLine("GRID-SPAN:" + text2, text2, new FramePoint3(array[num], double_3, 0.0), new FramePoint3(array[num], double_4, 0.0)));
		}
		return list;
	}

	private static string CUHMgJRG46R(int int_0)
	{
		int num = int_0 + 1;
		string text = string.Empty;
		while (num > 0)
		{
			num--;
			text = (char)(65 + num % 26) + text;
			num /= 26;
		}
		return text;
	}

	private static IReadOnlyList<T> Copy<T>(IEnumerable<T> values, string name)
	{
		if (values == null)
		{
			throw new ArgumentNullException(name);
		}
		return new ReadOnlyCollection<T>(values.ToList());
	}

	internal static bool EPARRoQa4oV9d42qaVQQ()
	{
		return cVJkihQaE9JaOa6wmGAD == null;
	}
}
