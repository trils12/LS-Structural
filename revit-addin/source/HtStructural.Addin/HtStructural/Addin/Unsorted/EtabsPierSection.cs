using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Unsorted;

public class EtabsPierSection
{
	[CompilerGenerated]
	private string Kv4NCmLTXYN;

	[CompilerGenerated]
	private string T9UNCjaJCTh;

	[CompilerGenerated]
	private double z78NCNPogSA;

	[CompilerGenerated]
	private double TyyNCcOMM0m;

	[CompilerGenerated]
	private double TkDNCTlPAtV;

	[CompilerGenerated]
	private double bxuNC3W2SEd;

	[CompilerGenerated]
	private double BcmNCZcqDWk;

	[CompilerGenerated]
	private string LTdNCPOoad7;

	[CompilerGenerated]
	private int vxVNCRJs1b6;

	[CompilerGenerated]
	private int o7kNCJkpiNt;

	private static object ckGoGk6q324iuvOjdMX0;

	public string Pier
	{
		[CompilerGenerated]
		get
		{
			return Kv4NCmLTXYN;
		}
		[CompilerGenerated]
		set
		{
			Kv4NCmLTXYN = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return T9UNCjaJCTh;
		}
		[CompilerGenerated]
		set
		{
			T9UNCjaJCTh = value;
		}
	}

	public double L
	{
		[CompilerGenerated]
		get
		{
			return z78NCNPogSA;
		}
		[CompilerGenerated]
		set
		{
			z78NCNPogSA = value;
		}
	}

	public double t
	{
		[CompilerGenerated]
		get
		{
			return TyyNCcOMM0m;
		}
		[CompilerGenerated]
		set
		{
			TyyNCcOMM0m = value;
		}
	}

	public double L_top
	{
		[CompilerGenerated]
		get
		{
			return TkDNCTlPAtV;
		}
		[CompilerGenerated]
		set
		{
			TkDNCTlPAtV = value;
		}
	}

	public double t_top
	{
		[CompilerGenerated]
		get
		{
			return bxuNC3W2SEd;
		}
		[CompilerGenerated]
		set
		{
			bxuNC3W2SEd = value;
		}
	}

	public double Angle
	{
		[CompilerGenerated]
		get
		{
			return BcmNCZcqDWk;
		}
		[CompilerGenerated]
		set
		{
			BcmNCZcqDWk = value;
		}
	}

	public string Mat
	{
		[CompilerGenerated]
		get
		{
			return LTdNCPOoad7;
		}
		[CompilerGenerated]
		set
		{
			LTdNCPOoad7 = value;
		}
	}

	public int NArea
	{
		[CompilerGenerated]
		get
		{
			return vxVNCRJs1b6;
		}
		[CompilerGenerated]
		set
		{
			vxVNCRJs1b6 = value;
		}
	}

	public int NLine
	{
		[CompilerGenerated]
		get
		{
			return o7kNCJkpiNt;
		}
		[CompilerGenerated]
		set
		{
			o7kNCJkpiNt = value;
		}
	}

	public bool Uniform
	{
		get
		{
			if (Math.Abs(L - L_top) >= 1E-06)
			{
				return false;
			}
			return Math.Abs(t - t_top) < 1E-06;
		}
	}

	public string Grade
	{
		get
		{
			if (!string.IsNullOrEmpty(Mat))
			{
				Match match = Regex.Match(Mat, "B\\s*(\\d{2,3})");
				if (match.Success)
				{
					return $"B{int.Parse(match.Groups[1].Value)}";
				}
				return null;
			}
			return null;
		}
	}

	internal static bool uWEIUg6qZbUUmJDOM2fS()
	{
		return ckGoGk6q324iuvOjdMX0 == null;
	}
}
