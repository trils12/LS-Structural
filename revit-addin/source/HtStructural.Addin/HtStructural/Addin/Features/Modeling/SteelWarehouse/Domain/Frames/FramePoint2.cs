using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FramePoint2 : IEquatable<FramePoint2>
{
	[CompilerGenerated]
	private readonly double oLrMuHEYYQZ;

	[CompilerGenerated]
	private readonly double u0wMuU6KuXH;

	private static object BaIY9yQqJeou1Z8qBham;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return oLrMuHEYYQZ;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return u0wMuU6KuXH;
		}
	}

	public FramePoint2(double double_2, double double_3)
	{
		GeometryTolerance.eLxM5zHxem3(double_2, "x");
		GeometryTolerance.eLxM5zHxem3(double_3, "y");
		oLrMuHEYYQZ = double_2;
		u0wMuU6KuXH = double_3;
	}

	public double RPVMusGe8xZ(FramePoint2 framePoint2_0)
	{
		return (framePoint2_0 - this).Length;
	}

	public static FramePoint2 operator +(FramePoint2 framePoint2_0, FrameVector2 frameVector2_0)
	{
		return new FramePoint2(framePoint2_0.X + frameVector2_0.X, framePoint2_0.Y + frameVector2_0.Y);
	}

	public static FrameVector2 operator -(FramePoint2 framePoint2_0, FramePoint2 framePoint2_1)
	{
		return new FrameVector2(framePoint2_0.X - framePoint2_1.X, framePoint2_0.Y - framePoint2_1.Y);
	}

	public bool Equals(FramePoint2 other)
	{
		if (!X.Equals(other.X))
		{
			return false;
		}
		return Y.Equals(other.Y);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is FramePoint2 other))
		{
			return false;
		}
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return (X.GetHashCode() * 397) ^ Y.GetHashCode();
	}

	internal static bool nODNriQqDRGMZaU7Cv2O()
	{
		return BaIY9yQqJeou1Z8qBham == null;
	}
}
