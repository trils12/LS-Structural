using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftLevelId : IEquatable<DraftLevelId>
{
	public static readonly DraftLevelId UUHlqbAUhQS;

	[CompilerGenerated]
	private readonly Guid AAylqvX6epY;

	internal static object VQ1QehQXsDvQ2dcpARQJ;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return AAylqvX6epY;
		}
	}

	public bool IsEmpty => Value == Guid.Empty;

	public DraftLevelId(Guid guid_1)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("Level ID khong duoc rong.", "value");
		}
		AAylqvX6epY = guid_1;
	}

	public static DraftLevelId tkClqDctpf7()
	{
		return new DraftLevelId(Guid.NewGuid());
	}

	public bool Equals(DraftLevelId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is DraftLevelId other))
		{
			return false;
		}
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public override string ToString()
	{
		return Value.ToString("N");
	}

	public static bool operator ==(DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_2)
	{
		return cg7MEClqRoP1PRRXRqF0_1.Equals(cg7MEClqRoP1PRRXRqF0_2);
	}

	public static bool operator !=(DraftLevelId cg7MEClqRoP1PRRXRqF0_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_2)
	{
		return !cg7MEClqRoP1PRRXRqF0_1.Equals(cg7MEClqRoP1PRRXRqF0_2);
	}

	internal static bool ByrngaQXH2dlIsPDhiKJ()
	{
		return VQ1QehQXsDvQ2dcpARQJ == null;
	}
}
