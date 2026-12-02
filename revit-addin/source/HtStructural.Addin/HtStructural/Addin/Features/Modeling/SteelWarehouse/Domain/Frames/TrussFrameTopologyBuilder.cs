using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Truss;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class TrussFrameTopologyBuilder
{
	private static object JTENT0Q7r6iBJQWoX2TF;

	public static FrameTopology aA6MWss2osG(TrussFrameParameters trussFrameParameters_0)
	{
		if (trussFrameParameters_0 != null)
		{
			List<FramesFrameNode> list = new List<FramesFrameNode>();
			List<FrameMember> list2 = new List<FrameMember>();
			FramesFrameNode framesFrameNode = Node("C-L-B", 0.0, 0.0, FrameNodeConstraint.FixedBase);
			FramesFrameNode framesFrameNode2 = Node("C-R-B", trussFrameParameters_0.SpanMm, 0.0, FrameNodeConstraint.FixedBase);
			FramesFrameNode framesFrameNode3 = Node("C-L-T", 0.0, trussFrameParameters_0.EaveHeightMm, FrameNodeConstraint.InternalJoint);
			FramesFrameNode framesFrameNode4 = Node("C-R-T", trussFrameParameters_0.SpanMm, trussFrameParameters_0.EaveHeightMm, FrameNodeConstraint.InternalJoint);
			list.AddRange(new FramesFrameNode[4] { framesFrameNode, framesFrameNode3, framesFrameNode2, framesFrameNode4 });
			Add(list2, "C-L", framesFrameNode, framesFrameNode3, FrameMemberRole.Column, trussFrameParameters_0.ColumnSectionId);
			Add(list2, "C-R", framesFrameNode2, framesFrameNode4, FrameMemberRole.Column, trussFrameParameters_0.ColumnSectionId, mirror: true);
			FramesFrameNode[] array = new FramesFrameNode[trussFrameParameters_0.PanelCount + 1];
			FramesFrameNode[] array2 = new FramesFrameNode[trussFrameParameters_0.PanelCount + 1];
			double num = trussFrameParameters_0.SpanMm / (double)trussFrameParameters_0.PanelCount;
			for (int i = 0; i <= trussFrameParameters_0.PanelCount; i++)
			{
				double num2 = (double)i * num;
				double num3 = Math.Min(num2, trussFrameParameters_0.SpanMm - num2) * trussFrameParameters_0.RoofPitchPercent / 100.0;
				ref FramesFrameNode reference = ref array[i];
				FramesFrameNode framesFrameNode5;
				if (i != 0)
				{
					framesFrameNode5 = ((i != trussFrameParameters_0.PanelCount) ? Node("T" + i, num2, trussFrameParameters_0.EaveHeightMm + num3, FrameNodeConstraint.InternalJoint) : framesFrameNode4);
				}
				else
				{
					framesFrameNode5 = framesFrameNode3;
				}
				reference = framesFrameNode5;
				array2[i] = Node("B" + i, num2, trussFrameParameters_0.EaveHeightMm - trussFrameParameters_0.TrussDepthMm, FrameNodeConstraint.InternalJoint);
				if (i > 0 && i < trussFrameParameters_0.PanelCount)
				{
					list.Add(array[i]);
				}
				list.Add(array2[i]);
				if (i > 0)
				{
					Add(list2, "TC-" + i, array[i - 1], array[i], FrameMemberRole.TrussTopChord, trussFrameParameters_0.ChordSectionId);
					Add(list2, "BC-" + i, array2[i - 1], array2[i], FrameMemberRole.TrussBottomChord, trussFrameParameters_0.ChordSectionId);
				}
			}
			for (int j = 0; j <= trussFrameParameters_0.PanelCount; j += 2)
			{
				Add(list2, "V-" + j, array2[j], array[j], FrameMemberRole.TrussWeb, trussFrameParameters_0.WebSectionId);
			}
			rviMWHaBjh5(list2, array, array2, trussFrameParameters_0);
			return new FrameTopology(list, list2);
		}
		throw new ArgumentNullException("parameters");
	}

	private static void rviMWHaBjh5(List<FrameMember> list_0, object object_1, object object_2, TrussFrameParameters trussFrameParameters_0)
	{
		int panelCount = trussFrameParameters_0.PanelCount;
		for (int i = 0; i < panelCount; i++)
		{
			int num;
			int num2;
			switch (trussFrameParameters_0.Type)
			{
			case WarehouseTrussType.Fink:
				num = ((i >= panelCount / 2) ? Math.Max(panelCount / 2, i) : Math.Min(panelCount / 2, i + 1));
				num2 = ((i >= panelCount / 2) ? (i + 1) : i);
				break;
			default:
				num = ((i >= panelCount / 2) ? i : (i + 1));
				num2 = ((i >= panelCount / 2) ? (i + 1) : i);
				break;
			case WarehouseTrussType.Howe:
				num = ((i >= panelCount / 2) ? (i + 1) : i);
				num2 = ((i >= panelCount / 2) ? i : (i + 1));
				break;
			case WarehouseTrussType.Warren:
				num = ((i % 2 != 0) ? (i + 1) : i);
				num2 = ((i % 2 != 0) ? i : (i + 1));
				break;
			}
			Add(list_0, "W-" + (i + 1), (FramesFrameNode)((object[])object_2)[num2], (FramesFrameNode)((object[])object_1)[num], FrameMemberRole.TrussWeb, trussFrameParameters_0.WebSectionId);
		}
	}

	private static FramesFrameNode Node(string name, double x, double z, FrameNodeConstraint constraint)
	{
		return new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), name, new FramePoint2(x, z), constraint);
	}

	private static void Add(List<FrameMember> members, string mark, FramesFrameNode start, FramesFrameNode end, FrameMemberRole role, SectionId section, bool mirror = false)
	{
		members.Add(new FrameMember(FrameMemberId.VHQM8dDNVI7(), mark, start.Id, end.Id, role, section, SectionAnchor.Center, members.Count + 1, 0.0, mirror));
	}

	internal static bool rKsnqCQ7XGlC7QX9IcwO()
	{
		return JTENT0Q7r6iBJQWoX2TF == null;
	}
}
