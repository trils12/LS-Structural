using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Secondary;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class SecondaryMemberLayoutBuilder
{
	internal static object LO6eR7QOHiSQq3ijECOJ;

	public static IReadOnlyList<SpatialMember> VlXMWKAS7NP(FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, SectionDefinition sectionDefinition_0, SectionDefinition sectionDefinition_1, SectionDefinition sectionDefinition_2, StationDistribution stationDistribution_0, double double_0, ColdFormedOrientation coldFormedOrientation_0, BracingPattern bracingPattern_0)
	{
		if (frameTopology_0 != null)
		{
			if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
			{
				return Array.Empty<SpatialMember>();
			}
			List<SpatialMember> list = new List<SpatialMember>();
			EDLMWEaSvWv(list, frameTopology_0, ireadOnlyList_0, sectionDefinition_0, stationDistribution_0, coldFormedOrientation_0);
			i6iMW4F242q(list, frameTopology_0, ireadOnlyList_0, sectionDefinition_1, double_0, coldFormedOrientation_0);
			u3cMWoNSgL6(list, frameTopology_0, ireadOnlyList_0, sectionDefinition_2, bracingPattern_0);
			YKDMWkbY1lg(list, frameTopology_0, ireadOnlyList_0, sectionDefinition_2);
			return new ReadOnlyCollection<SpatialMember>(list);
		}
		throw new ArgumentNullException("topology");
	}

	private static void EDLMWEaSvWv(List<SpatialMember> list_0, FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, SectionDefinition sectionDefinition_0, StationDistribution stationDistribution_0, ColdFormedOrientation coldFormedOrientation_0)
	{
		double double_ = ireadOnlyList_0.Min();
		double double_2 = ireadOnlyList_0.Max();
		int num = 0;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (FrameMember item2 in frameTopology_0.Members.Where((FrameMember frameMember) => frameMember.Role == FrameMemberRole.Rafter || frameMember.Role == FrameMemberRole.TrussTopChord))
		{
			FramePoint2 position = frameTopology_0.pP5M1RKr3SJ(item2.StartNodeId).Position;
			FramePoint2 position2 = frameTopology_0.pP5M1RKr3SJ(item2.EndNodeId).Position;
			int num2 = 0;
			foreach (double normalizedStation in stationDistribution_0.NormalizedStations)
			{
				double num3 = position.X + (position2.X - position.X) * normalizedStation;
				double num4 = position.Y + (position2.Y - position.Y) * normalizedStation;
				string item = Math.Round(num3, 3).ToString("0.###", CultureInfo.InvariantCulture) + ":" + Math.Round(num4, 3).ToString("0.###", CultureInfo.InvariantCulture);
				if (hashSet.Add(item))
				{
					string string_ = "PURLIN:" + num + ":" + num2;
					list_0.Add(new SpatialMember(string_, "P-" + (num + 1) + "-" + (num2 + 1), WarehouseSystemKind.Purlin, FrameMemberRole.Auxiliary, new FramePoint3(num3, double_, num4), new FramePoint3(num3, double_2, num4), sectionDefinition_0, fStMWAWf3if(coldFormedOrientation_0)));
					num2++;
				}
				else
				{
					num2++;
				}
			}
			num++;
		}
	}

	private static void i6iMW4F242q(List<SpatialMember> list_0, FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, SectionDefinition sectionDefinition_0, double double_0, ColdFormedOrientation coldFormedOrientation_0)
	{
		if (double_0 > 0.0)
		{
			double double_1 = ireadOnlyList_0.Min();
			double double_2 = ireadOnlyList_0.Max();
			int num = 0;
			{
				foreach (FrameMember item in frameTopology_0.Members.Where((FrameMember item) => item.Role == FrameMemberRole.Column))
				{
					FramePoint2 position = frameTopology_0.pP5M1RKr3SJ(item.StartNodeId).Position;
					FramePoint2 position2 = frameTopology_0.pP5M1RKr3SJ(item.EndNodeId).Position;
					double num2 = Math.Min(position.Y, position2.Y);
					double num3 = Math.Max(position.Y, position2.Y);
					int num4 = 0;
					for (double num5 = num2 + double_0; num5 < num3 - 0.001; num5 += double_0)
					{
						string string_ = "GIRT:" + num + ":" + num4;
						list_0.Add(new SpatialMember(string_, "G-" + (num + 1) + "-" + (num4 + 1), WarehouseSystemKind.Girt, FrameMemberRole.Auxiliary, new FramePoint3(position.X, double_1, num5), new FramePoint3(position.X, double_2, num5), sectionDefinition_0, fStMWAWf3if(coldFormedOrientation_0), num % 2 == 1));
						num4++;
					}
					num++;
				}
				return;
			}
		}
		throw new ArgumentOutOfRangeException("spacingMm");
	}

	private static void u3cMWoNSgL6(List<SpatialMember> list_0, FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, SectionDefinition sectionDefinition_0, BracingPattern bracingPattern_0)
	{
		if (ireadOnlyList_0.Count >= 2)
		{
			double double_ = ireadOnlyList_0[0];
			double double_2 = ireadOnlyList_0[1];
			double double_3 = frameTopology_0.Nodes.Min((FramesFrameNode item) => item.Position.X);
			double double_4 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.X);
			double num = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.Y);
			if (bracingPattern_0 != BracingPattern.Single)
			{
				list_0.Add(new SpatialMember("BRACE:L1", "BR-L1", WarehouseSystemKind.Bracing, FrameMemberRole.Auxiliary, new FramePoint3(double_3, double_, 0.0), new FramePoint3(double_3, double_2, num * 0.75), sectionDefinition_0));
				list_0.Add(new SpatialMember("BRACE:L2", "BR-L2", WarehouseSystemKind.Bracing, FrameMemberRole.Auxiliary, new FramePoint3(double_3, double_, num * 0.75), new FramePoint3(double_3, double_2, (bracingPattern_0 != BracingPattern.K) ? 0.0 : (num * 0.375)), sectionDefinition_0));
				list_0.Add(new SpatialMember("BRACE:R1", "BR-R1", WarehouseSystemKind.Bracing, FrameMemberRole.Auxiliary, new FramePoint3(double_4, double_, 0.0), new FramePoint3(double_4, double_2, num * 0.75), sectionDefinition_0, 0.0, bool_1: true));
				list_0.Add(new SpatialMember("BRACE:R2", "BR-R2", WarehouseSystemKind.Bracing, FrameMemberRole.Auxiliary, new FramePoint3(double_4, double_, num * 0.75), new FramePoint3(double_4, double_2, (bracingPattern_0 != BracingPattern.K) ? 0.0 : (num * 0.375)), sectionDefinition_0, 0.0, bool_1: true));
			}
			else
			{
				list_0.Add(new SpatialMember("BRACE:S1", "BR-S1", WarehouseSystemKind.Bracing, FrameMemberRole.Auxiliary, new FramePoint3(double_3, double_, 0.0), new FramePoint3(double_3, double_2, num * 0.75), sectionDefinition_0));
			}
		}
	}

	private static void YKDMWkbY1lg(List<SpatialMember> list_0, FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, SectionDefinition sectionDefinition_0)
	{
		if (ireadOnlyList_0.Count >= 2)
		{
			double double_ = frameTopology_0.Nodes.Min((FramesFrameNode item) => item.Position.X);
			double double_2 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.X);
			double double_3 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.Y) * 0.92;
			for (int num = 0; num < ireadOnlyList_0.Count - 1; num++)
			{
				double double_4 = (ireadOnlyList_0[num] + ireadOnlyList_0[num + 1]) * 0.5;
				list_0.Add(new SpatialMember("SAG:" + num, "SR-" + (num + 1), WarehouseSystemKind.SagRod, FrameMemberRole.Auxiliary, new FramePoint3(double_, double_4, double_3), new FramePoint3(double_2, double_4, double_3), sectionDefinition_0));
			}
		}
	}

	private static double fStMWAWf3if(ColdFormedOrientation coldFormedOrientation_0)
	{
		return coldFormedOrientation_0 switch
		{
			ColdFormedOrientation.OpeningInward => -90.0, 
			ColdFormedOrientation.WebToLowSide => 180.0, 
			ColdFormedOrientation.OpeningOutward => 90.0, 
			_ => 0.0, 
		};
	}

	internal static bool qFYhISQOUgiYBbetulUC()
	{
		return LO6eR7QOHiSQq3ijECOJ == null;
	}
}
