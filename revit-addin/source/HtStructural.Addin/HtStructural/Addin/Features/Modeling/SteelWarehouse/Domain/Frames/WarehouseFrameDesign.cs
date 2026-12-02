using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class WarehouseFrameDesign
{
	[CompilerGenerated]
	private readonly FramePresetType SIKMqwnuGhe;

	[CompilerGenerated]
	private readonly FrameTopology IgYMqQqrttS;

	[CompilerGenerated]
	private readonly FrameSnapshot aZsMq6iFKkt;

	[CompilerGenerated]
	private readonly IReadOnlyList<SectionDefinition> mmJMqrKbfcD;

	[CompilerGenerated]
	private readonly IReadOnlyList<double> t8JMqXJMJ5U;

	[CompilerGenerated]
	private readonly IReadOnlyList<SpatialMember> IyeMq0nnKSp;

	public FramePresetType Preset
	{
		[CompilerGenerated]
		get
		{
			return SIKMqwnuGhe;
		}
	}

	public FrameTopology Topology
	{
		[CompilerGenerated]
		get
		{
			return IgYMqQqrttS;
		}
	}

	public FrameSnapshot Snapshot
	{
		[CompilerGenerated]
		get
		{
			return aZsMq6iFKkt;
		}
	}

	public IReadOnlyList<SectionDefinition> Sections
	{
		[CompilerGenerated]
		get
		{
			return mmJMqrKbfcD;
		}
	}

	public IReadOnlyList<double> FrameStationsMm
	{
		[CompilerGenerated]
		get
		{
			return t8JMqXJMJ5U;
		}
	}

	public IReadOnlyList<SpatialMember> SpatialMembers
	{
		[CompilerGenerated]
		get
		{
			return IyeMq0nnKSp;
		}
	}

	public WarehouseFrameDesign(FramePresetType framePresetType_1, FrameTopology frameTopology_1, FrameSnapshot frameSnapshot_1, IEnumerable<SectionDefinition> ienumerable_0, IEnumerable<double> ienumerable_1, IEnumerable<SpatialMember>? spatialMembers = null)
	{
		SIKMqwnuGhe = framePresetType_1;
		IgYMqQqrttS = frameTopology_1 ?? throw new ArgumentNullException("topology");
		aZsMq6iFKkt = frameSnapshot_1 ?? throw new ArgumentNullException("snapshot");
		mmJMqrKbfcD = new ReadOnlyCollection<SectionDefinition>((ienumerable_0 ?? throw new ArgumentNullException("sections")).ToList());
		t8JMqXJMJ5U = new ReadOnlyCollection<double>((ienumerable_1 ?? throw new ArgumentNullException("frameStationsMm")).ToList());
		IyeMq0nnKSp = new ReadOnlyCollection<SpatialMember>((spatialMembers ?? Array.Empty<SpatialMember>()).ToList());
	}
}
