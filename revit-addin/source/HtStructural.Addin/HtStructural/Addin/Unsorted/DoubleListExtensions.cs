using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Unsorted;

public static class DoubleListExtensions
{
	public static List<double> F9HUHgXoUjU(this IEnumerable<double> ienumerable_0, double double_0)
	{
		List<double> list = new List<double>();
		foreach (double dy0ZWs6ISPT in ienumerable_0)
		{
			if (!list.Any((double v) => Math.Abs(v - dy0ZWs6ISPT) < double_0))
			{
				list.Add(dy0ZWs6ISPT);
			}
		}
		return list.OrderBy((double x) => x).ToList();
	}
}
