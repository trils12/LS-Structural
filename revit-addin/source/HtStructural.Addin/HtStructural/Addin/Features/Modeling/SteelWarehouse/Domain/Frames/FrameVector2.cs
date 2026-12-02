using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameVector2
{
	[CompilerGenerated]
	private readonly double Q6KMueXsfNc;

	[CompilerGenerated]
	private readonly double PojMulRoa7N;

	internal static object F4ML77QqvvPhuIjPJOVH;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return Q6KMueXsfNc;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return PojMulRoa7N;
		}
	}

	public double Length => Math.Sqrt(X * X + Y * Y);

	public FrameVector2(double double_2, double double_3)
	{
		GeometryTolerance.eLxM5zHxem3(double_2, "x");
		GeometryTolerance.eLxM5zHxem3(double_3, "y");
		Q6KMueXsfNc = double_2;
		PojMulRoa7N = double_3;
	}

	public FrameVector2 C2cMui0ZLDw()
	{
		double length = Length;
		if (length <= 0.001)
		{
			throw new InvalidOperationException("Khong the chuan hoa vector co do dai bang khong.");
		}
		return new FrameVector2(X / length, Y / length);
	}

	public double Dot(FrameVector2 other)
	{
		return X * other.X + Y * other.Y;
	}

	internal static bool QYImeQQqBlMCI2AmOvPI()
	{
		return F4ML77QqvvPhuIjPJOVH == null;
	}
}
