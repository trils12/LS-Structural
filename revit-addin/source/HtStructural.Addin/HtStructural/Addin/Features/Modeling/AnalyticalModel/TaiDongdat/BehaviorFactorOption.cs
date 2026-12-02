using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class BehaviorFactorOption
{
	[CompilerGenerated]
	private string tLgxeDByggE;

	[CompilerGenerated]
	private string tXCxebBa4v3;

	[CompilerGenerated]
	private double x8fxevmC1HS;

	[CompilerGenerated]
	private double r1uxeBq4AMZ = 1.0;

	[CompilerGenerated]
	private double fyBxeG7LtZv = 0.075;

	internal static object GIBedh6ChlkQcbXbG7nE;

	public string System
	{
		[CompilerGenerated]
		get
		{
			return tLgxeDByggE;
		}
		[CompilerGenerated]
		set
		{
			tLgxeDByggE = value;
		}
	}

	public string Ductility
	{
		[CompilerGenerated]
		get
		{
			return tXCxebBa4v3;
		}
		[CompilerGenerated]
		set
		{
			tXCxebBa4v3 = value;
		}
	}

	public double Q0
	{
		[CompilerGenerated]
		get
		{
			return x8fxevmC1HS;
		}
		[CompilerGenerated]
		set
		{
			x8fxevmC1HS = value;
		}
	}

	public double Kw
	{
		[CompilerGenerated]
		get
		{
			return r1uxeBq4AMZ;
		}
		[CompilerGenerated]
		set
		{
			r1uxeBq4AMZ = value;
		}
	}

	public double Ct
	{
		[CompilerGenerated]
		get
		{
			return fyBxeG7LtZv;
		}
		[CompilerGenerated]
		set
		{
			fyBxeG7LtZv = value;
		}
	}

	public double Q => Math.Max(1.5, Q0 * Kw);

	public override string ToString()
	{
		return $"{Ductility} — {System} (q = {Q:0.00})";
	}

	internal static bool PP7CbF6Cw19W0Wc378rZ()
	{
		return GIBedh6ChlkQcbXbG7nE == null;
	}
}
