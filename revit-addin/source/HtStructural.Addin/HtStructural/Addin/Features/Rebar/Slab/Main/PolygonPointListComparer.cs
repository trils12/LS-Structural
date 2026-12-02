using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

internal sealed class PolygonPointListComparer : IEqualityComparer<List<(double X, double Y)>>
{
	internal static object rmnguFhYdByvdibnMpFn;

	public bool Equals(List<(double X, double Y)> x, List<(double X, double Y)> y)
	{
		return x == y;
	}

	public int GetHashCode(List<(double, double)> obj)
	{
		if (obj == null)
		{
			return 0;
		}
		return RuntimeHelpers.GetHashCode(obj);
	}

	internal static bool V4nFvhhYpfkEwjai9Sbi()
	{
		return rmnguFhYdByvdibnMpFn == null;
	}
}
