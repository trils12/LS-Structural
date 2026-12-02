using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Media3D;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

internal class ColumnInteractionCalculator
{
	public class CvARUsG2HcI8ybmZHwhc
	{
		[CompilerGenerated]
		private double lvVG2Usdshr;

		[CompilerGenerated]
		private double PFrG2L4lGwk;

		[CompilerGenerated]
		private double y1QG2COOmhG;

		[CompilerGenerated]
		private double MN2G2idA6iT;

		private static object rIuS2aIpHcggaGUaWhRm;

		public double X
		{
			[CompilerGenerated]
			get
			{
				return lvVG2Usdshr;
			}
			[CompilerGenerated]
			set
			{
				lvVG2Usdshr = value;
			}
		}

		public double Y
		{
			[CompilerGenerated]
			get
			{
				return PFrG2L4lGwk;
			}
			[CompilerGenerated]
			set
			{
				PFrG2L4lGwk = value;
			}
		}

		public double Area
		{
			[CompilerGenerated]
			get
			{
				return y1QG2COOmhG;
			}
			[CompilerGenerated]
			set
			{
				y1QG2COOmhG = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return MN2G2idA6iT;
			}
			[CompilerGenerated]
			set
			{
				MN2G2idA6iT = value;
			}
		}

		internal static bool mGURsTIpUdwhkk8sFfLP()
		{
			return rIuS2aIpHcggaGUaWhRm == null;
		}
	}

	[CompilerGenerated]
	private double XeANEVquKow = 300.0;

	[CompilerGenerated]
	private double qG0NEn7Wdw2 = 300.0;

	[CompilerGenerated]
	private double BFHNEsCwNJr = 30.0;

	[CompilerGenerated]
	private double JSYNEHGaHTQ = 14.5;

	[CompilerGenerated]
	private double msQNEUmdN8E = 0.85;

	[CompilerGenerated]
	private double bTDNELwa37C = 30000.0;

	[CompilerGenerated]
	private double t38NECxXOaR = 350.0;

	[CompilerGenerated]
	private double oHHNEiJtb7n = 200000.0;

	[CompilerGenerated]
	private double q53NEeUjH1d = 804.0;

	[CompilerGenerated]
	private int pEsNElWRdlY = 2;

	[CompilerGenerated]
	private int fnfNEMQ3c1I = 2;

	[CompilerGenerated]
	private double TjNNE9WLYwp = 16.0;

	[CompilerGenerated]
	private double DNRNExkw5Su;

	[CompilerGenerated]
	private double Xm7NEmlGIvl;

	[CompilerGenerated]
	private double VPeNEjfWFSG;

	[CompilerGenerated]
	private double GvJNENJpQRf;

	[CompilerGenerated]
	private double fcANEcTLNJM;

	[CompilerGenerated]
	private double MfKNETL3XPQ;

	[CompilerGenerated]
	private double C9CNE3SJapU;

	private readonly List<CvARUsG2HcI8ybmZHwhc> CKQNEZY0tfj = new List<CvARUsG2HcI8ybmZHwhc>();

	private readonly List<(double, double)> FLSNEPxnRVf = new List<(double, double)>();

	private readonly List<(double, double)> EhqNERQv1eo = new List<(double, double)>();

