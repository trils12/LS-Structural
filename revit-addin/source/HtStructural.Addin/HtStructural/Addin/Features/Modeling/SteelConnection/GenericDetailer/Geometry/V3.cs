using System;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

public struct V3(double x, double y, double z)
{
	public double X = x;

	public double Y = y;

	public double Z = z;

	public static readonly V3 Zero;

	public static readonly V3 UnitX;

	public static readonly V3 UnitY;

	public static readonly V3 UnitZ;

	private static object quVODLrx3CsFxaL2694V;

	public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

	public static V3 operator +(V3 a, V3 b)
	{
		return new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static V3 operator -(V3 a, V3 b)
	{
		return new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static V3 operator -(V3 a)
	{
		return new V3(0.0 - a.X, 0.0 - a.Y, 0.0 - a.Z);
	}

	public static V3 operator *(V3 a, double s)
	{
		return new V3(a.X * s, a.Y * s, a.Z * s);
	}

	public static V3 operator *(double s, V3 a)
	{
		return new V3(a.X * s, a.Y * s, a.Z * s);
	}

	public static V3 operator /(V3 a, double s)
	{
		return new V3(a.X / s, a.Y / s, a.Z / s);
	}

	public V3 Normalize()
	{
		double length = Length;
		if (!(length >= 1E-12))
		{
			return Zero;
		}
		return new V3(X / length, Y / length, Z / length);
	}

	public static double Dot(V3 a, V3 b)
	{
		return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
	}

	public static V3 Cross(V3 a, V3 b)
	{
		return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
	}

	public static double Distance(V3 a, V3 b)
	{
		return (a - b).Length;
	}

	public override string ToString()
	{
		return FormattableString.Invariant($"({X:0.###}, {Y:0.###}, {Z:0.###})");
	}

	static V3()
	{
		Zero = new V3(0.0, 0.0, 0.0);
		UnitX = new V3(1.0, 0.0, 0.0);
		UnitY = new V3(0.0, 1.0, 0.0);
		UnitZ = new V3(0.0, 0.0, 1.0);
	}

	internal static bool LptimxrxZjMWT8XNZTiR()
	{
		return quVODLrx3CsFxaL2694V == null;
	}
}
