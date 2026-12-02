using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftEntityId : IEquatable<DraftEntityId>
{
	public static readonly DraftEntityId JrTlqZKFeFQ;

	[CompilerGenerated]
	private readonly Guid HvOlqPSDqNy;

	internal static object qM9cj0QrzQwvnQHsL5wV;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return HvOlqPSDqNy;
		}
	}

	public bool IsEmpty => Value == Guid.Empty;

	public DraftEntityId(Guid guid_1)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("Entity ID khong duoc rong.", "value");
		}
		HvOlqPSDqNy = guid_1;
	}

	public static DraftEntityId tUjlq3yy5Z6()
	{
		return new DraftEntityId(Guid.NewGuid());
	}

	public bool Equals(DraftEntityId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is DraftEntityId other)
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

	public static bool operator ==(DraftEntityId draftEntityId_1, DraftEntityId draftEntityId_2)
	{
		return draftEntityId_1.Equals(draftEntityId_2);
	}

	public static bool operator !=(DraftEntityId draftEntityId_1, DraftEntityId draftEntityId_2)
	{
		return !draftEntityId_1.Equals(draftEntityId_2);
	}

	internal static bool P7YgjtQXVAYaVsKAV329()
	{
		return qM9cj0QrzQwvnQHsL5wV == null;
	}
}
