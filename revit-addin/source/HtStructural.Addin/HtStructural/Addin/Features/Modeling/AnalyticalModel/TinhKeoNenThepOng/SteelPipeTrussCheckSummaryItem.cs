using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public sealed class SteelPipeTrussCheckSummaryItem
{
	[CompilerGenerated]
	private int ufEMtP9mXri;

	[CompilerGenerated]
	private string UNDMtRMKtTd = string.Empty;

	[CompilerGenerated]
	private string OZyMtJrrxN9 = string.Empty;

	[CompilerGenerated]
	private string ILbMtD7Xyj8 = string.Empty;

	[CompilerGenerated]
	private double? gHTMtb7vFF5;

	[CompilerGenerated]
	private SteelPipeTrussCheckState fbUMtvl7BxU;

	[CompilerGenerated]
	private string XBfMtBo34XO = string.Empty;

	internal static object yiJNd4QoJZGjJRVdNKfA;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return ufEMtP9mXri;
		}
		[CompilerGenerated]
		set
		{
			ufEMtP9mXri = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return UNDMtRMKtTd;
		}
		[CompilerGenerated]
		set
		{
			UNDMtRMKtTd = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return OZyMtJrrxN9;
		}
		[CompilerGenerated]
		set
		{
			OZyMtJrrxN9 = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return ILbMtD7Xyj8;
		}
		[CompilerGenerated]
		set
		{
			ILbMtD7Xyj8 = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return gHTMtb7vFF5;
		}
		[CompilerGenerated]
		set
		{
			gHTMtb7vFF5 = value;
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

	public SteelPipeTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return fbUMtvl7BxU;
		}
		[CompilerGenerated]
		set
		{
			fbUMtvl7BxU = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelPipeTrussCheckState.Pass => "ĐẠT", 
		SteelPipeTrussCheckState.Fail => "KHÔNG ĐẠT", 
		_ => "N/A", 
	};

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return XBfMtBo34XO;
		}
		[CompilerGenerated]
		set
		{
			XBfMtBo34XO = value;
		}
	}

	internal static bool MA71NZQoDi2Fsw2ovVTb()
	{
		return yiJNd4QoJZGjJRVdNKfA == null;
	}
}
