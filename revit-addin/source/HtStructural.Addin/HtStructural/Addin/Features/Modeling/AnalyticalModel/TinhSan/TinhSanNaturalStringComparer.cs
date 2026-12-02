using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class TinhSanNaturalStringComparer : IComparer<string>
{
	private static object QkxNBsQtBlJhC84s9mGu;

	public int Compare(string x, string y)
	{
		if (x == y)
		{
			return 0;
		}
		if (x == null)
		{
			return -1;
		}
		if (y != null)
		{
			MatchCollection matchCollection = Regex.Matches(x, "\\d+|\\D+");
			MatchCollection matchCollection2 = Regex.Matches(y, "\\d+|\\D+");
			int num = Math.Min(matchCollection.Count, matchCollection2.Count);
			int num2 = 0;
			int num4;
			while (true)
			{
				if (num2 < num)
				{
					string value = matchCollection[num2].Value;
					string value2 = matchCollection2[num2].Value;
					double result;
					double result2;
					if (!char.IsDigit(value[0]) || !char.IsDigit(value2[0]))
					{
						int num3 = string.Compare(value, value2, StringComparison.OrdinalIgnoreCase);
						if (num3 != 0)
						{
							return num3;
						}
					}
					else if (double.TryParse(value, out result) && double.TryParse(value2, out result2))
					{
						num4 = result.CompareTo(result2);
						if (num4 != 0)
						{
							break;
						}
					}
					num2++;
					continue;
				}
				return matchCollection.Count.CompareTo(matchCollection2.Count);
			}
			return num4;
		}
		return 1;
	}

	internal static bool pi4xBmQtGQlqaNTFdDN8()
	{
		return QkxNBsQtBlJhC84s9mGu == null;
	}
}
