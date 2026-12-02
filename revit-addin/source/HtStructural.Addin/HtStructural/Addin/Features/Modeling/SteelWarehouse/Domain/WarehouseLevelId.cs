using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal readonly struct WarehouseLevelId(Guid guid_1) : IEquatable<WarehouseLevelId>
{
	[CompilerGenerated]
	private readonly Guid OfZM5mMlpGb = DWGM5x29m9v(guid_1, "value");

	private static object qwJpO5QOkwbHI7xNAyAP;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return OfZM5mMlpGb;
		}
	}

	public static WarehouseLevelId tAxM59tvJl9()
	{
		return new WarehouseLevelId(Guid.NewGuid());
	}

	public bool Equals(WarehouseLevelId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is WarehouseLevelId other)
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

	private static Guid DWGM5x29m9v(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool OaiocBQOAUUYm9D8MEBN()
	{
		return qwJpO5QOkwbHI7xNAyAP == null;
	}
}
