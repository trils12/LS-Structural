using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabCoverageRegion
{
	[CompilerGenerated]
	private double vvinWJU8eki;

	[CompilerGenerated]
	private List<(double, double)> hCLnWDfpGCe = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> KaWnWbC4QWi = new List<List<(double, double)>>();

	private static object gkqcnvhYu4UbZJfjkisl;

	public double ElevationTop
	{
		[CompilerGenerated]
		get
		{
			return vvinWJU8eki;
		}
		[CompilerGenerated]
		set
		{
			vvinWJU8eki = value;
		}
	}

	public List<(double X, double Y)> BoundaryVertices
	{
		[CompilerGenerated]
		get
		{
			return hCLnWDfpGCe;
		}
		[CompilerGenerated]
		set
		{
			hCLnWDfpGCe = value;
		}
	}

	public List<List<(double X, double Y)>> HoleVertices
	{
		[CompilerGenerated]
		get
		{
			return KaWnWbC4QWi;
		}
		[CompilerGenerated]
		set
		{
			KaWnWbC4QWi = value;
		}
	}

	internal static bool bQCSldhY1k8idkhdiV4F()
	{
		return gkqcnvhYu4UbZJfjkisl == null;
	}
}
