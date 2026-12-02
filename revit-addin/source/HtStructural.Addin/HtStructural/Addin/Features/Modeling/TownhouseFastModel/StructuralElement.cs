using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public abstract class StructuralElement
{
	[CompilerGenerated]
	private readonly DraftEntityId YdRla95DwXY;

	[CompilerGenerated]
	private readonly DraftLevelId USSlaxq6xX0;

	[CompilerGenerated]
	private readonly StructuralElementCategory pqflamwHrW3;

	[CompilerGenerated]
	private readonly DraftSectionId? lgSlajbfmPc;

	[CompilerGenerated]
	private readonly double k1blaNnhFbU;

	public DraftEntityId Id
	{
		[CompilerGenerated]
		get
		{
			return YdRla95DwXY;
		}
	}

	public DraftLevelId LevelId
	{
		[CompilerGenerated]
		get
		{
			return USSlaxq6xX0;
		}
	}

	public StructuralElementCategory Category
	{
		[CompilerGenerated]
		get
		{
			return pqflamwHrW3;
		}
	}

	public DraftSectionId? SectionProfileId
	{
		[CompilerGenerated]
		get
		{
			return lgSlajbfmPc;
		}
	}

	public double BaseOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return k1blaNnhFbU;
		}
	}

	protected StructuralElement(DraftEntityId draftEntityId_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1, StructuralElementCategory structuralElementCategory_1, DraftSectionId? nullable_0, double double_1)
	{
		if (!draftEntityId_1.IsEmpty)
		{
			if (!cg7MEClqRoP1PRRXRqF0_1.IsEmpty)
			{
				if (structuralElementCategory_1 == StructuralElementCategory.Opening || (nullable_0.HasValue && !nullable_0.Value.IsEmpty))
				{
					if (!GeometryTolerance.G2algX6kZqh(double_1))
					{
						throw new ArgumentOutOfRangeException("baseOffsetMm");
					}
					YdRla95DwXY = draftEntityId_1;
					USSlaxq6xX0 = cg7MEClqRoP1PRRXRqF0_1;
					pqflamwHrW3 = structuralElementCategory_1;
					lgSlajbfmPc = nullable_0;
					k1blaNnhFbU = double_1;
					return;
				}
				throw new ArgumentException("Section ID khong duoc rong.", "sectionProfileId");
			}
			throw new ArgumentException("Level ID khong duoc rong.", "levelId");
		}
		throw new ArgumentException("Element ID khong duoc rong.", "id");
	}
}
