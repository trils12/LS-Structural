using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamMomentComparisonRow
{
	[CompilerGenerated]
	private string Kq7NEGV9sPS = "";

	[CompilerGenerated]
	private string Xl2NEhYXThw = "";

	[CompilerGenerated]
	private string vJ1NEwO5Ooh = "";

	[CompilerGenerated]
	private double fRGNEQHJ40N;

	[CompilerGenerated]
	private double GBQNE6VB22H;

	private static object LFmaq26dFpyMSD5ki5HY;

	public string BeamName
	{
		[CompilerGenerated]
		get
		{
			return Kq7NEGV9sPS;
		}
		[CompilerGenerated]
		set
		{
			Kq7NEGV9sPS = value;
		}
	}

	public string AxisName
	{
		[CompilerGenerated]
		get
		{
			return Xl2NEhYXThw;
		}
		[CompilerGenerated]
		set
		{
			Xl2NEhYXThw = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return vJ1NEwO5Ooh;
		}
		[CompilerGenerated]
		set
		{
			vJ1NEwO5Ooh = value;
		}
	}

	public double SolverMmid
	{
		[CompilerGenerated]
		get
		{
			return fRGNEQHJ40N;
		}
		[CompilerGenerated]
		set
		{
			fRGNEQHJ40N = value;
		}
	}

	public double EtabsMmid
	{
		[CompilerGenerated]
		get
		{
			return GBQNE6VB22H;
		}
		[CompilerGenerated]
		set
		{
			GBQNE6VB22H = value;
		}
	}

	public double DiffMmid => Math.Abs(SolverMmid - EtabsMmid);

	public double ErrorPercent
	{
		get
		{
			if (!(Math.Abs(EtabsMmid) <= 1E-06))
			{
				return 100.0 * DiffMmid / Math.Abs(EtabsMmid);
			}
			if (DiffMmid <= 0.01)
			{
				return 0.0;
			}
			return double.PositiveInfinity;
		}
	}

	public bool IsPass => DiffMmid <= 0.01 + 0.03 * Math.Abs(EtabsMmid);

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

	internal static bool QXM14q6dYfxnatWZNUMl()
	{
		return LFmaq26dFpyMSD5ki5HY == null;
	}
}
