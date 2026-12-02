using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftSectionId : IEquatable<DraftSectionId>
{
	public static readonly DraftSectionId GHxlqw7aN2Z;

	[CompilerGenerated]
	private readonly Guid zsQlqQLiXPt;

	internal static object MkylrmQXLaIvm0pm8TTK;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return zsQlqQLiXPt;
		}
	}

	public bool IsEmpty => Value == Guid.Empty;

	public DraftSectionId(Guid guid_1)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("Section ID khong duoc rong.", "value");
		}
		zsQlqQLiXPt = guid_1;
	}

	public static DraftSectionId vGflqhjadgl()
	{
		return new DraftSectionId(Guid.NewGuid());
	}

	public bool Equals(DraftSectionId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is DraftSectionId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public override string ToString()
	{
		return Value.ToString("N");
	}

	public static bool operator ==(DraftSectionId draftSectionId_1, DraftSectionId draftSectionId_2)
	{
		return draftSectionId_1.Equals(draftSectionId_2);
	}

	public static bool operator !=(DraftSectionId draftSectionId_1, DraftSectionId draftSectionId_2)
	{
		return !draftSectionId_1.Equals(draftSectionId_2);
	}

	internal static bool qVn2rFQXCppu8bpEN1qb()
	{
		return MkylrmQXLaIvm0pm8TTK == null;
	}
}
