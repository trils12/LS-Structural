using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FramePoint3 : IEquatable<FramePoint3>
{
	[CompilerGenerated]
	private readonly double gNDMuTnQGWO;

	[CompilerGenerated]
	private readonly double E9pMu34g2yh;

	[CompilerGenerated]
	private readonly double jgIMuZre7Yf;

	private static object xkps89Qq6awc8PKQFv6o;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return gNDMuTnQGWO;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return E9pMu34g2yh;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		get
		{
			return jgIMuZre7Yf;
		}
	}

	public FramePoint3(double double_3, double double_4, double double_5)
	{
		GeometryTolerance.eLxM5zHxem3(double_3, "x");
		GeometryTolerance.eLxM5zHxem3(double_4, "y");
		GeometryTolerance.eLxM5zHxem3(double_5, "z");
		gNDMuTnQGWO = double_3;
		E9pMu34g2yh = double_4;
		jgIMuZre7Yf = double_5;
	}

	public double NFBMucYA1gb(FramePoint3 framePoint3_0)
	{
		return (framePoint3_0 - this).Length;
	}

	public static FramePoint3 operator +(FramePoint3 framePoint3_0, FrameVector3 frameVector3_0)
	{
		return new FramePoint3(framePoint3_0.X + frameVector3_0.X, framePoint3_0.Y + frameVector3_0.Y, framePoint3_0.Z + frameVector3_0.Z);
	}

	public static FrameVector3 operator -(FramePoint3 framePoint3_0, FramePoint3 framePoint3_1)
	{
		return new FrameVector3(framePoint3_0.X - framePoint3_1.X, framePoint3_0.Y - framePoint3_1.Y, framePoint3_0.Z - framePoint3_1.Z);
	}

	public bool Equals(FramePoint3 other)
	{
		if (!X.Equals(other.X) || !Y.Equals(other.Y))
		{
			return false;
		}
		return Z.Equals(other.Z);
	}

	public override bool Equals(object? obj)
	{
		if (obj is FramePoint3 other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((X.GetHashCode() * 397) ^ Y.GetHashCode()) * 397) ^ Z.GetHashCode();
	}

	internal static bool rv3YhhQqrrm9fMcJBhLg()
	{
		return xkps89Qq6awc8PKQFv6o == null;
	}
}
