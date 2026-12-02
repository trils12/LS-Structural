using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct ViewportSize
{
	[CompilerGenerated]
	private readonly double CHylAQhTTla;

	[CompilerGenerated]
	private readonly double c2tlA6ENYKL;

	private static object xeeYKuQ24H0atxxdyi81;

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return CHylAQhTTla;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return c2tlA6ENYKL;
		}
	}

	public ViewportSize(double double_2, double double_3)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_2) || double_2 < 0.0)
		{
			throw new ArgumentOutOfRangeException("width");
		}
		if (!GeometryTolerance.G2algX6kZqh(double_3) || double_3 < 0.0)
		{
			throw new ArgumentOutOfRangeException("height");
		}
		CHylAQhTTla = double_2;
		c2tlA6ENYKL = double_3;
	}

	internal static bool uCJN0yQ2oOnaY4XH7jqL()
	{
		return xeeYKuQ24H0atxxdyi81 == null;
	}
}
