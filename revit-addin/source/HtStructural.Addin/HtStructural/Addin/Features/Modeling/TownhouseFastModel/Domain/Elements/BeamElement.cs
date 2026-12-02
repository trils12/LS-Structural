using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;

public sealed class BeamElement : StructuralElement
{
	[CompilerGenerated]
	private readonly DraftSegment moOlaDl6Jnr;

	[CompilerGenerated]
	private readonly DraftArc? lwhlabsEiOP;

	[CompilerGenerated]
	private readonly ElementAlignment BFGlavleTyo;

	internal static object LKtk11Q0l5SCqfC5Xi3x;

	public DraftSegment CenterLine
	{
		[CompilerGenerated]
		get
		{
			return moOlaDl6Jnr;
		}
	}

	public DraftArc? Arc
	{
		[CompilerGenerated]
		get
		{
			return lwhlabsEiOP;
		}
	}

	public bool IsArc => Arc.HasValue;

	public ElementAlignment Alignment
	{
		[CompilerGenerated]
		get
		{
			return BFGlavleTyo;
		}
	}

	public BeamElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftSectionId draftSectionId_0, DraftSegment draftSegment_1, ElementAlignment elementAlignment_1 = ElementAlignment.Center, double double_1 = 0.0)
		: base(draftEntityId_1, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Beam, draftSectionId_0, double_1)
	{
		moOlaDl6Jnr = draftSegment_1;
		BFGlavleTyo = elementAlignment_1;
		lwhlabsEiOP = null;
	}

	public BeamElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftSectionId draftSectionId_0, DraftArc draftArc_0, ElementAlignment elementAlignment_1 = ElementAlignment.Center, double double_1 = 0.0)
		: base(draftEntityId_1, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Beam, draftSectionId_0, double_1)
	{
		lwhlabsEiOP = draftArc_0;
		moOlaDl6Jnr = new DraftSegment(draftArc_0.Start, draftArc_0.End);
		BFGlavleTyo = elementAlignment_1;
	}

	internal static bool AZs3ZXQ0MOgit65GMp2k()
	{
		return LKtk11Q0l5SCqfC5Xi3x == null;
	}
}
