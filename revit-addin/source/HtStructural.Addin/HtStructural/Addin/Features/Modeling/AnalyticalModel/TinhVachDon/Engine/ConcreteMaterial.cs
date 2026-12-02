using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class ConcreteMaterial
{
	[CompilerGenerated]
	private readonly string gTBNHq8Xdlo;

	[CompilerGenerated]
	private readonly double gc4NHg1UG9T;

	[CompilerGenerated]
	private readonly double N5LNHaKLOsQ;

	[CompilerGenerated]
	private readonly double GPcNHKi8CX5;

	[CompilerGenerated]
	private readonly double JDkNHEeg2hS;

	[CompilerGenerated]
	private readonly double eKwNH4y28Hc;

	[CompilerGenerated]
	private readonly double pyANHoprKJr = 0.002;

	[CompilerGenerated]
	private readonly double UNPNHkxJrhw;

	[CompilerGenerated]
	private readonly double QPJNHAnFjLS = 0.0001;

	[CompilerGenerated]
	private readonly double C8aNHFDnhld = 0.00015;

	[CompilerGenerated]
	private readonly double TpPNHY639BG = 0.0015;

	[CompilerGenerated]
	private string yGENHdFdDoP = "bilinear";

	[CompilerGenerated]
	private readonly bool MgqNHpDFq3N;

	private static readonly Dictionary<string, (double, double, double, double, double)> eLQNHt5rEOs;

	private static object mU1NDi6OwEQreugDRYW0;

	public string Grade
	{
		[CompilerGenerated]
		get
		{
			return gTBNHq8Xdlo;
		}
	}

	public double Rb_n
	{
		[CompilerGenerated]
		get
		{
			return gc4NHg1UG9T;
		}
	}

	public double Rbt_n
	{
		[CompilerGenerated]
		get
		{
			return N5LNHaKLOsQ;
		}
	}

	public double Rb
	{
		[CompilerGenerated]
		get
		{
			return GPcNHKi8CX5;
		}
	}

	public double Rbt
	{
		[CompilerGenerated]
		get
		{
			return JDkNHEeg2hS;
		}
	}

	public double Eb
	{
		[CompilerGenerated]
		get
		{
			return eKwNH4y28Hc;
		}
	}

	public double Eps_b0
	{
		[CompilerGenerated]
		get
		{
			return pyANHoprKJr;
		}
	}

	public double Eps_b2
	{
		[CompilerGenerated]
		get
		{
			return UNPNHkxJrhw;
		}
	}

	public double Eps_bt0
	{
		[CompilerGenerated]
		get
		{
			return QPJNHAnFjLS;
		}
	}

	public double Eps_bt2
	{
		[CompilerGenerated]
		get
		{
			return C8aNHFDnhld;
		}
	}

	public double Eps_b1red
	{
		[CompilerGenerated]
		get
		{
			return TpPNHY639BG;
		}
	}

	public string Diagram
	{
		[CompilerGenerated]
		get
		{
			return yGENHdFdDoP;
		}
		[CompilerGenerated]
		private set
		{
			yGENHdFdDoP = value;
		}
	}

	public bool ConsiderTension
	{
		[CompilerGenerated]
		get
		{
			return MgqNHpDFq3N;
		}
	}

	public double Eb_red => Rb / Eps_b1red;

	public double Eps_b1 => 0.6 * Rb / Eb;

	internal ConcreteMaterial(string string_2, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, bool bool_1 = false)
	{
		gTBNHq8Xdlo = string_2;
		gc4NHg1UG9T = double_10;
		N5LNHaKLOsQ = double_11;
		GPcNHKi8CX5 = double_12;
		JDkNHEeg2hS = double_13;
		eKwNH4y28Hc = double_14;
		UNPNHkxJrhw = double_15;
		MgqNHpDFq3N = bool_1;
	}

	private static double TJ2NH8v3Z1Q(string string_2)
	{
		if (!string_2.StartsWith("B", StringComparison.OrdinalIgnoreCase) || !int.TryParse(string_2.Substring(1), out var result))
		{
			return 0.0035;
		}
		if (result > 60)
		{
			if (result < 100)
			{
				return 0.0033 + -0.0005 * (double)(result - 70) / 30.0;
			}
			return 0.0028;
		}
		return 0.0035;
	}

	public static ConcreteMaterial mdoNH5GkECO(string string_2, bool bool_1 = false)
	{
		if (!eLQNHt5rEOs.TryGetValue(string_2, out var value))
		{
			throw new KeyNotFoundException("Cấp bền '" + string_2 + "' không có trong bảng B20..B100");
		}
		return new ConcreteMaterial(string_2.ToUpper(), value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, TJ2NH8v3Z1Q(string_2), bool_1);
	}

	public static ConcreteMaterial cN1NHuV0HO9(string string_2)
	{
		ConcreteMaterial concreteMaterial = mdoNH5GkECO(string_2);
		concreteMaterial.Diagram = "trilinear";
		return concreteMaterial;
	}

	public double FjtNH1AbYAD(double double_10)
	{
		double result = 0.0;
		double num = 0.0 - double_10;
		if (!(num > 0.0))
		{
			if (ConsiderTension && double_10 > 0.0)
			{
				double num2 = Math.Min(Eb * double_10, Rbt);
				if (double_10 <= Eps_bt2 + 1E-09)
				{
					result = num2;
				}
			}
		}
		else if (Diagram == "bilinear")
		{
			if (!(num <= Eps_b1red + 1E-09))
			{
				if (num <= Eps_b2 + 1E-09)
				{
					result = 0.0 - Rb;
				}
			}
			else
			{
				result = (0.0 - Eb_red) * num;
			}
		}
		else if (Diagram == "trilinear")
		{
			double eps_b = Eps_b1;
			double eps_b2 = Eps_b0;
			double num3 = 0.6;
			if (num <= eps_b + 1E-09)
			{
				result = (0.0 - Eb) * num;
			}
			else if (num > eps_b2 + 1E-09)
			{
				if (num <= Eps_b2 + 1E-09)
				{
					result = 0.0 - Rb;
				}
			}
			else
			{
				result = 0.0 - ((1.0 - num3) * (num - eps_b) / (eps_b2 - eps_b) + num3) * Rb;
			}
		}
		return result;
	}

	public double QM5NH7hIw6b(double double_10)
	{
		double double_11 = ((double_10 >= 0.0 - Eps_b2) ? double_10 : (0.0 - Eps_b2));
		return FjtNH1AbYAD(double_11);
	}

	public double PJtNHO5fESE(double double_10, double double_11)
	{
		if (!(double_10 <= 0.0) || !(double_11 <= 0.0))
		{
			return Eps_b2;
		}
		double num = Math.Abs(double_10);
		double num2 = Math.Abs(double_11);
		if (!(num2 >= num))
		{
			double num3 = num;
			num = num2;
			num2 = num3;
		}
		if (!(num2 <= 0.0))
		{
			double num4 = Math.Min(num / num2, 1.0);
			return Eps_b2 - (Eps_b2 - Eps_b0) * num4;
		}
		return Eps_b2;
	}

	static ConcreteMaterial()
	{
		eLQNHt5rEOs = new Dictionary<string, (double, double, double, double, double)>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"B20",
				(15.0, 1.35, 11.5, 0.9, 27500.0)
			},
			{
				"B25",
				(18.5, 1.55, 14.5, 1.05, 30000.0)
			},
			{
				"B30",
				(22.0, 1.75, 17.5, 1.15, 32500.0)
			},
			{
				"B35",
				(25.5, 1.95, 19.5, 1.3, 34500.0)
			},
			{
				"B40",
				(29.0, 2.1, 22.0, 1.4, 36000.0)
			},
			{
				"B45",
				(32.0, 2.25, 25.0, 1.5, 37000.0)
			},
			{
				"B50",
				(36.0, 2.45, 27.5, 1.6, 38000.0)
			},
			{
				"B55",
				(39.5, 2.6, 30.0, 1.7, 39000.0)
			},
			{
				"B60",
				(43.0, 2.75, 33.0, 1.8, 39500.0)
			},
			{
				"B70",
				(50.0, 3.0, 37.0, 1.9, 41000.0)
			},
			{
				"B80",
				(57.0, 3.3, 41.0, 2.1, 42000.0)
			},
			{
				"B90",
				(64.0, 3.6, 44.0, 2.15, 42500.0)
			},
			{
				"B100",
				(71.0, 3.8, 47.5, 2.2, 43000.0)
			}
		};
	}

	internal static bool LMced86OQoMEVE7ZOYaU()
	{
		return mU1NDi6OwEQreugDRYW0 == null;
	}
}
