using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class WallElement : StructuralElement
{
	[CompilerGenerated]
	private readonly DraftSegment Xwclahs9aCd;

	[CompilerGenerated]
	private readonly double FIAlawZQ21e;

	[CompilerGenerated]
	private readonly ElementAlignment gbWlaQcdDaF;

	private static object i8qt7cQ0xILoGfUUkcm5;

	public DraftSegment CenterLine
	{
		[CompilerGenerated]
		get
		{
			return Xwclahs9aCd;
		}
	}

	public double UnconnectedHeightMm
	{
		[CompilerGenerated]
		get
		{
			return FIAlawZQ21e;
		}
	}

	public ElementAlignment Alignment
	{
		[CompilerGenerated]
		get
		{
			return gbWlaQcdDaF;
		}
	}

	public WallElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftSectionId draftSectionId_0, DraftSegment draftSegment_1, double double_2, ElementAlignment elementAlignment_0 = ElementAlignment.Center, double double_3 = 0.0)
		: base(draftEntityId_1, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Wall, draftSectionId_0, double_3)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_2))
		{
			throw new ArgumentOutOfRangeException("unconnectedHeightMm");
		}
		Xwclahs9aCd = draftSegment_1;
		FIAlawZQ21e = double_2;
		gbWlaQcdDaF = elementAlignment_0;
	}

	internal static bool cELoJGQ0mWpdfi2gJkfC()
	{
		return i8qt7cQ0xILoGfUUkcm5 == null;
	}
}
