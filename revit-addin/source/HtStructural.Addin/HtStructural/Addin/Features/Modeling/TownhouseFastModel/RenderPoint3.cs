using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct RenderPoint3(double double_3, double double_4, double double_5)
{
	[CompilerGenerated]
	private readonly double ApnlkfcUJRQ = double_3;

	[CompilerGenerated]
	private readonly double BsylkIEdx96 = double_4;

	[CompilerGenerated]
	private readonly double WiSlkyFAU6F = double_5;

	internal static object rjCkuGQ26ME62jivDqL2;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return ApnlkfcUJRQ;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return BsylkIEdx96;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		get
		{
			return WiSlkyFAU6F;
		}
	}

	public static RenderPoint3 operator +(RenderPoint3 renderPoint3_0, RenderPoint3 renderPoint3_1)
	{
		return new RenderPoint3(renderPoint3_0.X + renderPoint3_1.X, renderPoint3_0.Y + renderPoint3_1.Y, renderPoint3_0.Z + renderPoint3_1.Z);
	}

	public static RenderPoint3 operator -(RenderPoint3 renderPoint3_0, RenderPoint3 renderPoint3_1)
	{
		return new RenderPoint3(renderPoint3_0.X - renderPoint3_1.X, renderPoint3_0.Y - renderPoint3_1.Y, renderPoint3_0.Z - renderPoint3_1.Z);
	}

	internal static bool m2eJBBQ2r0w9GSsYtxHO()
	{
		return rjCkuGQ26ME62jivDqL2 == null;
	}
}
