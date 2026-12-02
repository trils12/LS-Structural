using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct ScreenPoint
{
	[CompilerGenerated]
	private readonly double U64lABAOCkF;

	[CompilerGenerated]
	private readonly double yoalAGoP9lS;

	private static object DlIaEmQ2a3OFQTi1WLTw;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return U64lABAOCkF;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return yoalAGoP9lS;
		}
	}

	public ScreenPoint(double double_2, double double_3)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_2))
		{
			throw new ArgumentOutOfRangeException("x");
		}
		if (!GeometryTolerance.G2algX6kZqh(double_3))
		{
			throw new ArgumentOutOfRangeException("y");
		}
		U64lABAOCkF = double_2;
		yoalAGoP9lS = double_3;
	}

	internal static bool WESWNXQ2Kt6VshIdhNZE()
	{
		return DlIaEmQ2a3OFQTi1WLTw == null;
	}
}
