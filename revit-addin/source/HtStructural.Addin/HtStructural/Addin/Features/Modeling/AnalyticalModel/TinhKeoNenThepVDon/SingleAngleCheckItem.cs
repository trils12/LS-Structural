using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public sealed class SingleAngleCheckItem
{
	[CompilerGenerated]
	private int w5qMo2kcCHM;

	[CompilerGenerated]
	private string RAAMof9AT8S = string.Empty;

	[CompilerGenerated]
	private string l6RMoIhGOsE = string.Empty;

	[CompilerGenerated]
	private string AXIMoyj20yS = string.Empty;

	[CompilerGenerated]
	private string J5vMoSeSYQ1 = string.Empty;

	[CompilerGenerated]
	private string karMoWpokGB = string.Empty;

	[CompilerGenerated]
	private string z3BMo8RyE0C = string.Empty;

	[CompilerGenerated]
	private string yQQMo5Lvpif = string.Empty;

	[CompilerGenerated]
	private double YxDMoufhCch;

	[CompilerGenerated]
	private SingleAngleTrussCheckState JLgMo1Qgw3d;

	[CompilerGenerated]
	private string XgtMo7juVgA = string.Empty;

	internal static object df56q9QE2y2SYpvET1Nx;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return w5qMo2kcCHM;
		}
		[CompilerGenerated]
		set
		{
			w5qMo2kcCHM = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return RAAMof9AT8S;
		}
		[CompilerGenerated]
		set
		{
			RAAMof9AT8S = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return l6RMoIhGOsE;
		}
		[CompilerGenerated]
		set
		{
			l6RMoIhGOsE = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return AXIMoyj20yS;
		}
		[CompilerGenerated]
		set
		{
			AXIMoyj20yS = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return J5vMoSeSYQ1;
		}
		[CompilerGenerated]
		set
		{
			J5vMoSeSYQ1 = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return karMoWpokGB;
		}
		[CompilerGenerated]
		set
		{
			karMoWpokGB = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return z3BMo8RyE0C;
		}
		[CompilerGenerated]
		set
		{
			z3BMo8RyE0C = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return yQQMo5Lvpif;
		}
		[CompilerGenerated]
		set
		{
			yQQMo5Lvpif = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return YxDMoufhCch;
		}
		[CompilerGenerated]
		set
		{
			YxDMoufhCch = value;
		}
	}

	public SingleAngleTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return JLgMo1Qgw3d;
		}
		[CompilerGenerated]
		set
		{
			JLgMo1Qgw3d = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return XgtMo7juVgA;
		}
		[CompilerGenerated]
		set
		{
			XgtMo7juVgA = value;
		}
	}

	public string StatusText => State switch
	{
		SingleAngleTrussCheckState.Pass => "ĐẠT", 
		SingleAngleTrussCheckState.Fail => "KHÔNG ĐẠT", 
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

	internal static bool wDboGuQEfB6WcNc5I54U()
	{
		return df56q9QE2y2SYpvET1Nx == null;
	}
}
