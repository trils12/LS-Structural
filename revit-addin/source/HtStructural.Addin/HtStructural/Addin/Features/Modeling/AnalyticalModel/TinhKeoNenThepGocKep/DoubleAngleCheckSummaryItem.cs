using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public sealed class DoubleAngleCheckSummaryItem
{
	[CompilerGenerated]
	private int RVLMFAJD1x3;

	[CompilerGenerated]
	private string na0MFFJcmIF = string.Empty;

	[CompilerGenerated]
	private string TDIMFY5gXT4 = string.Empty;

	[CompilerGenerated]
	private string AG4MFdVxMFt = string.Empty;

	[CompilerGenerated]
	private double? oTyMFpcq4wE;

	[CompilerGenerated]
	private DoubleAngleTrussCheckState S3uMFtZvsek;

	[CompilerGenerated]
	private string boBMFzfDJFK = string.Empty;

	internal static object NtYrgWQ4GnIoti6jk6Cc;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return RVLMFAJD1x3;
		}
		[CompilerGenerated]
		set
		{
			RVLMFAJD1x3 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return na0MFFJcmIF;
		}
		[CompilerGenerated]
		set
		{
			na0MFFJcmIF = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return TDIMFY5gXT4;
		}
		[CompilerGenerated]
		set
		{
			TDIMFY5gXT4 = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return AG4MFdVxMFt;
		}
		[CompilerGenerated]
		set
		{
			AG4MFdVxMFt = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return oTyMFpcq4wE;
		}
		[CompilerGenerated]
		set
		{
			oTyMFpcq4wE = value;
		}
	}

	public string RatioPercent
	{
		get
		{
			if (Ratio.HasValue)
			{
				return $"{Ratio.Value * 100.0:F1}%";
			}
			return "-";
		}
	}

	public DoubleAngleTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return S3uMFtZvsek;
		}
		[CompilerGenerated]
		set
		{
			S3uMFtZvsek = value;
		}
	}

	public string StateBadgeText => State switch
	{
		DoubleAngleTrussCheckState.Fail => "KHÔNG ĐẠT", 
		DoubleAngleTrussCheckState.Pass => "ĐẠT", 
		_ => "N/A", 
	};

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return boBMFzfDJFK;
		}
		[CompilerGenerated]
		set
		{
			boBMFzfDJFK = value;
		}
	}

	internal static bool ulURe0Q4hjHJbYuFMntL()
	{
		return NtYrgWQ4GnIoti6jk6Cc == null;
	}
}
