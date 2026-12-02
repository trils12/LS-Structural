using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class SteelBoxCheckItem
{
	[CompilerGenerated]
	private int p8T9ljea7H2;

	[CompilerGenerated]
	private string MKI9lNKjZA9 = string.Empty;

	[CompilerGenerated]
	private string SQe9lcFsjdV = string.Empty;

	[CompilerGenerated]
	private string M4r9lTDH4kO = string.Empty;

	[CompilerGenerated]
	private string NsJ9l3NkBiY = string.Empty;

	[CompilerGenerated]
	private string P1R9lZPv5dI = string.Empty;

	[CompilerGenerated]
	private string Ds89lPuG94T = string.Empty;

	[CompilerGenerated]
	private string X0p9lR36aQP = string.Empty;

	[CompilerGenerated]
	private string gsT9lJPihJ7 = string.Empty;

	[CompilerGenerated]
	private string qGb9lDOV7hL = string.Empty;

	[CompilerGenerated]
	private double? YKN9lby2dCQ;

	[CompilerGenerated]
	private SteelBoxColumnCheckState Edo9lvydqUY;

	[CompilerGenerated]
	private string CAB9lB5RjS8 = string.Empty;

	[CompilerGenerated]
	private string Jtf9lGLMTAY = string.Empty;

	internal static object AvYpnxQFM25l3wa8AgbY;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return p8T9ljea7H2;
		}
		[CompilerGenerated]
		set
		{
			p8T9ljea7H2 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return MKI9lNKjZA9;
		}
		[CompilerGenerated]
		set
		{
			MKI9lNKjZA9 = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return SQe9lcFsjdV;
		}
		[CompilerGenerated]
		set
		{
			SQe9lcFsjdV = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return M4r9lTDH4kO;
		}
		[CompilerGenerated]
		set
		{
			M4r9lTDH4kO = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return NsJ9l3NkBiY;
		}
		[CompilerGenerated]
		set
		{
			NsJ9l3NkBiY = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return P1R9lZPv5dI;
		}
		[CompilerGenerated]
		set
		{
			P1R9lZPv5dI = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return Ds89lPuG94T;
		}
		[CompilerGenerated]
		set
		{
			Ds89lPuG94T = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return X0p9lR36aQP;
		}
		[CompilerGenerated]
		set
		{
			X0p9lR36aQP = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return gsT9lJPihJ7;
		}
		[CompilerGenerated]
		set
		{
			gsT9lJPihJ7 = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return qGb9lDOV7hL;
		}
		[CompilerGenerated]
		set
		{
			qGb9lDOV7hL = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return YKN9lby2dCQ;
		}
		[CompilerGenerated]
		set
		{
			YKN9lby2dCQ = value;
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

	public string RatioPercentText => RatioPercent;

	public SteelBoxColumnCheckState State
	{
		[CompilerGenerated]
		get
		{
			return Edo9lvydqUY;
		}
		[CompilerGenerated]
		set
		{
			Edo9lvydqUY = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelBoxColumnCheckState.Review => "XEM XET", 
		SteelBoxColumnCheckState.Pass => "DAT", 
		SteelBoxColumnCheckState.Fail => "FAIL", 
		_ => "N/A", 
	};

	public string StatusText => StateBadgeText;

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return CAB9lB5RjS8;
		}
		[CompilerGenerated]
		set
		{
			CAB9lB5RjS8 = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return Jtf9lGLMTAY;
		}
		[CompilerGenerated]
		set
		{
			Jtf9lGLMTAY = value;
		}
	}

	internal static bool RhnWVIQF9cUNKaLbwpgl()
	{
		return AvYpnxQFM25l3wa8AgbY == null;
	}
}
