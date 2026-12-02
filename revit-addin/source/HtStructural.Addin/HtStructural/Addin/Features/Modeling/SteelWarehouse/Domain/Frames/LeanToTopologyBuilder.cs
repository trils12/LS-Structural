using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames.Topology;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class LeanToTopologyBuilder
{
	internal static object qfPPkuQgTWUh3tmAtW20;

	public static FrameTopology W0XM17g0ulr(FrameTopology frameTopology_0, LeanToParameters leanToParameters_0)
	{
		if (frameTopology_0 == null)
		{
			throw new ArgumentNullException("baseTopology");
		}
		if (leanToParameters_0 == null)
		{
			throw new ArgumentNullException("parameters");
		}
		List<FramesFrameNode> list = frameTopology_0.Nodes.ToList();
		List<FrameMember> list2 = frameTopology_0.Members.ToList();
		List<FramesFrameNode> list3 = (from item in frameTopology_0.Members
			where item.Role == FrameMemberRole.Column
			select zT0M1ORUdkl(frameTopology_0.pP5M1RKr3SJ(item.StartNodeId), frameTopology_0.pP5M1RKr3SJ(item.EndNodeId))).ToList();
		if (list3.Count != 0)
		{
			FramesFrameNode framesFrameNode = ((leanToParameters_0.Side != LeanToSide.Left) ? list3.OrderByDescending((FramesFrameNode item) => item.Position.X).First() : list3.OrderBy((FramesFrameNode item) => item.Position.X).First());
			double num = ((leanToParameters_0.Side != LeanToSide.Left) ? 1.0 : (-1.0));
			double x = framesFrameNode.Position.X + num * leanToParameters_0.ProjectionMm;
			FramesFrameNode l8jWroM1mKPRBXtjtmcE_ = PortalFrameTopologyBuilder.AddNode(list, (leanToParameters_0.Side != LeanToSide.Left) ? "LT-RB" : "LT-LB", x, 0.0, FrameNodeConstraint.FixedBase);
			FramesFrameNode framesFrameNode2 = PortalFrameTopologyBuilder.AddNode(list, (leanToParameters_0.Side == LeanToSide.Left) ? "LT-LE" : "LT-RE", x, leanToParameters_0.OuterEaveHeightMm, FrameNodeConstraint.InternalJoint);
			string text = ((leanToParameters_0.Side != LeanToSide.Left) ? "R" : "L");
			PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "LT-C-" + text, l8jWroM1mKPRBXtjtmcE_, framesFrameNode2, FrameMemberRole.Column, leanToParameters_0.ColumnSectionId, "LEAN-TO-" + text, null);
			PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "LT-R-" + text, framesFrameNode2, framesFrameNode, FrameMemberRole.Rafter, leanToParameters_0.RafterSectionId, "LEAN-TO-" + text, null);
			return new FrameTopology(list, list2);
		}
		throw new ArgumentException("Khung nen khong co cot de gan mai phu.", "baseTopology");
	}

	private static FramesFrameNode zT0M1ORUdkl(FramesFrameNode framesFrameNode_0, FramesFrameNode framesFrameNode_1)
	{
		if (!(framesFrameNode_0.Position.Y < framesFrameNode_1.Position.Y))
		{
			return framesFrameNode_0;
		}
		return framesFrameNode_1;
	}

	internal static bool b4JQIwQg3YC4QK2R4xmI()
	{
		return qfPPkuQgTWUh3tmAtW20 == null;
	}
}
