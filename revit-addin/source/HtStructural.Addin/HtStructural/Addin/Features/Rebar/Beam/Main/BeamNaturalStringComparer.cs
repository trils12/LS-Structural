using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamNaturalStringComparer : IComparer<string>
{
	internal static object pir1tEwQgFk8F3eeAj5e;

	public int Compare(string x, string y)
	{
		if (x != null || y != null)
		{
			if (x != null)
			{
				if (y != null)
				{
					int num = 0;
					int num2 = 0;
					int num5;
					while (true)
					{
						if (num >= x.Length || num2 >= y.Length)
						{
							return x.Length.CompareTo(y.Length);
						}
						if (char.IsDigit(x[num]) && char.IsDigit(y[num2]))
						{
							string text = "";
							string text2 = "";
							while (num < x.Length && char.IsDigit(x[num]))
							{
								text += x[num++];
							}
							while (num2 < y.Length && char.IsDigit(y[num2]))
							{
								text2 += y[num2++];
							}
							if (!long.TryParse(text, out var result) || !long.TryParse(text2, out var result2))
							{
								int num3 = string.Compare(text, text2, StringComparison.OrdinalIgnoreCase);
								if (num3 != 0)
								{
									return num3;
								}
							}
							else
							{
								int num4 = result.CompareTo(result2);
								if (num4 != 0)
								{
									return num4;
								}
							}
						}
						else
						{
							num5 = string.Compare(x[num].ToString(), y[num2].ToString(), StringComparison.OrdinalIgnoreCase);
							if (num5 != 0)
							{
								break;
							}
							num++;
							num2++;
						}
					}
					return num5;
				}
				return 1;
			}
			return -1;
		}
		return 0;
	}

	internal static bool XElCd3wQajTSB6iUCtRM()
	{
		return pir1tEwQgFk8F3eeAj5e == null;
	}
}
