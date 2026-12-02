using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class StoryRebarRule
{
	[CompilerGenerated]
	private int KwWNxDvMLH9;

	[CompilerGenerated]
	private string wBoNxbmpsNg = "";

	[CompilerGenerated]
	private double OpLNxvLoL1D = 25.0;

	[CompilerGenerated]
	private double UrtNxBl5LMT = 16.0;

	[CompilerGenerated]
	private double a4lNxGX3V7m = 200.0;

	[CompilerGenerated]
	private double hGENxhZfmLw = 600.0;

	[CompilerGenerated]
	private int TS9NxwAKDty = 8;

	[CompilerGenerated]
	private string nfQNxQvVtoV = "";

	[CompilerGenerated]
	private List<string> Ex9Nx6mANqH = new List<string>();

	private static object BHWJxE6aDbRf2mYDRGur;

	public int RuleId
	{
		[CompilerGenerated]
		get
		{
			return KwWNxDvMLH9;
		}
		[CompilerGenerated]
		set
		{
			KwWNxDvMLH9 = value;
		}
	}

	public string RuleName
	{
		[CompilerGenerated]
		get
		{
			return wBoNxbmpsNg;
		}
		[CompilerGenerated]
		set
		{
			wBoNxbmpsNg = value;
		}
	}

	public double DiameterGroupA
	{
		[CompilerGenerated]
		get
		{
			return OpLNxvLoL1D;
		}
		[CompilerGenerated]
		set
		{
			OpLNxvLoL1D = value;
		}
	}

	public double DiameterGroupB
	{
		[CompilerGenerated]
		get
		{
			return UrtNxBl5LMT;
		}
		[CompilerGenerated]
		set
		{
			UrtNxBl5LMT = value;
		}
	}

	public double SpacingGroupB
	{
		[CompilerGenerated]
		get
		{
			return a4lNxGX3V7m;
		}
		[CompilerGenerated]
		set
		{
			a4lNxGX3V7m = value;
		}
	}

	public double BoundaryLengthLb
	{
		[CompilerGenerated]
		get
		{
			return hGENxhZfmLw;
		}
		[CompilerGenerated]
		set
		{
			hGENxhZfmLw = value;
		}
	}

	public int BoundaryBarsCount
	{
		[CompilerGenerated]
		get
		{
			return TS9NxwAKDty;
		}
		[CompilerGenerated]
		set
		{
			TS9NxwAKDty = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return nfQNxQvVtoV;
		}
		[CompilerGenerated]
		set
		{
			nfQNxQvVtoV = value;
		}
	}

	public List<string> AppliedStories
	{
		[CompilerGenerated]
		get
		{
			return Ex9Nx6mANqH;
		}
		[CompilerGenerated]
		set
		{
			Ex9Nx6mANqH = value;
		}
	}

	public bool s1JNxJeJdBo(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return false;
		}
		foreach (string appliedStory in AppliedStories)
		{
			if (!string_2.Equals(appliedStory, StringComparison.OrdinalIgnoreCase))
			{
				if (string_2.IndexOf(appliedStory, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	internal static bool CemB7A6abEqE5f1rYpe9()
	{
		return BHWJxE6aDbRf2mYDRGur == null;
	}
}
