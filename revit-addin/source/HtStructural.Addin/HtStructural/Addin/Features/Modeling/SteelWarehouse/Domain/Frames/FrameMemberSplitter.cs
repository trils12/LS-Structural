using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class FrameMemberSplitter
{
	public static FrameTopology Split(FrameTopology topology, FrameMemberId memberId, IEnumerable<double> spliceDistancesFromStartMm)
	{
		if (topology != null)
		{
			if (spliceDistancesFromStartMm != null)
			{
				FrameMember frameMember = topology.Members.FirstOrDefault((FrameMember item) => item.Id.Equals(memberId));
				if (frameMember != null)
				{
					FrameSegment2 frameSegment22 = topology.zE8M1JPt44N(frameMember);
					List<double> list = spliceDistancesFromStartMm.OrderBy((double item) => item).ToList();
					if (list.Count != 0)
					{
						qXqM16Zj6R2(list, frameSegment22.Length);
						List<FramesFrameNode> list2 = topology.Nodes.ToList();
						List<FrameMember> list3 = topology.Members.Where((FrameMember item) => !item.Id.Equals(memberId)).ToList();
						List<FrameNodeId> list4 = new List<FrameNodeId> { frameMember.StartNodeId };
						FrameVector2 frameVector2 = frameSegment22.Direction.C2cMui0ZLDw();
						for (int num = 0; num < list.Count; num++)
						{
							FramePoint2 xk8qXnMuVMnkgo9n4ahZ_ = frameSegment22.Start + new FrameVector2(frameVector2.X * list[num], frameVector2.Y * list[num]);
							FramesFrameNode framesFrameNode = new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), frameMember.Mark + "-SP" + (num + 1), xk8qXnMuVMnkgo9n4ahZ_, FrameNodeConstraint.InternalJoint);
							list2.Add(framesFrameNode);
							list4.Add(framesFrameNode.Id);
						}
						list4.Add(frameMember.EndNodeId);
						int num2 = list4.Count - 1;
						for (int num3 = 0; num3 < num2; num3++)
						{
							list3.Add(new FrameMember(FrameMemberId.VHQM8dDNVI7(), frameMember.Mark + ".S" + (num3 + 1).ToString("00"), list4[num3], list4[num3 + 1], frameMember.Role, frameMember.SectionId, frameMember.SectionAnchor, frameMember.FabricationSequence + num3, frameMember.RotationDegrees, frameMember.MirrorSection, frameMember.ContinuityGroup, null, frameMember.Id, num3, num2));
						}
						return new FrameTopology(list2, list3);
					}
					return topology;
				}
				throw new ArgumentException("Khong tim thay thanh can chia.", "memberId");
			}
			throw new ArgumentNullException("spliceDistancesFromStartMm");
		}
		throw new ArgumentNullException("topology");
	}

	private static void qXqM16Zj6R2(IReadOnlyList<double> ireadOnlyList_0, double double_0)
	{
		double num = 0.0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			double num2 = ireadOnlyList_0[i];
			GeometryTolerance.eLxM5zHxem3(num2, "distances");
			if (!(num2 > 0.001) || !(num2 < double_0 - 0.001))
			{
				throw new ArgumentOutOfRangeException("distances", "Vi tri noi phai nam ben trong thanh.");
			}
			if (i <= 0 || !(num2 <= num + 0.001))
			{
				num = num2;
				continue;
			}
			throw new ArgumentException("Hai vi tri noi khong duoc trung nhau.", "distances");
		}
	}
}
