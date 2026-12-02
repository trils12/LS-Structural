using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameMemberId(Guid guid_1) : IEquatable<FrameMemberId>
{
	[CompilerGenerated]
	private readonly Guid eL8M8tuYKQL = FEXM8plS37K(guid_1, "value");

	internal static object A7xVUCQO7jOvxpN3tlR7;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return eL8M8tuYKQL;
		}
	}

	public static FrameMemberId VHQM8dDNVI7()
	{
		return new FrameMemberId(Guid.NewGuid());
	}

	public bool Equals(FrameMemberId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is FrameMemberId other)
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

	private static Guid FEXM8plS37K(Guid guid_1, string string_0)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("ID khong duoc rong.", string_0);
		}
		return guid_1;
	}

	internal static bool l3QaLYQOOumeRCHrHt9C()
	{
		return A7xVUCQO7jOvxpN3tlR7 == null;
	}
}
