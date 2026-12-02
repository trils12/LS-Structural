using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public struct HtVec(double x, double y, double z = 0.0)
{
	public double X = x;

	public double Y = y;

	public double Z = z;

	internal static object Vb7ENv6FxIj0YVnw8IxU;

	public double Length => Math.Sqrt(Dot(this));

	public bool IsFinite
	{
		get
		{
			if (!double.IsNaN(Length))
			{
				return !double.IsInfinity(Length);
			}
			return false;
		}
	}

	public double this[int i] => i switch
	{
		0 => X, 
		1 => Y, 
		_ => Z, 
	};

	public double Dot(HtVec b)
	{
		return X * b.X + Y * b.Y + Z * b.Z;
	}

	public HtVec Cross(HtVec b)
	{
		return new HtVec(Y * b.Z - Z * b.Y, Z * b.X - X * b.Z, X * b.Y - Y * b.X);
	}

	public HtVec Unit()
	{
		double length = Length;
		if (!IsFinite || !(length >= 1E-12))
		{
			throw new InvalidOperationException("Vector trục không hợp lệ.");
		}
		return this / length;
	}

	public static HtVec operator +(HtVec a, HtVec b)
	{
		return new HtVec(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static HtVec operator -(HtVec a, HtVec b)
	{
		return new HtVec(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static HtVec operator *(HtVec a, double b)
	{
		return new HtVec(a.X * b, a.Y * b, a.Z * b);
	}

	public static HtVec operator /(HtVec a, double b)
	{
		return a * (1.0 / b);
	}

	internal static bool EB6Qpq6Fmjy3lvxdI9sW()
	{
		return Vb7ENv6FxIj0YVnw8IxU == null;
	}
}
