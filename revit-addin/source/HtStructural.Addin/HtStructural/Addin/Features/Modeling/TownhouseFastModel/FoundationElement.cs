using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class FoundationElement : StructuralElement
{
	[CompilerGenerated]
	private readonly DraftPoint WpYla5KCAGQ;

	[CompilerGenerated]
	private readonly double LNqlauVO7qv;

	[CompilerGenerated]
	private readonly ElementAlignment Bkdla1jsF6e;

	private static object iVsCHOQ0RoMGa8tS9GG7;

	public DraftPoint Location
	{
		[CompilerGenerated]
		get
		{
			return WpYla5KCAGQ;
		}
	}

	public double RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return LNqlauVO7qv;
		}
	}

	public ElementAlignment Alignment
	{
		[CompilerGenerated]
		get
		{
			return Bkdla1jsF6e;
		}
	}

	public FoundationElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftSectionId draftSectionId_0, DraftPoint draftPoint_1, double double_2 = 0.0, ElementAlignment elementAlignment_1 = ElementAlignment.Center, double double_3 = 0.0)
		: base(draftEntityId_1, cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory.Foundation, draftSectionId_0, double_3)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_2))
		{
			throw new ArgumentOutOfRangeException("rotationDegrees");
		}
		WpYla5KCAGQ = draftPoint_1;
		LNqlauVO7qv = double_2;
		Bkdla1jsF6e = elementAlignment_1;
	}

	internal static bool sD2Z85Q0JYbdRcTTGY1d()
	{
		return iVsCHOQ0RoMGa8tS9GG7 == null;
	}
}
