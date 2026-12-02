using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class DiscretizedSection
{
	[CompilerGenerated]
	private double[] XYvNUgXwGNF;

	[CompilerGenerated]
	private double[] ybQNUafY7AZ;

	[CompilerGenerated]
	private double[] fLPNUKtYbVM;

	[CompilerGenerated]
	private double[] txrNUEZZIka;

	[CompilerGenerated]
	private double[] WRrNU4gkUqs;

	[CompilerGenerated]
	private double[] td4NUo1C34O;

	[CompilerGenerated]
	private double[] FulNUkc0i0n;

	[CompilerGenerated]
	private double[] pS4NUAHiT3D;

	[CompilerGenerated]
	private double jt1NUFisXyo;

	[CompilerGenerated]
	private double sPQNUYQVa1Z;

	[CompilerGenerated]
	private double W9TNUdi4mx3;

	[CompilerGenerated]
	private double N9RNUpnsulY;

	[CompilerGenerated]
	private List<List<(double, double)>> qntNUt2XKkt = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<List<(double, double)>> gqBNUzvhVGm = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<SectionEdge> eAsNLVjjN62 = new List<SectionEdge>();

	internal static object TPnGQ86OFJAfCE17374V;

	public double[] Cx
	{
		[CompilerGenerated]
		get
		{
			return XYvNUgXwGNF;
		}
		[CompilerGenerated]
		set
		{
			XYvNUgXwGNF = value;
		}
	}

	public double[] Cy
	{
		[CompilerGenerated]
		get
		{
			return ybQNUafY7AZ;
		}
		[CompilerGenerated]
		set
		{
			ybQNUafY7AZ = value;
		}
	}

	public double[] Ca
	{
		[CompilerGenerated]
		get
		{
			return fLPNUKtYbVM;
		}
		[CompilerGenerated]
		set
		{
			fLPNUKtYbVM = value;
		}
	}

	public double[] CIx
	{
		[CompilerGenerated]
		get
		{
			return txrNUEZZIka;
		}
		[CompilerGenerated]
		set
		{
			txrNUEZZIka = value;
		}
	}

	public double[] CIy
	{
		[CompilerGenerated]
		get
		{
			return WRrNU4gkUqs;
		}
		[CompilerGenerated]
		set
		{
			WRrNU4gkUqs = value;
		}
	}

	public double[] Sx
	{
		[CompilerGenerated]
		get
		{
			return td4NUo1C34O;
		}
		[CompilerGenerated]
		set
		{
			td4NUo1C34O = value;
		}
	}

	public double[] Sy
	{
		[CompilerGenerated]
		get
		{
			return FulNUkc0i0n;
		}
		[CompilerGenerated]
		set
		{
			FulNUkc0i0n = value;
		}
	}

	public double[] Sa
	{
		[CompilerGenerated]
		get
		{
			return pS4NUAHiT3D;
		}
		[CompilerGenerated]
		set
		{
			pS4NUAHiT3D = value;
		}
	}

	public double Xc
	{
		[CompilerGenerated]
		get
		{
			return jt1NUFisXyo;
		}
		[CompilerGenerated]
		set
		{
			jt1NUFisXyo = value;
		}
	}

	public double Yc
	{
		[CompilerGenerated]
		get
		{
			return sPQNUYQVa1Z;
		}
		[CompilerGenerated]
		set
		{
			sPQNUYQVa1Z = value;
		}
	}

	public double Ag
	{
		[CompilerGenerated]
		get
		{
			return W9TNUdi4mx3;
		}
		[CompilerGenerated]
		set
		{
			W9TNUdi4mx3 = value;
		}
	}

	public double As
	{
		[CompilerGenerated]
		get
		{
			return N9RNUpnsulY;
		}
		[CompilerGenerated]
		set
		{
			N9RNUpnsulY = value;
		}
	}

	public List<List<(double X, double Y)>> Outlines
	{
		[CompilerGenerated]
		get
		{
			return qntNUt2XKkt;
		}
		[CompilerGenerated]
		set
		{
			qntNUt2XKkt = value;
		}
	}

	public List<List<(double X, double Y)>> Holes
	{
		[CompilerGenerated]
		get
		{
			return gqBNUzvhVGm;
		}
		[CompilerGenerated]
		set
		{
			gqBNUzvhVGm = value;
		}
	}

	public List<SectionEdge> SpacingEdges
	{
		[CompilerGenerated]
		get
		{
			return eAsNLVjjN62;
		}
		[CompilerGenerated]
		set
		{
			eAsNLVjjN62 = value;
		}
	}

	public int NCells => Cx?.Length ?? 0;

	public double Rho
	{
		get
		{
			if (!(Ag <= 0.0))
			{
				return As / Ag;
			}
			return 0.0;
		}
	}

	public double URef
	{
		get
		{
			if (Outlines == null || !Outlines.Any((List<(double X, double Y)> o) => o.Count > 0))
			{
				if (Cx != null && Cx.Length != 0)
				{
					double num = 0.0;
					for (int num2 = 0; num2 < Cx.Length; num2++)
					{
						double num3 = Math.Sqrt(Cx[num2] * Cx[num2] + Cy[num2] * Cy[num2]);
						if (!(num3 <= num))
						{
							num = num3;
						}
					}
					if (!(num > 0.0))
					{
						return 1.0;
					}
					return num;
				}
				return 1.0;
			}
			return Math.Max(Outlines.SelectMany((List<(double X, double Y)> o) => o).Max(((double X, double Y) p) => Math.Sqrt(p.X * p.X + p.Y * p.Y)), 1E-12);
		}
	}

	internal static bool ARhmRA6OYCVUe3SbHVYK()
	{
		return TPnGQ86OFJAfCE17374V == null;
	}
}
