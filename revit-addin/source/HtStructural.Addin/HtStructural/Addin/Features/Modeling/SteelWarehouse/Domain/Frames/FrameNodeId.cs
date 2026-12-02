using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameNodeId(Guid guid_1) : IEquatable<FrameNodeId>
{
	[CompilerGenerated]
	private readonly Guid kIiM8AR9KNJ = NaQM8k5K7aE(guid_1, "value");

	internal static object d48UwxQO536q8Z1URToF;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return kIiM8AR9KNJ;
		}
	}

	public static FrameNodeId nF3M8oAeWA6()
	{
		return new FrameNodeId(Guid.NewGuid());
	}

	public bool Equals(FrameNodeId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is FrameNodeId other))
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

	private static Guid NaQM8k5K7aE(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool xj50F0QOucYustFp9A7w()
	{
		return d48UwxQO536q8Z1URToF == null;
	}
}
