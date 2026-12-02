using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SlabOpeningElement : StructuralElement
{
	[CompilerGenerated]
	private readonly DraftEntityId Ll8lafH6Rqc;

	[CompilerGenerated]
	private readonly DraftPolygon nBdlaISrc8s;

	[CompilerGenerated]
	private readonly DraftLevelId? gtUlayPUUPh;

	[CompilerGenerated]
	private readonly double pvvlaSM1Y5T;

	public DraftEntityId HostSlabId
	{
		[CompilerGenerated]
		get
		{
			return Ll8lafH6Rqc;
		}
	}

	public DraftPolygon Boundary
	{
		[CompilerGenerated]
		get
		{
			return nBdlaISrc8s;
		}
	}

	public DraftLevelId? TopLevelId
	{
		[CompilerGenerated]
		get
		{
			return gtUlayPUUPh;
		}
	}

	public double TopOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return pvvlaSM1Y5T;
		}
	}

	public SlabOpeningElement(DraftEntityId draftEntityId_2, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftEntityId draftEntityId_3, DraftPolygon draftPolygon_1, double double_2 = 0.0, DraftLevelId? nullable_1 = null, double double_3 = 0.0)
		: base(draftEntityId_2, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Opening, null, double_2)
	{
		Ll8lafH6Rqc = draftEntityId_3;
		nBdlaISrc8s = draftPolygon_1 ?? throw new ArgumentNullException("boundary");
		gtUlayPUUPh = nullable_1;
		pvvlaSM1Y5T = double_3;
	}
}
