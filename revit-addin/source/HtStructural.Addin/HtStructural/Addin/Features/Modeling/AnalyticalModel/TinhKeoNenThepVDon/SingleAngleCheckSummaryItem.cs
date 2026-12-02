using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public sealed class SingleAngleCheckSummaryItem
{
	[CompilerGenerated]
	private int AIAMoByAWJR;

	[CompilerGenerated]
	private string F5sMoGQcFkc = string.Empty;

	[CompilerGenerated]
	private string J43Moh1HBI2 = string.Empty;

	[CompilerGenerated]
	private string aVlMowI3mKo = string.Empty;

	[CompilerGenerated]
	private double? AJMMoQiYbY4;

	[CompilerGenerated]
	private SingleAngleTrussCheckState X0XMo6I42wA;

	[CompilerGenerated]
	private string xIXMorpKFZD = string.Empty;

	internal static object gGOg79QEr6mud6oh04RG;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return AIAMoByAWJR;
		}
		[CompilerGenerated]
		set
		{
			AIAMoByAWJR = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return F5sMoGQcFkc;
		}
		[CompilerGenerated]
		set
		{
			F5sMoGQcFkc = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return J43Moh1HBI2;
		}
		[CompilerGenerated]
		set
		{
			J43Moh1HBI2 = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return aVlMowI3mKo;
		}
		[CompilerGenerated]
		set
		{
			aVlMowI3mKo = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return AJMMoQiYbY4;
		}
		[CompilerGenerated]
		set
		{
			AJMMoQiYbY4 = value;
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

	public SingleAngleTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return X0XMo6I42wA;
		}
		[CompilerGenerated]
		set
		{
			X0XMo6I42wA = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SingleAngleTrussCheckState.Fail => "KHÔNG ĐẠT", 
		SingleAngleTrussCheckState.Pass => "ĐẠT", 
		_ => "N/A", 
	};

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return xIXMorpKFZD;
		}
		[CompilerGenerated]
		set
		{
			xIXMorpKFZD = value;
		}
	}

	internal static bool JPh0BsQEX7gqT1puaSRp()
	{
		return gGOg79QEr6mud6oh04RG == null;
	}
}
