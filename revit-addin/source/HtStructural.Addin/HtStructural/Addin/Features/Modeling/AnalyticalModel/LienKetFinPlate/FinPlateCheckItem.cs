using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateCheckItem
{
	[CompilerGenerated]
	private int va3xb8o784e;

	[CompilerGenerated]
	private string m7exb5YgWpY;

	[CompilerGenerated]
	private string yWHxbuHIak1;

	[CompilerGenerated]
	private string DKuxb1H35sp;

	[CompilerGenerated]
	private string eSvxb70SXyy;

	[CompilerGenerated]
	private string d2QxbO3UNos;

	[CompilerGenerated]
	private string gWPxbqQljZl;

	[CompilerGenerated]
	private string pgUxbgHsUVu;

	[CompilerGenerated]
	private string NmNxbaEPO4K;

	[CompilerGenerated]
	private double hppxbKx9UVm;

	[CompilerGenerated]
	private double Va2xbEfpSXq;

	[CompilerGenerated]
	private double? KpKxb4vWnJW;

	[CompilerGenerated]
	private string TnZxboWl6We;

	internal static object JqGif56M1W58T7hfP2GV;

	public int Stt
	{
		[CompilerGenerated]
		get
		{
			return va3xb8o784e;
		}
		[CompilerGenerated]
		set
		{
			va3xb8o784e = value;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return m7exb5YgWpY;
		}
		[CompilerGenerated]
		set
		{
			m7exb5YgWpY = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return yWHxbuHIak1;
		}
		[CompilerGenerated]
		set
		{
			yWHxbuHIak1 = value;
		}
	}

	public string Title => Name;

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return DKuxb1H35sp;
		}
		[CompilerGenerated]
		set
		{
			DKuxb1H35sp = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return eSvxb70SXyy;
		}
		[CompilerGenerated]
		set
		{
			eSvxb70SXyy = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return d2QxbO3UNos;
		}
		[CompilerGenerated]
		set
		{
			d2QxbO3UNos = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return gWPxbqQljZl;
		}
		[CompilerGenerated]
		set
		{
			gWPxbqQljZl = value;
		}
	}

	public string StandardClause => Clause;

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return pgUxbgHsUVu;
		}
		[CompilerGenerated]
		set
		{
			pgUxbgHsUVu = value;
		}
	}

	public string Combo
	{
		[CompilerGenerated]
		get
		{
			return NmNxbaEPO4K;
		}
		[CompilerGenerated]
		set
		{
			NmNxbaEPO4K = value;
		}
	}

	public double Demand
	{
		[CompilerGenerated]
		get
		{
			return hppxbKx9UVm;
		}
		[CompilerGenerated]
		set
		{
			hppxbKx9UVm = value;
		}
	}

	public double Capacity
	{
		[CompilerGenerated]
		get
		{
			return Va2xbEfpSXq;
		}
		[CompilerGenerated]
		set
		{
			Va2xbEfpSXq = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return KpKxb4vWnJW;
		}
		[CompilerGenerated]
		set
		{
			KpKxb4vWnJW = value;
		}
	}

	public string State
	{
		[CompilerGenerated]
		get
		{
			return TnZxboWl6We;
		}
		[CompilerGenerated]
		set
		{
			TnZxboWl6We = value;
		}
	}

	public string Comparison
	{
		get
		{
			if (Ratio.HasValue)
			{
				return $"{Demand:0.###} / {Capacity:0.###} {Unit}";
			}
			return "—";
		}
	}

	public string RatioText
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return "—";
			}
			return $"{Ratio.Value:P1}";
		}
	}

	public string RatioPercent
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return "—";
			}
			return $"{Ratio.Value:P1}";
		}
	}

	public string Reference => Clause + ((!string.IsNullOrEmpty(Note)) ? (" · " + Note) : "");

	internal static bool jbiG8r6M7LEcNvgsHZFd()
	{
		return JqGif56M1W58T7hfP2GV == null;
	}
}
