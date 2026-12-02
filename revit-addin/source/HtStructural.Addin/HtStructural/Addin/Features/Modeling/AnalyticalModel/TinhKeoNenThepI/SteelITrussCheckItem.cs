using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public sealed class SteelITrussCheckItem
{
	[CompilerGenerated]
	private int CbYMapXPIh4;

	[CompilerGenerated]
	private string kuhMat3iCKX = string.Empty;

	[CompilerGenerated]
	private string TAXMazY3KgI = string.Empty;

	[CompilerGenerated]
	private string JPLMKV7DoPF = string.Empty;

	[CompilerGenerated]
	private string ATkMKnPkwbJ = string.Empty;

	[CompilerGenerated]
	private string WijMKs5LKOL = string.Empty;

	[CompilerGenerated]
	private string wLAMKH4E2VK = string.Empty;

	[CompilerGenerated]
	private string DJqMKUmy13f = string.Empty;

	[CompilerGenerated]
	private double K85MKL0Qq9G;

	[CompilerGenerated]
	private SteelITrussCheckState jSQMKCFgkEf;

	[CompilerGenerated]
	private string G7GMKi3DgCl = string.Empty;

	internal static object fLEsRQQKWgQ7cI3aXPGH;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return CbYMapXPIh4;
		}
		[CompilerGenerated]
		set
		{
			CbYMapXPIh4 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return kuhMat3iCKX;
		}
		[CompilerGenerated]
		set
		{
			kuhMat3iCKX = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return TAXMazY3KgI;
		}
		[CompilerGenerated]
		set
		{
			TAXMazY3KgI = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return JPLMKV7DoPF;
		}
		[CompilerGenerated]
		set
		{
			JPLMKV7DoPF = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return ATkMKnPkwbJ;
		}
		[CompilerGenerated]
		set
		{
			ATkMKnPkwbJ = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return WijMKs5LKOL;
		}
		[CompilerGenerated]
		set
		{
			WijMKs5LKOL = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return wLAMKH4E2VK;
		}
		[CompilerGenerated]
		set
		{
			wLAMKH4E2VK = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return DJqMKUmy13f;
		}
		[CompilerGenerated]
		set
		{
			DJqMKUmy13f = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return K85MKL0Qq9G;
		}
		[CompilerGenerated]
		set
		{
			K85MKL0Qq9G = value;
		}
	}

	public SteelITrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return jSQMKCFgkEf;
		}
		[CompilerGenerated]
		set
		{
			jSQMKCFgkEf = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return G7GMKi3DgCl;
		}
		[CompilerGenerated]
		set
		{
			G7GMKi3DgCl = value;
		}
	}

	public string StatusText => State switch
	{
		SteelITrussCheckState.Fail => "KHÔNG ĐẠT", 
		SteelITrussCheckState.Pass => "ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	public string RatioPercentText
	{
		get
		{
			if (!(Ratio <= 0.0))
			{
				return $"{Ratio:P1}";
			}
			return "—";
		}
	}

	internal static bool nFt684QK80tmmGUClRoo()
	{
		return fLEsRQQKWgQ7cI3aXPGH == null;
	}
}
