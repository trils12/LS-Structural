using System;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemSectionProperties
{
	public double E;

	public double Nu;

	public double A;

	public double wMcNSRbV6Mc;

	public double VAmNSJx4uZF;

	public double w6vNSD2bTo0;

	public double J8oNSb60Vdb;

	public double g3vNSvF7f4u;

	public double nlHNSBTvD6L;

	private static object sLcXbr6F3TDkHYmSyw0V;

	public double G => E / (2.0 * (1.0 + Nu));

	public void Validate(string name)
	{
		if (new double[9] { E, A, wMcNSRbV6Mc, VAmNSJx4uZF, w6vNSD2bTo0, Nu, J8oNSb60Vdb, g3vNSvF7f4u, nlHNSBTvD6L }.Any((double v) => double.IsNaN(v) || double.IsInfinity(v)) || E <= 0.0 || !(A > 0.0) || !(wMcNSRbV6Mc > 0.0) || !(VAmNSJx4uZF > 0.0) || !(w6vNSD2bTo0 > 0.0) || !(Nu > -1.0) || !(Nu < 0.5) || !(J8oNSb60Vdb >= 0.0) || !(g3vNSvF7f4u >= 0.0) || !(nlHNSBTvD6L >= 0.0))
		{
			throw new InvalidOperationException("Tiết diện/vật liệu không hợp lệ: " + name + ".");
		}
	}

	public static FemSectionProperties Rectangle(double b, double h, double e, double nu, double density)
	{
		double num = Math.Max(b, h);
		double num2 = Math.Min(b, h);
		return new FemSectionProperties
		{
			A = b * h,
			wMcNSRbV6Mc = h * b * b * b / 12.0,
			VAmNSJx4uZF = b * h * h * h / 12.0,
			w6vNSD2bTo0 = num * num2 * num2 * num2 * (1.0 / 3.0 - 0.21 * num2 / num * (1.0 - Math.Pow(num2 / num, 4.0) / 12.0)),
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 5.0 / 6.0 * b * h,
			nlHNSBTvD6L = 5.0 / 6.0 * b * h
		};
	}

	public static FemSectionProperties nAxNSZMl7dp(double double_6, double double_7, double double_8, double double_9, double double_10)
	{
		double num = Math.Max(double_6, double_7);
		double num2 = Math.Min(double_6, double_7);
		return new FemSectionProperties
		{
			A = double_6 * double_7,
			wMcNSRbV6Mc = double_6 * Math.Pow(double_7, 3.0) / 12.0,
			VAmNSJx4uZF = double_7 * Math.Pow(double_6, 3.0) / 12.0,
			w6vNSD2bTo0 = num * num2 * num2 * num2 * (1.0 / 3.0 - 0.21 * num2 / num * (1.0 - Math.Pow(num2 / num, 4.0) / 12.0)),
			E = double_8,
			Nu = double_9,
			J8oNSb60Vdb = double_10,
			g3vNSvF7f4u = 5.0 / 6.0 * double_6 * double_7,
			nlHNSBTvD6L = 5.0 / 6.0 * double_6 * double_7
		};
	}

	public static FemSectionProperties Circle(double d, double e, double nu, double density)
	{
		double num = d / 2.0;
		double num2 = Math.PI * num * num;
		double vAmNSJx4uZF = Math.PI * Math.Pow(d, 4.0) / 64.0;
		double num3 = Math.PI * Math.Pow(d, 4.0) / 32.0;
		return new FemSectionProperties
		{
			A = num2,
			wMcNSRbV6Mc = vAmNSJx4uZF,
			VAmNSJx4uZF = vAmNSJx4uZF,
			w6vNSD2bTo0 = num3,
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 0.9 * num2,
			nlHNSBTvD6L = 0.9 * num2
		};
	}

	public static FemSectionProperties SteelPipe(double d, double t, double e, double nu, double density)
	{
		double num = Math.Max(0.001, d - 2.0 * t);
		double num2 = Math.PI * (d * d - num * num) / 4.0;
		double num3 = Math.PI * (Math.Pow(d, 4.0) - Math.Pow(num, 4.0)) / 64.0;
		double num4 = 2.0 * num3;
		return new FemSectionProperties
		{
			A = num2,
			wMcNSRbV6Mc = num3,
			VAmNSJx4uZF = num3,
			w6vNSD2bTo0 = num4,
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 0.5 * num2,
			nlHNSBTvD6L = 0.5 * num2
		};
	}

	public static FemSectionProperties SteelBox(double h, double b, double tf, double tw, double e, double nu, double density)
	{
		double num = Math.Max(0.001, h - 2.0 * tf);
		double num2 = Math.Max(0.001, b - 2.0 * tw);
		double a = Math.Max(1E-06, b * h - num2 * num);
		double vAmNSJx4uZF = Math.Max(1E-09, (b * Math.Pow(h, 3.0) - num2 * Math.Pow(num, 3.0)) / 12.0);
		double num3 = Math.Max(1E-09, (h * Math.Pow(b, 3.0) - num * Math.Pow(num2, 3.0)) / 12.0);
		double num4 = (b - tw) * (h - tf);
		double num5 = 2.0 * (b - tw) / tf + 2.0 * (h - tf) / tw;
		double num6 = ((num5 <= 0.0) ? 1E-09 : (4.0 * num4 * num4 / num5));
		return new FemSectionProperties
		{
			A = a,
			wMcNSRbV6Mc = num3,
			VAmNSJx4uZF = vAmNSJx4uZF,
			w6vNSD2bTo0 = num6,
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 2.0 * b * tf,
			nlHNSBTvD6L = 2.0 * h * tw
		};
	}

	public static FemSectionProperties SteelI(double h, double b, double tf, double tw, double e, double nu, double density)
	{
		double num = Math.Max(0.001, h - 2.0 * tf);
		double a = Math.Max(1E-06, 2.0 * b * tf + num * tw);
		double vAmNSJx4uZF = Math.Max(1E-09, (b * Math.Pow(h, 3.0) - (b - tw) * Math.Pow(num, 3.0)) / 12.0);
		double num2 = Math.Max(1E-09, (2.0 * tf * Math.Pow(b, 3.0) + num * Math.Pow(tw, 3.0)) / 12.0);
		double num3 = (2.0 * b * Math.Pow(tf, 3.0) + num * Math.Pow(tw, 3.0)) / 3.0;
		return new FemSectionProperties
		{
			A = a,
			wMcNSRbV6Mc = num2,
			VAmNSJx4uZF = vAmNSJx4uZF,
			w6vNSD2bTo0 = num3,
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 5.0 / 6.0 * (2.0 * b * tf),
			nlHNSBTvD6L = h * tw
		};
	}

	public static FemSectionProperties SteelChannel(double h, double b, double tf, double tw, double e, double nu, double density)
	{
		double num = Math.Max(0.001, h - 2.0 * tf);
		double num2 = Math.Max(1E-06, 2.0 * b * tf + num * tw);
		double vAmNSJx4uZF = Math.Max(1E-09, (b * Math.Pow(h, 3.0) - (b - tw) * Math.Pow(num, 3.0)) / 12.0);
		double num3 = (2.0 * (b * tf * (b / 2.0)) + num * tw * (tw / 2.0)) / num2;
		double val = 2.0 * (tf * Math.Pow(b, 3.0) / 12.0 + b * tf * Math.Pow(b / 2.0 - num3, 2.0)) + num * Math.Pow(tw, 3.0) / 12.0 + num * tw * Math.Pow(num3 - tw / 2.0, 2.0);
		double num4 = (2.0 * b * Math.Pow(tf, 3.0) + num * Math.Pow(tw, 3.0)) / 3.0;
		return new FemSectionProperties
		{
			A = num2,
			wMcNSRbV6Mc = Math.Max(1E-09, val),
			VAmNSJx4uZF = vAmNSJx4uZF,
			w6vNSD2bTo0 = num4,
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 5.0 / 6.0 * (2.0 * b * tf),
			nlHNSBTvD6L = h * tw
		};
	}

	public static FemSectionProperties SteelAngle(double h, double b, double t, double e, double nu, double density)
	{
		double num = Math.Max(1E-06, (h + b - t) * t);
		double num2 = (h * t * (h / 2.0) + (b - t) * t * (t / 2.0)) / num;
		double num3 = (b * t * (b / 2.0) + (h - t) * t * (t / 2.0)) / num;
		double val = t * Math.Pow(h, 3.0) / 12.0 + h * t * Math.Pow(h / 2.0 - num2, 2.0) + (b - t) * Math.Pow(t, 3.0) / 12.0 + (b - t) * t * Math.Pow(num2 - t / 2.0, 2.0);
		double val2 = t * Math.Pow(b, 3.0) / 12.0 + b * t * Math.Pow(b / 2.0 - num3, 2.0) + (h - t) * Math.Pow(t, 3.0) / 12.0 + (h - t) * t * Math.Pow(num3 - t / 2.0, 2.0);
		double num4 = (h + b - t) * Math.Pow(t, 3.0) / 3.0;
		return new FemSectionProperties
		{
			A = num,
			wMcNSRbV6Mc = Math.Max(1E-09, val2),
			VAmNSJx4uZF = Math.Max(1E-09, val),
			w6vNSD2bTo0 = num4,
			E = e,
			Nu = nu,
			J8oNSb60Vdb = density,
			g3vNSvF7f4u = 5.0 / 6.0 * b * t,
			nlHNSBTvD6L = 5.0 / 6.0 * h * t
		};
	}

	public static FemSectionProperties AsUNSPNAsY6(HtSectionCatalogItem htSectionCatalogItem_0, double double_6, double double_7, double double_8)
	{
		if (htSectionCatalogItem_0 != null)
		{
			return new FemSectionProperties
			{
				A = Math.Max(1E-06, htSectionCatalogItem_0.AreaA),
				wMcNSRbV6Mc = Math.Max(1E-09, htSectionCatalogItem_0.InertiaI2),
				VAmNSJx4uZF = Math.Max(1E-09, htSectionCatalogItem_0.InertiaI3),
				w6vNSD2bTo0 = Math.Max(1E-09, htSectionCatalogItem_0.TorsionJ),
				g3vNSvF7f4u = Math.Max(1E-06, htSectionCatalogItem_0.ShearAreaAv2),
				nlHNSBTvD6L = Math.Max(1E-06, htSectionCatalogItem_0.ShearAreaAv3),
				E = double_6,
				Nu = double_7,
				J8oNSb60Vdb = double_8
			};
		}
		return Rectangle(0.22, 0.4, double_6, double_7, double_8);
	}

	internal static bool Hq3GIL6FZUpamvg1GB2i()
	{
		return sLcXbr6F3TDkHYmSyw0V == null;
	}
}
