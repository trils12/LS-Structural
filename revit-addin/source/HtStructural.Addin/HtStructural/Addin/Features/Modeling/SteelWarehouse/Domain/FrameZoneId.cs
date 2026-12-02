using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal readonly struct FrameZoneId(Guid guid_1) : IEquatable<FrameZoneId>
{
	[CompilerGenerated]
	private readonly Guid aDhM5eWa8Yi = R4RM5iOGZGP(guid_1, "value");

	private static object NaM5NCQOEmYwqfGKDadm;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return aDhM5eWa8Yi;
		}
	}

	public static FrameZoneId zYSM5Co73LJ()
	{
		return new FrameZoneId(Guid.NewGuid());
	}

	public bool Equals(FrameZoneId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is FrameZoneId other)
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

	private static Guid R4RM5iOGZGP(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool VJlfQrQO4mQjfd23i6rg()
	{
		return NaM5NCQOEmYwqfGKDadm == null;
	}
}
