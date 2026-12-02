using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class ColumnElement : StructuralElement
{
	[CompilerGenerated]
	private readonly DraftPoint dCola35fCrX;

	[CompilerGenerated]
	private readonly double j9YlaZgDUkm;

	[CompilerGenerated]
	private readonly ElementAlignment lN8laP1nbl6;

	[CompilerGenerated]
	private readonly DraftLevelId? Q7YlaR3WeKI;

	[CompilerGenerated]
	private readonly double K98laJwWP5Z;

	public DraftPoint Location
	{
		[CompilerGenerated]
		get
		{
			return dCola35fCrX;
		}
	}

	public double RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return j9YlaZgDUkm;
		}
	}

	public ElementAlignment Alignment
	{
		[CompilerGenerated]
		get
		{
			return lN8laP1nbl6;
		}
	}

	public DraftLevelId? TopLevelId
	{
		[CompilerGenerated]
		get
		{
			return Q7YlaR3WeKI;
		}
	}

	public double TopOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return K98laJwWP5Z;
		}
	}

	public ColumnElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftSectionId draftSectionId_0, DraftPoint draftPoint_1, double double_3 = 0.0, ElementAlignment elementAlignment_1 = ElementAlignment.Center, double double_4 = 0.0, DraftLevelId? nullable_1 = null, double double_5 = 0.0)
		: base(draftEntityId_1, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Column, draftSectionId_0, double_4)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_3))
		{
			throw new ArgumentOutOfRangeException("rotationDegrees");
		}
		dCola35fCrX = draftPoint_1;
		j9YlaZgDUkm = double_3;
		lN8laP1nbl6 = elementAlignment_1;
		Q7YlaR3WeKI = nullable_1;
		K98laJwWP5Z = double_5;
	}
}
