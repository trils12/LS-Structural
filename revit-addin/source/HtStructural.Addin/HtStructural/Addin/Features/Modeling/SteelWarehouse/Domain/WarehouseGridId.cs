using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal readonly struct WarehouseGridId(Guid guid_1) : IEquatable<WarehouseGridId>
{
	[CompilerGenerated]
	private readonly Guid p2lM53A1X9A = y7vM5TTYVHQ(guid_1, "value");

	private static object KIqkwlQOY5ytsaIBIlgs;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return p2lM53A1X9A;
		}
	}

	public static WarehouseGridId Sr7M5cl8doH()
	{
		return new WarehouseGridId(Guid.NewGuid());
	}

	public bool Equals(WarehouseGridId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is WarehouseGridId other)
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

	private static Guid y7vM5TTYVHQ(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool Kt8f3oQOd5ahDIqoTSKt()
	{
		return KIqkwlQOY5ytsaIBIlgs == null;
	}
}
