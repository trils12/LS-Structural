using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class MultiSpanTopologyBuilder
{
	private static object miYIN9QgjDAVYeCPbbtn;

	public static FrameTopology YPgM151Yfkv(MultiSpanFrameParameters multiSpanFrameParameters_0)
	{
		if (multiSpanFrameParameters_0 == null)
		{
			throw new ArgumentNullException("parameters");
		}
		List<FramesFrameNode> list = new List<FramesFrameNode>();
		List<FrameMember> list2 = new List<FrameMember>();
		List<FramesFrameNode> list3 = new List<FramesFrameNode>();
		double num = 0.0;
		for (int i = 0; i <= multiSpanFrameParameters_0.SpanWidthsMm.Count; i++)
		{
			FramesFrameNode l8jWroM1mKPRBXtjtmcE_ = PortalFrameTopologyBuilder.AddNode(list, "B" + (i + 1), num, 0.0, FrameNodeConstraint.FixedBase);
			FramesFrameNode framesFrameNode = PortalFrameTopologyBuilder.AddNode(list, "E" + (i + 1), num, multiSpanFrameParameters_0.EaveHeightMm, FrameNodeConstraint.InternalJoint);
			list3.Add(framesFrameNode);
			SectionId a2JFhNM8zQyCrqvZLBsq_ = ((i != 0 && i != multiSpanFrameParameters_0.SpanWidthsMm.Count) ? multiSpanFrameParameters_0.InteriorColumnSectionId : multiSpanFrameParameters_0.ExteriorColumnSectionId);
			PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "C-" + (i + 1), l8jWroM1mKPRBXtjtmcE_, framesFrameNode, FrameMemberRole.Column, a2JFhNM8zQyCrqvZLBsq_, "COLUMN", null);
			if (i < multiSpanFrameParameters_0.SpanWidthsMm.Count)
			{
				num += multiSpanFrameParameters_0.SpanWidthsMm[i];
			}
		}
		num = 0.0;
		for (int j = 0; j < multiSpanFrameParameters_0.SpanWidthsMm.Count; j++)
		{
			double num2 = multiSpanFrameParameters_0.SpanWidthsMm[j];
			double y = multiSpanFrameParameters_0.EaveHeightMm + num2 * multiSpanFrameParameters_0.RoofPitchPercent / 200.0;
			FramesFrameNode framesFrameNode2 = PortalFrameTopologyBuilder.AddNode(list, "R" + (j + 1), num + num2 / 2.0, y, FrameNodeConstraint.InternalJoint);
			FrameMember frameMember = PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "R-" + (j + 1) + "L", list3[j], framesFrameNode2, FrameMemberRole.Rafter, multiSpanFrameParameters_0.RafterSectionId, "RAFTER-" + (j + 1), null);
			PortalFrameTopologyBuilder.d1vM12Gr3sk(list2, "R-" + (j + 1) + "R", framesFrameNode2, list3[j + 1], FrameMemberRole.Rafter, multiSpanFrameParameters_0.RafterSectionId, "RAFTER-" + (j + 1), frameMember.Id);
			num += num2;
		}
		return new FrameTopology(list, list2);
	}

	internal static bool JshRuvQgNasCmkLYoB4W()
	{
		return miYIN9QgjDAVYeCPbbtn == null;
	}
}
