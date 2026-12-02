using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal readonly struct FrameInstanceId(Guid guid_1) : IEquatable<FrameInstanceId>
{
	[CompilerGenerated]
	private readonly Guid pnfM8KWtfFl = T8LM8a7d6Xw(guid_1, "value");

	private static object ADtoieQOSgo2lndIqeT0;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return pnfM8KWtfFl;
		}
	}

	public static FrameInstanceId tIIM8gqDwZQ()
	{
		return new FrameInstanceId(Guid.NewGuid());
	}

	public bool Equals(FrameInstanceId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is FrameInstanceId other))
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

	private static Guid T8LM8a7d6Xw(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool nYfmQRQOW3sEVPpLo3Yp()
	{
		return ADtoieQOSgo2lndIqeT0 == null;
	}
}
