using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnLinkStirrupItem : INotifyPropertyChanged
{
	private int RsrnwFaZvhC;

	private string EICnwYlDW8S;

	private string SFinwdyUHgI = "D6";

	private double NRvnwpc4ymx = 200.0;

	[CompilerGenerated]
	private List<(int, int)> SVEnwtRcApu = new List<(int, int)>();

	[CompilerGenerated]
	private HashSet<string> cAfnwzLbv8u = new HashSet<string>(StringComparer.Ordinal);

	private static object ovYB8chArhfZMkGKnrej;

	public int StoryIndex
	{
		get
		{
			return RsrnwFaZvhC;
		}
		set
		{
			RsrnwFaZvhC = value;
			bdanwq5Ilr1("StoryIndex");
		}
	}

	public string StoryName
	{
		get
		{
			return EICnwYlDW8S;
		}
		set
		{
			EICnwYlDW8S = value;
			bdanwq5Ilr1("StoryName");
		}
	}

	public string Diameter
	{
		get
		{
			return SFinwdyUHgI;
		}
		set
		{
			SFinwdyUHgI = value;
			bdanwq5Ilr1("Diameter");
		}
	}

	public double Spacing
	{
		get
		{
			return NRvnwpc4ymx;
		}
		set
		{
			NRvnwpc4ymx = value;
			bdanwq5Ilr1("Spacing");
		}
	}

	public List<(int, int)> DefinedPairs
	{
		[CompilerGenerated]
		get
		{
			return SVEnwtRcApu;
		}
		[CompilerGenerated]
		set
		{
			SVEnwtRcApu = value;
		}
	}

	public HashSet<string> ClosedPairKeys
	{
		[CompilerGenerated]
		get
		{
			return cAfnwzLbv8u;
		}
		[CompilerGenerated]
		set
		{
			cAfnwzLbv8u = value;
		}
	}

	public string PositionDesc
	{
		get
		{
			if (DefinedPairs.Count == 0)
			{
				return "";
			}
			return string.Join("; ", DefinedPairs.Select(((int, int) valueTuple_0) => (!kPenwagDFdJ(valueTuple_0.Item1, valueTuple_0.Item2)) ? $"{valueTuple_0.Item1}-{valueTuple_0.Item2}" : $"{valueTuple_0.Item1}-{valueTuple_0.Item2}(K)"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void bdanwq5Ilr1(string string_2)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
	}

	private static string V5bnwgKtMVr(int int_1, int int_2)
	{
		int value = Math.Min(int_1, int_2);
		int value2 = Math.Max(int_1, int_2);
		return $"{value}-{value2}";
	}

	public bool kPenwagDFdJ(int int_1, int int_2)
	{
		if (ClosedPairKeys == null)
		{
			return false;
		}
		return ClosedPairKeys.Contains(V5bnwgKtMVr(int_1, int_2));
	}

	public void mOEnwKA2LCk(int int_1, int int_2)
	{
		jLJnwE8OJVp(int_1, int_2, bool_0: false);
	}

	public void jLJnwE8OJVp(int int_1, int int_2, bool bool_0)
	{
		int min = Math.Min(int_1, int_2);
		int max = Math.Max(int_1, int_2);
		string item = $"{min}-{max}";
		int num = DefinedPairs.FindIndex(((int, int) p) => p.Item1 == min && p.Item2 == max);
		if (num >= 0)
		{
			if (ClosedPairKeys.Contains(item) != bool_0)
			{
				if (!bool_0)
				{
					ClosedPairKeys.Remove(item);
				}
				else
				{
					ClosedPairKeys.Add(item);
				}
			}
			else
			{
				DefinedPairs.RemoveAt(num);
				ClosedPairKeys.Remove(item);
			}
		}
		else
		{
			DefinedPairs.Add((min, max));
			if (!bool_0)
			{
				ClosedPairKeys.Remove(item);
			}
			else
			{
				ClosedPairKeys.Add(item);
			}
		}
		bdanwq5Ilr1("DefinedPairs");
		bdanwq5Ilr1("ClosedPairKeys");
		bdanwq5Ilr1("PositionDesc");
	}

	public void IWinw4KBY92()
	{
		DefinedPairs.Clear();
		ClosedPairKeys.Clear();
		bdanwq5Ilr1("DefinedPairs");
		bdanwq5Ilr1("ClosedPairKeys");
		bdanwq5Ilr1("PositionDesc");
	}

	public void hdcnwohD0Jr(IEnumerable<(int, int)> ienumerable_0)
	{
		FKynwkf2ujH(ienumerable_0, null);
	}

	public void FKynwkf2ujH(IEnumerable<(int, int)> ienumerable_0, IEnumerable<bool> ienumerable_1)
	{
		DefinedPairs.Clear();
		ClosedPairKeys.Clear();
		if (ienumerable_0 != null)
		{
			List<bool> list = ienumerable_1?.ToList();
			int num = 0;
			foreach (var item in ienumerable_0)
			{
				int num2 = Math.Min(item.Item1, item.Item2);
				int num3 = Math.Max(item.Item1, item.Item2);
				DefinedPairs.Add((num2, num3));
				if (list != null && num < list.Count && list[num])
				{
					ClosedPairKeys.Add($"{num2}-{num3}");
				}
				num++;
			}
		}
		bdanwq5Ilr1("DefinedPairs");
		bdanwq5Ilr1("ClosedPairKeys");
		bdanwq5Ilr1("PositionDesc");
	}

	[CompilerGenerated]
	private string wxsnwAasZWB((int, int) valueTuple_0)
	{
		if (!kPenwagDFdJ(valueTuple_0.Item1, valueTuple_0.Item2))
		{
			return $"{valueTuple_0.Item1}-{valueTuple_0.Item2}";
		}
		return $"{valueTuple_0.Item1}-{valueTuple_0.Item2}(K)";
	}

	internal static bool VucLDAhAXqdsOgY5XVqg()
	{
		return ovYB8chArhfZMkGKnrej == null;
	}
}
