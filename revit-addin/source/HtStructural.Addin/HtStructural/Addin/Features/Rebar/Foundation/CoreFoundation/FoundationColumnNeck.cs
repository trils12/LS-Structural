using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationColumnNeck
{
	[CompilerGenerated]
	private ElementId j7gnSewgBNK = ElementId.InvalidElementId;

	[CompilerGenerated]
	private bool hUmnSlCSrhQ;

	[CompilerGenerated]
	private string yqFnSMhjIBq = "C1";

	[CompilerGenerated]
	private double nAvnS9hcU5v;

	[CompilerGenerated]
	private double hwVnSxlM5dL;

	[CompilerGenerated]
	private double IWQnSmZjwjs = 300.0;

	[CompilerGenerated]
	private double bWUnSjmH2tq = 400.0;

	[CompilerGenerated]
	private double obonSNZhb4g = 850.0;

	[CompilerGenerated]
	private double S7qnScwkC5g = 25.0;

	[CompilerGenerated]
	private int KAEnSTPF9tN = 2;

	[CompilerGenerated]
	private int k17nS333qnn = 3;

	[CompilerGenerated]
	private double xnTnSZDeM60 = 20.0;

	[CompilerGenerated]
	private double Tm4nSPZ82yt = 6.0;

	[CompilerGenerated]
	private double pclnSRnub7D = 100.0;

	[CompilerGenerated]
	private double tF0nSJU0iwO = 40.0;

	[CompilerGenerated]
	private string SW9nSDDB6Pc = "";

	[CompilerGenerated]
	private string sRfnSbpdg4d = "MacDinh";

	[CompilerGenerated]
	private List<(double, double)> YrsnSvxLtPH = new List<(double, double)>();

	internal static object otLZXehYZ3oQ1Smf0uC6;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return j7gnSewgBNK;
		}
		[CompilerGenerated]
		set
		{
			j7gnSewgBNK = value;
		}
	}

	public bool IsWall
	{
		[CompilerGenerated]
		get
		{
			return hUmnSlCSrhQ;
		}
		[CompilerGenerated]
		set
		{
			hUmnSlCSrhQ = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return yqFnSMhjIBq;
		}
		[CompilerGenerated]
		set
		{
			yqFnSMhjIBq = value;
		}
	}

	public double CenterXMm
	{
		[CompilerGenerated]
		get
		{
			return nAvnS9hcU5v;
		}
		[CompilerGenerated]
		set
		{
			nAvnS9hcU5v = value;
		}
	}

	public double CenterYMm
	{
		[CompilerGenerated]
		get
		{
			return hwVnSxlM5dL;
		}
		[CompilerGenerated]
		set
		{
			hwVnSxlM5dL = value;
		}
	}

	public double WidthXMm
	{
		[CompilerGenerated]
		get
		{
			return IWQnSmZjwjs;
		}
		[CompilerGenerated]
		set
		{
			IWQnSmZjwjs = value;
		}
	}

	public double WidthYMm
	{
		[CompilerGenerated]
		get
		{
			return bWUnSjmH2tq;
		}
		[CompilerGenerated]
		set
		{
			bWUnSjmH2tq = value;
		}
	}

	public double NeckHeightMm
	{
		[CompilerGenerated]
		get
		{
			return obonSNZhb4g;
		}
		[CompilerGenerated]
		set
		{
			obonSNZhb4g = value;
		}
	}

	public double CoverMm
	{
		[CompilerGenerated]
		get
		{
			return S7qnScwkC5g;
		}
		[CompilerGenerated]
		set
		{
			S7qnScwkC5g = value;
		}
	}

	public int BarsCountB
	{
		[CompilerGenerated]
		get
		{
			return KAEnSTPF9tN;
		}
		[CompilerGenerated]
		set
		{
			KAEnSTPF9tN = value;
		}
	}

	public int BarsCountH
	{
		[CompilerGenerated]
		get
		{
			return k17nS333qnn;
		}
		[CompilerGenerated]
		set
		{
			k17nS333qnn = value;
		}
	}

	public double MainBarDiaMm
	{
		[CompilerGenerated]
		get
		{
			return xnTnSZDeM60;
		}
		[CompilerGenerated]
		set
		{
			xnTnSZDeM60 = value;
		}
	}

	public double StirrupDiaMm
	{
		[CompilerGenerated]
		get
		{
			return Tm4nSPZ82yt;
		}
		[CompilerGenerated]
		set
		{
			Tm4nSPZ82yt = value;
		}
	}

	public double StirrupSpacingMm
	{
		[CompilerGenerated]
		get
		{
			return pclnSRnub7D;
		}
		[CompilerGenerated]
		set
		{
			pclnSRnub7D = value;
		}
	}

	public double LapMultiplier
	{
		[CompilerGenerated]
		get
		{
			return tF0nSJU0iwO;
		}
		[CompilerGenerated]
		set
		{
			tF0nSJU0iwO = value;
		}
	}

	public string SubStirrupSpec
	{
		[CompilerGenerated]
		get
		{
			return SW9nSDDB6Pc;
		}
		[CompilerGenerated]
		set
		{
			SW9nSDDB6Pc = value;
		}
	}

	public string RebarSource
	{
		[CompilerGenerated]
		get
		{
			return sRfnSbpdg4d;
		}
		[CompilerGenerated]
		set
		{
			sRfnSbpdg4d = value;
		}
	}

	public int BarsAlongX
	{
		get
		{
			if (!(WidthXMm > WidthYMm))
			{
				return Math.Max(2, BarsCountB);
			}
			return Math.Max(2, BarsCountH);
		}
	}

	public int BarsAlongY
	{
		get
		{
			if (!(WidthYMm >= WidthXMm))
			{
				return Math.Max(2, BarsCountB);
			}
			return Math.Max(2, BarsCountH);
		}
	}

	public int TotalMainBars => Math.Max(4, 2 * Math.Max(2, BarsCountB) + 2 * Math.Max(0, Math.Max(2, BarsCountH) - 2));

	public List<(double X, double Y)> OutlineVertices
	{
		[CompilerGenerated]
		get
		{
			return YrsnSvxLtPH;
		}
		[CompilerGenerated]
		set
		{
			YrsnSvxLtPH = value;
		}
	}

	internal static bool stP3wyhYPAOc8RkDWgfA()
	{
		return otLZXehYZ3oQ1Smf0uC6 == null;
	}
}
