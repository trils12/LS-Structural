using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal readonly struct FrameTypeId(Guid guid_1) : IEquatable<FrameTypeId>
{
	[CompilerGenerated]
	private readonly Guid nRvM872CiIW = sUmM81EukgP(guid_1, "value");

	internal static object iLyLvZQOfMaynAUrT0e1;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return nRvM872CiIW;
		}
	}

	public static FrameTypeId nK5M8u8YZKr()
	{
		return new FrameTypeId(Guid.NewGuid());
	}

	public bool Equals(FrameTypeId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is FrameTypeId other)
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

	private static Guid sUmM81EukgP(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool RoV7aiQOI2QneHF1ErAo()
	{
		return iLyLvZQOfMaynAUrT0e1 == null;
	}
}
