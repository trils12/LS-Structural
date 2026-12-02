using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class RectColumnSection
{
	[CompilerGenerated]
	private double aiHmNlg5V3X = 600.0;

	[CompilerGenerated]
	private double ETWmNMHapKW = 300.0;

	[CompilerGenerated]
	private double S7TmN9Yiwln = 30.0;

	[CompilerGenerated]
	private double zgsmNxWRCIU = 20.0;

	[CompilerGenerated]
	private int rYQmNmg1ShS = 3;

	[CompilerGenerated]
	private int nQEmNj04uHu = 4;

	[CompilerGenerated]
	private double RRAmNNVNjIW = 7800.0;

	[CompilerGenerated]
	private double b9tmNcB2YBS = 0.7;

	[CompilerGenerated]
	private double A1hmNTs21vS = 0.7;

	[CompilerGenerated]
	private ConcreteGrade XoXmN3BliUU = ConcreteGrade.B25;

	[CompilerGenerated]
	private RebarGrade UGxmNZoyuP6 = RebarGrade.CB400V;

	[CompilerGenerated]
	private RebarGrade dyImNPDUrMM;

	[CompilerGenerated]
	private double g5umNROTh22 = 0.85;

	[CompilerGenerated]
	private bool bBMmNJTRm47;

	[CompilerGenerated]
	private double Un9mND45M3G = 2.0;

	internal static object idqQrE6JoPDpE7YKN1Ux;

	public double Cx
	{
		[CompilerGenerated]
		get
		{
			return aiHmNlg5V3X;
		}
		[CompilerGenerated]
		set
		{
			aiHmNlg5V3X = value;
		}
	}

	public double Cy
	{
		[CompilerGenerated]
		get
		{
			return ETWmNMHapKW;
		}
		[CompilerGenerated]
		set
		{
			ETWmNMHapKW = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return S7TmN9Yiwln;
		}
		[CompilerGenerated]
		set
		{
			S7TmN9Yiwln = value;
		}
	}

	public double BarDiameter
	{
		[CompilerGenerated]
		get
		{
			return zgsmNxWRCIU;
		}
		[CompilerGenerated]
		set
		{
			zgsmNxWRCIU = value;
		}
	}

	public int Nx
	{
		[CompilerGenerated]
		get
		{
			return rYQmNmg1ShS;
		}
		[CompilerGenerated]
		set
		{
			rYQmNmg1ShS = value;
		}
	}

	public int Ny
	{
		[CompilerGenerated]
		get
		{
			return nQEmNj04uHu;
		}
		[CompilerGenerated]
		set
		{
			nQEmNj04uHu = value;
		}
	}

	public int TotalBars => 2 * (Nx + Ny) - 4;

	public double SingleBarArea => Math.PI * BarDiameter * BarDiameter / 4.0;

	public double TotalSteelArea => (double)TotalBars * SingleBarArea;

	public double SteelRatio => TotalSteelArea / (Cx * Cy) * 100.0;

	public double ColumnHeight
	{
		[CompilerGenerated]
		get
		{
			return RRAmNNVNjIW;
		}
		[CompilerGenerated]
		set
		{
			RRAmNNVNjIW = value;
		}
	}

	public double PsiX
	{
		[CompilerGenerated]
		get
		{
			return b9tmNcB2YBS;
		}
		[CompilerGenerated]
		set
		{
			b9tmNcB2YBS = value;
		}
	}

	public double PsiY
	{
		[CompilerGenerated]
		get
		{
			return A1hmNTs21vS;
		}
		[CompilerGenerated]
		set
		{
			A1hmNTs21vS = value;
		}
	}

	public ConcreteGrade ConcreteGrade
	{
		[CompilerGenerated]
		get
		{
			return XoXmN3BliUU;
		}
		[CompilerGenerated]
		set
		{
			XoXmN3BliUU = value;
		}
	}

	public RebarGrade RebarGrade
	{
		[CompilerGenerated]
		get
		{
			return UGxmNZoyuP6;
		}
		[CompilerGenerated]
		set
		{
			UGxmNZoyuP6 = value;
		}
	}

	public RebarGrade StirrupGrade
	{
		[CompilerGenerated]
		get
		{
			return dyImNPDUrMM;
		}
		[CompilerGenerated]
		set
		{
			dyImNPDUrMM = value;
		}
	}

	public double GammaB
	{
		[CompilerGenerated]
		get
		{
			return g5umNROTh22;
		}
		[CompilerGenerated]
		set
		{
			g5umNROTh22 = value;
		}
	}

	public bool UseCustomPhiL
	{
		[CompilerGenerated]
		get
		{
			return bBMmNJTRm47;
		}
		[CompilerGenerated]
		set
		{
			bBMmNJTRm47 = value;
		}
	}

	public double CustomPhiLValue
	{
		[CompilerGenerated]
		get
		{
			return Un9mND45M3G;
		}
		[CompilerGenerated]
		set
		{
			Un9mND45M3G = value;
		}
	}

	internal static bool JybbKw6JkJEbG4pOfn4s()
	{
		return idqQrE6JoPDpE7YKN1Ux == null;
	}
}
