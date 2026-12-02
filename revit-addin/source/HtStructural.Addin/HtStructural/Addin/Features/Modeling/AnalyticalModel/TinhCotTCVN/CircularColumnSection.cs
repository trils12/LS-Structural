using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class CircularColumnSection
{
	[CompilerGenerated]
	private double wLVmU416fq4 = 600.0;

	[CompilerGenerated]
	private double qkEmUodYlJw = 30.0;

	[CompilerGenerated]
	private double JIjmUkZ6X7v = 8.0;

	[CompilerGenerated]
	private double nVAmUAWbnjf = 20.0;

	[CompilerGenerated]
	private int h8jmUFD5LCD = 8;

	[CompilerGenerated]
	private double GCrmUYbTmY5 = 7800.0;

	[CompilerGenerated]
	private double eqjmUd4bckU = 0.7;

	[CompilerGenerated]
	private ConcreteGrade CujmUpmfwgl = ConcreteGrade.B25;

	[CompilerGenerated]
	private RebarGrade Ya2mUtwmlnx = RebarGrade.CB400V;

	[CompilerGenerated]
	private double uWXmUz92rbA = 0.85;

	[CompilerGenerated]
	private bool hAnmLVq269U;

	[CompilerGenerated]
	private double uZumLnpUlYs = 2.0;

	[CompilerGenerated]
	private bool s3BmLsaS0DU;

	private static object WRB2jp6RmQ7xfFxTC1rN;

	public double D
	{
		[CompilerGenerated]
		get
		{
			return wLVmU416fq4;
		}
		[CompilerGenerated]
		set
		{
			wLVmU416fq4 = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return qkEmUodYlJw;
		}
		[CompilerGenerated]
		set
		{
			qkEmUodYlJw = value;
		}
	}

	public double StirrupDiameter
	{
		[CompilerGenerated]
		get
		{
			return JIjmUkZ6X7v;
		}
		[CompilerGenerated]
		set
		{
			JIjmUkZ6X7v = value;
		}
	}

	public double BarDiameter
	{
		[CompilerGenerated]
		get
		{
			return nVAmUAWbnjf;
		}
		[CompilerGenerated]
		set
		{
			nVAmUAWbnjf = value;
		}
	}

	public int BarCount
	{
		[CompilerGenerated]
		get
		{
			return h8jmUFD5LCD;
		}
		[CompilerGenerated]
		set
		{
			h8jmUFD5LCD = value;
		}
	}

	public double R => D / 2.0;

	public double Rs_circle => R - Cover - StirrupDiameter - BarDiameter / 2.0;

	public double D0 => R + Rs_circle;

	public double Ag => Math.PI * R * R;

	public double SingleBarArea => Math.PI * BarDiameter * BarDiameter / 4.0;

	public double TotalSteelArea => (double)BarCount * SingleBarArea;

	public double SteelRatio => TotalSteelArea / Ag * 100.0;

	public double ColumnHeight
	{
		[CompilerGenerated]
		get
		{
			return GCrmUYbTmY5;
		}
		[CompilerGenerated]
		set
		{
			GCrmUYbTmY5 = value;
		}
	}

	public double Psi
	{
		[CompilerGenerated]
		get
		{
			return eqjmUd4bckU;
		}
		[CompilerGenerated]
		set
		{
			eqjmUd4bckU = value;
		}
	}

	public ConcreteGrade ConcreteGrade
	{
		[CompilerGenerated]
		get
		{
			return CujmUpmfwgl;
		}
		[CompilerGenerated]
		set
		{
			CujmUpmfwgl = value;
		}
	}

	public RebarGrade RebarGrade
	{
		[CompilerGenerated]
		get
		{
			return Ya2mUtwmlnx;
		}
		[CompilerGenerated]
		set
		{
			Ya2mUtwmlnx = value;
		}
	}

	public double GammaB
	{
		[CompilerGenerated]
		get
		{
			return uWXmUz92rbA;
		}
		[CompilerGenerated]
		set
		{
			uWXmUz92rbA = value;
		}
	}

	public bool UseCustomPhiL
	{
		[CompilerGenerated]
		get
		{
			return hAnmLVq269U;
		}
		[CompilerGenerated]
		set
		{
			hAnmLVq269U = value;
		}
	}

	public double CustomPhiLValue
	{
		[CompilerGenerated]
		get
		{
			return uZumLnpUlYs;
		}
		[CompilerGenerated]
		set
		{
			uZumLnpUlYs = value;
		}
	}

	public bool SeismicMinRatio
	{
		[CompilerGenerated]
		get
		{
			return s3BmLsaS0DU;
		}
		[CompilerGenerated]
		set
		{
			s3BmLsaS0DU = value;
		}
	}

	internal static bool fJAI7u6RjhojopZAcmEu()
	{
		return WRB2jp6RmQ7xfFxTC1rN == null;
	}
}
