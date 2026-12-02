using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnStructuralStirrupItem : ObservableObject
{
	[CompilerGenerated]
	private int zvRn6opFLyU;

	[CompilerGenerated]
	private string aw0n6kqkp8a;

	private string vx2n6Ar1Fxs = "M_T1";

	private string Bmkn6FqrxBI = "Stirrup - 90 deg";

	private string ryAn6YCkibh = "D6";

	private string dFgn6dwp7WJ = "";

	[CompilerGenerated]
	private List<int[]> xj5n6pCWWA7 = new List<int[]>();

	private double QUFn6tMqsqs = 100.0;

	private double eLyn6zE0Msg = 200.0;

	private bool yornrVwEZPr = true;

	private bool BIQnrnMKpb2;

	private bool xv2nrsS5IWc;

	internal static object gcWnBGhFH7OF2pXDj3PA;

	public int StoryIndex
	{
		[CompilerGenerated]
		get
		{
			return zvRn6opFLyU;
		}
		[CompilerGenerated]
		set
		{
			zvRn6opFLyU = value;
		}
	}

	public string StoryName
	{
		[CompilerGenerated]
		get
		{
			return aw0n6kqkp8a;
		}
		[CompilerGenerated]
		set
		{
			aw0n6kqkp8a = value;
		}
	}

	public string Shape
	{
		get
		{
			return vx2n6Ar1Fxs;
		}
		set
		{
			vx2n6Ar1Fxs = value;
			OnPropertyChanged("Shape");
		}
	}

	public string Hook
	{
		get
		{
			return Bmkn6FqrxBI;
		}
		set
		{
			Bmkn6FqrxBI = value;
			OnPropertyChanged("Hook");
		}
	}

	public string Diameter
	{
		get
		{
			return ryAn6YCkibh;
		}
		set
		{
			ryAn6YCkibh = value;
			OnPropertyChanged("Diameter");
		}
	}

	public string PositionDesc
	{
		get
		{
			return dFgn6dwp7WJ;
		}
		set
		{
			dFgn6dwp7WJ = value;
			OnPropertyChanged("PositionDesc");
		}
	}

	public List<int[]> DefinedPairs
	{
		[CompilerGenerated]
		get
		{
			return xj5n6pCWWA7;
		}
		[CompilerGenerated]
		set
		{
			xj5n6pCWWA7 = value;
		}
	}

	public double SpacingSupport
	{
		get
		{
			return QUFn6tMqsqs;
		}
		set
		{
			QUFn6tMqsqs = value;
			OnPropertyChanged("SpacingSupport");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return eLyn6zE0Msg;
		}
		set
		{
			eLyn6zE0Msg = value;
			OnPropertyChanged("SpacingCenter");
		}
	}

	public bool IsUniform
	{
		get
		{
			return yornrVwEZPr;
		}
		set
		{
			yornrVwEZPr = value;
			if (yornrVwEZPr)
			{
				IsFollowMain = false;
			}
			OnPropertyChanged("IsUniform");
		}
	}

	public bool IsFollowMain
	{
		get
		{
			return BIQnrnMKpb2;
		}
		set
		{
			BIQnrnMKpb2 = value;
			if (BIQnrnMKpb2)
			{
				IsUniform = false;
			}
			OnPropertyChanged("IsFollowMain");
		}
	}

	public bool IsClosedStirrup
	{
		get
		{
			return xv2nrsS5IWc;
		}
		set
		{
			xv2nrsS5IWc = value;
			OnPropertyChanged("IsClosedStirrup");
		}
	}

	public bool Lnin6gHJ26C(int int_1, int int_2, int int_3 = 0)
	{
		int min = Math.Min(int_1, int_2);
		int max = Math.Max(int_1, int_2);
		int[] array = DefinedPairs.FirstOrDefault((int[] p) => p[0] == min && p[1] == max);
		bool result;
		if (array != null)
		{
			DefinedPairs.Remove(array);
			result = false;
		}
		else
		{
			DefinedPairs.Add(new int[3] { min, max, int_3 });
			result = true;
		}
		DefinedPairs.Sort((int[] a, int[] b) => a[0].CompareTo(b[0]));
		vpgn647fGmY();
		return result;
	}

	public void Gkun6ai8b9o(int int_1, int int_2, int int_3 = 0)
	{
		int min = Math.Min(int_1, int_2);
		int max = Math.Max(int_1, int_2);
		int[] array = DefinedPairs.FirstOrDefault((int[] p) => p[0] == min && p[1] == max);
		if (array == null)
		{
			DefinedPairs.Add(new int[3] { min, max, int_3 });
		}
		else if (array.Length > 2)
		{
			array[2] = int_3;
		}
		else
		{
			DefinedPairs.Remove(array);
			DefinedPairs.Add(new int[3] { min, max, int_3 });
		}
		DefinedPairs.Sort((int[] a, int[] b) => a[0].CompareTo(b[0]));
		vpgn647fGmY();
	}

	public void cWtn6KNZyHp(int int_1, int int_2)
	{
		int min = Math.Min(int_1, int_2);
		int max = Math.Max(int_1, int_2);
		int[] array = DefinedPairs.FirstOrDefault((int[] p) => p[0] == min && p[1] == max);
		if (array != null)
		{
			DefinedPairs.Remove(array);
			vpgn647fGmY();
		}
	}

	public void tlEn6El0jJa()
	{
		DefinedPairs.Clear();
		vpgn647fGmY();
	}

	public void vpgn647fGmY()
	{
		if (DefinedPairs.Count == 0)
		{
			PositionDesc = "";
			return;
		}
		PositionDesc = string.Join(", ", DefinedPairs.Select((int[] p) =>
		{
			string value = ((p.Length > 2 && p[2] == 1) ? "(Kín)" : "(C)");
			return $"{p[0] + 1}-{p[1] + 1}{value}";
		}));
	}

	internal static bool I4u4KKhFUH0QqBLXBslP()
	{
		return gcWnBGhFH7OF2pXDj3PA == null;
	}
}
