using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class SectionPreset
{
	[CompilerGenerated]
	private readonly string arBMZYwef8V;

	[CompilerGenerated]
	private readonly double L5vMZdvGYSF;

	[CompilerGenerated]
	private readonly double DM0MZpAxGph;

	[CompilerGenerated]
	private readonly double RG5MZtN583l;

	[CompilerGenerated]
	private readonly double lm0MZz8DQDw;

	[CompilerGenerated]
	private readonly double ihHMPVsTjUr;

	[CompilerGenerated]
	private readonly string F7xMPneAFy9 = string.Empty;

	[CompilerGenerated]
	private readonly double bitMPsmpJbO = -1.0;

	[CompilerGenerated]
	private readonly double NtXMPHfOA32 = -1.0;

	[CompilerGenerated]
	private readonly bool oUkMPUuMtc4;

	private static object XRoy6iQWQux4fD8SVLNs;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return arBMZYwef8V;
		}
	}

	public double DepthStart
	{
		[CompilerGenerated]
		get
		{
			return L5vMZdvGYSF;
		}
	}

	public double DepthEnd
	{
		[CompilerGenerated]
		get
		{
			return DM0MZpAxGph;
		}
	}

	public double FlangeWidth
	{
		[CompilerGenerated]
		get
		{
			return RG5MZtN583l;
		}
	}

	public double WebThickness
	{
		[CompilerGenerated]
		get
		{
			return lm0MZz8DQDw;
		}
	}

	public double FlangeThickness
	{
		[CompilerGenerated]
		get
		{
			return ihHMPVsTjUr;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return F7xMPneAFy9;
		}
	}

	public double BottomWidth
	{
		[CompilerGenerated]
		get
		{
			return bitMPsmpJbO;
		}
	}

	public double BottomFlangeThickness
	{
		[CompilerGenerated]
		get
		{
			return NtXMPHfOA32;
		}
	}

	public bool IsUser
	{
		[CompilerGenerated]
		get
		{
			return oUkMPUuMtc4;
		}
	}

	public string DisplayLabel
	{
		get
		{
			if (!IsUser)
			{
				return Label;
			}
			return "★ " + Label;
		}
	}

	public SectionPreset(string string_2, double double_7, double double_8, double double_9, double double_10, double double_11)
	{
		arBMZYwef8V = string_2;
		L5vMZdvGYSF = double_7;
		DM0MZpAxGph = double_8;
		RG5MZtN583l = double_9;
		lm0MZz8DQDw = double_10;
		ihHMPVsTjUr = double_11;
	}

	public SectionPreset(string string_2, string string_3, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, bool bool_1)
		: this(string_2, double_7, double_8, double_9, double_10, double_11)
	{
		F7xMPneAFy9 = string_3;
		bitMPsmpJbO = double_12;
		NtXMPHfOA32 = double_13;
		oUkMPUuMtc4 = bool_1;
	}

	internal static bool dIbmZqQW6l1o00m7EoQp()
	{
		return XRoy6iQWQux4fD8SVLNs == null;
	}
}
