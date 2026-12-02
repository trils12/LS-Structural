using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public sealed class SteelITrussCheckSummaryItem
{
	[CompilerGenerated]
	private int qt2MaKPL0RW;

	[CompilerGenerated]
	private string CHpMaEvlWEk = string.Empty;

	[CompilerGenerated]
	private string zrkMa4e5lVs = string.Empty;

	[CompilerGenerated]
	private string GyeMaoohQsC = string.Empty;

	[CompilerGenerated]
	private double? WToMakMrhTu;

	[CompilerGenerated]
	private SteelITrussCheckState B0KMaABZnCK;

	[CompilerGenerated]
	private string ak4MaFh1V7V = string.Empty;

	internal static object KWRvV7QKIbCQYka7MwVB;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return qt2MaKPL0RW;
		}
		[CompilerGenerated]
		set
		{
			qt2MaKPL0RW = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return CHpMaEvlWEk;
		}
		[CompilerGenerated]
		set
		{
			CHpMaEvlWEk = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return zrkMa4e5lVs;
		}
		[CompilerGenerated]
		set
		{
			zrkMa4e5lVs = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return GyeMaoohQsC;
		}
		[CompilerGenerated]
		set
		{
			GyeMaoohQsC = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return WToMakMrhTu;
		}
		[CompilerGenerated]
		set
		{
			WToMakMrhTu = value;
		}
	}

	public string RatioPercent
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return "-";
			}
			return $"{Ratio.Value * 100.0:F1}%";
		}
	}

	public SteelITrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return B0KMaABZnCK;
		}
		[CompilerGenerated]
		set
		{
			B0KMaABZnCK = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelITrussCheckState.Pass => "ĐẠT", 
		SteelITrussCheckState.Fail => "KHÔNG ĐẠT", 
		_ => "N/A", 
	};

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return ak4MaFh1V7V;
		}
		[CompilerGenerated]
		set
		{
			ak4MaFh1V7V = value;
		}
	}

	internal static bool KP3yijQKyyQLKEklWhvt()
	{
		return KWRvV7QKIbCQYka7MwVB == null;
	}
}
