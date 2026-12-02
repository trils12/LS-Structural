using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class MezzanineTopologyBuilder
{
	internal static object GL7B5uQ7KvPe2HU4rKAq;

	public static FrameTopology LdIMWy1Te8q(FrameTopology frameTopology_0, MezzanineParameters mezzanineParameters_0)
	{
		if (frameTopology_0 == null)
		{
			throw new ArgumentNullException("portal");
		}
		if (mezzanineParameters_0 == null)
		{
			throw new ArgumentNullException("parameters");
		}
		List<FramesFrameNode> list = frameTopology_0.Nodes.ToList();
		List<FrameMember> list2 = frameTopology_0.Members.ToList();
		FramesFrameNode framesFrameNode = Node("MZ-B1", mezzanineParameters_0.StartXMm, 0.0, FrameNodeConstraint.FixedBase);
		FramesFrameNode framesFrameNode2 = Node("MZ-T1", mezzanineParameters_0.StartXMm, mezzanineParameters_0.ElevationMm, FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode3 = Node("MZ-B2", mezzanineParameters_0.EndXMm, 0.0, FrameNodeConstraint.FixedBase);
		FramesFrameNode framesFrameNode4 = Node("MZ-T2", mezzanineParameters_0.EndXMm, mezzanineParameters_0.ElevationMm, FrameNodeConstraint.InternalJoint);
		list.AddRange(new FramesFrameNode[4] { framesFrameNode, framesFrameNode2, framesFrameNode3, framesFrameNode4 });
		list2.Add(new FrameMember(FrameMemberId.VHQM8dDNVI7(), "MZ-C1", framesFrameNode.Id, framesFrameNode2.Id, FrameMemberRole.MezzanineColumn, mezzanineParameters_0.ColumnSectionId, SectionAnchor.Center, list2.Count + 1));
		list2.Add(new FrameMember(FrameMemberId.VHQM8dDNVI7(), "MZ-C2", framesFrameNode3.Id, framesFrameNode4.Id, FrameMemberRole.MezzanineColumn, mezzanineParameters_0.ColumnSectionId, SectionAnchor.Center, list2.Count + 1));
		list2.Add(new FrameMember(FrameMemberId.VHQM8dDNVI7(), "MZ-B1", framesFrameNode2.Id, framesFrameNode4.Id, FrameMemberRole.MezzanineBeam, mezzanineParameters_0.BeamSectionId, SectionAnchor.TopCenter, list2.Count + 1));
		return new FrameTopology(list, list2);
	}

	public static IReadOnlyList<SpatialMember> U8lMWSynqRT(IReadOnlyList<double> ireadOnlyList_0, MezzanineParameters mezzanineParameters_0, SectionDefinition sectionDefinition_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
		{
			return Array.Empty<SpatialMember>();
		}
		List<SpatialMember> list = new List<SpatialMember>();
		double double_ = ireadOnlyList_0.Min();
		double double_2 = ireadOnlyList_0.Max();
		for (int i = 0; i <= mezzanineParameters_0.SecondaryBeamCount; i++)
		{
			double double_3 = mezzanineParameters_0.StartXMm + (mezzanineParameters_0.EndXMm - mezzanineParameters_0.StartXMm) * (double)i / (double)mezzanineParameters_0.SecondaryBeamCount;
			list.Add(new SpatialMember("MZ-L-" + i, "MZ-L" + (i + 1), WarehouseSystemKind.Mezzanine, FrameMemberRole.MezzanineBeam, new FramePoint3(double_3, double_, mezzanineParameters_0.ElevationMm), new FramePoint3(double_3, double_2, mezzanineParameters_0.ElevationMm), sectionDefinition_0));
		}
		return new ReadOnlyCollection<SpatialMember>(list);
	}

	private static FramesFrameNode Node(string name, double x, double z, FrameNodeConstraint constraint)
	{
		return new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), name, new FramePoint2(x, z), constraint);
	}

	internal static bool k0antjQ7E21MjS2QI2dt()
	{
		return GL7B5uQ7KvPe2HU4rKAq == null;
	}
}
