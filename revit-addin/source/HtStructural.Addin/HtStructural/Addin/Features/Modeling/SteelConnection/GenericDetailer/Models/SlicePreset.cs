using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class SlicePreset
{
	[CompilerGenerated]
	private readonly string yBgMPBbE9Yh;

	[CompilerGenerated]
	private readonly string si2MPGc40I3;

	[CompilerGenerated]
	private readonly string JJbMPhavaXF;

	[CompilerGenerated]
	private readonly double DZmMPwGMPyO;

	[CompilerGenerated]
	private readonly double YkmMPQda7Za;

	[CompilerGenerated]
	private readonly double HNhMP68MvZL;

	[CompilerGenerated]
	private readonly string LtvMPrvoAfa;

	[CompilerGenerated]
	private readonly int UdkMPXw0Oam;

	[CompilerGenerated]
	private double FshMP0MSCUA;

	[CompilerGenerated]
	private double UZxMP2wcpXk;

	[CompilerGenerated]
	private double uvZMPfXyYe5;

	[CompilerGenerated]
	private double SUpMPIa2ipX = 1.0;

	private static object XZl0i8QW5KF90fOmNKJB;

	public string Mode
	{
		[CompilerGenerated]
		get
		{
			return yBgMPBbE9Yh;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return si2MPGc40I3;
		}
	}

	public string DisplayLabel
	{
		[CompilerGenerated]
		get
		{
			return JJbMPhavaXF;
		}
	}

	public double CoordMm
	{
		[CompilerGenerated]
		get
		{
			return DZmMPwGMPyO;
		}
	}

	public double DefaultNegMm
	{
		[CompilerGenerated]
		get
		{
			return YkmMPQda7Za;
		}
	}

	public double DefaultPosMm
	{
		[CompilerGenerated]
		get
		{
			return HNhMP68MvZL;
		}
	}

	public string AutoView
	{
		[CompilerGenerated]
		get
		{
			return LtvMPrvoAfa;
		}
	}

	public int TargetSheetIdx
	{
		[CompilerGenerated]
		get
		{
			return UdkMPXw0Oam;
		}
	}

	public double CustomOriginX
	{
		[CompilerGenerated]
		get
		{
			return FshMP0MSCUA;
		}
		[CompilerGenerated]
		set
		{
			FshMP0MSCUA = value;
		}
	}

	public double CustomOriginY
	{
		[CompilerGenerated]
		get
		{
			return UZxMP2wcpXk;
		}
		[CompilerGenerated]
		set
		{
			UZxMP2wcpXk = value;
		}
	}

	public double CustomNormalX
	{
		[CompilerGenerated]
		get
		{
			return uvZMPfXyYe5;
		}
		[CompilerGenerated]
		set
		{
			uvZMPfXyYe5 = value;
		}
	}

	public double CustomNormalY
	{
		[CompilerGenerated]
		get
		{
			return SUpMPIa2ipX;
		}
		[CompilerGenerated]
		set
		{
			SUpMPIa2ipX = value;
		}
	}

	public SlicePreset(string string_4, string string_5, string string_6, double double_7, double double_8, double double_9, string string_7 = "iso", int int_1 = 0)
	{
		yBgMPBbE9Yh = string_4;
		si2MPGc40I3 = string_5;
		JJbMPhavaXF = string_6;
		DZmMPwGMPyO = double_7;
		YkmMPQda7Za = double_8;
		HNhMP68MvZL = double_9;
		LtvMPrvoAfa = string_7;
		UdkMPXw0Oam = int_1;
	}

	public override string ToString()
	{
		return DisplayLabel;
	}

	internal static bool WuADWBQWuujHAuvbPtv7()
	{
		return XZl0i8QW5KF90fOmNKJB == null;
	}
}
