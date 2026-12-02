using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public sealed class SteelPipeTrussCheckItem
{
	[CompilerGenerated]
	private int GyjMtwMF6MO;

	[CompilerGenerated]
	private string qKtMtQMha7k = string.Empty;

	[CompilerGenerated]
	private string OhnMt6VG5GZ = string.Empty;

	[CompilerGenerated]
	private string PnqMtr7VpNp = string.Empty;

	[CompilerGenerated]
	private string zjDMtX6VSmv = string.Empty;

	[CompilerGenerated]
	private string T6xMt0J5jgc = string.Empty;

	[CompilerGenerated]
	private string T2wMt2MsTGe = string.Empty;

	[CompilerGenerated]
	private string UqwMtfA9bbG = string.Empty;

	[CompilerGenerated]
	private double rZdMtIml9s1;

	[CompilerGenerated]
	private SteelPipeTrussCheckState N2CMtyGLsVl;

	[CompilerGenerated]
	private string tS4MtSs4f5m = string.Empty;

	internal static object Ft0SOvQovIFx9kJB9b1H;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return GyjMtwMF6MO;
		}
		[CompilerGenerated]
		set
		{
			GyjMtwMF6MO = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return qKtMtQMha7k;
		}
		[CompilerGenerated]
		set
		{
			qKtMtQMha7k = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return OhnMt6VG5GZ;
		}
		[CompilerGenerated]
		set
		{
			OhnMt6VG5GZ = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return PnqMtr7VpNp;
		}
		[CompilerGenerated]
		set
		{
			PnqMtr7VpNp = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return zjDMtX6VSmv;
		}
		[CompilerGenerated]
		set
		{
			zjDMtX6VSmv = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return T6xMt0J5jgc;
		}
		[CompilerGenerated]
		set
		{
			T6xMt0J5jgc = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return T2wMt2MsTGe;
		}
		[CompilerGenerated]
		set
		{
			T2wMt2MsTGe = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return UqwMtfA9bbG;
		}
		[CompilerGenerated]
		set
		{
			UqwMtfA9bbG = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return rZdMtIml9s1;
		}
		[CompilerGenerated]
		set
		{
			rZdMtIml9s1 = value;
		}
	}

	public SteelPipeTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return N2CMtyGLsVl;
		}
		[CompilerGenerated]
		set
		{
			N2CMtyGLsVl = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return tS4MtSs4f5m;
		}
		[CompilerGenerated]
		set
		{
			tS4MtSs4f5m = value;
		}
	}

	public string StatusText => State switch
	{
		SteelPipeTrussCheckState.Pass => "ĐẠT", 
		SteelPipeTrussCheckState.Fail => "KHÔNG ĐẠT", 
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

	internal static bool PQvBpnQoBFbss1o3DlSC()
	{
		return Ft0SOvQovIFx9kJB9b1H == null;
	}
}
