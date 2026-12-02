using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct SectionEndDimensions(double double_3, double double_4, double double_5)
{
	[CompilerGenerated]
	private readonly double YotM8NNkpI2 = XGOM8j0mpjg(double_3, "depthMm");

	[CompilerGenerated]
	private readonly double xEXM8chtmA4 = XGOM8j0mpjg(double_4, "topFlangeWidthMm");

	[CompilerGenerated]
	private readonly double gSIM8TpAidU = XGOM8j0mpjg(double_5, "bottomFlangeWidthMm");

	private static object nQRC3CQORcPSEFLsoNsn;

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return YotM8NNkpI2;
		}
	}

	public double TopFlangeWidthMm
	{
		[CompilerGenerated]
		get
		{
			return xEXM8chtmA4;
		}
	}

	public double BottomFlangeWidthMm
	{
		[CompilerGenerated]
		get
		{
			return gSIM8TpAidU;
		}
	}

	public SectionEndDimensions boLM8mbteOt(SectionEndDimensions sectionEndDimensions_0, double double_3)
	{
		if (!(double_3 >= 0.0) || double_3 > 1.0 || !GeometryTolerance.chsM5t7PJOV(double_3))
		{
			throw new ArgumentOutOfRangeException("t");
		}
		return new SectionEndDimensions(DepthMm + (sectionEndDimensions_0.DepthMm - DepthMm) * double_3, TopFlangeWidthMm + (sectionEndDimensions_0.TopFlangeWidthMm - TopFlangeWidthMm) * double_3, BottomFlangeWidthMm + (sectionEndDimensions_0.BottomFlangeWidthMm - BottomFlangeWidthMm) * double_3);
	}

	private static double XGOM8j0mpjg(double double_3, string string_0)
	{
		GeometryTolerance.eLxM5zHxem3(double_3, string_0);
		if (!(double_3 > 0.001))
		{
			throw new ArgumentOutOfRangeException(string_0, "Kich thuoc dau tiet dien phai lon hon khong.");
		}
		return double_3;
	}

	internal static bool f3cH3jQOJqcQbERwob4L()
	{
		return nQRC3CQORcPSEFLsoNsn == null;
	}
}
