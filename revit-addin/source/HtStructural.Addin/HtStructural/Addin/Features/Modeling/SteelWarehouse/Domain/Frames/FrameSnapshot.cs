using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FrameSnapshot
{
	[CompilerGenerated]
	private readonly IReadOnlyList<FrameSnapshotMember> kDRMugP47wb;

	[CompilerGenerated]
	private readonly FrameBounds2 m5hMua5UGf9;

	[CompilerGenerated]
	private readonly string YRTMuKUep6n;

	internal static object wOs3ewQq46HvIBoidVFr;

	public IReadOnlyList<FrameSnapshotMember> Members
	{
		[CompilerGenerated]
		get
		{
			return kDRMugP47wb;
		}
	}

	public FrameBounds2 Bounds
	{
		[CompilerGenerated]
		get
		{
			return m5hMua5UGf9;
		}
	}

	public string GeometryKey
	{
		[CompilerGenerated]
		get
		{
			return YRTMuKUep6n;
		}
	}

	private FrameSnapshot(IReadOnlyList<FrameSnapshotMember> ireadOnlyList_1, FrameBounds2 frameBounds2_1, string string_1)
	{
		kDRMugP47wb = ireadOnlyList_1;
		m5hMua5UGf9 = frameBounds2_1;
		YRTMuKUep6n = string_1;
	}

	public static FrameSnapshot Create(FrameTopology topology)
	{
		return Create(topology, Array.Empty<SectionDefinition>());
	}

	public static FrameSnapshot Create(FrameTopology topology, IEnumerable<SectionDefinition> sections)
	{
		if (topology != null)
		{
			if (sections != null)
			{
				if (topology.Nodes.Count != 0)
				{
					Dictionary<SectionId, SectionDefinition> UYXDnRNq9nx = sections.ToDictionary((SectionDefinition item) => item.Id);
					List<FrameSnapshotMember> list = topology.Members.Select((FrameMember item) => new FrameSnapshotMember(item, topology.pP5M1RKr3SJ(item.StartNodeId).Position, topology.pP5M1RKr3SJ(item.EndNodeId).Position, UYXDnRNq9nx.TryGetValue(item.SectionId, out var value) ? value : null)).ToList();
					FrameBounds2 ofFo2cMuEOONbjZIkTvZ_ = FrameBounds2.PAjMuoXpMF2(topology.Nodes.Select((FramesFrameNode item) => item.Position));
					return new FrameSnapshot(new ReadOnlyCollection<FrameSnapshotMember>(list), ofFo2cMuEOONbjZIkTvZ_, cIgMuqG793v(list));
				}
				throw new ArgumentException("Topology khong co nut.", "topology");
			}
			throw new ArgumentNullException("sections");
		}
		throw new ArgumentNullException("topology");
	}

	private static string cIgMuqG793v(IEnumerable<FrameSnapshotMember> ienumerable_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (FrameSnapshotMember item in ienumerable_0.OrderBy((FrameSnapshotMember item) => item.Mark, StringComparer.Ordinal))
		{
			stringBuilder.Append(item.Mark).Append('|').Append((int)item.Role)
				.Append('|')
				.Append(Format(item.Start.X))
				.Append(',')
				.Append(Format(item.Start.Y))
				.Append('|')
				.Append(Format(item.End.X))
				.Append(',')
				.Append(Format(item.End.Y))
				.Append('|')
				.Append(item.SectionId.ToString())
				.Append('|')
				.Append(Format(item.StartDepthMm))
				.Append(',')
				.Append(Format(item.EndDepthMm))
				.Append('|')
				.Append(Format(item.StartFlangeWidthMm))
				.Append(',')
				.Append(Format(item.EndFlangeWidthMm))
				.Append(';');
		}
		return stringBuilder.ToString();
	}

	private static string Format(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	internal static bool c1OyHsQqoxtxprKZcwvx()
	{
		return wOs3ewQq46HvIBoidVFr == null;
	}
}
