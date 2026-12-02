using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftVector2 : IEquatable<DraftVector2>
{
	[CompilerGenerated]
	private readonly double pgXlg7KJo1t;

	[CompilerGenerated]
	private readonly double SLvlgOnWPZ3;

	internal static object wM9mq6QXohnAvyKA7nxA;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return pgXlg7KJo1t;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return SLvlgOnWPZ3;
		}
	}

	public double Length => Math.Sqrt(X * X + Y * Y);

	public DraftVector2(double double_2, double double_3)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_2))
		{
			throw new ArgumentOutOfRangeException("x");
		}
		if (!GeometryTolerance.G2algX6kZqh(double_3))
		{
			throw new ArgumentOutOfRangeException("y");
		}
		pgXlg7KJo1t = double_2;
		SLvlgOnWPZ3 = double_3;
	}

	public DraftVector2 Mt9lgurumdG()
	{
		double length = Length;
		if (length <= 0.1)
		{
			throw new InvalidOperationException("Khong the chuan hoa vector co do dai bang khong.");
		}
		return new DraftVector2(X / length, Y / length);
	}

	public double Dot(DraftVector2 other)
	{
		return X * other.X + Y * other.Y;
	}

	public double Cross(DraftVector2 other)
	{
		return X * other.Y - Y * other.X;
	}

	public DraftVector2 SV0lg1UGYiP()
	{
		return new DraftVector2(0.0 - Y, X);
	}

	public static DraftVector2 operator -(DraftVector2 draftVector2_0)
	{
		return new DraftVector2(0.0 - draftVector2_0.X, 0.0 - draftVector2_0.Y);
	}

	public static DraftVector2 operator +(DraftVector2 draftVector2_0, DraftVector2 draftVector2_1)
	{
		return new DraftVector2(draftVector2_0.X + draftVector2_1.X, draftVector2_0.Y + draftVector2_1.Y);
	}

	public static DraftVector2 operator -(DraftVector2 draftVector2_0, DraftVector2 draftVector2_1)
	{
		return new DraftVector2(draftVector2_0.X - draftVector2_1.X, draftVector2_0.Y - draftVector2_1.Y);
	}

	public static DraftVector2 operator *(DraftVector2 draftVector2_0, double double_2)
	{
		return new DraftVector2(draftVector2_0.X * double_2, draftVector2_0.Y * double_2);
	}

	public static DraftVector2 operator /(DraftVector2 draftVector2_0, double double_2)
	{
		if (Math.Abs(double_2) <= double.Epsilon)
		{
			throw new DivideByZeroException();
		}
		return new DraftVector2(draftVector2_0.X / double_2, draftVector2_0.Y / double_2);
	}

	public bool Equals(DraftVector2 other)
	{
		if (X.Equals(other.X))
		{
			return Y.Equals(other.Y);
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is DraftVector2 other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (X.GetHashCode() * 397) ^ Y.GetHashCode();
	}

	public static bool operator ==(DraftVector2 draftVector2_0, DraftVector2 draftVector2_1)
	{
		return draftVector2_0.Equals(draftVector2_1);
	}

	public static bool operator !=(DraftVector2 draftVector2_0, DraftVector2 draftVector2_1)
	{
		return !draftVector2_0.Equals(draftVector2_1);
	}

	internal static bool pdHJ2EQXkprKvRQP6bW4()
	{
		return wM9mq6QXohnAvyKA7nxA == null;
	}
}
