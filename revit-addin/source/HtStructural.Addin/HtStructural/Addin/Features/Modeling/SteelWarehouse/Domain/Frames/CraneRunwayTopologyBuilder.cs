using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class CraneRunwayTopologyBuilder
{
	private static object ASkWiFQ71BBbjnv506PA;

	public static FrameTopology uYRMWvRIngW(FrameTopology frameTopology_0, CraneRunwayParameters craneRunwayParameters_0)
	{
		if (frameTopology_0 != null)
		{
			if (craneRunwayParameters_0 != null)
			{
				List<FramesFrameNode> list = frameTopology_0.Nodes.ToList();
				List<FrameMember> list2 = frameTopology_0.Members.ToList();
				double num = frameTopology_0.Nodes.Min((FramesFrameNode item) => item.Position.X);
				double num2 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.X);
				YgvMWG1Vl72(list, list2, "L", num, num + craneRunwayParameters_0.BracketLengthMm, craneRunwayParameters_0, bool_0: false);
				YgvMWG1Vl72(list, list2, "R", num2, num2 - craneRunwayParameters_0.BracketLengthMm, craneRunwayParameters_0, bool_0: true);
				return new FrameTopology(list, list2);
			}
			throw new ArgumentNullException("parameters");
		}
		throw new ArgumentNullException("portal");
	}

	public static IReadOnlyList<SpatialMember> zQIMWBWyLIx(FrameTopology frameTopology_0, IReadOnlyList<double> ireadOnlyList_0, CraneRunwayParameters craneRunwayParameters_0, SectionDefinition sectionDefinition_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
		{
			return Array.Empty<SpatialMember>();
		}
		double num = frameTopology_0.Nodes.Min((FramesFrameNode item) => item.Position.X);
		double num2 = frameTopology_0.Nodes.Max((FramesFrameNode item) => item.Position.X);
		double double_ = ireadOnlyList_0.Min();
		double double_2 = ireadOnlyList_0.Max();
		return new ReadOnlyCollection<SpatialMember>(new List<SpatialMember>
		{
			new SpatialMember("CRANE-RUNWAY-L", "CR-L", WarehouseSystemKind.Crane, FrameMemberRole.CraneBeam, new FramePoint3(num + craneRunwayParameters_0.BracketLengthMm, double_, craneRunwayParameters_0.RailElevationMm), new FramePoint3(num + craneRunwayParameters_0.BracketLengthMm, double_2, craneRunwayParameters_0.RailElevationMm), sectionDefinition_0),
			new SpatialMember("CRANE-RUNWAY-R", "CR-R", WarehouseSystemKind.Crane, FrameMemberRole.CraneBeam, new FramePoint3(num2 - craneRunwayParameters_0.BracketLengthMm, double_, craneRunwayParameters_0.RailElevationMm), new FramePoint3(num2 - craneRunwayParameters_0.BracketLengthMm, double_2, craneRunwayParameters_0.RailElevationMm), sectionDefinition_0, 0.0, bool_1: true)
		});
	}

	private static void YgvMWG1Vl72(List<FramesFrameNode> list_0, List<FrameMember> list_1, string string_0, double double_0, double double_1, CraneRunwayParameters craneRunwayParameters_0, bool bool_0)
	{
		FramesFrameNode framesFrameNode = new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), "CR-" + string_0 + "-C", new FramePoint2(double_0, craneRunwayParameters_0.RailElevationMm), FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode2 = new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), "CR-" + string_0 + "-T", new FramePoint2(double_1, craneRunwayParameters_0.RailElevationMm), FrameNodeConstraint.InternalJoint);
		list_0.Add(framesFrameNode);
		list_0.Add(framesFrameNode2);
		list_1.Add(new FrameMember(FrameMemberId.VHQM8dDNVI7(), "CB-" + string_0, framesFrameNode.Id, framesFrameNode2.Id, FrameMemberRole.Auxiliary, craneRunwayParameters_0.BracketSectionId, SectionAnchor.TopCenter, list_1.Count + 1, 0.0, bool_0, "CRANE"));
	}

	internal static bool AESDA2Q77XiPHFf3a3lN()
	{
		return ASkWiFQ71BBbjnv506PA == null;
	}
}
