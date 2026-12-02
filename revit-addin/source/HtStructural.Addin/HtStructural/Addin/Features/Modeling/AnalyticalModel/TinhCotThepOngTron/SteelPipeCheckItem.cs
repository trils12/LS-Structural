using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeCheckItem
{
	[CompilerGenerated]
	private int kRt9LWTELeJ;

	[CompilerGenerated]
	private string AeC9L8PCSGv = string.Empty;

	[CompilerGenerated]
	private string zWE9L5pa0TO = string.Empty;

	[CompilerGenerated]
	private string T0J9Lu8XFao = string.Empty;

	[CompilerGenerated]
	private string UJE9L12a8qj = string.Empty;

	[CompilerGenerated]
	private string sbE9L7e02uC = string.Empty;

	[CompilerGenerated]
	private string LIG9LOKGvEp = string.Empty;

	[CompilerGenerated]
	private string OVF9LqHwkYH = string.Empty;

	[CompilerGenerated]
	private string AZS9LgACnDO = string.Empty;

	[CompilerGenerated]
	private string K169LaOMADY = string.Empty;

	[CompilerGenerated]
	private double? saI9LKEHPMW;

	[CompilerGenerated]
	private SteelPipeColumnCheckState ors9LEoCeU1;

	[CompilerGenerated]
	private string VDS9L4vZRkX = string.Empty;

	[CompilerGenerated]
	private string Rsb9LoMuviG = string.Empty;

	private static object e8N89UQANnf0lpaQWpC9;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return kRt9LWTELeJ;
		}
		[CompilerGenerated]
		set
		{
			kRt9LWTELeJ = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return AeC9L8PCSGv;
		}
		[CompilerGenerated]
		set
		{
			AeC9L8PCSGv = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return zWE9L5pa0TO;
		}
		[CompilerGenerated]
		set
		{
			zWE9L5pa0TO = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return T0J9Lu8XFao;
		}
		[CompilerGenerated]
		set
		{
			T0J9Lu8XFao = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return UJE9L12a8qj;
		}
		[CompilerGenerated]
		set
		{
			UJE9L12a8qj = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return sbE9L7e02uC;
		}
		[CompilerGenerated]
		set
		{
			sbE9L7e02uC = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return LIG9LOKGvEp;
		}
		[CompilerGenerated]
		set
		{
			LIG9LOKGvEp = value;
		}
	}

	public string ValueText
	{
		[CompilerGenerated]
		get
		{
			return OVF9LqHwkYH;
		}
		[CompilerGenerated]
		set
		{
			OVF9LqHwkYH = value;
		}
	}

	public string LimitText
	{
		[CompilerGenerated]
		get
		{
			return AZS9LgACnDO;
		}
		[CompilerGenerated]
		set
		{
			AZS9LgACnDO = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return K169LaOMADY;
		}
		[CompilerGenerated]
		set
		{
			K169LaOMADY = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return saI9LKEHPMW;
		}
		[CompilerGenerated]
		set
		{
			saI9LKEHPMW = value;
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

	public string RatioPercentText => RatioPercent;

	public SteelPipeColumnCheckState State
	{
		[CompilerGenerated]
		get
		{
			return ors9LEoCeU1;
		}
		[CompilerGenerated]
		set
		{
			ors9LEoCeU1 = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelPipeColumnCheckState.Review => "XEM XET", 
		SteelPipeColumnCheckState.Fail => "FAIL", 
		SteelPipeColumnCheckState.Pass => "DAT", 
		_ => "N/A", 
	};

	public string StatusText => StateBadgeText;

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return VDS9L4vZRkX;
		}
		[CompilerGenerated]
		set
		{
			VDS9L4vZRkX = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return Rsb9LoMuviG;
		}
		[CompilerGenerated]
		set
		{
			Rsb9LoMuviG = value;
		}
	}

	internal static bool aAE2uSQAcWeYFGJWkbqQ()
	{
		return e8N89UQANnf0lpaQWpC9 == null;
	}
}
