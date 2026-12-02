using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasViewport
{
	[CompilerGenerated]
	private double VOklAgOkM5a;

	[CompilerGenerated]
	private double plglAaBQ1n2;

	[CompilerGenerated]
	private double YyslAKyHCG7;

	internal static object cmIjn3Q2dOFgN4vZtdFl;

	public double Scale
	{
		[CompilerGenerated]
		get
		{
			return VOklAgOkM5a;
		}
		[CompilerGenerated]
		private set
		{
			VOklAgOkM5a = value;
		}
	}

	public double OriginScreenX
	{
		[CompilerGenerated]
		get
		{
			return plglAaBQ1n2;
		}
		[CompilerGenerated]
		private set
		{
			plglAaBQ1n2 = value;
		}
	}

	public double OriginScreenY
	{
		[CompilerGenerated]
		get
		{
			return YyslAKyHCG7;
		}
		[CompilerGenerated]
		private set
		{
			YyslAKyHCG7 = value;
		}
	}

	public CanvasViewport(double double_3 = 0.1, double double_4 = 0.0, double double_5 = 0.0)
	{
		Set(double_3, double_4, double_5);
	}

	public ScreenPoint lULlAuy1jVU(DraftPoint draftPoint_0)
	{
		return new ScreenPoint(OriginScreenX + draftPoint_0.X * Scale, OriginScreenY - draftPoint_0.Y * Scale);
	}

	public double hIFlA1DiIyH(double double_3)
	{
		return double_3 * Scale;
	}

	public DraftPoint a4PlA7NOSCO(ScreenPoint screenPoint_0)
	{
		return new DraftPoint((screenPoint_0.X - OriginScreenX) / Scale, (OriginScreenY - screenPoint_0.Y) / Scale);
	}

	public void Ei8lAOPvo8e(double double_3, double double_4)
	{
		if (GeometryTolerance.G2algX6kZqh(double_3))
		{
			if (!GeometryTolerance.G2algX6kZqh(double_4))
			{
				throw new ArgumentOutOfRangeException("deltaY");
			}
			OriginScreenX += double_3;
			OriginScreenY += double_4;
			return;
		}
		throw new ArgumentOutOfRangeException("deltaX");
	}

	public void FR0lAqexHIw(ScreenPoint screenPoint_0, double double_3)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_3) || !(double_3 > 0.0))
		{
			throw new ArgumentOutOfRangeException("factor");
		}
		DraftPoint draftPoint2 = a4PlA7NOSCO(screenPoint_0);
		double scale = Math.Max(0.005, Math.Min(8.0, Scale * double_3));
		Scale = scale;
		OriginScreenX = screenPoint_0.X - draftPoint2.X * Scale;
		OriginScreenY = screenPoint_0.Y + draftPoint2.Y * Scale;
	}

	public void Fit(DraftBounds bounds, ViewportSize viewport, double paddingPixels = 48.0)
	{
		if (viewport.Width > 0.0 && !(viewport.Height <= 0.0))
		{
			if (!GeometryTolerance.G2algX6kZqh(paddingPixels) || paddingPixels < 0.0)
			{
				throw new ArgumentOutOfRangeException("paddingPixels");
			}
			double num = Math.Max(1.0, viewport.Width - 2.0 * paddingPixels);
			double num2 = Math.Max(1.0, viewport.Height - 2.0 * paddingPixels);
			double num3 = Math.Max(bounds.Width, 0.1);
			double val = Math.Min(val2: num2 / Math.Max(bounds.Height, 0.1), val1: num / num3);
			Scale = Math.Max(0.005, Math.Min(8.0, val));
			DraftPoint center = bounds.Center;
			OriginScreenX = viewport.Width * 0.5 - center.X * Scale;
			OriginScreenY = viewport.Height * 0.5 + center.Y * Scale;
		}
	}

	private void Set(double scale, double originScreenX, double originScreenY)
	{
		if (!GeometryTolerance.G2algX6kZqh(scale) || scale < 0.005 || !(scale <= 8.0))
		{
			throw new ArgumentOutOfRangeException("scale");
		}
		if (GeometryTolerance.G2algX6kZqh(originScreenX))
		{
			if (!GeometryTolerance.G2algX6kZqh(originScreenY))
			{
				throw new ArgumentOutOfRangeException("originScreenY");
			}
			Scale = scale;
			OriginScreenX = originScreenX;
			OriginScreenY = originScreenY;
			return;
		}
		throw new ArgumentOutOfRangeException("originScreenX");
	}

	internal static bool EcfjtrQ2pIeCxFoXPxfw()
	{
		return cmIjn3Q2dOFgN4vZtdFl == null;
	}
}
