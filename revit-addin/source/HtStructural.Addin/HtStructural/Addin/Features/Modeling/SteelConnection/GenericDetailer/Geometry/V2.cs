using System;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

public struct V2(double x, double y)
{
	public double X = x;

	public double Y = y;

	public static readonly V2 Zero;

	private static object cWiPqWrxN6xlEnvl8bnm;

	public double Length => Math.Sqrt(X * X + Y * Y);

	public static V2 operator +(V2 a, V2 b)
	{
		return new V2(a.X + b.X, a.Y + b.Y);
	}

	public static V2 operator -(V2 a, V2 b)
	{
		return new V2(a.X - b.X, a.Y - b.Y);
	}

	public static V2 operator -(V2 a)
	{
		return new V2(0.0 - a.X, 0.0 - a.Y);
	}

	public static V2 operator *(V2 a, double s)
	{
		return new V2(a.X * s, a.Y * s);
	}

	public static V2 operator *(double s, V2 a)
	{
		return new V2(a.X * s, a.Y * s);
	}

	public V2 Normalize()
	{
		double length = Length;
		if (!(length >= 1E-12))
		{
			return Zero;
		}
		return new V2(X / length, Y / length);
	}

	public static double Dot(V2 a, V2 b)
	{
		return a.X * b.X + a.Y * b.Y;
	}

	public static double Cross(V2 a, V2 b)
	{
		return a.X * b.Y - a.Y * b.X;
	}

	public override string ToString()
	{
		return FormattableString.Invariant($"({X:0.###}, {Y:0.###})");
	}

	static V2()
	{
		Zero = new V2(0.0, 0.0);
	}

	internal static bool MwG4VRrxcRXmf0C1ejfh()
	{
		return cWiPqWrxN6xlEnvl8bnm == null;
	}
}