	internal static object UnAmt36dKgqh5PBipIMa;

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return XeANEVquKow;
		}
		[CompilerGenerated]
		set
		{
			XeANEVquKow = value;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return qG0NEn7Wdw2;
		}
		[CompilerGenerated]
		set
		{
			qG0NEn7Wdw2 = value;
		}
	}

	public double CoverMm
	{
		[CompilerGenerated]
		get
		{
			return BFHNEsCwNJr;
		}
		[CompilerGenerated]
		set
		{
			BFHNEsCwNJr = value;
		}
	}

	public double ConcreteRbMpa
	{
		[CompilerGenerated]
		get
		{
			return JSYNEHGaHTQ;
		}
		[CompilerGenerated]
		set
		{
			JSYNEHGaHTQ = value;
		}
	}

	public double GammaB
	{
		[CompilerGenerated]
		get
		{
			return msQNEUmdN8E;
		}
		[CompilerGenerated]
		set
		{
			msQNEUmdN8E = value;
		}
	}

	public double ConcreteEbMpa
	{
		[CompilerGenerated]
		get
		{
			return bTDNELwa37C;
		}
		[CompilerGenerated]
		set
		{
			bTDNELwa37C = value;
		}
	}

	public double SteelRsMpa
	{
		[CompilerGenerated]
		get
		{
			return t38NECxXOaR;
		}
		[CompilerGenerated]
		set
		{
			t38NECxXOaR = value;
		}
	}

	public double SteelEsMpa
	{
		[CompilerGenerated]
		get
		{
			return oHHNEiJtb7n;
		}
		[CompilerGenerated]
		set
		{
			oHHNEiJtb7n = value;
		}
	}

	public double TotalAstMm2
	{
		[CompilerGenerated]
		get
		{
			return q53NEeUjH1d;
		}
		[CompilerGenerated]
		set
		{
			q53NEeUjH1d = value;
		}
	}

	public int Nx
	{
		[CompilerGenerated]
		get
		{
			return pEsNElWRdlY;
		}
		[CompilerGenerated]
		set
		{
			pEsNElWRdlY = value;
		}
	}

	public int Ny
	{
		[CompilerGenerated]
		get
		{
			return fnfNEMQ3c1I;
		}
		[CompilerGenerated]
		set
		{
			fnfNEMQ3c1I = value;
		}
	}

	public double BarDiameterMm
	{
		[CompilerGenerated]
		get
		{
			return TjNNE9WLYwp;
		}
		[CompilerGenerated]
		set
		{
			TjNNE9WLYwp = value;
		}
	}

	public double N0_CompressionKN
	{
		[CompilerGenerated]
		get
		{
			return DNRNExkw5Su;
		}
		[CompilerGenerated]
		private set
		{
			DNRNExkw5Su = value;
		}
	}

	public double Nt_TensionKN
	{
		[CompilerGenerated]
		get
		{
			return Xm7NEmlGIvl;
		}
		[CompilerGenerated]
		private set
		{
			Xm7NEmlGIvl = value;
		}
	}

	public double N_BalanceKN
	{
		[CompilerGenerated]
		get
		{
			return VPeNEjfWFSG;
		}
		[CompilerGenerated]
		private set
		{
			VPeNEjfWFSG = value;
		}
	}

	public double Mu20_PureKNm
	{
		[CompilerGenerated]
		get
		{
			return GvJNENJpQRf;
		}
		[CompilerGenerated]
		private set
		{
			GvJNENJpQRf = value;
		}
	}

	public double Mu30_PureKNm
	{
		[CompilerGenerated]
		get
		{
			return fcANEcTLNJM;
		}
		[CompilerGenerated]
		private set
		{
			fcANEcTLNJM = value;
		}
	}

	public double Mu2_MaxKNm
	{
		[CompilerGenerated]
		get
		{
			return MfKNETL3XPQ;
		}
		[CompilerGenerated]
		private set
		{
			MfKNETL3XPQ = value;
		}
	}

	public double Mu3_MaxKNm
	{
		[CompilerGenerated]
		get
		{
			return C9CNE3SJapU;
		}
		[CompilerGenerated]
		private set
		{
			C9CNE3SJapU = value;
		}
	}

	public ColumnInteractionCalculator()
	{
		EIuNKK54vuq();
	}

	public void ubBNKOhIxjv(ColumnDesignRow columnDesignRow_0)
	{
		if (columnDesignRow_0 == null)
		{
			return;
		}
		WidthMm = ((columnDesignRow_0.WidthMm <= 0.0) ? 300.0 : columnDesignRow_0.WidthMm);
		DepthMm = ((columnDesignRow_0.DepthMm <= 0.0) ? 300.0 : columnDesignRow_0.DepthMm);
		if (!(columnDesignRow_0.TotalSteelArea <= 0.0))
		{
			TotalAstMm2 = columnDesignRow_0.TotalSteelArea * 100.0;
		}
		if (!(columnDesignRow_0.BarDiameter <= 0.0))
		{
			BarDiameterMm = columnDesignRow_0.BarDiameter;
		}
		if (!string.IsNullOrEmpty(columnDesignRow_0.PatternNxNy))
		{
			string[] array = columnDesignRow_0.PatternNxNy.Split(new char[3] { 'x', '*', 'X' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
			{
				Nx = Math.Max(2, result);
				Ny = Math.Max(2, result2);
			}
		}
		EIuNKK54vuq();
	}

	private void yf5NKqieQTA()
	{
		CKQNEZY0tfj.Clear();
		double num = Math.Max(100.0, WidthMm);
		double num2 = Math.Max(100.0, DepthMm);
		double num3 = CoverMm + 8.0 + BarDiameterMm / 2.0;
		double num4 = (0.0 - num) / 2.0 + num3;
		double num5 = num / 2.0 - num3;
		double num6 = (0.0 - num2) / 2.0 + num3;
		double num7 = num2 / 2.0 - num3;
		if (!(num5 > num4) || num7 <= num6)
		{
			num4 = (0.0 - num) * 0.35;
			num5 = num * 0.35;
			num6 = (0.0 - num2) * 0.35;
			num7 = num2 * 0.35;
		}
		int num8 = Math.Max(2, Nx);
		int num9 = Math.Max(2, Ny);
		int num10 = 2 * (num8 + num9) - 4;
		if (num10 <= 0)
		{
			num10 = 4;
		}
		double area = ((TotalAstMm2 <= 0.0) ? (Math.PI * BarDiameterMm * BarDiameterMm / 4.0) : (TotalAstMm2 / (double)num10));
		CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
		{
			X = num4,
			Y = num6,
			Area = area,
			Diameter = BarDiameterMm
		});
		CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
		{
			X = num5,
			Y = num6,
			Area = area,
			Diameter = BarDiameterMm
		});
		CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
		{
			X = num5,
			Y = num7,
			Area = area,
			Diameter = BarDiameterMm
		});
		CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
		{
			X = num4,
			Y = num7,
			Area = area,
			Diameter = BarDiameterMm
		});
		if (num8 > 2)
		{
			double num11 = (num5 - num4) / (double)(num8 - 1);
			for (int i = 1; i < num8 - 1; i++)
			{
				double x = num4 + (double)i * num11;
				CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
				{
					X = x,
					Y = num6,
					Area = area,
					Diameter = BarDiameterMm
				});
				CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
				{
					X = x,
					Y = num7,
					Area = area,
					Diameter = BarDiameterMm
				});
			}
		}
		if (num9 > 2)
		{
			double num12 = (num7 - num6) / (double)(num9 - 1);
			for (int j = 1; j < num9 - 1; j++)
			{
				double y = num6 + (double)j * num12;
				CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
				{
					X = num4,
					Y = y,
					Area = area,
					Diameter = BarDiameterMm
				});
				CKQNEZY0tfj.Add(new CvARUsG2HcI8ybmZHwhc
				{
					X = num5,
					Y = y,
					Area = area,
					Diameter = BarDiameterMm
				});
			}
		}
	}

	private List<(double, double)> BMlNKgncRpl(double double_17, double double_18, Func<CvARUsG2HcI8ybmZHwhc, double> func_0)
	{
		List<(double, double)> list = new List<(double, double)>();
		double num = ConcreteRbMpa * GammaB;
		double steelRsMpa = SteelRsMpa;
		double steelRsMpa2 = SteelRsMpa;
		double steelEsMpa = SteelEsMpa;
		double num2 = 0.0035;
		double num3 = 0.0;
		foreach (CvARUsG2HcI8ybmZHwhc item5 in CKQNEZY0tfj)
		{
			num3 += item5.Area;
		}
		double item = (0.0 - steelRsMpa * num3) / 1000.0;
		list.Add((item, 0.0));
		int num4 = 12;
		for (int i = 1; i <= num4; i++)
		{
			double num5 = -0.01 + 0.01 * (double)i / (double)num4;
			double num6 = -0.01;
			double num7 = 0.0;
			double num8 = 0.0;
			foreach (CvARUsG2HcI8ybmZHwhc item6 in CKQNEZY0tfj)
			{
				double num9 = func_0(item6);
				double num10 = (num9 + double_18 * 0.5) / double_18;
				double num11 = num6 + (num5 - num6) * num10;
				double num12 = Math.Max(0.0 - steelRsMpa, Math.Min(steelRsMpa2, steelEsMpa * num11)) * item6.Area;
				num7 += num12;
				num8 += num12 * num9;
			}
			list.Add((num7 / 1000.0, Math.Abs(num8) / 1000000.0));
		}
		int num13 = 45;
		for (int j = 1; j <= num13; j++)
		{
			double num14 = (double)j / (double)num13;
			double num16;
			if (num14 > 0.6)
			{
				double num15 = (num14 - 0.6) / 0.4;
				num16 = (0.75 + 1.75 * (num15 * num15)) * double_18;
			}
			else
			{
				num16 = (0.03 + 0.72 * (num14 / 0.6)) * double_18;
			}
			double num17 = Math.Min(double_18, 0.8 * num16);
			double num18 = num * double_17 * num17;
			double num19 = double_18 * 0.5 - num17 * 0.5;
			double num20 = num18 * num19;
			double num21 = 0.0;
			double num22 = 0.0;
			foreach (CvARUsG2HcI8ybmZHwhc item7 in CKQNEZY0tfj)
			{
				double num23 = func_0(item7);
				double num24 = num2 * (1.0 - (double_18 * 0.5 - num23) / num16);
				double num25 = Math.Max(0.0 - steelRsMpa, Math.Min(steelRsMpa2, steelEsMpa * num24)) * item7.Area;
				num21 += num25;
				num22 += num25 * num23;
			}
			double item2 = (num18 + num21) / 1000.0;
			double item3 = Math.Abs(num20 + num22) / 1000000.0;
			list.Add((item2, item3));
		}
		double num26 = Math.Max(0.0, double_17 * double_18 - num3);
		double item4 = (num * num26 + steelRsMpa2 * num3) / 1000.0;
		list.Add((item4, 0.0));
		list.Sort(((double P, double M) p1, (double P, double M) p2) => p1.P.CompareTo(p2.P));
		List<(double, double)> list2 = new List<(double, double)>();
		double num27 = double.MinValue;
		foreach (var item8 in list)
		{
			if (item8.Item1 > num27 + 0.5)
			{
				list2.Add(item8);
				(num27, _) = item8;
			}
		}
		return list2;
	}

	private double K9iNKaWfT91(List<(double, double)> list_3, double double_17)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return 0.0;
		}
		if (!(double_17 > list_3[0].Item1) || !(double_17 < list_3[list_3.Count - 1].Item1))
		{
			return 0.0;
		}
		for (int i = 0; i < list_3.Count - 1; i++)
		{
			if (!(double_17 < list_3[i].Item1) && double_17 <= list_3[i + 1].Item1)
			{
				double num = list_3[i + 1].Item1 - list_3[i].Item1;
				if (num > 1E-06)
				{
					double num2 = (double_17 - list_3[i].Item1) / num;
					return Math.Max(0.0, list_3[i].Item2 + num2 * (list_3[i + 1].Item2 - list_3[i].Item2));
				}
				return list_3[i].Item2;
			}
		}
		return 0.0;
	}

	public void EIuNKK54vuq()
	{
		yf5NKqieQTA();
		double num = Math.Max(100.0, WidthMm);
		double num2 = Math.Max(100.0, DepthMm);
		FLSNEPxnRVf.Clear();
		FLSNEPxnRVf.AddRange(BMlNKgncRpl(num, num2, (CvARUsG2HcI8ybmZHwhc bar) => bar.Y));
		EhqNERQv1eo.Clear();
		EhqNERQv1eo.AddRange(BMlNKgncRpl(num2, num, (CvARUsG2HcI8ybmZHwhc bar) => bar.X));
		Nt_TensionKN = Math.Min(FLSNEPxnRVf[0].Item1, EhqNERQv1eo[0].Item1);
		N0_CompressionKN = Math.Max(FLSNEPxnRVf[FLSNEPxnRVf.Count - 1].Item1, EhqNERQv1eo[EhqNERQv1eo.Count - 1].Item1);
		double num3 = 0.0;
		double n_BalanceKN = 0.0;
		foreach (var item in FLSNEPxnRVf)
		{
			if (item.Item2 > num3)
			{
				num3 = item.Item2;
				(n_BalanceKN, _) = item;
			}
		}
		Mu3_MaxKNm = Math.Max(5.0, num3);
		N_BalanceKN = n_BalanceKN;
		double num4 = 0.0;
		foreach (var item2 in EhqNERQv1eo)
		{
			if (item2.Item2 > num4)
			{
				num4 = item2.Item2;
			}
		}
		Mu2_MaxKNm = Math.Max(5.0, num4);
		Mu30_PureKNm = Math.Max(5.0, K9iNKaWfT91(FLSNEPxnRVf, 0.0));
		Mu20_PureKNm = Math.Max(5.0, K9iNKaWfT91(EhqNERQv1eo, 0.0));
	}

	public double krQNKEaLt2y(double double_17)
	{
		return K9iNKaWfT91(FLSNEPxnRVf, double_17);
	}

	public double dQfNK4iNOF8(double double_17)
	{
		return K9iNKaWfT91(EhqNERQv1eo, double_17);
	}

	public double wItNKoZKfx9(double double_17, double double_18)
	{
		double num = krQNKEaLt2y(double_18);
		double num2 = dQfNK4iNOF8(double_18);
		if (num > 0.0001 || !(num2 <= 0.0001))
		{
			if (num > 0.0001)
			{
				if (num2 > 0.0001)
				{
					double value = Math.Cos(double_17);
					double value2 = Math.Sin(double_17);
					double num3;
					if (double_18 > 0.0)
					{
						if (double_18 > N_BalanceKN || !(N_BalanceKN > 0.0))
						{
							if (N0_CompressionKN <= N_BalanceKN)
							{
								num3 = 1.5;
							}
							else
							{
								double val = (double_18 - N_BalanceKN) / (N0_CompressionKN - N_BalanceKN);
								num3 = 1.5 + 0.35 * Math.Min(1.0, Math.Max(0.0, val));
							}
						}
						else
						{
							num3 = 1.15 + 0.35 * (double_18 / N_BalanceKN);
						}
					}
					else
					{
						num3 = 1.1;
					}
					double num4 = Math.Pow(Math.Abs(value) / num, num3);
					double num5 = Math.Pow(Math.Abs(value2) / num2, num3);
					double num6 = num4 + num5;
					if (num6 > 1E-09)
					{
						return Math.Pow(num6, -1.0 / num3);
					}
					return 0.0;
				}
				return num * Math.Abs(Math.Cos(double_17));
			}
			return num2 * Math.Abs(Math.Sin(double_17));
		}
		return 0.0;
	}

	public (double, double, double) T4aNKkGgay2(double double_17, double double_18, double double_19)
	{
		double num = Math.Sqrt(double_18 * double_18 + double_19 * double_19);
		if (num > 0.0001)
		{
			double double_20 = Math.Atan2(double_18, double_19);
			double num2 = wItNKoZKfx9(double_20, double_17);
			return ((num2 <= 0.0001) ? 0.01 : (num2 / num), num2, num);
		}
		return (99.0, 999.0, 0.0);
	}

	public List<Point> f3VNKAFAf12(double double_17, int int_2 = 60)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		double num = double_17 * Math.PI / 180.0;
		double double_18 = num + Math.PI;
		double nt_TensionKN = Nt_TensionKN;
		double num2 = (N0_CompressionKN - nt_TensionKN) / (double)(int_2 - 1);
		for (int i = 0; i < int_2; i++)
		{
			double num3 = nt_TensionKN + (double)i * num2;
			double num4 = wItNKoZKfx9(num, num3);
			list.Add(new Point(num4, num3));
		}
		for (int num5 = int_2 - 1; num5 >= 0; num5--)
		{
			double num6 = nt_TensionKN + (double)num5 * num2;
			double num7 = 0.0 - wItNKoZKfx9(double_18, num6);
			list.Add(new Point(num7, num6));
		}
		return list;
	}

	public List<Point> H0cNKFqlVoL(double double_17, int int_2 = 64)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		double double_18 = Math.Min(N0_CompressionKN, Math.Max(Nt_TensionKN, double_17));
		for (int i = 0; i <= int_2; i++)
		{
			double num = Math.PI * 2.0 * (double)i / (double)int_2;
			double num2 = wItNKoZKfx9(num, double_18);
			double num3 = num2 * Math.Cos(num);
			double num4 = num2 * Math.Sin(num);
			list.Add(new Point(num3, num4));
		}
		return list;
	}

	public MeshGeometry3D RrxNKYsKtaV(int int_2, int int_3, double double_17, double double_18, double double_19)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double nt_TensionKN = Nt_TensionKN;
		double n0_CompressionKN = N0_CompressionKN;
		double z = (nt_TensionKN - double_19) * double_18;
		double z2 = (n0_CompressionKN - double_19) * double_18;
		int count = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(new Point3D(0.0, 0.0, z));
		int num = Math.Max(6, int_2 - 2);
		double num2 = (n0_CompressionKN - nt_TensionKN) / (double)(num + 1);
		int[,] array = new int[num, int_3];
		for (int i = 0; i < num; i++)
		{
			double num3 = nt_TensionKN + (double)(i + 1) * num2;
			double z3 = (num3 - double_19) * double_18;
			for (int j = 0; j < int_3; j++)
			{
				double num4 = Math.PI * 2.0 * (double)j / (double)int_3;
				double num5 = wItNKoZKfx9(num4, num3);
				double num6 = num5 * Math.Cos(num4);
				double num7 = num5 * Math.Sin(num4);
				double x = num6 * double_17;
				double y = num7 * double_17;
				array[i, j] = meshGeometry3D.Positions.Count;
				meshGeometry3D.Positions.Add(new Point3D(x, y, z3));
			}
		}
		int count2 = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(new Point3D(0.0, 0.0, z2));
		for (int k = 0; k < int_3; k++)
		{
			int num8 = (k + 1) % int_3;
			int value = count;
			int value2 = array[0, num8];
			int value3 = array[0, k];
			meshGeometry3D.TriangleIndices.Add(value);
			meshGeometry3D.TriangleIndices.Add(value2);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value2);
		}
		for (int l = 0; l < num - 1; l++)
		{
			for (int m = 0; m < int_3; m++)
			{
				int num9 = (m + 1) % int_3;
				int value4 = array[l, m];
				int value5 = array[l, num9];
				int value6 = array[l + 1, num9];
				int value7 = array[l + 1, m];
				meshGeometry3D.TriangleIndices.Add(value4);
				meshGeometry3D.TriangleIndices.Add(value5);
				meshGeometry3D.TriangleIndices.Add(value6);
				meshGeometry3D.TriangleIndices.Add(value4);
				meshGeometry3D.TriangleIndices.Add(value6);
				meshGeometry3D.TriangleIndices.Add(value7);
				meshGeometry3D.TriangleIndices.Add(value4);
				meshGeometry3D.TriangleIndices.Add(value6);
				meshGeometry3D.TriangleIndices.Add(value5);
				meshGeometry3D.TriangleIndices.Add(value4);
				meshGeometry3D.TriangleIndices.Add(value7);
				meshGeometry3D.TriangleIndices.Add(value6);
			}
		}
		int num10 = num - 1;
		for (int n = 0; n < int_3; n++)
		{
			int num11 = (n + 1) % int_3;
			int value8 = count2;
			int value9 = array[num10, n];
			int value10 = array[num10, num11];
			meshGeometry3D.TriangleIndices.Add(value8);
			meshGeometry3D.TriangleIndices.Add(value9);
			meshGeometry3D.TriangleIndices.Add(value10);
			meshGeometry3D.TriangleIndices.Add(value8);
			meshGeometry3D.TriangleIndices.Add(value10);
			meshGeometry3D.TriangleIndices.Add(value9);
		}
		((Freezable)meshGeometry3D).Freeze();
		return meshGeometry3D;
	}

	public List<List<Point3D>> zoONKdkT4YQ(int int_2, int int_3, double double_17, double double_18, double double_19)
	{
		List<List<Point3D>> list = new List<List<Point3D>>();
		double nt_TensionKN = Nt_TensionKN;
		double n0_CompressionKN = N0_CompressionKN;
		double z = (nt_TensionKN - double_19) * double_18;
		double z2 = (n0_CompressionKN - double_19) * double_18;
		double num = (n0_CompressionKN - nt_TensionKN) / (double)(int_3 - 1);
		for (int i = 0; i < int_2; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / (double)int_2;
			double num3 = Math.Cos(num2);
			double num4 = Math.Sin(num2);
			List<Point3D> list2 = new List<Point3D>();
			list2.Add(new Point3D(0.0, 0.0, z));
			for (int j = 1; j < int_3 - 1; j++)
			{
				double num5 = nt_TensionKN + (double)j * num;
				double num6 = wItNKoZKfx9(num2, num5);
				double x = num6 * num3 * double_17;
				double y = num6 * num4 * double_17;
				double z3 = (num5 - double_19) * double_18;
				list2.Add(new Point3D(x, y, z3));
			}
			list2.Add(new Point3D(0.0, 0.0, z2));
			list.Add(list2);
		}
		return list;
	}

	public List<List<Point3D>> Jq4NKpJ3F77(int int_2, int int_3, double double_17, double double_18, double double_19)
	{
		List<List<Point3D>> list = new List<List<Point3D>>();
		double nt_TensionKN = Nt_TensionKN;
		double num = (N0_CompressionKN - nt_TensionKN) / (double)(int_2 + 1);
		for (int i = 1; i <= int_2; i++)
		{
			double num2 = nt_TensionKN + (double)i * num;
			double z = (num2 - double_19) * double_18;
			List<Point3D> list2 = new List<Point3D>();
			for (int j = 0; j <= int_3; j++)
			{
				double num3 = Math.PI * 2.0 * (double)j / (double)int_3;
				double num4 = wItNKoZKfx9(num3, num2);
				double x = num4 * Math.Cos(num3) * double_17;
				double y = num4 * Math.Sin(num3) * double_17;
				list2.Add(new Point3D(x, y, z));
			}
			list.Add(list2);
		}
		return list;
	}

	public List<Point3D> w5sNKttQ6C5(double double_17, int int_2, double double_18, double double_19, double double_20)
	{
		List<Point3D> list = new List<Point3D>();
		double num = double_17 * Math.PI / 180.0;
		double num2 = num + Math.PI;
		double nt_TensionKN = Nt_TensionKN;
		double num3 = (N0_CompressionKN - nt_TensionKN) / (double)(int_2 - 1);
		for (int i = 0; i < int_2; i++)
		{
			double num4 = nt_TensionKN + (double)i * num3;
			double num5 = wItNKoZKfx9(num, num4);
			double x = num5 * Math.Cos(num) * double_18;
			double y = num5 * Math.Sin(num) * double_18;
			double z = (num4 - double_20) * double_19;
			list.Add(new Point3D(x, y, z));
		}
		for (int num6 = int_2 - 1; num6 >= 0; num6--)
		{
			double num7 = nt_TensionKN + (double)num6 * num3;
			double num8 = wItNKoZKfx9(num2, num7);
			double x2 = num8 * Math.Cos(num2) * double_18;
			double y2 = num8 * Math.Sin(num2) * double_18;
			double z2 = (num7 - double_20) * double_19;
			list.Add(new Point3D(x2, y2, z2));
		}
		return list;
	}

	public List<Point3D> nBENKzhamF2(double double_17, int int_2, double double_18, double double_19, double double_20)
	{
		List<Point3D> list = new List<Point3D>();
		double num = Math.Min(N0_CompressionKN, Math.Max(Nt_TensionKN, double_17));
		double z = (num - double_20) * double_19;
		for (int i = 0; i <= int_2; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / (double)int_2;
			double num3 = wItNKoZKfx9(num2, num);
			double x = num3 * Math.Cos(num2) * double_18;
			double y = num3 * Math.Sin(num2) * double_18;
			list.Add(new Point3D(x, y, z));
		}
		return list;
	}

	internal static bool rFcHam6dEc49wpErWZht()
	{
		return UnAmt36dKgqh5PBipIMa == null;
	}
}
