using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2CheckItem
{
	[CompilerGenerated]
	private string WVIx4dBngW6 = string.Empty;

	[CompilerGenerated]
	private string oX2x4pVo0l2 = string.Empty;

	[CompilerGenerated]
	private string yahx4tKuQvu = string.Empty;

	[CompilerGenerated]
	private string pCEx4znRPP8 = string.Empty;

	[CompilerGenerated]
	private string zaCxoVuTR8w = string.Empty;

	[CompilerGenerated]
	private string c2Xxons6HR1 = string.Empty;

	[CompilerGenerated]
	private string IOfxos0sATj = string.Empty;

	[CompilerGenerated]
	private string qHjxoHnA5Yr = string.Empty;

	[CompilerGenerated]
	private string vWexoUbBV2S = string.Empty;

	[CompilerGenerated]
	private string X0xxoLCmPHk = string.Empty;

	[CompilerGenerated]
	private double? NIZxoCmAR8O;

	[CompilerGenerated]
	private SteelBeamCheckState wY9xoiD7vDi;

	[CompilerGenerated]
	private string KQZxoeFbq5r = string.Empty;

	private static object V1i9qv63IXkGO9eFiWtp;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return WVIx4dBngW6;
		}
		[CompilerGenerated]
		set
		{
			WVIx4dBngW6 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return oX2x4pVo0l2;
		}
		[CompilerGenerated]
		set
		{
			oX2x4pVo0l2 = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return yahx4tKuQvu;
		}
		[CompilerGenerated]
		set
		{
			yahx4tKuQvu = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return pCEx4znRPP8;
		}
		[CompilerGenerated]
		set
		{
			pCEx4znRPP8 = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return zaCxoVuTR8w;
		}
		[CompilerGenerated]
		set
		{
			zaCxoVuTR8w = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return c2Xxons6HR1;
		}
		[CompilerGenerated]
		set
		{
			c2Xxons6HR1 = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return IOfxos0sATj;
		}
		[CompilerGenerated]
		set
		{
			IOfxos0sATj = value;
		}
	}

	public string CompareText
	{
		[CompilerGenerated]
		get
		{
			return qHjxoHnA5Yr;
		}
		[CompilerGenerated]
		set
		{
			qHjxoHnA5Yr = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return vWexoUbBV2S;
		}
		[CompilerGenerated]
		set
		{
			vWexoUbBV2S = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return X0xxoLCmPHk;
		}
		[CompilerGenerated]
		set
		{
			X0xxoLCmPHk = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return NIZxoCmAR8O;
		}
		[CompilerGenerated]
		set
		{
			NIZxoCmAR8O = value;
		}
	}

	public SteelBeamCheckState State
	{
		[CompilerGenerated]
		get
		{
			return wY9xoiD7vDi;
		}
		[CompilerGenerated]
		set
		{
			wY9xoiD7vDi = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return KQZxoeFbq5r;
		}
		[CompilerGenerated]
		set
		{
			KQZxoeFbq5r = value;
		}
	}

	public string RatioPercentText
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return "—";
			}
			return $"{Ratio.Value * 100.0:F1}%";
		}
	}

	public string StatusText => State switch
	{
		SteelBeamCheckState.NotRequired => "MIỄN KIỂM TRA", 
		SteelBeamCheckState.Pass => "ĐẠT", 
		SteelBeamCheckState.Fail => "KHÔNG ĐẠT", 
		SteelBeamCheckState.Review => "CẦN XEM XÉT", 
		_ => "CHƯA KIỂM TRA", 
	};

	internal static bool aHKuIF63yqqa6QFqjn1O()
	{
		return V1i9qv63IXkGO9eFiWtp == null;
	}
}
