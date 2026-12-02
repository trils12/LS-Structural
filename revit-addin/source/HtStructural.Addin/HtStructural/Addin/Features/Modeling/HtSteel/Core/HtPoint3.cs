using System;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtPoint3
{
	private static object VMtQJKQ8aDFwj61OFLI0;

	public double X { get; set; }

	public double Y { get; set; }

	public double Z { get; set; }

	public HtPoint3()
	{
	}

	public HtPoint3(double x, double y, double z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public double DistanceTo(HtPoint3 other)
	{
		double num = other.X - X;
		double num2 = other.Y - Y;
		double num3 = other.Z - Z;
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public override string ToString()
	{
		return HtSteelFormatHelper.Number(X) + "," + HtSteelFormatHelper.Number(Y) + "," + HtSteelFormatHelper.Number(Z);
	}

	internal static bool TIYaBcQ8K69PB2cWpMsG()
	{
		return VMtQJKQ8aDFwj61OFLI0 == null;
	}
}
