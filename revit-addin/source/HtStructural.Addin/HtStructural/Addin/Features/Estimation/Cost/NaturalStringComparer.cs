using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.Estimation.Cost;

public class NaturalStringComparer : IComparer<string>
{
	internal static object y9LW7BwTeNL3vYL7cCYC;

	public int Compare(string? x, string? y)
	{
		if (x != null || y != null)
		{
			if (x == null)
			{
				return -1;
			}
			if (y != null)
			{
				Regex regex = new Regex("(\\d+)");
				string[] array = regex.Split(x);
				string[] array2 = regex.Split(y);
				int num = 0;
				while (true)
				{
					if (num < Math.Min(array.Length, array2.Length))
					{
						if (array[num] != array2[num])
						{
							break;
						}
						num++;
						continue;
					}
					return array.Length.CompareTo(array2.Length);
				}
				if (int.TryParse(array[num], out var result) && int.TryParse(array2[num], out var result2))
				{
					return result.CompareTo(result2);
				}
				return string.Compare(array[num], array2[num], StringComparison.OrdinalIgnoreCase);
			}
			return 1;
		}
		return 0;
	}

	internal static bool Y5L2vRwTlonJ10tVaFFE()
	{
		return y9LW7BwTeNL3vYL7cCYC == null;
	}
}
