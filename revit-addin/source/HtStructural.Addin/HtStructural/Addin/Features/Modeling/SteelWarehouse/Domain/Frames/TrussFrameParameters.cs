using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Truss;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class TrussFrameParameters
{
	[CompilerGenerated]
	private readonly double Kd9MSo7FS8H;

	[CompilerGenerated]
	private readonly double AGIMSkhZkZm;

	[CompilerGenerated]
	private readonly double LglMSAT0qZM;

	[CompilerGenerated]
	private readonly double WIAMSFpEkkL;

	[CompilerGenerated]
	private readonly int stbMSYmn5Bk;

	[CompilerGenerated]
	private readonly WarehouseTrussType I12MSduytaf;

	[CompilerGenerated]
	private readonly SectionId pFoMSpGwoFy;

	[CompilerGenerated]
	private readonly SectionId CW9MStjwDnj;

	[CompilerGenerated]
	private readonly SectionId rOLMSzoh1xv;

	private static object B7hPKRQ7wNQxJlm3blpl;

	public double SpanMm
	{
		[CompilerGenerated]
		get
		{
			return Kd9MSo7FS8H;
		}
	}

	public double EaveHeightMm
	{
		[CompilerGenerated]
		get
		{
			return AGIMSkhZkZm;
		}
	}

	public double RoofPitchPercent
	{
		[CompilerGenerated]
		get
		{
			return LglMSAT0qZM;
		}
	}

	public double TrussDepthMm
	{
		[CompilerGenerated]
		get
		{
			return WIAMSFpEkkL;
		}
	}

	public int PanelCount
	{
		[CompilerGenerated]
		get
		{
			return stbMSYmn5Bk;
		}
	}

	public WarehouseTrussType Type
	{
		[CompilerGenerated]
		get
		{
			return I12MSduytaf;
		}
	}

	public SectionId ColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return pFoMSpGwoFy;
		}
	}

	public SectionId ChordSectionId
	{
		[CompilerGenerated]
		get
		{
			return CW9MStjwDnj;
		}
	}

	public SectionId WebSectionId
	{
		[CompilerGenerated]
		get
		{
			return rOLMSzoh1xv;
		}
	}

	public TrussFrameParameters(double double_4, double double_5, double double_6, double double_7, int int_1, WarehouseTrussType warehouseTrussType_1, SectionId sectionId_3, SectionId sectionId_4, SectionId sectionId_5)
	{
		if (!(double_4 > 0.0) || double_5 <= 0.0 || double_7 <= 0.0 || int_1 < 4 || int_1 % 2 != 0)
		{
			throw new ArgumentOutOfRangeException("panelCount");
		}
		Kd9MSo7FS8H = double_4;
		AGIMSkhZkZm = double_5;
		LglMSAT0qZM = double_6;
		WIAMSFpEkkL = double_7;
		stbMSYmn5Bk = int_1;
		I12MSduytaf = warehouseTrussType_1;
		pFoMSpGwoFy = sectionId_3;
		CW9MStjwDnj = sectionId_4;
		rOLMSzoh1xv = sectionId_5;
	}

	internal static bool hkI1EbQ7Qidm6336CsfO()
	{
		return B7hPKRQ7wNQxJlm3blpl == null;
	}
}
