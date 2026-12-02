using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public sealed class SingleAngleSectionPreset
{
	[CompilerGenerated]
	private string AbbM4dg7LUA = string.Empty;

	[CompilerGenerated]
	private double Q45M4pSFcwX;

	[CompilerGenerated]
	private double B9lM4txKRL6;

	internal static object Mt0vy3QEPawAb0RMDNly;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return AbbM4dg7LUA;
		}
		[CompilerGenerated]
		set
		{
			AbbM4dg7LUA = value;
		}
	}

	public double LegBMm
	{
		[CompilerGenerated]
		get
		{
			return Q45M4pSFcwX;
		}
		[CompilerGenerated]
		set
		{
			Q45M4pSFcwX = value;
		}
	}

	public double ThicknessTMm
	{
		[CompilerGenerated]
		get
		{
			return B9lM4txKRL6;
		}
		[CompilerGenerated]
		set
		{
			B9lM4txKRL6 = value;
		}
	}

	public string DisplayText => $"{Name} (L {LegBMm:F0}x{LegBMm:F0}x{ThicknessTMm:F1})";

	internal static bool MYt1HOQEROSnc5UdkDvZ()
	{
		return Mt0vy3QEPawAb0RMDNly == null;
	}
}
