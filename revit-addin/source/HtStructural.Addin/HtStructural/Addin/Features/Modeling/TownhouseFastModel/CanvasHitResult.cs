using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasHitResult
{
	[CompilerGenerated]
	private readonly CanvasPrimitive RK0lANytJgy;

	[CompilerGenerated]
	private readonly DraftPoint VJulAcFUrwO;

	[CompilerGenerated]
	private readonly double XuSlATUsJoL;

	private static object DOrR8hQ2uCwPVVl8JoB3;

	public CanvasPrimitive Primitive
	{
		[CompilerGenerated]
		get
		{
			return RK0lANytJgy;
		}
	}

	public DraftPoint WorldPoint
	{
		[CompilerGenerated]
		get
		{
			return VJulAcFUrwO;
		}
	}

	public double DistanceMm
	{
		[CompilerGenerated]
		get
		{
			return XuSlATUsJoL;
		}
	}

	public CanvasHitResult(CanvasPrimitive canvasPrimitive_1, DraftPoint draftPoint_1, double double_1)
	{
		RK0lANytJgy = canvasPrimitive_1 ?? throw new ArgumentNullException("primitive");
		VJulAcFUrwO = draftPoint_1;
		XuSlATUsJoL = double_1;
	}

	internal static bool nEP5CFQ21BxQsMA5WRsQ()
	{
		return DOrR8hQ2uCwPVVl8JoB3 == null;
	}
}
