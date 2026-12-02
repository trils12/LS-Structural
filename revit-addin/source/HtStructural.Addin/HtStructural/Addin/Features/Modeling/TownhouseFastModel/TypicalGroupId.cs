using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct TypicalGroupId : IEquatable<TypicalGroupId>
{
	[CompilerGenerated]
	private readonly Guid z1klq0ZRTuS;

	private static object fsbxJIQXeQoZxNPbVJ10;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return z1klq0ZRTuS;
		}
	}

	public bool IsEmpty => Value == Guid.Empty;

	public TypicalGroupId(Guid guid_1)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("Typical group ID khong duoc rong.", "value");
		}
		z1klq0ZRTuS = guid_1;
	}

	public static TypicalGroupId rojlqXeNGLt()
	{
		return new TypicalGroupId(Guid.NewGuid());
	}

	public bool Equals(TypicalGroupId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TypicalGroupId other)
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

	public static bool operator ==(TypicalGroupId typicalGroupId_0, TypicalGroupId typicalGroupId_1)
	{
		return typicalGroupId_0.Equals(typicalGroupId_1);
	}

	public static bool operator !=(TypicalGroupId typicalGroupId_0, TypicalGroupId typicalGroupId_1)
	{
		return !typicalGroupId_0.Equals(typicalGroupId_1);
	}

	internal static bool YtTLFLQXlBoTK6fsBWII()
	{
		return fsbxJIQXeQoZxNPbVJ10 == null;
	}
}
