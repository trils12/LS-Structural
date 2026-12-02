using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DLengthExpr
{
	[CompilerGenerated]
	private readonly double mjULIERwSDX;

	[CompilerGenerated]
	private readonly string W7iLI4Fdnld;

	private static object k3TVIiw5EJSvpwoVxYyq;

	public double Value
	{
		[CompilerGenerated]
		get
		{
			return mjULIERwSDX;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return W7iLI4Fdnld;
		}
	}

	public RC2DLengthExpr(double double_1, string string_1)
	{
		mjULIERwSDX = double_1;
		W7iLI4Fdnld = string_1;
	}

	public static RC2DLengthExpr Length(double mm)
	{
		return new RC2DLengthExpr(mm, mm.ToString("R", CultureInfo.InvariantCulture) + " mm");
	}

	public static RC2DLengthExpr AujLIK6tu4Y(string string_1, double double_1)
	{
		return new RC2DLengthExpr(double_1, string_1);
	}

	public static RC2DLengthExpr operator +(RC2DLengthExpr rC2DLengthExpr_0, RC2DLengthExpr rC2DLengthExpr_1)
	{
		return new RC2DLengthExpr(rC2DLengthExpr_0.Value + rC2DLengthExpr_1.Value, "(" + rC2DLengthExpr_0.Formula + " + " + rC2DLengthExpr_1.Formula + ")");
	}

	public static RC2DLengthExpr operator -(RC2DLengthExpr rC2DLengthExpr_0, RC2DLengthExpr rC2DLengthExpr_1)
	{
		return new RC2DLengthExpr(rC2DLengthExpr_0.Value - rC2DLengthExpr_1.Value, "(" + rC2DLengthExpr_0.Formula + " - " + rC2DLengthExpr_1.Formula + ")");
	}

	public static RC2DLengthExpr operator *(RC2DLengthExpr rC2DLengthExpr_0, double double_1)
	{
		double_1 = Math.Round(double_1, 12);
		return new RC2DLengthExpr(rC2DLengthExpr_0.Value * double_1, "(" + rC2DLengthExpr_0.Formula + " * " + double_1.ToString("0.############", CultureInfo.InvariantCulture) + ")");
	}

	internal static bool qhSRnFw54m9mLBCT80HK()
	{
		return k3TVIiw5EJSvpwoVxYyq == null;
	}
}
