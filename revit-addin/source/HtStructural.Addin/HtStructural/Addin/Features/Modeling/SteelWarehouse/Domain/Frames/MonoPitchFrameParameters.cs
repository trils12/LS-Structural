using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class MonoPitchFrameParameters
{
	[CompilerGenerated]
	private readonly double PWqM7ndMWTS;

	[CompilerGenerated]
	private readonly double Yn2M7sqXXiy;

	[CompilerGenerated]
	private readonly double t8PM7HNdtUO;

	[CompilerGenerated]
	private readonly bool GgXM7UpCUeu;

	[CompilerGenerated]
	private readonly double YMCM7LskBJv;

	[CompilerGenerated]
	private readonly double jQFM7CxsbAC;

	[CompilerGenerated]
	private readonly SectionId J61M7iN6XrJ;

	[CompilerGenerated]
	private readonly SectionId PCwM7eLD0Rc;

	private static object JrY45FQgDJT5n0fUMgV8;

	public double SpanMm
	{
		[CompilerGenerated]
		get
		{
			return PWqM7ndMWTS;
		}
	}

	public double LowEaveHeightMm
	{
		[CompilerGenerated]
		get
		{
			return Yn2M7sqXXiy;
		}
	}

	public double RoofPitchPercent
	{
		[CompilerGenerated]
		get
		{
			return t8PM7HNdtUO;
		}
	}

	public bool RisesToRight
	{
		[CompilerGenerated]
		get
		{
			return GgXM7UpCUeu;
		}
	}

	public double LeftOverhangMm
	{
		[CompilerGenerated]
		get
		{
			return YMCM7LskBJv;
		}
	}

	public double RightOverhangMm
	{
		[CompilerGenerated]
		get
		{
			return jQFM7CxsbAC;
		}
	}

	public SectionId ColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return J61M7iN6XrJ;
		}
	}

	public SectionId RafterSectionId
	{
		[CompilerGenerated]
		get
		{
			return PCwM7eLD0Rc;
		}
	}

	public MonoPitchFrameParameters(double double_5, double double_6, double double_7, bool bool_1, double double_8, double double_9, SectionId sectionId_2, SectionId sectionId_3)
	{
		PWqM7ndMWTS = PortalFrameParameters.pTaM1Kho8fF(double_5, "spanMm");
		Yn2M7sqXXiy = PortalFrameParameters.pTaM1Kho8fF(double_6, "lowEaveHeightMm");
		t8PM7HNdtUO = PortalFrameParameters.pTaM1Kho8fF(double_7, "roofPitchPercent");
		GgXM7UpCUeu = bool_1;
		YMCM7LskBJv = PortalFrameParameters.gvLM1E6984B(double_8, "leftOverhangMm");
		jQFM7CxsbAC = PortalFrameParameters.gvLM1E6984B(double_9, "rightOverhangMm");
		J61M7iN6XrJ = sectionId_2;
		PCwM7eLD0Rc = sectionId_3;
	}

	internal static bool Cto8ciQgbdV4R4DASJXH()
	{
		return JrY45FQgDJT5n0fUMgV8 == null;
	}
}
