using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

internal sealed class FloorChord
{
	[CompilerGenerated]
	private XYZ g5oespTv32e;

	[CompilerGenerated]
	private XYZ P09esttZMXA;

	[CompilerGenerated]
	private double VOdeszJPqIJ;

	private static object zbosPmQl9BBjlp7JwjHF;

	public XYZ Start
	{
		[CompilerGenerated]
		get
		{
			return g5oespTv32e;
		}
		[CompilerGenerated]
		set
		{
			g5oespTv32e = value;
		}
	}

	public XYZ End
	{
		[CompilerGenerated]
		get
		{
			return P09esttZMXA;
		}
		[CompilerGenerated]
		set
		{
			P09esttZMXA = value;
		}
	}

	public double Station
	{
		[CompilerGenerated]
		get
		{
			return VOdeszJPqIJ;
		}
		[CompilerGenerated]
		set
		{
			VOdeszJPqIJ = value;
		}
	}

	public double Length
	{
		get
		{
			if (Start == null || End == null)
			{
				return 0.0;
			}
			return Start.DistanceTo(End);
		}
	}

	internal static bool IoW10qQlxDpjMyglhxqa()
	{
		return zbosPmQl9BBjlp7JwjHF == null;
	}
}
