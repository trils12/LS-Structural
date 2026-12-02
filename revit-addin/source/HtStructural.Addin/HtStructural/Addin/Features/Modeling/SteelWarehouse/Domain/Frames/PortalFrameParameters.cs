using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class PortalFrameParameters
{
	[CompilerGenerated]
	private readonly double OBZM143DQnA;

	[CompilerGenerated]
	private readonly double HeRM1oiHXcD;

	[CompilerGenerated]
	private readonly double zuxM1keiy2q;

	[CompilerGenerated]
	private readonly double jftM1AiqnNy;

	[CompilerGenerated]
	private readonly double fnVM1FOlce4;

	[CompilerGenerated]
	private readonly double to7M1YTQMS3;

	[CompilerGenerated]
	private readonly double a5jM1dZRBgR;

	[CompilerGenerated]
	private readonly SectionId FTVM1p4Xjtq;

	[CompilerGenerated]
	private readonly SectionId RVbM1tPrW8e;

	private static object CH8BOIQgPP83DmtjrHdy;

	public double SpanMm
	{
		[CompilerGenerated]
		get
		{
			return OBZM143DQnA;
		}
	}

	public double LeftEaveHeightMm
	{
		[CompilerGenerated]
		get
		{
			return HeRM1oiHXcD;
		}
	}

	public double RightEaveHeightMm
	{
		[CompilerGenerated]
		get
		{
			return zuxM1keiy2q;
		}
	}

	public double LeftRoofPitchPercent
	{
		[CompilerGenerated]
		get
		{
			return jftM1AiqnNy;
		}
	}

	public double RightRoofPitchPercent
	{
		[CompilerGenerated]
		get
		{
			return fnVM1FOlce4;
		}
	}

	public double LeftOverhangMm
	{
		[CompilerGenerated]
		get
		{
			return to7M1YTQMS3;
		}
	}

	public double RightOverhangMm
	{
		[CompilerGenerated]
		get
		{
			return a5jM1dZRBgR;
		}
	}

	public SectionId ColumnSectionId
	{
		[CompilerGenerated]
		get
		{
			return FTVM1p4Xjtq;
		}
	}

	public SectionId RafterSectionId
	{
		[CompilerGenerated]
		get
		{
			return RVbM1tPrW8e;
		}
	}

	public PortalFrameParameters(double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, SectionId sectionId_2, SectionId sectionId_3)
	{
		OBZM143DQnA = pTaM1Kho8fF(double_7, "spanMm");
		HeRM1oiHXcD = pTaM1Kho8fF(double_8, "leftEaveHeightMm");
		zuxM1keiy2q = pTaM1Kho8fF(double_9, "rightEaveHeightMm");
		jftM1AiqnNy = pTaM1Kho8fF(double_10, "leftRoofPitchPercent");
		fnVM1FOlce4 = pTaM1Kho8fF(double_11, "rightRoofPitchPercent");
		to7M1YTQMS3 = gvLM1E6984B(double_12, "leftOverhangMm");
		a5jM1dZRBgR = gvLM1E6984B(double_13, "rightOverhangMm");
		FTVM1p4Xjtq = sectionId_2;
		RVbM1tPrW8e = sectionId_3;
	}

	public static PortalFrameParameters UvOM1aLxBfL(double double_7, double double_8, double double_9, double double_10, SectionId sectionId_2, SectionId sectionId_3)
	{
		return new PortalFrameParameters(double_7, double_8, double_8, double_9, double_9, double_10, double_10, sectionId_2, sectionId_3);
	}

	internal static double pTaM1Kho8fF(double double_7, string string_0)
	{
		GeometryTolerance.eLxM5zHxem3(double_7, string_0);
		if (!(double_7 > 0.001))
		{
			throw new ArgumentOutOfRangeException(string_0, "Gia tri phai lon hon khong.");
		}
		return double_7;
	}

	internal static double gvLM1E6984B(double double_7, string string_0)
	{
		GeometryTolerance.eLxM5zHxem3(double_7, string_0);
		if (!(double_7 >= 0.0))
		{
			throw new ArgumentOutOfRangeException(string_0, "Gia tri khong duoc am.");
		}
		return double_7;
	}

	internal static bool G28LIPQgRnvsq9j8xLHL()
	{
		return CH8BOIQgPP83DmtjrHdy == null;
	}
}
