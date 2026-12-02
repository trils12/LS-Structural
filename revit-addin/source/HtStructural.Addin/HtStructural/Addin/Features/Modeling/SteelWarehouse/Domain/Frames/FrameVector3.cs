using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameVector3
{
	[CompilerGenerated]
	private readonly double dwXMuD3mrNX;

	[CompilerGenerated]
	private readonly double jtyMub9Mu3t;

	[CompilerGenerated]
	private readonly double GktMuvms8WB;

	private static object EbBkYJQq0yQK5hPIY6VP;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return dwXMuD3mrNX;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return jtyMub9Mu3t;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		get
		{
			return GktMuvms8WB;
		}
	}

	public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

	public FrameVector3(double double_3, double double_4, double double_5)
	{
		GeometryTolerance.eLxM5zHxem3(double_3, "x");
		GeometryTolerance.eLxM5zHxem3(double_4, "y");
		GeometryTolerance.eLxM5zHxem3(double_5, "z");
		dwXMuD3mrNX = double_3;
		jtyMub9Mu3t = double_4;
		GktMuvms8WB = double_5;
	}

	public FrameVector3 XodMuJ6alhN()
	{
		double length = Length;
		if (length <= 0.001)
		{
			throw new InvalidOperationException("Khong the chuan hoa vector co do dai bang khong.");
		}
		return new FrameVector3(X / length, Y / length, Z / length);
	}

	public double Dot(FrameVector3 other)
	{
		return X * other.X + Y * other.Y + Z * other.Z;
	}

	public FrameVector3 Cross(FrameVector3 other)
	{
		return new FrameVector3(Y * other.Z - Z * other.Y, Z * other.X - X * other.Z, X * other.Y - Y * other.X);
	}

	internal static bool h6WL93Qq23lT8LOMm70X()
	{
		return EbBkYJQq0yQK5hPIY6VP == null;
	}
}
