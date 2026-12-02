using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class MonoPitchTopologyBuilder
{
	internal static object lsvCf0Qg9nn0ocilas6d;

	public static FrameTopology KnyM1SkOaDT(MonoPitchFrameParameters monoPitchFrameParameters_0)
	{
		if (monoPitchFrameParameters_0 == null)
		{
			throw new ArgumentNullException("parameters");
		}
		double num = monoPitchFrameParameters_0.SpanMm * monoPitchFrameParameters_0.RoofPitchPercent / 100.0;
		double num2 = (monoPitchFrameParameters_0.RisesToRight ? monoPitchFrameParameters_0.LowEaveHeightMm : (monoPitchFrameParameters_0.LowEaveHeightMm + num));
		double num3 = (monoPitchFrameParameters_0.RisesToRight ? (monoPitchFrameParameters_0.LowEaveHeightMm + num) : monoPitchFrameParameters_0.LowEaveHeightMm);
		double num4 = (num3 - num2) / monoPitchFrameParameters_0.SpanMm;
		double num5 = num2 - num4 * monoPitchFrameParameters_0.LeftOverhangMm;
		double num6 = num3 + num4 * monoPitchFrameParameters_0.RightOverhangMm;
		PortalFrameTopologyBuilder.Y2lM1fZDetW(num5, "LeftOverhangMm");
		PortalFrameTopologyBuilder.Y2lM1fZDetW(num6, "RightOverhangMm");
		List<FramesFrameNode> list = new List<FramesFrameNode>();
		List<FrameMember> list2 = new List<FrameMember>();
		FramesFrameNode l8jWroM1mKPRBXtjtmcE_ = PortalFrameTopologyBuilder.AddNode(list, "LB", 0.0, 0.0, FrameNodeConstraint.FixedBase);
		FramesFrameNode framesFrameNode = PortalFrameTopologyBuilder.AddNode(list, "LE", 0.0, num2, FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode2 = PortalFrameTopologyBuilder.AddNode(list, "RE", monoPitchFrameParameters_0.SpanMm, num3, FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode_2 = PortalFrameTopologyBuilder.AddNode(list, "RB", monoPitchFrameParameters_0.SpanMm, 0.0, FrameNodeConstraint.FixedBase);
		PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "C-L", l8jWroM1mKPRBXtjtmcE_, framesFrameNode, FrameMemberRole.Column, monoPitchFrameParameters_0.ColumnSectionId, "COLUMN", null);
		PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "C-R", framesFrameNode_2, framesFrameNode2, FrameMemberRole.Column, monoPitchFrameParameters_0.ColumnSectionId, "COLUMN", null);
		PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "R-01", framesFrameNode, framesFrameNode2, FrameMemberRole.Rafter, monoPitchFrameParameters_0.RafterSectionId, "RAFTER", null);
		if (monoPitchFrameParameters_0.LeftOverhangMm > 0.001)
		{
			FramesFrameNode framesFrameNode_3 = PortalFrameTopologyBuilder.AddNode(list, "OL", 0.0 - monoPitchFrameParameters_0.LeftOverhangMm, num5, FrameNodeConstraint.Free);
			PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "OH-L", framesFrameNode_3, framesFrameNode, FrameMemberRole.Rafter, monoPitchFrameParameters_0.RafterSectionId, "RAFTER", null);
		}
		if (monoPitchFrameParameters_0.RightOverhangMm > 0.001)
		{
			FramesFrameNode framesFrameNode_4 = PortalFrameTopologyBuilder.AddNode(list, "OR", monoPitchFrameParameters_0.SpanMm + monoPitchFrameParameters_0.RightOverhangMm, num6, FrameNodeConstraint.Free);
			PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "OH-R", framesFrameNode2, framesFrameNode_4, FrameMemberRole.Rafter, monoPitchFrameParameters_0.RafterSectionId, "RAFTER", null);
		}
		return new FrameTopology(list, list2);
	}

	internal static bool XAUmHQQgx48XskkfZ7oO()
	{
		return lsvCf0Qg9nn0ocilas6d == null;
	}
}
