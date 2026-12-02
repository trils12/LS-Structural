using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class CircularColumnComboForce
{
	[CompilerGenerated]
	private string EY4mLMtnmnb;

	[CompilerGenerated]
	private double RGEmL9Qv64u;

	[CompilerGenerated]
	private double b3emLxDkWDp;

	[CompilerGenerated]
	private double g7gmLmAL9dL;

	[CompilerGenerated]
	private double d34mLjL2ygV;

	[CompilerGenerated]
	private double KBImLN8Aju3;

	[CompilerGenerated]
	private double wNlmLcDrF07;

	[CompilerGenerated]
	private double pX8mLTooAu5 = 1.0;

	internal static object XDQWtf6RZkOZxxOu5CUT;

	public string Combo
	{
		[CompilerGenerated]
		get
		{
			return EY4mLMtnmnb;
		}
		[CompilerGenerated]
		set
		{
			EY4mLMtnmnb = value;
		}
	}

	public double Station
	{
		[CompilerGenerated]
		get
		{
			return RGEmL9Qv64u;
		}
		[CompilerGenerated]
		set
		{
			RGEmL9Qv64u = value;
		}
	}

	public double P_kN
	{
		[CompilerGenerated]
		get
		{
			return b3emLxDkWDp;
		}
		[CompilerGenerated]
		set
		{
			b3emLxDkWDp = value;
		}
	}

	public double V2_kN
	{
		[CompilerGenerated]
		get
		{
			return g7gmLmAL9dL;
		}
		[CompilerGenerated]
		set
		{
			g7gmLmAL9dL = value;
		}
	}

	public double V3_kN
	{
		[CompilerGenerated]
		get
		{
			return d34mLjL2ygV;
		}
		[CompilerGenerated]
		set
		{
			d34mLjL2ygV = value;
		}
	}

	public double M22_kNm
	{
		[CompilerGenerated]
		get
		{
			return KBImLN8Aju3;
		}
		[CompilerGenerated]
		set
		{
			KBImLN8Aju3 = value;
		}
	}

	public double M33_kNm
	{
		[CompilerGenerated]
		get
		{
			return wNlmLcDrF07;
		}
		[CompilerGenerated]
		set
		{
			wNlmLcDrF07 = value;
		}
	}

	public double Ratio_ML
	{
		[CompilerGenerated]
		get
		{
			return pX8mLTooAu5;
		}
		[CompilerGenerated]
		set
		{
			pX8mLTooAu5 = value;
		}
	}

	public double M_total_kNm => Math.Sqrt(M22_kNm * M22_kNm + M33_kNm * M33_kNm);

	internal static bool mOmsI46RPRW8aq0FF5Nw()
	{
		return XDQWtf6RZkOZxxOu5CUT == null;
	}
}
