using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public sealed class CanvasViewTransform
{
	[CompilerGenerated]
	private double vRYNipoweC9 = 1.0;

	[CompilerGenerated]
	private double B12Nit0CehC;

	[CompilerGenerated]
	private double VpINizEsj5J;

	private static object cvTmnX6qYGbOkm2egEQL;

	public double Scale
	{
		[CompilerGenerated]
		get
		{
			return vRYNipoweC9;
		}
		[CompilerGenerated]
		private set
		{
			vRYNipoweC9 = value;
		}
	}

	public double X
	{
		[CompilerGenerated]
		get
		{
			return B12Nit0CehC;
		}
		[CompilerGenerated]
		private set
		{
			B12Nit0CehC = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return VpINizEsj5J;
		}
		[CompilerGenerated]
		private set
		{
			VpINizEsj5J = value;
		}
	}

	public Vec2 hYpNidZB0jf(Vec2 vec2_0)
	{
		return new Vec2(X + vec2_0.X * Scale, Y - vec2_0.Y * Scale);
	}

	public Vec2 Inverse(Vec2 p)
	{
		return new Vec2((p.X - X) / Scale, (Y - p.Y) / Scale);
	}

	public void Fit(List<SectionEdge> edges, double width, double height)
	{
		if (width > 80.0 && height > 80.0)
		{
			double num = edges.Min((SectionEdge e) => e.A.X);
			double num2 = edges.Max((SectionEdge e) => e.A.X);
			double num3 = edges.Min((SectionEdge e) => e.A.Y);
			double num4 = edges.Max((SectionEdge e) => e.A.Y);
			Scale = Math.Min((width - 80.0) / Math.Max(1.0, num2 - num), (height - 80.0) / Math.Max(1.0, num4 - num3));
			X = width / 2.0 - (num + num2) * Scale / 2.0;
			Y = height / 2.0 + (num3 + num4) * Scale / 2.0;
		}
	}

	public void Zoom(Vec2 anchor, double factor)
	{
		Vec2 vec22 = Inverse(anchor);
		Scale = Math.Max(0.005, Math.Min(20.0, Scale * factor));
		X = anchor.X - vec22.X * Scale;
		Y = anchor.Y + vec22.Y * Scale;
	}

	public void Pan(double dx, double dy)
	{
		X += dx;
		Y += dy;
	}

	internal static bool wnVfcD6qd42yO10dIoWn()
	{
		return cvTmnX6qYGbOkm2egEQL == null;
	}
}
