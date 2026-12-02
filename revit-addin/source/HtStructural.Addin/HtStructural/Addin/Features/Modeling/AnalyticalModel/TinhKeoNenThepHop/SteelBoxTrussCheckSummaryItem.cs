using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public sealed class SteelBoxTrussCheckSummaryItem
{
	[CompilerGenerated]
	private int Jts9nADpxvQ;

	[CompilerGenerated]
	private string TLk9nFrcwAx = string.Empty;

	[CompilerGenerated]
	private string xSe9nYdhnu5 = string.Empty;

	[CompilerGenerated]
	private string Jnn9ndlIWyk = string.Empty;

	[CompilerGenerated]
	private double? b299npBRcZo;

	[CompilerGenerated]
	private SteelBoxTrussCheckState oci9ntcMGBe;

	[CompilerGenerated]
	private string pgK9nzN0jPB = string.Empty;

	private static object sDU4brQkTCqIhLqEwQ9C;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return Jts9nADpxvQ;
		}
		[CompilerGenerated]
		set
		{
			Jts9nADpxvQ = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return TLk9nFrcwAx;
		}
		[CompilerGenerated]
		set
		{
			TLk9nFrcwAx = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return xSe9nYdhnu5;
		}
		[CompilerGenerated]
		set
		{
			xSe9nYdhnu5 = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return Jnn9ndlIWyk;
		}
		[CompilerGenerated]
		set
		{
			Jnn9ndlIWyk = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return b299npBRcZo;
		}
		[CompilerGenerated]
		set
		{
			b299npBRcZo = value;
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

	public SteelBoxTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return oci9ntcMGBe;
		}
		[CompilerGenerated]
		set
		{
			oci9ntcMGBe = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelBoxTrussCheckState.Fail => "KHÔNG ĐẠT", 
		SteelBoxTrussCheckState.Pass => "ĐẠT", 
		_ => "N/A", 
	};

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return pgK9nzN0jPB;
		}
		[CompilerGenerated]
		set
		{
			pgK9nzN0jPB = value;
		}
	}

	internal static bool rdI15lQk3oN6X7KEbIZl()
	{
		return sDU4brQkTCqIhLqEwQ9C == null;
	}
}
