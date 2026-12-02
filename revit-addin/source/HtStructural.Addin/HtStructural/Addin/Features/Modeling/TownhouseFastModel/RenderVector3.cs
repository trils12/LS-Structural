using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct RenderVector3(double double_3, double double_4, double double_5)
{
	[CompilerGenerated]
	private readonly double K4tlk8LQq11 = double_3;

	[CompilerGenerated]
	private readonly double Smelk5sLPNA = double_4;

	[CompilerGenerated]
	private readonly double N5qlkucNR1Y = double_5;

	internal static object HFfG4jQ20CrJkq0eu5vj;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return K4tlk8LQq11;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return Smelk5sLPNA;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		get
		{
			return N5qlkucNR1Y;
		}
	}

	public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

	public static RenderVector3 operator -(RenderVector3 renderVector3_0, RenderVector3 renderVector3_1)
	{
		return new RenderVector3(renderVector3_0.X - renderVector3_1.X, renderVector3_0.Y - renderVector3_1.Y, renderVector3_0.Z - renderVector3_1.Z);
	}

	public static RenderVector3 operator +(RenderVector3 renderVector3_0, RenderVector3 renderVector3_1)
	{
		return new RenderVector3(renderVector3_0.X + renderVector3_1.X, renderVector3_0.Y + renderVector3_1.Y, renderVector3_0.Z + renderVector3_1.Z);
	}

	internal static bool K9yqH7Q22Q4EvOf1bfEI()
	{
		return HFfG4jQ20CrJkq0eu5vj == null;
	}
}
