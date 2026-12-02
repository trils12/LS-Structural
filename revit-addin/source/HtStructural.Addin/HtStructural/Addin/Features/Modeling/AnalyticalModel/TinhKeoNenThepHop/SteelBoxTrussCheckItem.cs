using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public sealed class SteelBoxTrussCheckItem
{
	[CompilerGenerated]
	private int Osc9ssTxVWb;

	[CompilerGenerated]
	private string jMA9sHbUFQf = string.Empty;

	[CompilerGenerated]
	private string Vfc9sUZp1SV = string.Empty;

	[CompilerGenerated]
	private string D8J9sLqVL6w = string.Empty;

	[CompilerGenerated]
	private string Sj69sCsNCUd = string.Empty;

	[CompilerGenerated]
	private string gEM9sivUOra = string.Empty;

	[CompilerGenerated]
	private string jbL9seOgW9o = string.Empty;

	[CompilerGenerated]
	private string Rf09slZ9YBh = string.Empty;

	[CompilerGenerated]
	private double dXY9sMqXf9X;

	[CompilerGenerated]
	private SteelBoxTrussCheckState GXn9s9OuSDE;

	[CompilerGenerated]
	private string icb9sxrXDvx = string.Empty;

	internal static object Yn9Q2hQkPRXXNq6CHnND;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return Osc9ssTxVWb;
		}
		[CompilerGenerated]
		set
		{
			Osc9ssTxVWb = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return jMA9sHbUFQf;
		}
		[CompilerGenerated]
		set
		{
			jMA9sHbUFQf = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return Vfc9sUZp1SV;
		}
		[CompilerGenerated]
		set
		{
			Vfc9sUZp1SV = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return D8J9sLqVL6w;
		}
		[CompilerGenerated]
		set
		{
			D8J9sLqVL6w = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return Sj69sCsNCUd;
		}
		[CompilerGenerated]
		set
		{
			Sj69sCsNCUd = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return gEM9sivUOra;
		}
		[CompilerGenerated]
		set
		{
			gEM9sivUOra = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return jbL9seOgW9o;
		}
		[CompilerGenerated]
		set
		{
			jbL9seOgW9o = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return Rf09slZ9YBh;
		}
		[CompilerGenerated]
		set
		{
			Rf09slZ9YBh = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return dXY9sMqXf9X;
		}
		[CompilerGenerated]
		set
		{
			dXY9sMqXf9X = value;
		}
	}

	public SteelBoxTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return GXn9s9OuSDE;
		}
		[CompilerGenerated]
		set
		{
			GXn9s9OuSDE = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return icb9sxrXDvx;
		}
		[CompilerGenerated]
		set
		{
			icb9sxrXDvx = value;
		}
	}

	public string StatusText => State switch
	{
		SteelBoxTrussCheckState.Pass => "ĐẠT", 
		SteelBoxTrussCheckState.Fail => "KHÔNG ĐẠT", 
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

	internal static bool w0TZdqQkRu0eY2nUg4mv()
	{
		return Yn9Q2hQkPRXXNq6CHnND == null;
	}
}
