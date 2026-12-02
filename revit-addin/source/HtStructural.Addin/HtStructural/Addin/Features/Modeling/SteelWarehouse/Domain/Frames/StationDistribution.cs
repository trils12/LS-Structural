using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class StationDistribution
{
	[CompilerGenerated]
	private readonly IReadOnlyList<double> NkAMWqrgVcE;

	internal static object oiOSTJQOV5GQIQ7qkvBr;

	public IReadOnlyList<double> NormalizedStations
	{
		[CompilerGenerated]
		get
		{
			return NkAMWqrgVcE;
		}
	}

	public StationDistribution(IEnumerable<double> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			double[] array = (from item in ienumerable_0.Distinct()
				orderby item
				select item).ToArray();
			if (array.Length == 0 || array.Any((double item) => !(item >= 0.0) || item > 1.0))
			{
				throw new ArgumentOutOfRangeException("normalizedStations");
			}
			NkAMWqrgVcE = new ReadOnlyCollection<double>(array);
			return;
		}
		throw new ArgumentNullException("normalizedStations");
	}

	public static StationDistribution OnTMW7srTmH(int int_0)
	{
		if (int_0 < 1)
		{
			throw new ArgumentOutOfRangeException("spaceCount");
		}
		return new StationDistribution(from index in Enumerable.Range(0, int_0 + 1)
			select (double)index / (double)int_0);
	}

	public static StationDistribution jlyMWOHhH69(IEnumerable<double> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			double[] array = ienumerable_0.ToArray();
			if (array.Length == 0 || array.Any((double item) => item <= 0.0))
			{
				throw new ArgumentOutOfRangeException("distancesMm");
			}
			double num = array.Sum();
			List<double> list = new List<double> { 0.0 };
			double num2 = 0.0;
			double[] array2 = array;
			foreach (double num4 in array2)
			{
				num2 += num4;
				list.Add(num2 / num);
			}
			return new StationDistribution(list);
		}
		throw new ArgumentNullException("distancesMm");
	}

	internal static bool sko6SmQOnTTODff7v2g7()
	{
		return oiOSTJQOV5GQIQ7qkvBr == null;
	}
}
