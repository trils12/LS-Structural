using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FrameTopology
{
	private readonly IReadOnlyDictionary<FrameNodeId, FramesFrameNode> h6iM1Beiwtb;

	[CompilerGenerated]
	private readonly IReadOnlyList<FramesFrameNode> pSqM1Go73r6;

	[CompilerGenerated]
	private readonly IReadOnlyList<FrameMember> oghM1hMVFTI;

	private static object ChQvKJQgsWyIXFNI5gQk;

	public IReadOnlyList<FramesFrameNode> Nodes
	{
		[CompilerGenerated]
		get
		{
			return pSqM1Go73r6;
		}
	}

	public IReadOnlyList<FrameMember> Members
	{
		[CompilerGenerated]
		get
		{
			return oghM1hMVFTI;
		}
	}

	public FrameTopology(IEnumerable<FramesFrameNode> ienumerable_0, IEnumerable<FrameMember> ienumerable_1)
	{
		if (ienumerable_0 != null)
		{
			if (ienumerable_1 != null)
			{
				List<FramesFrameNode> list = ienumerable_0.ToList();
				List<FrameMember> list2 = ienumerable_1.ToList();
				VFFM1bMXK2l(list.Select((FramesFrameNode item) => item.Id), "ID nut khung bi trung.");
				VFFM1bMXK2l(list2.Select((FrameMember item) => item.Id), "ID thanh khung bi trung.");
				Dictionary<FrameNodeId, FramesFrameNode> dictionary = list.ToDictionary((FramesFrameNode item) => item.Id);
				foreach (FrameMember item in list2)
				{
					if (!dictionary.ContainsKey(item.StartNodeId) || !dictionary.ContainsKey(item.EndNodeId))
					{
						throw new ArgumentException("Thanh khung tham chieu nut khong ton tai.", "members");
					}
				}
				pSqM1Go73r6 = new ReadOnlyCollection<FramesFrameNode>(list);
				oghM1hMVFTI = new ReadOnlyCollection<FrameMember>(list2);
				h6iM1Beiwtb = new ReadOnlyDictionary<FrameNodeId, FramesFrameNode>(dictionary);
				return;
			}
			throw new ArgumentNullException("members");
		}
		throw new ArgumentNullException("nodes");
	}

	public FramesFrameNode pP5M1RKr3SJ(FrameNodeId itq5sEM8ER1wN90E4Ly1_0)
	{
		if (!h6iM1Beiwtb.TryGetValue(itq5sEM8ER1wN90E4Ly1_0, out var value))
		{
			throw new KeyNotFoundException("Khong tim thay nut khung.");
		}
		return value;
	}

	public FrameSegment2 zE8M1JPt44N(FrameMember rtsExTMudMWBwVWFDmX9_0)
	{
		if (rtsExTMudMWBwVWFDmX9_0 == null)
		{
			throw new ArgumentNullException("member");
		}
		return new FrameSegment2(pP5M1RKr3SJ(rtsExTMudMWBwVWFDmX9_0.StartNodeId).Position, pP5M1RKr3SJ(rtsExTMudMWBwVWFDmX9_0.EndNodeId).Position);
	}

	public FramePoint3 sGHM1DoPWkI(FrameNodeId itq5sEM8ER1wN90E4Ly1_0, double double_0)
	{
		GeometryTolerance.eLxM5zHxem3(double_0, "stationMm");
		FramePoint2 position = pP5M1RKr3SJ(itq5sEM8ER1wN90E4Ly1_0).Position;
		return new FramePoint3(position.X, double_0, position.Y);
	}

	private static void VFFM1bMXK2l<T>(IEnumerable<T> ienumerable_0, string string_0)
	{
		HashSet<T> hashSet = new HashSet<T>();
		foreach (T item in ienumerable_0)
		{
			if (!hashSet.Add(item))
			{
				throw new ArgumentException(string_0);
			}
		}
	}

	internal static bool jKRenUQgH6b69Mc5dUnF()
	{
		return ChQvKJQgsWyIXFNI5gQk == null;
	}
}
