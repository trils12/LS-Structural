using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public static class LayerBarDistributionHelper
{
	internal static object HrtucBhkcbbsAt81fMJu;

	public static List<int> C6NnDWvBwBM(int int_0, int int_1, LayerBarDistributionMode layerBarDistributionMode_0, string string_0 = null)
	{
		List<int> list = new List<int>();
		if (int_0 <= 0 || int_1 <= 0)
		{
			return list;
		}
		if (int_1 < int_0)
		{
			if (layerBarDistributionMode_0 != LayerBarDistributionMode.CustomPick || string.IsNullOrWhiteSpace(string_0))
			{
				if (layerBarDistributionMode_0 != LayerBarDistributionMode.EvenColumns)
				{
					int num = (int_1 + 1) / 2;
					int num2 = int_1 / 2;
					for (int i = 0; i < num && i < int_0; i++)
					{
						if (!list.Contains(i))
						{
							list.Add(i);
						}
					}
					for (int j = int_0 - num2; j < int_0; j++)
					{
						if (j >= 0 && !list.Contains(j))
						{
							list.Add(j);
						}
					}
					list.Sort();
					return list;
				}
				return uaWnD8lXWMb(int_0, int_1);
			}
			string[] array = string_0.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (int_1 >= 2 && int_0 >= 2)
			{
				list.Add(0);
				list.Add(int_0 - 1);
			}
			string[] array2 = array;
			for (int k = 0; k < array2.Length; k++)
			{
				if (int.TryParse(array2[k].Trim(), out var result))
				{
					int num3 = result - 1;
					if (num3 >= 0 && num3 < int_0 && !list.Contains(num3) && list.Count < int_1)
					{
						list.Add(num3);
					}
				}
			}
			list.Sort();
			if (list.Count != int_1)
			{
				if (list.Count <= int_1)
				{
					foreach (int item in uaWnD8lXWMb(int_0, int_1))
					{
						if (list.Count < int_1)
						{
							if (!list.Contains(item))
							{
								list.Add(item);
							}
							continue;
						}
						break;
					}
					list.Sort();
					return list;
				}
				return (from x in list.OrderBy((int x) => (x != 0 && x != int_0 - 1) ? 1 : 0).Take(int_1)
					orderby x
					select x).ToList();
			}
			return list;
		}
		for (int num4 = 0; num4 < int_0; num4++)
		{
			list.Add(num4);
		}
		return list;
	}

	private static List<int> uaWnD8lXWMb(int int_0, int int_1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (int_1 != 1)
		{
			hashSet.Add(0);
			hashSet.Add(int_0 - 1);
			int num = int_1 / 2;
			for (int i = 1; i < num; i++)
			{
				int num2 = (int)Math.Round((double)i * (double)(int_0 - 1) / (double)(int_1 - 1));
				int j = Math.Max(1, Math.Min(int_0 - 2, num2));
				int num3 = Math.Max(1, Math.Min(int_0 - 2, int_0 - 1 - num2));
				for (; hashSet.Contains(j) && j < int_0 - 1; j++)
				{
				}
				if (j < int_0 - 1)
				{
					hashSet.Add(j);
				}
				while (hashSet.Contains(num3) && num3 > 0)
				{
					num3--;
				}
				if (num3 > 0)
				{
					hashSet.Add(num3);
				}
			}
			if (int_1 % 2 == 1 && hashSet.Count < int_1)
			{
				int num4 = int_0 / 2;
				int num5 = 0;
				while (hashSet.Count < int_1 && num5 < int_0)
				{
					int num6 = num4 - num5;
					int num7 = num4 + num5;
					if (num6 < 0 || num6 >= int_0 || hashSet.Contains(num6))
					{
						if (num7 < 0 || num7 >= int_0 || hashSet.Contains(num7))
						{
							num5++;
							continue;
						}
						hashSet.Add(num7);
						break;
					}
					hashSet.Add(num6);
					break;
				}
			}
			for (int k = 1; k < int_0 - 1; k++)
			{
				if (hashSet.Count >= int_1)
				{
					break;
				}
				if (!hashSet.Contains(k))
				{
					hashSet.Add(k);
				}
			}
			return hashSet.OrderBy((int x) => x).ToList();
		}
		hashSet.Add(0);
		return hashSet.OrderBy((int x) => x).ToList();
	}

	public static string ushnD5Q2iyc(IList<int> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return "";
		}
		return string.Join(",", from x in ilist_0
			orderby x
			select (x + 1).ToString());
	}

	public static string EHUnDu51s2o(LayerBarDistributionMode layerBarDistributionMode_0)
	{
		return layerBarDistributionMode_0 switch
		{
			LayerBarDistributionMode.EvenColumns => "Chia đều theo cột L1", 
			LayerBarDistributionMode.CustomPick => "Chọn vị trí trên mặt cắt", 
			_ => "Dồn 2 phía biên", 
		};
	}

	internal static bool IBDSRYhkTMuIlFbu8R2n()
	{
		return HrtucBhkcbbsAt81fMJu == null;
	}
}
