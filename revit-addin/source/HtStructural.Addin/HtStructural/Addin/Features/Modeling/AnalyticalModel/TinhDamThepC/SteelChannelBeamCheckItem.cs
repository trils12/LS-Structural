using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamCheckItem
{
	[CompilerGenerated]
	private string LcvxOVbG7wg = string.Empty;

	[CompilerGenerated]
	private string kgsxOnyZjPI = string.Empty;

	[CompilerGenerated]
	private string JMtxOsuCekG = string.Empty;

	[CompilerGenerated]
	private string YuRxOHH7oVk = string.Empty;

	[CompilerGenerated]
	private string G7wxOU5CTLR = string.Empty;

	[CompilerGenerated]
	private string UbjxOLG1tLQ = string.Empty;

	[CompilerGenerated]
	private string uZ9xOCPPfuN = string.Empty;

	[CompilerGenerated]
	private double? KapxOixSvI1;

	[CompilerGenerated]
	private string sDZxOe1aetV = string.Empty;

	[CompilerGenerated]
	private string K8jxOl1LKPT = string.Empty;

	[CompilerGenerated]
	private string oXhxOMtSJI1 = string.Empty;

	[CompilerGenerated]
	private SteelChannelBeamCheckState bqwxO9Ns9W2;

	internal static object SOcsNx6c17EiQxW1clsJ;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return LcvxOVbG7wg;
		}
		[CompilerGenerated]
		set
		{
			LcvxOVbG7wg = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return kgsxOnyZjPI;
		}
		[CompilerGenerated]
		set
		{
			kgsxOnyZjPI = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return JMtxOsuCekG;
		}
		[CompilerGenerated]
		set
		{
			JMtxOsuCekG = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return YuRxOHH7oVk;
		}
		[CompilerGenerated]
		set
		{
			YuRxOHH7oVk = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return G7wxOU5CTLR;
		}
		[CompilerGenerated]
		set
		{
			G7wxOU5CTLR = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return UbjxOLG1tLQ;
		}
		[CompilerGenerated]
		set
		{
			UbjxOLG1tLQ = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return uZ9xOCPPfuN;
		}
		[CompilerGenerated]
		set
		{
			uZ9xOCPPfuN = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return KapxOixSvI1;
		}
		[CompilerGenerated]
		set
		{
			KapxOixSvI1 = value;
		}
	}

	public double DisplayRatio => Math.Min(Math.Max(Ratio.GetValueOrDefault(), 0.0), 1.5);

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return sDZxOe1aetV;
		}
		[CompilerGenerated]
		set
		{
			sDZxOe1aetV = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return K8jxOl1LKPT;
		}
		[CompilerGenerated]
		set
		{
			K8jxOl1LKPT = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return oXhxOMtSJI1;
		}
		[CompilerGenerated]
		set
		{
			oXhxOMtSJI1 = value;
		}
	}

	public SteelChannelBeamCheckState State
	{
		[CompilerGenerated]
		get
		{
			return bqwxO9Ns9W2;
		}
		[CompilerGenerated]
		set
		{
			bqwxO9Ns9W2 = value;
		}
	}

	public string RatioPercentText
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return string.Empty;
			}
			return $"({Ratio.Value * 100.0:F0}%)";
		}
	}

	public string StatusText => State switch
	{
		SteelChannelBeamCheckState.NotRequired => "MIỄN KIỂM TRA", 
		SteelChannelBeamCheckState.Pass => "ĐẠT", 
		SteelChannelBeamCheckState.Fail => "KHÔNG ĐẠT", 
		SteelChannelBeamCheckState.Review => "CẦN XEM XÉT", 
		_ => "CHƯA KIỂM TRA", 
	};

	internal static bool R74Gql6c7ZFCiTZ5UsVF()
	{
		return SOcsNx6c17EiQxW1clsJ == null;
	}
}
