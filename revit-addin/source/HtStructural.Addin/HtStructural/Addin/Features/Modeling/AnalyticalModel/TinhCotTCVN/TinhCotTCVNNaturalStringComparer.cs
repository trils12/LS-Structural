using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class TinhCotTCVNNaturalStringComparer : IComparer<string>
{
	internal static object KreegO6DXctxZwQ6Tsf2;

	public int Compare(string x, string y)
	{
		if (!(x == y))
		{
			if (x != null)
			{
				if (y == null)
				{
					return 1;
				}
				int i = 0;
				int j = 0;
				long num2;
				long num3;
				while (true)
				{
					if (i >= x.Length || j >= y.Length)
					{
						return x.Length.CompareTo(y.Length);
					}
					if (!char.IsDigit(x[i]) || !char.IsDigit(y[j]))
					{
						int num = char.ToUpperInvariant(x[i]).CompareTo(char.ToUpperInvariant(y[j]));
						if (num != 0)
						{
							return num;
						}
						i++;
						j++;
						continue;
					}
					num2 = 0L;
					num3 = 0L;
					for (; i < x.Length && char.IsDigit(x[i]); i++)
					{
						num2 = num2 * 10L + (x[i] - 48);
					}
					for (; j < y.Length && char.IsDigit(y[j]); j++)
					{
						num3 = num3 * 10L + (y[j] - 48);
					}
					if (num2 != num3)
					{
						break;
					}
				}
				return num2.CompareTo(num3);
			}
			return -1;
		}
		return 0;
	}

	internal static bool JiU9Dt6D0L6K51mHFXDe()
	{
		return KreegO6DXctxZwQ6Tsf2 == null;
	}
}
