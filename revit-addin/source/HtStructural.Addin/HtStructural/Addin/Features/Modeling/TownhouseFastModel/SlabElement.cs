using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class SlabElement : StructuralElement
{
	[CompilerGenerated]
	private readonly DraftPolygon vxqlaXfdY4Z;

	internal static object RReE7ZQ0Ny1mymaCUkey;

	public DraftPolygon Boundary
	{
		[CompilerGenerated]
		get
		{
			return vxqlaXfdY4Z;
		}
	}

	public SlabElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftSectionId draftSectionId_0, DraftPolygon draftPolygon_1, double double_1 = 0.0)
		: base(draftEntityId_1, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Slab, draftSectionId_0, double_1)
	{
		vxqlaXfdY4Z = draftPolygon_1 ?? throw new ArgumentNullException("boundary");
	}

	internal static bool PgDnCsQ0c379fG1RWsOm()
	{
		return RReE7ZQ0Ny1mymaCUkey == null;
	}
}
