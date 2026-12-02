using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

internal sealed class StairZigzagRebarSet
{
	[CompilerGenerated]
	private ZigzagSetKind xKqiFpQ9VrZ;

	[CompilerGenerated]
	private int ItriFthmuHj;

	[CompilerGenerated]
	private int wpEiFz0Fxx3;

	[CompilerGenerated]
	private int e9PiYVgFwHH;

	[CompilerGenerated]
	private List<Curve> z7HiYna1uEn;

	[CompilerGenerated]
	private XYZ ojBiYsa22ED;

	[CompilerGenerated]
	private double UejiYHoeyRs;

	[CompilerGenerated]
	private double wRTiYUy3Noi;

	[CompilerGenerated]
	private bool jEoiYLwhtDE;

	[CompilerGenerated]
	private string vMgiYCCdmtS;

	[CompilerGenerated]
	private double QU6iYiGrFLv;

	internal static object wZJNNWQiVKVT8QKCtcTi;

	public ZigzagSetKind Kind
	{
		[CompilerGenerated]
		get
		{
			return xKqiFpQ9VrZ;
		}
		[CompilerGenerated]
		set
		{
			xKqiFpQ9VrZ = value;
		}
	}

	public int FrameIndex
	{
		[CompilerGenerated]
		get
		{
			return ItriFthmuHj;
		}
		[CompilerGenerated]
		set
		{
			ItriFthmuHj = value;
		}
	}

	public int FirstInterval
	{
		[CompilerGenerated]
		get
		{
			return wpEiFz0Fxx3;
		}
		[CompilerGenerated]
		set
		{
			wpEiFz0Fxx3 = value;
		}
	}

	public int Step
	{
		[CompilerGenerated]
		get
		{
			return e9PiYVgFwHH;
		}
		[CompilerGenerated]
		set
		{
			e9PiYVgFwHH = value;
		}
	}

	public List<Curve> Curves
	{
		[CompilerGenerated]
		get
		{
			return z7HiYna1uEn;
		}
		[CompilerGenerated]
		set
		{
			z7HiYna1uEn = value;
		}
	}

	public XYZ Normal
	{
		[CompilerGenerated]
		get
		{
			return ojBiYsa22ED;
		}
		[CompilerGenerated]
		set
		{
			ojBiYsa22ED = value;
		}
	}

	public double SpacingFt
	{
		[CompilerGenerated]
		get
		{
			return UejiYHoeyRs;
		}
		[CompilerGenerated]
		set
		{
			UejiYHoeyRs = value;
		}
	}

	public double SpanFt
	{
		[CompilerGenerated]
		get
		{
			return wRTiYUy3Noi;
		}
		[CompilerGenerated]
		set
		{
			wRTiYUy3Noi = value;
		}
	}

	public bool UsesDistType
	{
		[CompilerGenerated]
		get
		{
			return jEoiYLwhtDE;
		}
		[CompilerGenerated]
		set
		{
			jEoiYLwhtDE = value;
		}
	}

	public string Comment
	{
		[CompilerGenerated]
		get
		{
			return vMgiYCCdmtS;
		}
		[CompilerGenerated]
		set
		{
			vMgiYCCdmtS = value;
		}
	}

	public double DiameterFt
	{
		[CompilerGenerated]
		get
		{
			return QU6iYiGrFLv;
		}
		[CompilerGenerated]
		set
		{
			QU6iYiGrFLv = value;
		}
	}

	public int ListOrdinal
	{
		get
		{
			if (Kind == ZigzagSetKind.TreadStirrup || Kind == ZigzagSetKind.TreadBar)
			{
				return 1;
			}
			if (Kind == ZigzagSetKind.RiserStirrup)
			{
				return 2;
			}
			if (Kind != ZigzagSetKind.LandingTop && Kind != ZigzagSetKind.LandingDistTop)
			{
				if (Kind == ZigzagSetKind.LandingBot || Kind == ZigzagSetKind.LandingDistBot)
				{
					return 4;
				}
				return 0;
			}
			return 3;
		}
	}

	public int BarCount
	{
		get
		{
			if (SpanFt <= 1E-06 || SpacingFt <= 1E-06)
			{
				return 1;
			}
			return Math.Max(1, (int)Math.Ceiling(SpanFt / SpacingFt - 1E-06)) + 1;
		}
	}

	public IEnumerable<XYZ> Y62iFdwLCf8()
	{
		int n = BarCount - 1;
		if (n > 0)
		{
			for (int k = 0; k <= n; k++)
			{
				yield return Normal * (SpanFt * (double)k / (double)n);
			}
		}
		else
		{
			yield return XYZ.Zero;
		}
	}

	internal static bool Rq37hUQinrw7kXhIRI8f()
	{
		return wZJNNWQiVKVT8QKCtcTi == null;
	}
}
