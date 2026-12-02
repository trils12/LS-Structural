using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class BomReconciliationResult
{
	[CompilerGenerated]
	private readonly int z36MI9A9kBM;

	[CompilerGenerated]
	private readonly int iJGMIxZdGMA;

	[CompilerGenerated]
	private readonly double F5uMImqgfX3;

	[CompilerGenerated]
	private readonly double GKUMIjMsjTf;

	private static object aKE0HJQ1vrRvfcoE0B6J;

	public int ComparedCount
	{
		[CompilerGenerated]
		get
		{
			return z36MI9A9kBM;
		}
	}

	public int MissingVolumeCount
	{
		[CompilerGenerated]
		get
		{
			return iJGMIxZdGMA;
		}
	}

	public double DomainWeightKg
	{
		[CompilerGenerated]
		get
		{
			return F5uMImqgfX3;
		}
	}

	public double RevitWeightKg
	{
		[CompilerGenerated]
		get
		{
			return GKUMIjMsjTf;
		}
	}

	public double DifferencePercent
	{
		get
		{
			if (!(DomainWeightKg > 1E-09))
			{
				return 0.0;
			}
			return Math.Abs(RevitWeightKg - DomainWeightKg) / DomainWeightKg * 100.0;
		}
	}

	public BomReconciliationResult(int int_2, int int_3, double double_2, double double_3)
	{
		z36MI9A9kBM = int_2;
		iJGMIxZdGMA = int_3;
		F5uMImqgfX3 = double_2;
		GKUMIjMsjTf = double_3;
	}

	public bool klPMIMcQ6nN(double double_2)
	{
		if (MissingVolumeCount != 0)
		{
			return false;
		}
		return DifferencePercent <= double_2;
	}

	internal static bool MXKZXUQ1BnGImy1uw0Nw()
	{
		return aKE0HJQ1vrRvfcoE0B6J == null;
	}
}
