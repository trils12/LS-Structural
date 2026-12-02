using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal readonly struct WarehouseProjectId(Guid guid_1) : IEquatable<WarehouseProjectId>
{
	[CompilerGenerated]
	private readonly Guid pnOM8WriVLn = SWIM8SXsCh2(guid_1, "value");

	private static object WABuxoQOXt3WVMjKYAVR;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return pnOM8WriVLn;
		}
	}

	public static WarehouseProjectId ycKM8ykYaSe()
	{
		return new WarehouseProjectId(Guid.NewGuid());
	}

	public bool Equals(WarehouseProjectId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is WarehouseProjectId other))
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

	private static Guid SWIM8SXsCh2(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool rsIaY4QO0wnPbM0EQt08()
	{
		return WABuxoQOXt3WVMjKYAVR == null;
	}
}
