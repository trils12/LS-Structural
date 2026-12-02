using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftPoint : IEquatable<DraftPoint>
{
	[CompilerGenerated]
	private readonly double TJKlgS3dIpj;

	[CompilerGenerated]
	private readonly double KyvlgWfPt5o;

	private static object c8skvEQXKnhWUSR651ki;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return TJKlgS3dIpj;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return KyvlgWfPt5o;
		}
	}

	public DraftPoint(double double_2, double double_3)
	{
		if (GeometryTolerance.G2algX6kZqh(double_2))
		{
			if (!GeometryTolerance.G2algX6kZqh(double_3))
			{
				throw new ArgumentOutOfRangeException("y");
			}
			TJKlgS3dIpj = double_2;
			KyvlgWfPt5o = double_3;
			return;
		}
		throw new ArgumentOutOfRangeException("x");
	}

	public double ED3lgIV0hQa(DraftPoint draftPoint_0)
	{
		double num = draftPoint_0.X - X;
		double num2 = draftPoint_0.Y - Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	public bool hGHlgybdGhL(DraftPoint draftPoint_0, double double_2 = 0.1)
	{
		return ED3lgIV0hQa(draftPoint_0) <= double_2;
	}

	public static DraftVector2 operator -(DraftPoint draftPoint_0, DraftPoint draftPoint_1)
	{
		return new DraftVector2(draftPoint_0.X - draftPoint_1.X, draftPoint_0.Y - draftPoint_1.Y);
	}

	public static DraftPoint operator +(DraftPoint draftPoint_0, DraftVector2 draftVector2_0)
	{
		return new DraftPoint(draftPoint_0.X + draftVector2_0.X, draftPoint_0.Y + draftVector2_0.Y);
	}

	public static DraftPoint operator -(DraftPoint draftPoint_0, DraftVector2 draftVector2_0)
	{
		return new DraftPoint(draftPoint_0.X - draftVector2_0.X, draftPoint_0.Y - draftVector2_0.Y);
	}

	public bool Equals(DraftPoint other)
	{
		if (!X.Equals(other.X))
		{
			return false;
		}
		return Y.Equals(other.Y);
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is DraftPoint other))
		{
			return false;
		}
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return (X.GetHashCode() * 397) ^ Y.GetHashCode();
	}

	public static bool operator ==(DraftPoint draftPoint_0, DraftPoint draftPoint_1)
	{
		return draftPoint_0.Equals(draftPoint_1);
	}

	public static bool operator !=(DraftPoint draftPoint_0, DraftPoint draftPoint_1)
	{
		return !draftPoint_0.Equals(draftPoint_1);
	}

	public override string ToString()
	{
		return $"({X:0.###}, {Y:0.###})";
	}

	internal static bool Jf7FOuQXERB8MYiE12Pq()
	{
		return c8skvEQXKnhWUSR651ki == null;
	}
}
