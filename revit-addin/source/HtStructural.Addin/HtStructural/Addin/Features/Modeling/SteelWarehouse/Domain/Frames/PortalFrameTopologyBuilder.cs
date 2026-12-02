using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class PortalFrameTopologyBuilder
{
	internal static object VlGu8kQgeDajgQFr19xM;

	public static FrameTopology tsDM10kbGQ6(PortalFrameParameters portalFrameParameters_0)
	{
		if (portalFrameParameters_0 == null)
		{
			throw new ArgumentNullException("parameters");
		}
		double num = portalFrameParameters_0.LeftRoofPitchPercent / 100.0;
		double num2 = portalFrameParameters_0.RightRoofPitchPercent / 100.0;
		double num3 = (portalFrameParameters_0.RightEaveHeightMm - portalFrameParameters_0.LeftEaveHeightMm + num2 * portalFrameParameters_0.SpanMm) / (num + num2);
		if (!(num3 > 0.001) || !(num3 < portalFrameParameters_0.SpanMm - 0.001))
		{
			throw new ArgumentException("Giao diem hai mai phai nam ben trong nhip khung.", "parameters");
		}
		double y = portalFrameParameters_0.LeftEaveHeightMm + num * num3;
		double num4 = portalFrameParameters_0.LeftEaveHeightMm - num * portalFrameParameters_0.LeftOverhangMm;
		double num5 = portalFrameParameters_0.RightEaveHeightMm - num2 * portalFrameParameters_0.RightOverhangMm;
		Y2lM1fZDetW(num4, "LeftOverhangMm");
		Y2lM1fZDetW(num5, "RightOverhangMm");
		List<FramesFrameNode> list = new List<FramesFrameNode>();
		List<FrameMember> list2 = new List<FrameMember>();
		FramesFrameNode l8jWroM1mKPRBXtjtmcE_ = AddNode(list, "LB", 0.0, 0.0, FrameNodeConstraint.FixedBase);
		FramesFrameNode framesFrameNode = AddNode(list, "LE", 0.0, portalFrameParameters_0.LeftEaveHeightMm, FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode2 = AddNode(list, "R", num3, y, FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode3 = AddNode(list, "RE", portalFrameParameters_0.SpanMm, portalFrameParameters_0.RightEaveHeightMm, FrameNodeConstraint.InternalJoint);
		FramesFrameNode framesFrameNode_2 = AddNode(list, "RB", portalFrameParameters_0.SpanMm, 0.0, FrameNodeConstraint.FixedBase);
		FrameMember frameMember = d1vM12Gr3sk(list2, "C-L", l8jWroM1mKPRBXtjtmcE_, framesFrameNode, FrameMemberRole.Column, portalFrameParameters_0.ColumnSectionId, "COLUMN", null);
		d1vM12Gr3sk(list2, "C-R", framesFrameNode_2, framesFrameNode3, FrameMemberRole.Column, portalFrameParameters_0.ColumnSectionId, "COLUMN", frameMember.Id);
		FrameMember frameMember2 = d1vM12Gr3sk(list2, "R-L", framesFrameNode, framesFrameNode2, FrameMemberRole.Rafter, portalFrameParameters_0.RafterSectionId, "RAFTER", null);
		d1vM12Gr3sk(list2, "R-R", framesFrameNode2, framesFrameNode3, FrameMemberRole.Rafter, portalFrameParameters_0.RafterSectionId, "RAFTER", frameMember2.Id);
		FrameMember frameMember3 = null;
		if (portalFrameParameters_0.LeftOverhangMm > 0.001)
		{
			FramesFrameNode framesFrameNode_3 = AddNode(list, "OL", 0.0 - portalFrameParameters_0.LeftOverhangMm, num4, FrameNodeConstraint.Free);
			frameMember3 = d1vM12Gr3sk(list2, "OH-L", framesFrameNode_3, framesFrameNode, FrameMemberRole.Rafter, portalFrameParameters_0.RafterSectionId, "RAFTER", null);
		}
		if (portalFrameParameters_0.RightOverhangMm > 0.001)
		{
			FramesFrameNode framesFrameNode_4 = AddNode(list, "OR", portalFrameParameters_0.SpanMm + portalFrameParameters_0.RightOverhangMm, num5, FrameNodeConstraint.Free);
			d1vM12Gr3sk(list2, "OH-R", framesFrameNode3, framesFrameNode_4, FrameMemberRole.Rafter, portalFrameParameters_0.RafterSectionId, "RAFTER", frameMember3?.Id);
		}
		return new FrameTopology(list, list2);
	}

	internal static FramesFrameNode AddNode(ICollection<FramesFrameNode> nodes, string name, double x, double y, FrameNodeConstraint constraint)
	{
		FramesFrameNode framesFrameNode = new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), name, new FramePoint2(x, y), constraint);
		nodes.Add(framesFrameNode);
		return framesFrameNode;
	}

	internal static FrameMember d1vM12Gr3sk(ICollection<FrameMember> icollection_0, string string_0, FramesFrameNode framesFrameNode_0, FramesFrameNode framesFrameNode_1, FrameMemberRole frameMemberRole_0, SectionId sectionId_0, string string_1, FrameMemberId? nullable_0)
	{
		FrameMember frameMember = new FrameMember(FrameMemberId.VHQM8dDNVI7(), string_0, framesFrameNode_0.Id, framesFrameNode_1.Id, frameMemberRole_0, sectionId_0, SectionAnchor.WebCenter, icollection_0.Count + 1, 0.0, bool_1: false, string_1, nullable_0);
		icollection_0.Add(frameMember);
		return frameMember;
	}

	internal static void Y2lM1fZDetW(double double_0, string string_0)
	{
		if (double_0 <= 0.001)
		{
			throw new ArgumentOutOfRangeException(string_0, "Dau mai dua phai nam tren cot 0.000.");
		}
	}

	internal static bool iNVSKcQglpHgc6JrX744()
	{
		return VlGu8kQgeDajgQFr19xM == null;
	}
}
