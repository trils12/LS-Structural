using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AxialForceComparisonRow
{
	[CompilerGenerated]
	private string dr7NE07Eb4o = "";

	[CompilerGenerated]
	private double FmmNE2ihIDx;

	[CompilerGenerated]
	private double Qr3NEfdgQXL;

	internal static object MhgMNR6dpYmc75CXgLnr;

	public string ColumnName
	{
		[CompilerGenerated]
		get
		{
			return dr7NE07Eb4o;
		}
		[CompilerGenerated]
		set
		{
			dr7NE07Eb4o = value;
		}
	}

	public double SolverN
	{
		[CompilerGenerated]
		get
		{
			return FmmNE2ihIDx;
		}
		[CompilerGenerated]
		set
		{
			FmmNE2ihIDx = value;
		}
	}

	public double EtabsN
	{
		[CompilerGenerated]
		get
		{
			return Qr3NEfdgQXL;
		}
		[CompilerGenerated]
		set
		{
			Qr3NEfdgQXL = value;
		}
	}

	public double DiffN => Math.Abs(SolverN - EtabsN);

	public double ErrorPercent
	{
		get
		{
			if (!(Math.Abs(EtabsN) <= 1E-06))
			{
				return 100.0 * DiffN / Math.Abs(EtabsN);
			}
			if (DiffN > 0.01)
			{
				return double.PositiveInfinity;
			}
			return 0.0;
		}
	}

	public bool IsPass => DiffN <= 0.01 + 0.03 * Math.Abs(EtabsN);

	public string StatusDisplay
	{
		get
		{
			if (!IsPass)
			{
				return "WARN";
			}
			return "PASS";
		}
	}

	internal static bool HDn82O6dtw0t4aoJf1VJ()
	{
		return MhgMNR6dpYmc75CXgLnr == null;
	}
}
