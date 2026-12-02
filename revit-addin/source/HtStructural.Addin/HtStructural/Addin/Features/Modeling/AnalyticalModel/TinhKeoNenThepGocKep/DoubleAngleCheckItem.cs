using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public sealed class DoubleAngleCheckItem
{
	[CompilerGenerated]
	private int grLMYsXuMH7;

	[CompilerGenerated]
	private string bNeMYHRvoND = string.Empty;

	[CompilerGenerated]
	private string SkWMYUaJUlo = string.Empty;

	[CompilerGenerated]
	private string MM4MYLicWFB = string.Empty;

	[CompilerGenerated]
	private string dA0MYCYTGe3 = string.Empty;

	[CompilerGenerated]
	private string MHqMYikMK9G = string.Empty;

	[CompilerGenerated]
	private string zUyMYeJ8FfY = string.Empty;

	[CompilerGenerated]
	private string btCMYln9TMI = string.Empty;

	[CompilerGenerated]
	private double xXOMYMHKxvZ;

	[CompilerGenerated]
	private DoubleAngleTrussCheckState jExMY9gESHr;

	[CompilerGenerated]
	private string KBRMYxbZDnd = string.Empty;

	internal static object QVjhXtQ4QAZfTRKVRAF7;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return grLMYsXuMH7;
		}
		[CompilerGenerated]
		set
		{
			grLMYsXuMH7 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return bNeMYHRvoND;
		}
		[CompilerGenerated]
		set
		{
			bNeMYHRvoND = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return SkWMYUaJUlo;
		}
		[CompilerGenerated]
		set
		{
			SkWMYUaJUlo = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return MM4MYLicWFB;
		}
		[CompilerGenerated]
		set
		{
			MM4MYLicWFB = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return dA0MYCYTGe3;
		}
		[CompilerGenerated]
		set
		{
			dA0MYCYTGe3 = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return MHqMYikMK9G;
		}
		[CompilerGenerated]
		set
		{
			MHqMYikMK9G = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return zUyMYeJ8FfY;
		}
		[CompilerGenerated]
		set
		{
			zUyMYeJ8FfY = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return btCMYln9TMI;
		}
		[CompilerGenerated]
		set
		{
			btCMYln9TMI = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return xXOMYMHKxvZ;
		}
		[CompilerGenerated]
		set
		{
			xXOMYMHKxvZ = value;
		}
	}

	public DoubleAngleTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return jExMY9gESHr;
		}
		[CompilerGenerated]
		set
		{
			jExMY9gESHr = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return KBRMYxbZDnd;
		}
		[CompilerGenerated]
		set
		{
			KBRMYxbZDnd = value;
		}
	}

	public string StatusText => State switch
	{
		DoubleAngleTrussCheckState.Fail => "KHÔNG ĐẠT", 
		DoubleAngleTrussCheckState.Pass => "ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	public string RatioPercentText
	{
		get
		{
			if (!(Ratio <= 0.0))
			{
				return $"{Ratio:P1}";
			}
			return "—";
		}
	}

	internal static bool yjOnwrQ46bepJ6bVRZba()
	{
		return QVjhXtQ4QAZfTRKVRAF7 == null;
	}
}
