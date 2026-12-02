using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct SectionId(Guid guid_1) : IEquatable<SectionId>
{
	[CompilerGenerated]
	private readonly Guid BNeM5HU3od6 = r3mM5smfmtV(guid_1, "value");

	private static object Gv5AiIQOg3ao0f7JBAa0;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return BNeM5HU3od6;
		}
	}

	public static SectionId F5KM5nVlGKv()
	{
		return new SectionId(Guid.NewGuid());
	}

	public bool Equals(SectionId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is SectionId other)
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

	private static Guid r3mM5smfmtV(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool zJs3bdQOawgoZZK08X1A()
	{
		return Gv5AiIQOg3ao0f7JBAa0 == null;
	}
}
