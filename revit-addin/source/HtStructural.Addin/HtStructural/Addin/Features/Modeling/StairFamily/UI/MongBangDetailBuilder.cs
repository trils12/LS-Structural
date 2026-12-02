using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class MongBangDetailBuilder
{
	private sealed class hrfXgmRZ9whhKr94mua7
	{
		public double Length;

		public double Width;

		public double BeamWidth;

		public double H1;

		public double H2;

		public double H3;

		public double iK8RZxVjQrG;

		public double B1;

		public double B2;

		public double Cover;

		public double ya5RZmVED3m;

		public int StripCount;

		public double xi8RZjmSd4d;

		public double eEcRZNAbO6q;

		public bool gdFRZcusJqw;

		public bool kvgRZTgUGFq;

		public double tsfRZ3Bx34X;

		public double KgnRZZ3EUr3;

		public List<MongBangSupport> Supports = new List<MongBangSupport>();

		public List<MongBangStirrupSpan> Spans = new List<MongBangStirrupSpan>();

		internal static object frhrXQ2CxB0lIy9w6HBS;

		internal static bool zbU8ZL2CmOcWPdUEBjUQ()
		{
			return frhrXQ2CxB0lIy9w6HBS == null;
		}
	}

	private sealed class ow66L2RZPou06s2hUWo9
	{
		public int BarMark;

		public string Oa8RZRdrE7l = "";

		public string RoleName = "";

		public string zNtRZJixmfw = "Ø16";

		public double DiaMm = 16.0;

		public int Quantity = 2;

		public double S9kRZDIyo7t;

		public double YsJRZb062uV;

		public double HBGRZv8b3ZH;

		public double VrqRZBaNHct;

		public bool yTVRZGZVkEt;

		public bool h2WRZhAFvNb;

		public bool xlMRZw3K2mV;

		public bool bfARZQCxGNh;

		public int IE8RZ6asAYS;

		public double wgyRZruLQvV;

		public double LengthMm;

		public string ShapeCode = "HT_01";

		private static object LoS70Z2CNcNTihsmP1n0;

		internal static bool kFp52C2CcmAPWdMb7EpL()
		{
			return LoS70Z2CNcNTihsmP1n0 == null;
		}
	}

	private sealed class TtCNHxRZX6wbTOZQ2n3s
	{
		public int l96RZ0IgqsC;

		public double StartMm;

		public double EndMm;

		public double SpacingMm;

		public string Y0pRZ278fYs = "Ø8";

		public double DiaMm = 8.0;

		public bool IVwRZftjASa;

		public int BarCount;

		private static object r0xggJ2C34ls9ROi4rdh;

		internal static bool U7dBqJ2CZbxKEc3xlVIZ()
		{
			return r0xggJ2C34ls9ROi4rdh == null;
		}
	}

	private sealed class meYq2ARZIIdBI4qRGXZo
	{
		public int BarMark;

		public int dY4RZyQaC21;

		public int jJpRZS1GU7g;

		public bool jAdRZW8uF3a;

		public string KoNRZ8GBQSR = "Ø8";

		public double DiaMm = 8.0;

		internal static object sW5Wd52CRJRjn1wqSsUI;

		internal static bool x8SLue2CJ8Absb9bbDuM()
		{
			return sW5Wd52CRJRjn1wqSsUI == null;
		}
	}

	private sealed class vIuBiuRZ5P57OAbRWl5r
	{
		public List<ow66L2RZPou06s2hUWo9> yeyRZugYbh3 = new List<ow66L2RZPou06s2hUWo9>();

		public List<TtCNHxRZX6wbTOZQ2n3s> StirrupZones = new List<TtCNHxRZX6wbTOZQ2n3s>();

		public int febRZ1DCWh5;

		public string r82RZ7NKIdB = "Ø8";

		public double e98RZOIhthp = 8.0;

		public List<meYq2ARZIIdBI4qRGXZo> QvMRZqilGcM = new List<meYq2ARZIIdBI4qRGXZo>();

		public int sCORZggeNrV;

		public int X8nRZaMiBPV;

		public int ofyRZKGYS0c;

		public int Si2RZEdQ2AM;

		public List<MongBangBbsItem> N9tRZ4yrGYu = new List<MongBangBbsItem>();

		public Dictionary<int, string> WcvRZobk2Tx = new Dictionary<int, string>();

		public double rYgRZk2clDI;

		public double OVLRZAFDb9A;

		public double SIcRZF5urVZ;

		public double SteelRatioKgM3;

		private static object F4Sk8B2CbNP3cAKyJLmk;

		internal static bool JT7Z8Z2CvrtgkR3YrVYH()
		{
			return F4Sk8B2CbNP3cAKyJLmk == null;
		}
	}

	private sealed class Lx7cmpRZYvAmtb0pC99f
	{
		public double ORuRZd84YJW;

		public bool V8FRZpGUiwS;

		public string uYORZtYwEht = "";

		public string oPkRZzmKKtt = "";

		public int kcmRPVuYd1F = -1;

		public int GvjRPn3ZJ8b = -1;

		internal static object brNQcj2CGwnvWcer7bOS;

		internal static bool Kg8Aqv2ChFyHFchctwxl()
		{
			return brNQcj2CGwnvWcer7bOS == null;
		}
	}

	private sealed class klDat5RPsMncm010f2Hl
	{
		public int ir5RPHstMl4;

		public double K6IRPU83Tjm;

		public int nAcRPLyok2K;

		public string z7ORPChjOrF = "1-1";

		public int y48RPiRShyw = -1;

		public int EgLRPehjQ23 = -1;

		public string V1gRPlZyISf = "";

		internal static object ai3C9V2CQIXUuMQDeZB7;

		internal static bool rCMKFY2C62WOIyXffFDr()
		{
			return ai3C9V2CQIXUuMQDeZB7 == null;
		}
	}

	private sealed class BL5K7VRPMCCiqcolXd78
	{
		public DrawingScene Scene = new DrawingScene();

		public List<SectionCutHitTarget> wqlRP9D7NJG = new List<SectionCutHitTarget>();

		public List<RebarMarkHitTarget> P40RPxcCLOq = new List<RebarMarkHitTarget>();

		public List<ViewBlockHitTarget> apvRPmtbGTQ = new List<ViewBlockHitTarget>();

		public List<SectionBarDotHitTarget> Gc5RPjZ9toY = new List<SectionBarDotHitTarget>();

		public List<DetailRebarHitTarget> itfRPNjDtIp = new List<DetailRebarHitTarget>();

		public List<SpanLabelHitTarget> OsgRPcRp0Xr = new List<SpanLabelHitTarget>();

		public double QJaRPTV3Hav;

		public double YO5RP3E4NEp;

		public double qVQRPZifgwF;

		public double Cx6RPPNV1jN;

		private static object v5crxO2CXfSPeGBunFng;

		internal static bool XFr0kj2C0ivLJyO59ijP()
		{
			return v5crxO2CXfSPeGBunFng == null;
		}
	}

	private sealed class NcQOsiRPRJSbSCAcZ1AY
	{
		public string JatRPJ37jx9 = "";

		public string NYuRPDSJYbP = "";

		public int BarMark;

		public double p6PRPb2hPO5;

		public List<double> UjIRPvRluFr = new List<double>();

		public double SNVRPBecqIT;

		public bool a7jRPGAypyW;

		public double JJRRPhwxWZN;

		public double WDdRPwy1xU8;

		public bool v1IRPQVnmtx;

		public double EbyRP6QJr0S;

		internal static object MMqn5l2CfVErR597jrnJ;

		internal static bool BFFWX82CIrO3xOYsyeZ1()
		{
			return MMqn5l2CfVErR597jrnJ == null;
		}
	}

	private sealed class vDkVAuRPr4nKR13C1mYw
	{
		public List<double> WZZRPX0e44s = new List<double>();

		public double rokRP0ZNtBf;

		public double CpbRP2nnbe8;

		public string VPSRPf79tWq = "";

		public int BarMark;

		public bool SGiRPIENmW0;

		public bool UwxRPyP3dqC;

		public bool nttRPSuUtLU;

		private static object wwXfh12CSY2yVSTF9yte;

		internal static bool CFYmZC2CWWDukQYT1ovB()
		{
			return wwXfh12CSY2yVSTF9yte == null;
		}
	}

	private sealed class Vmr6Y9RPWjCntyjHKhHD
	{
		public double qZLRP8a5G8P;

		public double QGKRP5F21O4;

		public double f93RPumpCiD;

		public double rNXRP1ui0Sg;

		public string GcGRP79ONtt = "";

		public string UkyRPOjOfi3 = "";

		public int BarMark;

		public bool gN0RPqJvuIm;

		public double N6fRPgQr0R0;

		internal static object eej4d02C5aFLkDeCXDov;

		internal static bool eWvN1x2CuERfrQt67NpI()
		{
			return eej4d02C5aFLkDeCXDov == null;
		}
	}

	private sealed class Fr6LqBRPa6tVljW0fF85
	{
		public SectionCutInfo Cut;

		public List<double> QjERPKAJI8A = new List<double>();

		public List<double> mgSRPEMHswE = new List<double>();

		public List<double> M2vRP4BcL2m;

		public List<double> lg5RPo9L67n;

		public List<double> cIyRPkQSN5P;

		public List<double> GxnRPAEQaWP;

		public object oNnRPFglMkF;

		public object FlnRPYqwXCu;

		public object LpeRPdlWoe2;

		public object h5dRPpMooHZ;

		public object xDMRPteR7Dr;

		public object dy2RPzXL2jH;

		public object SideBar;

		public double GhhRRVeFIIo;

		public double SGhRRnAZ1Yg;

		public double b4IRRsWPwYt;

		public double gPWRRHih9um;

		public double gvlRRUEhvtK;

		public double RFSRRLD2pVv;

		public double tSNRRCdaaOy;

		public double FKtRRiaP6MD;

		public double bGDRReV3KXD;

		public double Bi2RRloP66Y;

		public double YGnRRMb0PO7;

		public double pXsRR9fgf3D;

		public double Rb;

		public double A8NRRxUF51S;

		public double Ql3RRmtEvHd;

		public List<vDkVAuRPr4nKR13C1mYw> fdBRRjjj1dx = new List<vDkVAuRPr4nKR13C1mYw>();

		public List<vDkVAuRPr4nKR13C1mYw> ouiRRNeZ8hq = new List<vDkVAuRPr4nKR13C1mYw>();

		public vDkVAuRPr4nKR13C1mYw YiSRRcfvr3r;

		public List<NcQOsiRPRJSbSCAcZ1AY> k4lRRTVLxVb = new List<NcQOsiRPRJSbSCAcZ1AY>();

		public List<Vmr6Y9RPWjCntyjHKhHD> KgiRR3ZAMhe = new List<Vmr6Y9RPWjCntyjHKhHD>();

		public List<double> M1TRRZYiSFw = new List<double>();

		public List<double> HqcRRPToauK = new List<double>();

		public double wmERRRVtjCS;

		public double TI2RRJMI1Jf;

		public double mabRRDHZfqf;

		public double yKcRRbbcKOw;

		public double jQ8RRv9GEcc;

		public double rY3RRBIiHKs;

		internal static object qKhnGn2C7gesqsttuDP8;

		internal static bool KLQLaT2COel8OhEYSGnf()
		{
			return qKhnGn2C7gesqsttuDP8 == null;
		}
	}

	private sealed class D2o057RRGDgSORPUfxhV
	{
		public double StartMm;

		public double EndMm;

		public bool t2GRRhjbVPD;

		public bool I89RRwZf5g6;

		public int q6hRRQKCZrJ = 1;

		public int SegmentCount = 1;

		public string GqDRR67mdYp = string.Empty;

		public string e92RRr3MAor = string.Empty;

		internal static object EPufov2CgMPkQyQ6wjnR;

		internal static bool CyDbPu2CaW5sjcrB0CG4()
		{
			return EPufov2CgMPkQyQ6wjnR == null;
		}
	}

	private sealed class SY8O7GRRXS65pORmM4MO
	{
		public string Kind;

		public List<BL5K7VRPMCCiqcolXd78> y6FRR0ZIAmQ = new List<BL5K7VRPMCCiqcolXd78>();

		public double Width;

		public double Height;

		public double CxnRR2xjwwc;

		public double Gp1RRfVYjxE;

		public double GapX;

		public double fmBRRIW3VtL;

		public bool TBQRRy1PW34;

		internal static object uYMILr2CEYVXBY5UV65u;

		internal static bool n3yax72C4UMN4Vt4xRe0()
		{
			return uYMILr2CEYVXBY5UV65u == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass57_0
	{
		public double pEXRJeKbDQu;

		public double k;

		public double F;

		public double X6cRJlMJVex;

		public int cIgRJM7ADSe;

		public Func<TtCNHxRZX6wbTOZQ2n3s, bool> KVvRJ9LAOF2;

		internal static _003C_003Ec__DisplayClass57_0 HuSsZn2ivUSvCDr8cEGU;

		internal double A6yRJnj4MPu(double xMm)
		{
			return (xMm - pEXRJeKbDQu) * k;
		}

		internal double BnaRJs5tD9U(double yMm)
		{
			return yMm * k;
		}

		internal bool dnARJHOV7wy(klDat5RPsMncm010f2Hl sl)
		{
			if (sl == null || sl.K6IRPU83Tjm < pEXRJeKbDQu + 15.0)
			{
				return false;
			}
			return sl.K6IRPU83Tjm <= X6cRJlMJVex - 15.0;
		}

		internal bool KHKRJUsyueA(klDat5RPsMncm010f2Hl sl)
		{
			return sl.EgLRPehjQ23 == cIgRJM7ADSe;
		}

		internal bool viJRJLjDUpC(ow66L2RZPou06s2hUWo9 b)
		{
			if (!b.xlMRZw3K2mV || !b.h2WRZhAFvNb || !(b.YsJRZb062uV > pEXRJeKbDQu + 10.0))
			{
				return false;
			}
			return b.S9kRZDIyo7t < X6cRJlMJVex - 10.0;
		}

		internal double VlyRJC3tCOj(Tuple<int, MongBangSupport> t)
		{
			return A6yRJnj4MPu(S73iCr2GJJM(t.Item2.Station, pEXRJeKbDQu, X6cRJlMJVex));
		}

		internal bool qqFRJiQgTq0(TtCNHxRZX6wbTOZQ2n3s z)
		{
			if (z.EndMm <= pEXRJeKbDQu + 20.0)
			{
				return false;
			}
			return z.StartMm < X6cRJlMJVex - 20.0;
		}

		internal static bool HPIws12iBwH8Ab29dBEW()
		{
			return HuSsZn2ivUSvCDr8cEGU == null;
		}
	}

	private static object L8bVjgwttJ0himmwTiSj;

	public static List<MongBangDetailSheet> JuliLXGcGpc(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, double double_0 = 420.0, double double_1 = 297.0, IList<Tuple<double, double, double, double>> ilist_0 = null, double double_2 = 0.0, double double_3 = 0.0, double double_4 = 0.0, double double_5 = 0.0)
	{
		//IL_0935: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		if (akwrFHC4PUYRcdoe76H6_0 == null)
		{
			akwrFHC4PUYRcdoe76H6_0 = new MongBangStripModel();
		}
		hrfXgmRZ9whhKr94mua7 hrfXgmRZ9whhKr94mua8 = BAciLfuSksv(akwrFHC4PUYRcdoe76H6_0);
		vIuBiuRZ5P57OAbRWl5r vIuBiuRZ5P57OAbRWl5r2 = uogiLI5NCxC(akwrFHC4PUYRcdoe76H6_0, hrfXgmRZ9whhKr94mua8);
		List<SectionCutInfo> list = AxHiLuBsvAG(akwrFHC4PUYRcdoe76H6_0, hrfXgmRZ9whhKr94mua8, (List<ow66L2RZPou06s2hUWo9>)(object)vIuBiuRZ5P57OAbRWl5r2);
		double num = ((double_0 <= 100.0) ? 420.0 : double_0);
		double num2 = ((double_1 <= 100.0) ? 297.0 : double_1);
		double num3 = ((double_2 < 0.5) ? 22.0 : double_2);
		double num4 = ((double_5 < 0.5) ? 10.0 : double_5);
		double num5 = ((double_4 < 0.5) ? 10.0 : double_4);
		double num6;
		if (double_3 < 0.5)
		{
			num6 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 12.0 : 58.0);
		}
		else
		{
			num6 = double_3;
		}
		double num7 = Math.Max(140.0, num - num3 - num6);
		double num8 = Math.Max(100.0, num2 - num4 - num5);
		double num9 = ((akwrFHC4PUYRcdoe76H6_0.McnScale <= 1.0) ? TneiLots092(hrfXgmRZ9whhKr94mua8, list.Count) : akwrFHC4PUYRcdoe76H6_0.McnScale);
		double num10;
		if (akwrFHC4PUYRcdoe76H6_0.ShowSchedule)
		{
			num10 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 148.0 : Math.Min(num7 * 0.42, 145.0));
		}
		else
		{
			num10 = 0.0;
		}
		double num11 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 340.0 : Math.Max(140.0, num7 - ((akwrFHC4PUYRcdoe76H6_0.ShowSchedule && !(num7 - num10 < 180.0)) ? (num10 + 8.0) : 0.0)));
		bool flag = akwrFHC4PUYRcdoe76H6_0.ShowSchedule && (!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock || num7 - num10 >= 180.0);
		double num12 = ((akwrFHC4PUYRcdoe76H6_0.McdScale <= 1.0) ? WIFiLkSQsGA(akwrFHC4PUYRcdoe76H6_0, hrfXgmRZ9whhKr94mua8, num11, num8, num9) : akwrFHC4PUYRcdoe76H6_0.McdScale);
		double num13 = 25.0 / Math.Max(5.0, num12);
		double double_6 = 25.0 / Math.Max(5.0, num9);
		double num14 = num3 * 25.0;
		double num15 = num4 * 25.0;
		double num16 = num7 * 25.0;
		double num17 = num8 * 25.0;
		double num18 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? double.MaxValue : (num11 * 25.0));
		double num19 = num10 * 25.0;
		List<D2o057RRGDgSORPUfxhV> list2 = updiLARpgL5(akwrFHC4PUYRcdoe76H6_0, (List<MongBangSupport>)(object)hrfXgmRZ9whhKr94mua8, num11, num12);
		List<BL5K7VRPMCCiqcolXd78> list3 = new List<BL5K7VRPMCCiqcolXd78>();
		if (akwrFHC4PUYRcdoe76H6_0.ShowMcd)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				D2o057RRGDgSORPUfxhV d2o057RRGDgSORPUfxhV_ = list2[i];
				BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd = hnSiLYrFbqI(akwrFHC4PUYRcdoe76H6_0, hrfXgmRZ9whhKr94mua8, vIuBiuRZ5P57OAbRWl5r2, list, 25.0, num13, num12, d2o057RRGDgSORPUfxhV_);
				iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd, 25.0);
				list3.Add(bL5K7VRPMCCiqcolXd);
			}
		}
		BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd2 = null;
		if (akwrFHC4PUYRcdoe76H6_0.ShowExplodedBars && list2.Count == 1)
		{
			bL5K7VRPMCCiqcolXd2 = qwaiCVWXPT4(akwrFHC4PUYRcdoe76H6_0, (List<MongBangSupport>)(object)hrfXgmRZ9whhKr94mua8, (List<ow66L2RZPou06s2hUWo9>)(object)vIuBiuRZ5P57OAbRWl5r2, 25.0, num13, num12);
			iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd2, 25.0);
		}
		List<List<BL5K7VRPMCCiqcolXd78>> list4 = new List<List<BL5K7VRPMCCiqcolXd78>>();
		double num20 = 250.0;
		if (akwrFHC4PUYRcdoe76H6_0.ShowMcn && list.Count > 0)
		{
			List<BL5K7VRPMCCiqcolXd78> list5 = mdqiCsHFQRg(akwrFHC4PUYRcdoe76H6_0, hrfXgmRZ9whhKr94mua8, vIuBiuRZ5P57OAbRWl5r2, list, 25.0, double_6, out var _);
			if (list5.Count > 0)
			{
				List<BL5K7VRPMCCiqcolXd78> list6 = new List<BL5K7VRPMCCiqcolXd78>();
				double num21 = 0.0;
				double num22 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? double.MaxValue : Math.Max(2000.0, num18 - 50.0));
				for (int j = 0; j < list5.Count; j++)
				{
					BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd3 = list5[j];
					double num23 = Math.Max(1.0, bL5K7VRPMCCiqcolXd3.qVQRPZifgwF - bL5K7VRPMCCiqcolXd3.QJaRPTV3Hav);
					double num24 = ((list6.Count != 0) ? (num21 + num20 + num23) : num23);
					if (list6.Count <= 0 || !(num24 > num22))
					{
						list6.Add(bL5K7VRPMCCiqcolXd3);
						num21 = num24;
						continue;
					}
					list4.Add(list6);
					list6 = new List<BL5K7VRPMCCiqcolXd78> { bL5K7VRPMCCiqcolXd3 };
					num21 = num23;
				}
				if (list6.Count > 0)
				{
					list4.Add(list6);
				}
			}
		}
		List<SY8O7GRRXS65pORmM4MO> list7 = new List<SY8O7GRRXS65pORmM4MO>();
		foreach (BL5K7VRPMCCiqcolXd78 item in list3)
		{
			list7.Add(new SY8O7GRRXS65pORmM4MO
			{
				Kind = "MCD",
				y6FRR0ZIAmQ = new List<BL5K7VRPMCCiqcolXd78> { item },
				Width = item.qVQRPZifgwF - item.QJaRPTV3Hav,
				Height = item.Cx6RPPNV1jN - item.YO5RP3E4NEp,
				Gp1RRfVYjxE = item.YO5RP3E4NEp,
				CxnRR2xjwwc = item.Cx6RPPNV1jN,
				GapX = 0.0
			});
		}
		if (bL5K7VRPMCCiqcolXd2 != null)
		{
			list7.Add(new SY8O7GRRXS65pORmM4MO
			{
				Kind = "EXPLODED",
				y6FRR0ZIAmQ = new List<BL5K7VRPMCCiqcolXd78> { bL5K7VRPMCCiqcolXd2 },
				Width = bL5K7VRPMCCiqcolXd2.qVQRPZifgwF - bL5K7VRPMCCiqcolXd2.QJaRPTV3Hav,
				Height = bL5K7VRPMCCiqcolXd2.Cx6RPPNV1jN - bL5K7VRPMCCiqcolXd2.YO5RP3E4NEp,
				Gp1RRfVYjxE = bL5K7VRPMCCiqcolXd2.YO5RP3E4NEp,
				CxnRR2xjwwc = bL5K7VRPMCCiqcolXd2.Cx6RPPNV1jN,
				GapX = 0.0
			});
		}
		foreach (List<BL5K7VRPMCCiqcolXd78> item2 in list4)
		{
			double num25 = 0.0;
			double num26 = double.MinValue;
			double num27 = double.MaxValue;
			for (int k = 0; k < item2.Count; k++)
			{
				num25 += item2[k].qVQRPZifgwF - item2[k].QJaRPTV3Hav;
				if (k > 0)
				{
					num25 += num20;
				}
				if (!(item2[k].Cx6RPPNV1jN <= num26))
				{
					num26 = item2[k].Cx6RPPNV1jN;
				}
				if (!(item2[k].YO5RP3E4NEp >= num27))
				{
					num27 = item2[k].YO5RP3E4NEp;
				}
			}
			list7.Add(new SY8O7GRRXS65pORmM4MO
			{
				Kind = "MCN",
				y6FRR0ZIAmQ = item2,
				Width = num25,
				Height = Math.Max(1.0, num26 - num27),
				Gp1RRfVYjxE = num27,
				CxnRR2xjwwc = num26,
				GapX = num20
			});
		}
		List<List<SY8O7GRRXS65pORmM4MO>> list8 = new List<List<SY8O7GRRXS65pORmM4MO>>();
		if (list7.Count != 0)
		{
			if (akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock)
			{
				double num28 = Math.Max(2000.0, num17 - 100.0);
				List<SY8O7GRRXS65pORmM4MO> list9 = new List<SY8O7GRRXS65pORmM4MO>();
				double num29 = 0.0;
				for (int l = 0; l < list7.Count; l++)
				{
					SY8O7GRRXS65pORmM4MO sY8O7GRRXS65pORmM4MO = list7[l];
					double num30;
					if (list9.Count != 0)
					{
						num30 = ((!(sY8O7GRRXS65pORmM4MO.Kind == "MCN")) ? 350.0 : 300.0);
					}
					else
					{
						num30 = 0.0;
					}
					double num31 = ((!(sY8O7GRRXS65pORmM4MO.Kind == "MCN")) ? num28 : (num28 * 1.06));
					if (list9.Count <= 0 || !(num29 + num30 + sY8O7GRRXS65pORmM4MO.Height > num31))
					{
						list9.Add(sY8O7GRRXS65pORmM4MO);
						num29 += num30 + sY8O7GRRXS65pORmM4MO.Height;
						continue;
					}
					list8.Add(list9);
					list9 = new List<SY8O7GRRXS65pORmM4MO> { sY8O7GRRXS65pORmM4MO };
					num29 = sY8O7GRRXS65pORmM4MO.Height;
				}
				if (list9.Count > 0)
				{
					list8.Add(list9);
				}
			}
			else
			{
				list8.Add(list7);
			}
		}
		else
		{
			list8.Add(new List<SY8O7GRRXS65pORmM4MO>());
		}
		List<MongBangDetailSheet> list10 = new List<MongBangDetailSheet>();
		bool flag2 = false;
		for (int m = 0; m < list8.Count; m++)
		{
			List<SY8O7GRRXS65pORmM4MO> list11 = list8[m];
			MongBangDetailSheet mongBangDetailSheet2 = new MongBangDetailSheet
			{
				Scene = new DrawingScene(),
				SourceModel = akwrFHC4PUYRcdoe76H6_0,
				SectionCuts = list,
				BbsItems = vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu,
				TotalConcreteM3 = vIuBiuRZ5P57OAbRWl5r2.rYgRZk2clDI,
				TotalFormworkM2 = vIuBiuRZ5P57OAbRWl5r2.OVLRZAFDb9A,
				TotalRebarKg = vIuBiuRZ5P57OAbRWl5r2.SIcRZF5urVZ,
				SteelRatioKgM3 = vIuBiuRZ5P57OAbRWl5r2.SteelRatioKgM3,
				FrameScale = 25.0,
				McdScale = num12,
				McnScale = num9,
				OuterWidthMm = num,
				OuterHeightMm = num2,
				InnerRegionRectScene = new Rect(num14, num15, num16, num17),
				PageIndex = m + 1,
				TotalPages = list8.Count,
				McdLengthScale = num13
			};
			double num32 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : num14);
			double num33 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : (num15 + num17));
			double num34 = num32;
			double num35 = num33;
			bool flag3 = false;
			bool flag4 = false;
			for (int n = 0; n < list11.Count; n++)
			{
				SY8O7GRRXS65pORmM4MO sY8O7GRRXS65pORmM4MO2 = list11[n];
				double num36;
				if (flag3)
				{
					num36 = ((!(sY8O7GRRXS65pORmM4MO2.Kind == "MCN")) ? 350.0 : 300.0);
				}
				else
				{
					num36 = 0.0;
				}
				if (!(sY8O7GRRXS65pORmM4MO2.Kind == "MCD"))
				{
					if (!(sY8O7GRRXS65pORmM4MO2.Kind == "EXPLODED"))
					{
						if (!(sY8O7GRRXS65pORmM4MO2.Kind == "MCN"))
						{
							continue;
						}
						double num37 = (flag3 ? (num33 - num36) : ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : (num15 + num17))) + ((m != 0) ? 0.0 : akwrFHC4PUYRcdoe76H6_0.McnRowOffsetYScene) - sY8O7GRRXS65pORmM4MO2.CxnRR2xjwwc;
						double num38 = (flag3 ? num32 : ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : num14)) + ((m != 0) ? 0.0 : akwrFHC4PUYRcdoe76H6_0.McnRowOffsetXScene);
						for (int num39 = 0; num39 < sY8O7GRRXS65pORmM4MO2.y6FRR0ZIAmQ.Count; num39++)
						{
							BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd4 = sY8O7GRRXS65pORmM4MO2.y6FRR0ZIAmQ[num39];
							double num40 = num38 - bL5K7VRPMCCiqcolXd4.QJaRPTV3Hav;
							rSliCjpZYi4(bL5K7VRPMCCiqcolXd4, mongBangDetailSheet2, num40, num37);
							num38 += bL5K7VRPMCCiqcolXd4.qVQRPZifgwF - bL5K7VRPMCCiqcolXd4.QJaRPTV3Hav + sY8O7GRRXS65pORmM4MO2.GapX;
							num34 = Math.Max(num34, bL5K7VRPMCCiqcolXd4.qVQRPZifgwF + num40);
							if (!flag3 && num39 == 0)
							{
								num32 = bL5K7VRPMCCiqcolXd4.QJaRPTV3Hav + num40;
								num35 = bL5K7VRPMCCiqcolXd4.Cx6RPPNV1jN + num37;
							}
							num33 = ((!flag3) ? (bL5K7VRPMCCiqcolXd4.YO5RP3E4NEp + num37) : Math.Min(num33, bL5K7VRPMCCiqcolXd4.YO5RP3E4NEp + num37));
						}
						flag3 = true;
					}
					else
					{
						BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd5 = sY8O7GRRXS65pORmM4MO2.y6FRR0ZIAmQ[0];
						double num41 = ((!flag4) ? (((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : num14) - bL5K7VRPMCCiqcolXd5.QJaRPTV3Hav) : mongBangDetailSheet2.McdOriginXScene);
						if (flag3 && bL5K7VRPMCCiqcolXd5.QJaRPTV3Hav + num41 < num32 - 1.0)
						{
							num41 = num32 - bL5K7VRPMCCiqcolXd5.QJaRPTV3Hav;
						}
						double num42 = num41 + akwrFHC4PUYRcdoe76H6_0.ExplodedOffsetXScene;
						double num43 = (flag3 ? (num33 - num36) : ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : (num15 + num17))) - bL5K7VRPMCCiqcolXd5.Cx6RPPNV1jN + akwrFHC4PUYRcdoe76H6_0.ExplodedOffsetYScene;
						rSliCjpZYi4(bL5K7VRPMCCiqcolXd5, mongBangDetailSheet2, num42, num43);
						if (!flag3)
						{
							num32 = bL5K7VRPMCCiqcolXd5.QJaRPTV3Hav + num42;
							num35 = bL5K7VRPMCCiqcolXd5.Cx6RPPNV1jN + num43;
						}
						num33 = ((!flag3) ? (bL5K7VRPMCCiqcolXd5.YO5RP3E4NEp + num43) : Math.Min(num33, bL5K7VRPMCCiqcolXd5.YO5RP3E4NEp + num43));
						num34 = Math.Max(num34, bL5K7VRPMCCiqcolXd5.qVQRPZifgwF + num42);
						flag3 = true;
					}
				}
				else
				{
					BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd6 = sY8O7GRRXS65pORmM4MO2.y6FRR0ZIAmQ[0];
					double num44 = ((m == 0 && !flag4) ? akwrFHC4PUYRcdoe76H6_0.McdOffsetXScene : 0.0);
					double num45 = ((m == 0 && !flag4) ? akwrFHC4PUYRcdoe76H6_0.McdOffsetYScene : 0.0);
					double num46 = ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : num14) - bL5K7VRPMCCiqcolXd6.QJaRPTV3Hav + num44;
					double num47 = (flag3 ? (num33 - num36) : ((!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock) ? 0.0 : (num15 + num17))) - bL5K7VRPMCCiqcolXd6.Cx6RPPNV1jN + num45;
					rSliCjpZYi4(bL5K7VRPMCCiqcolXd6, mongBangDetailSheet2, num46, num47);
					if (!flag4)
					{
						mongBangDetailSheet2.McdOriginXScene = num46;
						num32 = bL5K7VRPMCCiqcolXd6.QJaRPTV3Hav + num46;
						num35 = bL5K7VRPMCCiqcolXd6.Cx6RPPNV1jN + num47;
						flag4 = true;
					}
					num33 = Math.Min(num33, bL5K7VRPMCCiqcolXd6.YO5RP3E4NEp + num47);
					if (!flag3)
					{
						num33 = bL5K7VRPMCCiqcolXd6.YO5RP3E4NEp + num47;
					}
					num34 = Math.Max(num34, bL5K7VRPMCCiqcolXd6.qVQRPZifgwF + num46);
					flag3 = true;
				}
			}
			if (flag3)
			{
				mongBangDetailSheet2.Scene.IRfsjULxh4C(25.0);
				if (mongBangDetailSheet2.Scene.Polys.Count > 0)
				{
					ScenePolyline scenePolyline = mongBangDetailSheet2.Scene.Polys[mongBangDetailSheet2.Scene.Polys.Count - 1];
					if (scenePolyline?.gl8sm2foyLO != null)
					{
						foreach (Point item3 in scenePolyline.gl8sm2foyLO)
						{
							Point current3 = item3;
							if (current3.X > num34)
							{
								num34 = current3.X;
							}
						}
					}
				}
			}
			if (akwrFHC4PUYRcdoe76H6_0.ShowSchedule && vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu.Count > 0 && !flag2 && ((!flag) ? (m == list8.Count - 1) : (m == 0)))
			{
				BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd7 = cfKiCi1h5OO(akwrFHC4PUYRcdoe76H6_0, hrfXgmRZ9whhKr94mua8, (List<MongBangBbsItem>)(object)vIuBiuRZ5P57OAbRWl5r2, 25.0, num19);
				iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd7, 25.0);
				double num48;
				double num49;
				if (!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock)
				{
					num48 = ((!flag3) ? 0.0 : (num34 + 450.0)) + akwrFHC4PUYRcdoe76H6_0.ScheduleOffsetXScene;
					num49 = ((!flag3) ? 0.0 : num35) + akwrFHC4PUYRcdoe76H6_0.ScheduleOffsetYScene;
				}
				else
				{
					num48 = Math.Min(num14 + num16 - num19, (!flag3) ? num14 : (num34 + 300.0)) + akwrFHC4PUYRcdoe76H6_0.ScheduleOffsetXScene;
					num49 = num15 + num17 + akwrFHC4PUYRcdoe76H6_0.ScheduleOffsetYScene;
					double num50 = num14 + num18 + 100.0;
					if (flag && num48 < num50)
					{
						num48 = num50 + akwrFHC4PUYRcdoe76H6_0.ScheduleOffsetXScene;
					}
				}
				double double_8 = num48 - bL5K7VRPMCCiqcolXd7.QJaRPTV3Hav;
				double double_9 = num49 - bL5K7VRPMCCiqcolXd7.Cx6RPPNV1jN;
				rSliCjpZYi4(bL5K7VRPMCCiqcolXd7, mongBangDetailSheet2, double_8, double_9);
				flag2 = true;
			}
			p2viCNfIfaL(mongBangDetailSheet2, ilist_0, num, num2, num14, num15, num16, num17, 25.0);
			list10.Add(mongBangDetailSheet2);
		}
		return list10;
	}

	public static MongBangDetailSheet MDaiL0lUBct(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, double double_0 = 420.0, double double_1 = 297.0, IList<Tuple<double, double, double, double>> ilist_0 = null, double double_2 = 0.0, double double_3 = 0.0, double double_4 = 0.0, double double_5 = 0.0)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		List<MongBangDetailSheet> list = JuliLXGcGpc(akwrFHC4PUYRcdoe76H6_0, double_0, double_1, ilist_0, double_2, double_3, double_4, double_5);
		if (list.Count != 0)
		{
			if (list.Count != 1)
			{
				MongBangDetailSheet mongBangDetailSheet2 = list[0];
				MongBangDetailSheet mongBangDetailSheet3 = new MongBangDetailSheet
				{
					Scene = new DrawingScene(),
					SourceModel = mongBangDetailSheet2.SourceModel,
					SectionCuts = mongBangDetailSheet2.SectionCuts,
					BbsItems = mongBangDetailSheet2.BbsItems,
					TotalConcreteM3 = mongBangDetailSheet2.TotalConcreteM3,
					TotalFormworkM2 = mongBangDetailSheet2.TotalFormworkM2,
					TotalRebarKg = mongBangDetailSheet2.TotalRebarKg,
					SteelRatioKgM3 = mongBangDetailSheet2.SteelRatioKgM3,
					FrameScale = mongBangDetailSheet2.FrameScale,
					McdScale = mongBangDetailSheet2.McdScale,
					McnScale = mongBangDetailSheet2.McnScale,
					OuterWidthMm = mongBangDetailSheet2.OuterWidthMm,
					OuterHeightMm = mongBangDetailSheet2.OuterHeightMm,
					InnerRegionRectScene = mongBangDetailSheet2.InnerRegionRectScene,
					PageIndex = 1,
					TotalPages = list.Count,
					McdOriginXScene = mongBangDetailSheet2.McdOriginXScene,
					McdLengthScale = mongBangDetailSheet2.McdLengthScale
				};
				double num = Math.Max(1.0, mongBangDetailSheet2.FrameScale);
				double num2 = mongBangDetailSheet2.OuterWidthMm * num + 28.0 * num;
				for (int i = 0; i < list.Count; i++)
				{
					MongBangDetailSheet qgBSKWiLUPVys7HbUJTF_ = list[i];
					double double_6 = (double)i * num2;
					Y1hiL2WJDjr(qgBSKWiLUPVys7HbUJTF_, mongBangDetailSheet3, double_6);
				}
				return mongBangDetailSheet3;
			}
			return list[0];
		}
		return new MongBangDetailSheet
		{
			SourceModel = (akwrFHC4PUYRcdoe76H6_0 ?? new MongBangStripModel())
		};
	}

	private static void Y1hiL2WJDjr(MongBangDetailSheet mongBangDetailSheet_0, MongBangDetailSheet mongBangDetailSheet_1, double double_0)
	{
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0945: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		if (mongBangDetailSheet_0 == null || mongBangDetailSheet_1 == null)
		{
			return;
		}
		DrawingScene scene = mongBangDetailSheet_0.Scene;
		if (scene != null)
		{
			foreach (SceneLine line in scene.Lines)
			{
				if (line != null)
				{
					mongBangDetailSheet_1.Scene.Lines.Add(new SceneLine
					{
						X1 = line.X1 + double_0,
						Y1 = line.Y1,
						X2 = line.X2 + double_0,
						Y2 = line.Y2,
						Layer = line.Layer,
						fswsmQdDQEI = line.fswsmQdDQEI,
						Symbol = line.Symbol,
						PLesm6YV1ye = line.PLesm6YV1ye
					});
				}
			}
			foreach (ScenePolyline poly in scene.Polys)
			{
				if (poly != null)
				{
					mongBangDetailSheet_1.Scene.Polys.Add(new ScenePolyline
					{
						kjdsmf7ri0R = poly.kjdsmf7ri0R,
						Layer = poly.Layer,
						JSxsmINC5fp = poly.JSxsmINC5fp,
						Fill = poly.Fill,
						pFcsmSeRDuS = poly.pFcsmSeRDuS,
						Symbol = poly.Symbol,
						uVismWraRWF = poly.uVismWraRWF,
						gl8sm2foyLO = ((poly.gl8sm2foyLO == null) ? new List<Point>() : ((IEnumerable<Point>)poly.gl8sm2foyLO).Select((Func<Point, Point>)((Point pt) =>
						{
							//IL_0015: Unknown result type (might be due to invalid IL or missing references)
							return new Point(pt.X + double_0, pt.Y);
						})).ToList()),
						PeIsmy7IOYS = ((poly.PeIsmy7IOYS != null) ? new List<KeyValuePair<int, double>>(poly.PeIsmy7IOYS) : new List<KeyValuePair<int, double>>())
					});
				}
			}
			foreach (SceneCircle circle in scene.Circles)
			{
				if (circle != null)
				{
					mongBangDetailSheet_1.Scene.Circles.Add(new SceneCircle
					{
						CX = circle.CX + double_0,
						CY = circle.CY,
						R = circle.R,
						Layer = circle.Layer,
						FYQsm1I9AK3 = circle.FYQsm1I9AK3,
						Fill = circle.Fill,
						Symbol = circle.Symbol,
						DcPsm7lB4LY = circle.DcPsm7lB4LY
					});
				}
			}
			foreach (SceneText text in scene.Texts)
			{
				if (text != null)
				{
					mongBangDetailSheet_1.Scene.Texts.Add(new SceneText
					{
						X = text.X + double_0,
						Y = text.Y,
						Text = text.Text,
						Height = text.Height,
						Layer = text.Layer,
						Align = text.Align,
						omusmaMeFcL = text.omusmaMeFcL,
						Underline = text.Underline,
						IbssmKhcXGS = text.IbssmKhcXGS
					});
				}
			}
			foreach (SceneDimension dim in scene.Dims)
			{
				if (dim != null)
				{
					bool flag = string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase);
					mongBangDetailSheet_1.Scene.Dims.Add(new SceneDimension
					{
						X1 = dim.X1 + double_0,
						Y1 = dim.Y1,
						X2 = dim.X2 + double_0,
						Y2 = dim.Y2,
						N0AsmoeEyRh = (flag ? (dim.N0AsmoeEyRh + double_0) : dim.N0AsmoeEyRh),
						Orientation = dim.Orientation,
						Layer = dim.Layer,
						XYSsmklBOOc = dim.XYSsmklBOOc,
						Text = dim.Text
					});
				}
			}
			foreach (SceneLeader leader in scene.Leaders)
			{
				if (leader != null)
				{
					mongBangDetailSheet_1.Scene.Leaders.Add(new SceneLeader
					{
						Layer = leader.Layer,
						zvmsmpKLeg6 = leader.zvmsmpKLeg6,
						gY6smd5Z7uL = ((leader.gY6smd5Z7uL == null) ? new List<Point>() : ((IEnumerable<Point>)leader.gY6smd5Z7uL).Select((Func<Point, Point>)((Point pt) =>
						{
							//IL_0015: Unknown result type (might be due to invalid IL or missing references)
							return new Point(pt.X + double_0, pt.Y);
						})).ToList())
					});
				}
			}
		}
		if (mongBangDetailSheet_0.TitleBlockPreviewLinesScene != null)
		{
			foreach (Tuple<double, double, double, double> item in mongBangDetailSheet_0.TitleBlockPreviewLinesScene)
			{
				if (item != null)
				{
					mongBangDetailSheet_1.TitleBlockPreviewLinesScene.Add(Tuple.Create(item.Item1 + double_0, item.Item2, item.Item3 + double_0, item.Item4));
				}
			}
		}
		if (mongBangDetailSheet_0.CutHandles != null)
		{
			foreach (SectionCutHitTarget cutHandle in mongBangDetailSheet_0.CutHandles)
			{
				mongBangDetailSheet_1.CutHandles.Add(new SectionCutHitTarget
				{
					CutIndex = cutHandle.CutIndex,
					StationMm = cutHandle.StationMm,
					HitBoundsScene = HIjiCm1Ptqe(cutHandle.HitBoundsScene, double_0, 0.0)
				});
			}
		}
		Point val;
		if (mongBangDetailSheet_0.TagHandles != null)
		{
			foreach (RebarMarkHitTarget tagHandle in mongBangDetailSheet_0.TagHandles)
			{
				List<RebarMarkHitTarget> tagHandles = mongBangDetailSheet_1.TagHandles;
				RebarMarkHitTarget rebarMarkHitTarget = new RebarMarkHitTarget
				{
					BarMark = tagHandle.BarMark
				};
				val = tagHandle.AnchorScene;
				double num = val.X + double_0;
				val = tagHandle.AnchorScene;
				rebarMarkHitTarget.AnchorScene = new Point(num, val.Y);
				rebarMarkHitTarget.HitBoundsScene = HIjiCm1Ptqe(tagHandle.HitBoundsScene, double_0, 0.0);
				tagHandles.Add(rebarMarkHitTarget);
			}
		}
		if (mongBangDetailSheet_0.BlockHandles != null)
		{
			foreach (ViewBlockHitTarget blockHandle in mongBangDetailSheet_0.BlockHandles)
			{
				mongBangDetailSheet_1.BlockHandles.Add(new ViewBlockHitTarget
				{
					Kind = blockHandle.Kind,
					CutIndex = blockHandle.CutIndex,
					BoundsScene = HIjiCm1Ptqe(blockHandle.BoundsScene, double_0, 0.0)
				});
			}
		}
		if (mongBangDetailSheet_0.BarDotHandles != null)
		{
			foreach (SectionBarDotHitTarget barDotHandle in mongBangDetailSheet_0.BarDotHandles)
			{
				List<SectionBarDotHitTarget> barDotHandles = mongBangDetailSheet_1.BarDotHandles;
				SectionBarDotHitTarget sectionBarDotHitTarget = new SectionBarDotHitTarget
				{
					CutIndex = barDotHandle.CutIndex,
					ColumnIndex = barDotHandle.ColumnIndex,
					IsTopRow = barDotHandle.IsTopRow
				};
				val = barDotHandle.CenterScene;
				double num2 = val.X + double_0;
				val = barDotHandle.CenterScene;
				sectionBarDotHitTarget.CenterScene = new Point(num2, val.Y);
				sectionBarDotHitTarget.RadiusScene = barDotHandle.RadiusScene;
				sectionBarDotHitTarget.HitBoundsScene = HIjiCm1Ptqe(barDotHandle.HitBoundsScene, double_0, 0.0);
				barDotHandles.Add(sectionBarDotHitTarget);
			}
		}
		if (mongBangDetailSheet_0.RebarHits != null)
		{
			foreach (DetailRebarHitTarget rebarHit in mongBangDetailSheet_0.RebarHits)
			{
				List<DetailRebarHitTarget> rebarHits = mongBangDetailSheet_1.RebarHits;
				DetailRebarHitTarget detailRebarHitTarget = new DetailRebarHitTarget
				{
					BarMark = rebarHit.BarMark,
					ViewKind = rebarHit.ViewKind,
					CutIndex = rebarHit.CutIndex,
					SpanIndex = rebarHit.SpanIndex,
					IsPointDot = rebarHit.IsPointDot
				};
				val = rebarHit.P1Scene;
				double num3 = val.X + double_0;
				val = rebarHit.P1Scene;
				detailRebarHitTarget.P1Scene = new Point(num3, val.Y);
				val = rebarHit.P2Scene;
				double num4 = val.X + double_0;
				val = rebarHit.P2Scene;
				detailRebarHitTarget.P2Scene = new Point(num4, val.Y);
				detailRebarHitTarget.RadiusScene = rebarHit.RadiusScene;
				detailRebarHitTarget.BoundsScene = HIjiCm1Ptqe(rebarHit.BoundsScene, double_0, 0.0);
				detailRebarHitTarget.TooltipText = rebarHit.TooltipText;
				rebarHits.Add(detailRebarHitTarget);
			}
		}
		if (mongBangDetailSheet_0.SpanBoxes == null)
		{
			return;
		}
		foreach (SpanLabelHitTarget spanBox in mongBangDetailSheet_0.SpanBoxes)
		{
			mongBangDetailSheet_1.SpanBoxes.Add(new SpanLabelHitTarget
			{
				SpanIndex = spanBox.SpanIndex,
				Label = spanBox.Label,
				BoundsScene = HIjiCm1Ptqe(spanBox.BoundsScene, double_0, 0.0)
			});
		}
	}

	private static hrfXgmRZ9whhKr94mua7 BAciLfuSksv(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		double num = Math.Max(500.0, (akwrFHC4PUYRcdoe76H6_0.Length <= 0.0) ? 10000.0 : akwrFHC4PUYRcdoe76H6_0.Length);
		double num2 = Math.Max(200.0, (akwrFHC4PUYRcdoe76H6_0.Width <= 0.0) ? 1600.0 : akwrFHC4PUYRcdoe76H6_0.Width);
		double num3 = Math.Max(100.0, Math.Min(num2, (akwrFHC4PUYRcdoe76H6_0.BeamWidth <= 0.0) ? 500.0 : akwrFHC4PUYRcdoe76H6_0.BeamWidth));
		double num4 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.H1);
		double num5 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.H2);
		double num6 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.H3);
		if (!(num4 + num5 + num6 >= 50.0))
		{
			double num7 = ((!(akwrFHC4PUYRcdoe76H6_0.Height <= 50.0)) ? akwrFHC4PUYRcdoe76H6_0.Height : 600.0);
			num4 = Math.Round(num7 * 0.42);
			num5 = Math.Round(num7 * 0.25);
			num6 = Math.Max(50.0, num7 - num4 - num5);
		}
		double num8 = num4 + num5 + num6;
		double num9 = akwrFHC4PUYRcdoe76H6_0.B1;
		double num10 = akwrFHC4PUYRcdoe76H6_0.B2;
		if (!(num9 >= num3 * 0.5 - 1.0) || num10 < num3 * 0.5 - 1.0 || !(Math.Abs(num9 + num10 - num2) <= 10.0))
		{
			num9 = num2 * 0.5;
			num10 = num2 * 0.5;
		}
		else
		{
			num2 = num9 + num10;
		}
		double cover = S73iCr2GJJM((akwrFHC4PUYRcdoe76H6_0.Cover <= 0) ? 30.0 : ((double)akwrFHC4PUYRcdoe76H6_0.Cover), 15.0, 100.0);
		double ya5RZmVED3m = ((akwrFHC4PUYRcdoe76H6_0.RoundingStepMM <= 0.0) ? 50.0 : akwrFHC4PUYRcdoe76H6_0.RoundingStepMM);
		int stripCount = Math.Max(1, akwrFHC4PUYRcdoe76H6_0.StripCount);
		List<MongBangSupport> list = new List<MongBangSupport>();
		if (akwrFHC4PUYRcdoe76H6_0.Supports != null)
		{
			foreach (MongBangSupport support in akwrFHC4PUYRcdoe76H6_0.Supports)
			{
				if (support != null && support.IsActive)
				{
					list.Add(support);
				}
			}
			list.Sort((MongBangSupport a, MongBangSupport b) => a.Station.CompareTo(b.Station));
		}
		List<MongBangStirrupSpan> list2 = new List<MongBangStirrupSpan>();
		if (akwrFHC4PUYRcdoe76H6_0.Spans != null && akwrFHC4PUYRcdoe76H6_0.Spans.Count > 0)
		{
			foreach (MongBangStirrupSpan span in akwrFHC4PUYRcdoe76H6_0.Spans)
			{
				if (span != null && span.EndStation - span.StartStation >= 50.0)
				{
					list2.Add(span);
				}
			}
			list2.Sort((MongBangStirrupSpan a, MongBangStirrupSpan b) => a.StartStation.CompareTo(b.StartStation));
		}
		if (list2.Count == 0)
		{
			List<double> list3 = new List<double> { 0.0 };
			foreach (MongBangSupport item in list)
			{
				list3.Add(S73iCr2GJJM(item.Station, 0.0, num));
			}
			list3.Add(num);
			list3.Sort();
			List<double> list4 = new List<double>();
			foreach (double item2 in list3)
			{
				if (list4.Count == 0 || Math.Abs(item2 - list4[list4.Count - 1]) > 10.0)
				{
					list4.Add(item2);
				}
			}
			int num11 = 1;
			string diameter = ((akwrFHC4PUYRcdoe76H6_0.MainStirrup != null && !string.IsNullOrWhiteSpace(akwrFHC4PUYRcdoe76H6_0.MainStirrup.Diameter)) ? akwrFHC4PUYRcdoe76H6_0.MainStirrup.Diameter : "D8");
			double num12 = ((akwrFHC4PUYRcdoe76H6_0.MainStirrup == null || akwrFHC4PUYRcdoe76H6_0.MainStirrup.Spacing <= 0.0) ? 200.0 : akwrFHC4PUYRcdoe76H6_0.MainStirrup.Spacing);
			for (int num13 = 0; num13 + 1 < list4.Count; num13++)
			{
				double num14 = list4[num13];
				double num15 = list4[num13 + 1];
				if (!(num15 - num14 >= 50.0))
				{
					continue;
				}
				bool flag = false;
				foreach (MongBangSupport item3 in list)
				{
					double num16 = ((item3.Width <= 0.0) ? 300.0 : item3.Width);
					if (num14 >= item3.Station - num16 * 0.5 - 10.0 && !(num15 > item3.Station + num16 * 0.5 + 10.0))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list2.Add(new MongBangStirrupSpan
					{
						Index = num11++,
						StartStation = num14,
						EndStation = num15,
						Diameter = diameter,
						Spacing = num12,
						SpacingDense = Math.Min(num12, 100.0),
						LayoutType = ((num15 - num14 >= 1000.0) ? "Theo Zone" : "Rải đều")
					});
				}
			}
		}
		double double_;
		bool kvgRZTgUGFq;
		if (akwrFHC4PUYRcdoe76H6_0.HasTopElevation)
		{
			double_ = akwrFHC4PUYRcdoe76H6_0.TopElevationMm / 1000.0;
			kvgRZTgUGFq = true;
		}
		else if (!(kvgRZTgUGFq = qX1iCu6hIiO(akwrFHC4PUYRcdoe76H6_0.LevelName, out double_)))
		{
			double_ = 0.0;
		}
		double kgnRZZ3EUr = double_ - num8 / 1000.0;
		return new hrfXgmRZ9whhKr94mua7
		{
			Length = num,
			Width = num2,
			BeamWidth = num3,
			H1 = num4,
			H2 = num5,
			H3 = num6,
			iK8RZxVjQrG = num8,
			B1 = num9,
			B2 = num10,
			Cover = cover,
			ya5RZmVED3m = ya5RZmVED3m,
			StripCount = stripCount,
			xi8RZjmSd4d = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.LeanConcreteThickMm),
			eEcRZNAbO6q = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.LeanConcreteOffsetMm),
			gdFRZcusJqw = (akwrFHC4PUYRcdoe76H6_0.ShowLeanConcrete && akwrFHC4PUYRcdoe76H6_0.LeanConcreteThickMm > 1.0),
			kvgRZTgUGFq = kvgRZTgUGFq,
			tsfRZ3Bx34X = double_,
			KgnRZZ3EUr3 = kgnRZZ3EUr,
			Supports = list,
			Spans = list2
		};
	}

	private static vIuBiuRZ5P57OAbRWl5r uogiLI5NCxC(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1)
	{
		vIuBiuRZ5P57OAbRWl5r vIuBiuRZ5P57OAbRWl5r2 = new vIuBiuRZ5P57OAbRWl5r();
		int num = 1;
		double num2 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainStirrup?.Diameter, 8.0);
		double num3 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainTop?.Diameter, 16.0);
		double num4 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainBottom?.Diameter, 20.0);
		double num5 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainTopLayer2?.Diameter, num3);
		double num6 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2?.Diameter, num4);
		double num7 = ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - num2 - 0.5 * num3;
		double num8 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + num2 + 0.5 * num4;
		if (akwrFHC4PUYRcdoe76H6_0.MainTop != null && akwrFHC4PUYRcdoe76H6_0.MainTop.IsEnabled && akwrFHC4PUYRcdoe76H6_0.MainTop.Quantity > 0)
		{
			int num9 = Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainTop.Quantity);
			double cover = ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
			double num10 = Math.Max(cover + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num11 = num10 - cover;
			double num12 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.AnchorageTopLength);
			double num13 = Math.Round(num11 + 2.0 * num12);
			int num14 = num++;
			string text = v8ciCIuiIWK(num3);
			string text2 = ((!(num12 <= 1.0)) ? "HT_04_DOWN" : "HT_01");
			vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
			{
				BarMark = num14,
				Oa8RZRdrE7l = "TOP_L1",
				RoleName = "Thép chủ trên L1",
				zNtRZJixmfw = text,
				DiaMm = num3,
				Quantity = num9,
				S9kRZDIyo7t = cover,
				YsJRZb062uV = num10,
				HBGRZv8b3ZH = num12,
				VrqRZBaNHct = num12,
				yTVRZGZVkEt = true,
				h2WRZhAFvNb = true,
				IE8RZ6asAYS = 0,
				wgyRZruLQvV = num7,
				LengthMm = num13,
				ShapeCode = text2
			});
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, num14, "Thép chủ trên L1", text2, text, num3, (num12 <= 1.0) ? num11 : num12, (num12 <= 1.0) ? 0.0 : num11, (num12 <= 1.0) ? 0.0 : num12, num13, num9, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		double num15 = Math.Max(34.0, num3);
		double num16 = num7 - 0.5 * num3 - num15 - 0.5 * num5;
		if (akwrFHC4PUYRcdoe76H6_0.MainTopLayer2 != null && akwrFHC4PUYRcdoe76H6_0.MainTopLayer2.IsEnabled && akwrFHC4PUYRcdoe76H6_0.MainTopLayer2.Quantity > 0)
		{
			int num17 = Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainTopLayer2.Quantity);
			double cover2 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
			double num18 = Math.Max(cover2 + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num19 = Math.Round(num18 - cover2);
			int num20 = num++;
			string text3 = v8ciCIuiIWK(num5);
			vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
			{
				BarMark = num20,
				Oa8RZRdrE7l = "TOP_L2",
				RoleName = "Thép chủ trên L2",
				zNtRZJixmfw = text3,
				DiaMm = num5,
				Quantity = num17,
				S9kRZDIyo7t = cover2,
				YsJRZb062uV = num18,
				h2WRZhAFvNb = true,
				IE8RZ6asAYS = 1,
				wgyRZruLQvV = num16,
				LengthMm = num19,
				ShapeCode = "HT_01"
			});
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, num20, "Thép chủ trên L2", "HT_01", text3, num5, num19, 0.0, 0.0, num19, num17, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		if (akwrFHC4PUYRcdoe76H6_0.IsMainTopExtraEnabled && akwrFHC4PUYRcdoe76H6_0.MainTopExtraList != null && ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count > 0)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			double wgyRZruLQvV = ((akwrFHC4PUYRcdoe76H6_0.MainTopLayer2 != null && akwrFHC4PUYRcdoe76H6_0.MainTopLayer2.IsEnabled) ? (num16 - Math.Max(32.0, num5)) : num16);
			foreach (MongBangExtraRebar g0RRR7P4uP8 in akwrFHC4PUYRcdoe76H6_0.MainTopExtraList)
			{
				if (g0RRR7P4uP8 == null || !g0RRR7P4uP8.IsValid)
				{
					continue;
				}
				int num21 = VYYiCyVpbki(g0RRR7P4uP8.LocationName) - 1;
				if (num21 < 0 || num21 >= ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count)
				{
					num21 = ((hrfXgmRZ9whhKr94mua7)object_1).Spans.FindIndex((MongBangStirrupSpan s) => string.Equals(s.Name, g0RRR7P4uP8.LocationName, StringComparison.OrdinalIgnoreCase));
				}
				if (num21 < 0 || num21 >= ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count)
				{
					continue;
				}
				MongBangStirrupSpan mongBangStirrupSpan = ((hrfXgmRZ9whhKr94mua7)object_1).Spans[num21];
				if (!(mongBangStirrupSpan.Length < 400.0))
				{
					double num22 = vvPiCfut2Q9(g0RRR7P4uP8.Diameter, num3);
					MongBangSupport mongBangSupport = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan.StartStation);
					MongBangSupport mongBangSupport2 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan.EndStation);
					double num23;
					if (mongBangSupport == null)
					{
						num23 = 0.0;
					}
					else
					{
						num23 = ((!(mongBangSupport.Width <= 0.0)) ? mongBangSupport.Width : 300.0);
					}
					double num24;
					if (mongBangSupport2 == null)
					{
						num24 = 0.0;
					}
					else
					{
						num24 = ((mongBangSupport2.Width <= 0.0) ? 300.0 : mongBangSupport2.Width);
					}
					double num25 = ((mongBangSupport != null) ? (mongBangStirrupSpan.StartStation + 0.5 * num23) : mongBangStirrupSpan.StartStation);
					double num26 = ((mongBangSupport2 != null) ? (mongBangStirrupSpan.EndStation - 0.5 * num24) : mongBangStirrupSpan.EndStation);
					double num27 = Math.Max(100.0, num26 - num25);
					double num28 = ((num27 <= 100.0) ? num27 : (num27 - 100.0));
					double num29 = ((akwrFHC4PUYRcdoe76H6_0.TopZoneRatio <= 0.0) ? 4.0 : akwrFHC4PUYRcdoe76H6_0.TopZoneRatio);
					double num30 = TfXiCXJQqqq(num28 / num29, ((hrfXgmRZ9whhKr94mua7)object_1).ya5RZmVED3m);
					if (!(2.0 * num30 < num28))
					{
						num30 = num28 / 3.0;
					}
					double num31 = g0RRR7P4uP8.LeftOffset ?? (num30 + 50.0);
					double num32 = g0RRR7P4uP8.RightOffset ?? (num30 + 50.0);
					double num33 = S73iCr2GJJM(TfXiCXJQqqq(num25 + num31, 5.0), ((hrfXgmRZ9whhKr94mua7)object_1).Cover, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - 150.0);
					double num34 = S73iCr2GJJM(TfXiCXJQqqq(num26 - num32, 5.0), num33 + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
					double num35 = Math.Round(num34 - num33);
					string text4 = v8ciCIuiIWK(num22);
					string key = $"TOP_EX|{text4}|{num35:0}";
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = (dictionary[key] = num++);
						cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, value, "Gia cường nhịp (trên)", "HT_01", text4, num22, num35, 0.0, 0.0, num35, g0RRR7P4uP8.Quantity, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
					}
					else
					{
						VoIiL5ubbDf(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, value, g0RRR7P4uP8.Quantity, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
					}
					vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
					{
						BarMark = value,
						Oa8RZRdrE7l = "TOP_EX",
						RoleName = "Gia cường " + mongBangStirrupSpan.Name,
						zNtRZJixmfw = text4,
						DiaMm = num22,
						Quantity = g0RRR7P4uP8.Quantity,
						S9kRZDIyo7t = num33,
						YsJRZb062uV = num34,
						h2WRZhAFvNb = true,
						xlMRZw3K2mV = true,
						IE8RZ6asAYS = 2,
						wgyRZruLQvV = wgyRZruLQvV,
						LengthMm = num35,
						ShapeCode = "HT_01"
					});
				}
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.MainBottom != null && akwrFHC4PUYRcdoe76H6_0.MainBottom.IsEnabled && akwrFHC4PUYRcdoe76H6_0.MainBottom.Quantity > 0)
		{
			int num37 = Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainBottom.Quantity);
			double num38 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.MainBottomOffsetMM);
			double num39 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + num38;
			double num40 = Math.Max(num39 + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - num38);
			double num41 = num40 - num39;
			double num42 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.AnchorageBottomLength);
			double num43 = Math.Round(num41 + 2.0 * num42);
			int num44 = num++;
			string text5 = v8ciCIuiIWK(num4);
			string text6 = ((num42 <= 1.0) ? "HT_01" : "HT_04");
			vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
			{
				BarMark = num44,
				Oa8RZRdrE7l = "BOT_L1",
				RoleName = "Thép chủ dưới L1",
				zNtRZJixmfw = text5,
				DiaMm = num4,
				Quantity = num37,
				S9kRZDIyo7t = num39,
				YsJRZb062uV = num40,
				HBGRZv8b3ZH = num42,
				VrqRZBaNHct = num42,
				yTVRZGZVkEt = false,
				h2WRZhAFvNb = false,
				IE8RZ6asAYS = 0,
				wgyRZruLQvV = num8,
				LengthMm = num43,
				ShapeCode = text6
			});
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, num44, "Thép chủ dưới L1", text6, text5, num4, (num42 <= 1.0) ? num41 : num42, (num42 <= 1.0) ? 0.0 : num41, (num42 <= 1.0) ? 0.0 : num42, num43, num37, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		double num45 = Math.Max(34.0, num4);
		double num46 = num8 + 0.5 * num4 + num45 + 0.5 * num6;
		if (akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2 != null && akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2.IsEnabled && akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2.Quantity > 0)
		{
			int num47 = Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2.Quantity);
			double num48 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.MainBottomOffsetMM);
			double num49 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + num48;
			double num50 = Math.Max(num49 + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - num48);
			double num51 = Math.Round(num50 - num49);
			int num52 = num++;
			string text7 = v8ciCIuiIWK(num6);
			vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
			{
				BarMark = num52,
				Oa8RZRdrE7l = "BOT_L2",
				RoleName = "Thép chủ dưới L2",
				zNtRZJixmfw = text7,
				DiaMm = num6,
				Quantity = num47,
				S9kRZDIyo7t = num49,
				YsJRZb062uV = num50,
				h2WRZhAFvNb = false,
				IE8RZ6asAYS = 1,
				wgyRZruLQvV = num46,
				LengthMm = num51,
				ShapeCode = "HT_01"
			});
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, num52, "Thép chủ dưới L2", "HT_01", text7, num6, num51, 0.0, 0.0, num51, num47, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		if (akwrFHC4PUYRcdoe76H6_0.IsMainBottomExtraEnabled && akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList != null && ((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count > 0)
		{
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			double wgyRZruLQvV2 = ((akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2 == null || !akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2.IsEnabled) ? num46 : (num46 + Math.Max(32.0, num6)));
			foreach (MongBangExtraRebar Hb3RRqQoNFy in akwrFHC4PUYRcdoe76H6_0.MainBottomExtraList)
			{
				if (Hb3RRqQoNFy == null || !Hb3RRqQoNFy.IsValid)
				{
					continue;
				}
				int num53 = VYYiCyVpbki(Hb3RRqQoNFy.LocationName) - 1;
				MongBangSupport tlKRRKWhSSN = ((num53 >= 0 && num53 < ((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count) ? ((hrfXgmRZ9whhKr94mua7)object_1).Supports[num53] : ((hrfXgmRZ9whhKr94mua7)object_1).Supports.FirstOrDefault((MongBangSupport s) => string.Equals(s.ElementName, Hb3RRqQoNFy.LocationName, StringComparison.OrdinalIgnoreCase)));
				if (tlKRRKWhSSN == null)
				{
					continue;
				}
				double num54 = vvPiCfut2Q9(Hb3RRqQoNFy.Diameter, num4);
				double lrFRREVuh43 = ((tlKRRKWhSSN.Width <= 0.0) ? 300.0 : tlKRRKWhSSN.Width);
				double num55 = ((akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio <= 0.0) ? 4.0 : akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio);
				MongBangStirrupSpan mongBangStirrupSpan2 = ((hrfXgmRZ9whhKr94mua7)object_1).Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.EndStation - tlKRRKWhSSN.Station) <= 0.5 * lrFRREVuh43 + 25.0);
				MongBangStirrupSpan mongBangStirrupSpan3 = ((hrfXgmRZ9whhKr94mua7)object_1).Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.StartStation - tlKRRKWhSSN.Station) <= 0.5 * lrFRREVuh43 + 25.0);
				double num56;
				if (mongBangStirrupSpan2 == null)
				{
					num56 = Hb3RRqQoNFy.LeftOffset.GetValueOrDefault();
				}
				else
				{
					MongBangSupport mongBangSupport3 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan2.StartStation);
					double num57;
					if (mongBangSupport3 == null)
					{
						num57 = 0.0;
					}
					else
					{
						num57 = ((mongBangSupport3.Width <= 0.0) ? 300.0 : mongBangSupport3.Width);
					}
					double num58 = Math.Max(100.0, mongBangStirrupSpan2.Length - 0.5 * lrFRREVuh43 - 0.5 * num57);
					double num59 = ((num58 <= 100.0) ? num58 : (num58 - 100.0));
					double num60 = TfXiCXJQqqq(num59 / num55, ((hrfXgmRZ9whhKr94mua7)object_1).ya5RZmVED3m);
					if (!(2.0 * num60 < num59))
					{
						num60 = num59 / 3.0;
					}
					num56 = Hb3RRqQoNFy.LeftOffset ?? (num60 + 50.0);
				}
				double num65;
				if (mongBangStirrupSpan3 != null)
				{
					MongBangSupport mongBangSupport4 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan3.EndStation);
					double num61;
					if (mongBangSupport4 == null)
					{
						num61 = 0.0;
					}
					else
					{
						num61 = ((!(mongBangSupport4.Width <= 0.0)) ? mongBangSupport4.Width : 300.0);
					}
					double num62 = Math.Max(100.0, mongBangStirrupSpan3.Length - 0.5 * lrFRREVuh43 - 0.5 * num61);
					double num63 = ((!(num62 > 100.0)) ? num62 : (num62 - 100.0));
					double num64 = TfXiCXJQqqq(num63 / num55, ((hrfXgmRZ9whhKr94mua7)object_1).ya5RZmVED3m);
					if (!(2.0 * num64 < num63))
					{
						num64 = num63 / 3.0;
					}
					num65 = Hb3RRqQoNFy.RightOffset ?? (num64 + 50.0);
				}
				else
				{
					num65 = Hb3RRqQoNFy.RightOffset.GetValueOrDefault();
				}
				double num66 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.ExtraBottomOffsetMM);
				double num67 = ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.ExtraBottomOffsetMM);
				double num68 = ((!Hb3RRqQoNFy.LeftOffset.HasValue) ? TfXiCXJQqqq(tlKRRKWhSSN.Station - 0.5 * lrFRREVuh43 - num56, 5.0) : (tlKRRKWhSSN.Station - 0.5 * lrFRREVuh43 - num56));
				double num69 = (Hb3RRqQoNFy.RightOffset.HasValue ? (tlKRRKWhSSN.Station + 0.5 * lrFRREVuh43 + num65) : TfXiCXJQqqq(tlKRRKWhSSN.Station + 0.5 * lrFRREVuh43 + num65, 5.0));
				bool flag = false;
				bool flag2 = false;
				if (!(num68 > num66 + 5.0))
				{
					num68 = num66;
					flag = true;
				}
				if (!(num69 < num67 - 5.0))
				{
					num69 = num67;
					flag2 = true;
				}
				if (!(num69 > num68 + 50.0))
				{
					num69 = Math.Min(num67, num68 + 200.0);
				}
				double num70 = Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.AnchorageBottomLength);
				double num71 = ((!flag) ? 0.0 : num70);
				double num72 = (flag2 ? num70 : 0.0);
				double num73 = Math.Round(num69 - num68);
				double num74 = Math.Round(num73 + num71 + num72);
				string text8;
				if ((flag & flag2) && !(num70 <= 1.0))
				{
					text8 = "HT_04";
				}
				else
				{
					text8 = (((flag | flag2) && !(num70 <= 1.0)) ? "HT_02" : "HT_01");
				}
				string text9 = v8ciCIuiIWK(num54);
				string key2 = $"BOT_EX|{text9}|{text8}|{num74:0}";
				if (!dictionary2.TryGetValue(key2, out var value2))
				{
					value2 = (dictionary2[key2] = num++);
					cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, value2, "Gia cường gối (dưới)", text8, text9, num54, (num71 <= 0.0) ? num73 : num71, (num71 <= 0.0) ? num72 : num73, (num71 <= 0.0) ? 0.0 : num72, num74, Hb3RRqQoNFy.Quantity, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
				}
				else
				{
					VoIiL5ubbDf(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, value2, Hb3RRqQoNFy.Quantity, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
				}
				vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
				{
					BarMark = value2,
					Oa8RZRdrE7l = "BOT_EX",
					RoleName = "Gia cường " + (tlKRRKWhSSN.ElementName ?? ("Gối " + (num53 + 1))),
					zNtRZJixmfw = text9,
					DiaMm = num54,
					Quantity = Hb3RRqQoNFy.Quantity,
					S9kRZDIyo7t = num68,
					YsJRZb062uV = num69,
					HBGRZv8b3ZH = num71,
					VrqRZBaNHct = num72,
					yTVRZGZVkEt = false,
					h2WRZhAFvNb = false,
					xlMRZw3K2mV = true,
					IE8RZ6asAYS = 2,
					wgyRZruLQvV = wgyRZruLQvV2,
					LengthMm = num74,
					ShapeCode = text8
				});
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.HasSideConstruction && akwrFHC4PUYRcdoe76H6_0.SideBar != null && akwrFHC4PUYRcdoe76H6_0.SideBar.IsEnabled && akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity > 0)
		{
			int quantity = akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity;
			int num76 = quantity * 2;
			double num77 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SideBar.Diameter, 12.0);
			double cover3 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
			double num78 = Math.Max(cover3 + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num79 = Math.Round(num78 - cover3);
			int num80 = num++;
			string text10 = v8ciCIuiIWK(num77);
			for (int num81 = 1; num81 <= quantity; num81++)
			{
				double wgyRZruLQvV3 = num8 + (num7 - num8) * (double)num81 / ((double)quantity + 1.0);
				vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3.Add(new ow66L2RZPou06s2hUWo9
				{
					BarMark = num80,
					Oa8RZRdrE7l = "SIDE",
					RoleName = "Thép cấu tạo hông",
					zNtRZJixmfw = text10,
					DiaMm = num77,
					Quantity = ((num81 == 1) ? num76 : 0),
					S9kRZDIyo7t = cover3,
					YsJRZb062uV = num78,
					bfARZQCxGNh = true,
					IE8RZ6asAYS = num81 - 1,
					wgyRZruLQvV = wgyRZruLQvV3,
					LengthMm = num79,
					ShapeCode = "HT_01"
				});
			}
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, num80, "Thép cấu tạo hông", "HT_01", text10, num77, num79, 0.0, 0.0, num79, num76, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		vIuBiuRZ5P57OAbRWl5r2.e98RZOIhthp = num2;
		vIuBiuRZ5P57OAbRWl5r2.r82RZ7NKIdB = v8ciCIuiIWK(num2);
		KtZiLWsYleO(akwrFHC4PUYRcdoe76H6_0, object_1, vIuBiuRZ5P57OAbRWl5r2);
		if (akwrFHC4PUYRcdoe76H6_0.MainStirrup != null && akwrFHC4PUYRcdoe76H6_0.MainStirrup.IsEnabled && vIuBiuRZ5P57OAbRWl5r2.StirrupZones.Count > 0)
		{
			int num82 = 0;
			foreach (TtCNHxRZX6wbTOZQ2n3s stirrupZone in vIuBiuRZ5P57OAbRWl5r2.StirrupZones)
			{
				num82 += stirrupZone.BarCount;
			}
			double num83 = Math.Max(60.0, ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num84 = Math.Max(100.0, ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num85 = Math.Max(60.0, 10.0 * num2);
			double double_ = Math.Round(2.0 * (num83 + num84) + 2.0 * num85);
			vIuBiuRZ5P57OAbRWl5r2.febRZ1DCWh5 = num++;
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, vIuBiuRZ5P57OAbRWl5r2.febRZ1DCWh5, "Đai chính dầm", "HT_22", vIuBiuRZ5P57OAbRWl5r2.r82RZ7NKIdB, num2, num83, num84, num85, double_, num82, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		if (akwrFHC4PUYRcdoe76H6_0.HasSingleLegStirrup && akwrFHC4PUYRcdoe76H6_0.SingleStirrupPairs != null && akwrFHC4PUYRcdoe76H6_0.SingleStirrupPairs.Count > 0)
		{
			double num86 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SingleLegStirrup?.Diameter, num2);
			string text11 = v8ciCIuiIWK(num86);
			int num87 = 0;
			foreach (TtCNHxRZX6wbTOZQ2n3s stirrupZone2 in vIuBiuRZ5P57OAbRWl5r2.StirrupZones)
			{
				num87 += stirrupZone2.BarCount;
			}
			if (num87 <= 0)
			{
				num87 = Math.Max(1, (int)Math.Floor(((hrfXgmRZ9whhKr94mua7)object_1).Length / 200.0));
			}
			int num88 = ((akwrFHC4PUYRcdoe76H6_0.MainTop == null) ? 2 : Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainTop.Quantity));
			double num89 = Math.Max(60.0, ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num90 = Math.Max(20.0, num89 - num2 - num3);
			double num91 = Math.Max(100.0, ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			Dictionary<string, int> dictionary3 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			foreach (int[] singleStirrupPair in akwrFHC4PUYRcdoe76H6_0.SingleStirrupPairs)
			{
				if (singleStirrupPair == null || singleStirrupPair.Length < 2)
				{
					continue;
				}
				int num92 = singleStirrupPair[0];
				int num93 = singleStirrupPair[1];
				if (num92 < 0 || num93 < 0)
				{
					continue;
				}
				bool flag3 = num92 != num93;
				int num94 = Math.Min(num92, num93);
				int num95 = Math.Max(num92, num93);
				if (num94 < num88 && num95 < num88)
				{
					double num96;
					double num97;
					double num98;
					double double_2;
					string text12;
					string string_;
					if (!flag3)
					{
						num96 = num91;
						num97 = 0.0;
						num98 = Math.Max(50.0, 8.0 * num86);
						double_2 = Math.Round(num96 + 2.0 * num98);
						text12 = "HT_16";
						string_ = "Đai C đứng cấu tạo";
					}
					else
					{
						double num99 = ((num88 <= 1) ? 0.0 : (-0.5 * num90 + num90 * (double)num94 / ((double)num88 - 1.0)));
						double num100 = ((num88 <= 1) ? 0.0 : (-0.5 * num90 + num90 * (double)num95 / ((double)num88 - 1.0)));
						num96 = Math.Max(100.0, Math.Round(num100 - num99 + num3 + num86));
						num97 = num91;
						num98 = Math.Max(60.0, 10.0 * num86);
						double_2 = Math.Round(2.0 * (num96 + num97) + 2.0 * num98);
						text12 = "HT_22";
						string_ = "Đai kín lồng trong";
					}
					string key3 = $"{text12}|{text11}|{num96:0}x{num97:0}";
					if (dictionary3.TryGetValue(key3, out var value3))
					{
						VoIiL5ubbDf(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, value3, num87, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
					}
					else
					{
						value3 = (dictionary3[key3] = num++);
						cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, value3, string_, text12, text11, num86, num96, num97, num98, double_2, num87, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
					}
					vIuBiuRZ5P57OAbRWl5r2.QvMRZqilGcM.Add(new meYq2ARZIIdBI4qRGXZo
					{
						BarMark = value3,
						dY4RZyQaC21 = num94,
						jJpRZS1GU7g = num95,
						jAdRZW8uF3a = flag3,
						KoNRZ8GBQSR = text11,
						DiaMm = num86
					});
				}
			}
		}
		double num102 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SideTie?.Diameter, 8.0);
		string string_2 = v8ciCIuiIWK(num102);
		double num103 = ((akwrFHC4PUYRcdoe76H6_0.SideTie == null || akwrFHC4PUYRcdoe76H6_0.SideTie.Spacing <= 20.0) ? 500.0 : akwrFHC4PUYRcdoe76H6_0.SideTie.Spacing);
		double num104 = Math.Max(60.0, ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
		double num105 = Math.Max(50.0, 8.0 * num102);
		double double_3 = Math.Round(num104 + 2.0 * num105);
		if (akwrFHC4PUYRcdoe76H6_0.HasSideConstruction && akwrFHC4PUYRcdoe76H6_0.SideBar != null && akwrFHC4PUYRcdoe76H6_0.SideBar.IsEnabled && akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity > 0)
		{
			int int_ = ((int)Math.Floor(Math.Max(100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 200.0) / num103) + 1) * akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity;
			vIuBiuRZ5P57OAbRWl5r2.sCORZggeNrV = num++;
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, vIuBiuRZ5P57OAbRWl5r2.sCORZggeNrV, "Đai C ngang hông", "HT_16", string_2, num102, num104, 0.0, num105, double_3, int_, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		int num106 = 0;
		if (akwrFHC4PUYRcdoe76H6_0.MainTopLayer2 != null && akwrFHC4PUYRcdoe76H6_0.MainTopLayer2.IsEnabled && akwrFHC4PUYRcdoe76H6_0.MainTopLayer2.Quantity > 0)
		{
			num106 += (int)Math.Floor(Math.Max(100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 200.0) / num103) + 1;
		}
		if (akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2 != null && akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2.IsEnabled && akwrFHC4PUYRcdoe76H6_0.MainBottomLayer2.Quantity > 0)
		{
			num106 += (int)Math.Floor(Math.Max(100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 200.0) / num103) + 1;
		}
		foreach (ow66L2RZPou06s2hUWo9 item in vIuBiuRZ5P57OAbRWl5r2.yeyRZugYbh3)
		{
			if (item.xlMRZw3K2mV && item.Quantity > 2)
			{
				num106 += (int)Math.Floor(Math.Max(100.0, item.YsJRZb062uV - item.S9kRZDIyo7t) / num103) + 1;
			}
		}
		if (num106 > 0)
		{
			if (vIuBiuRZ5P57OAbRWl5r2.sCORZggeNrV <= 0)
			{
				vIuBiuRZ5P57OAbRWl5r2.X8nRZaMiBPV = num++;
				cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, vIuBiuRZ5P57OAbRWl5r2.X8nRZaMiBPV, "Đai C giữ lớp 2", "HT_16", string_2, num102, num104, 0.0, num105, double_3, num106, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
			}
			else
			{
				vIuBiuRZ5P57OAbRWl5r2.X8nRZaMiBPV = vIuBiuRZ5P57OAbRWl5r2.sCORZggeNrV;
				VoIiL5ubbDf(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, vIuBiuRZ5P57OAbRWl5r2.sCORZggeNrV, num106, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.SpreadingLow != null && akwrFHC4PUYRcdoe76H6_0.SpreadingLow.IsEnabled)
		{
			double double_4 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SpreadingLow.Diameter, 12.0);
			double num107 = Math.Max(50.0, (akwrFHC4PUYRcdoe76H6_0.SpreadingLow.Spacing <= 0.0) ? 150.0 : akwrFHC4PUYRcdoe76H6_0.SpreadingLow.Spacing);
			double num108 = Math.Max(150.0, ((hrfXgmRZ9whhKr94mua7)object_1).Width - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num109 = ((!akwrFHC4PUYRcdoe76H6_0.SpreadingLowHasLeftHook) ? 0.0 : Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.SpreadingLowHookLength));
			double num110 = (akwrFHC4PUYRcdoe76H6_0.SpreadingLowHasRightHook ? Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.SpreadingLowHookLength) : 0.0);
			double double_5 = Math.Round(num108 + num109 + num110);
			int int_2 = (int)Math.Floor(Math.Max(100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover) / num107) + 1;
			string string_3;
			if (!(num109 <= 1.0) && !(num110 <= 1.0))
			{
				string_3 = "HT_04";
			}
			else
			{
				string_3 = ((num109 <= 1.0 && !(num110 > 1.0)) ? "HT_01" : "HT_02");
			}
			vIuBiuRZ5P57OAbRWl5r2.ofyRZKGYS0c = num++;
			cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, vIuBiuRZ5P57OAbRWl5r2.ofyRZKGYS0c, "Thép bản móng ngang", string_3, v8ciCIuiIWK(double_4), double_4, (num109 <= 0.0) ? num108 : num109, (num109 <= 0.0) ? num110 : num108, (num109 <= 0.0) ? 0.0 : num110, double_5, int_2, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
		}
		if (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh != null && akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.IsEnabled)
		{
			double double_6 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Diameter, 12.0);
			double num111 = Math.Max(50.0, (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Spacing <= 0.0) ? 200.0 : akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Spacing);
			double num112 = ((hrfXgmRZ9whhKr94mua7)object_1).B1 - 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
			double num113 = ((hrfXgmRZ9whhKr94mua7)object_1).B2 - 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
			int num114 = ((!(num112 <= 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0)) ? ((int)Math.Floor((num112 - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover) / num111) + 1) : 0);
			int num115 = ((!(num113 <= 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0)) ? ((int)Math.Floor((num113 - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover) / num111) + 1) : 0);
			int num116 = Math.Max(0, num114 + num115);
			if (num116 > 0)
			{
				double num117 = Math.Round(Math.Max(150.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover));
				vIuBiuRZ5P57OAbRWl5r2.Si2RZEdQ2AM = num++;
				cgMiL8i7Z72(vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu, vIuBiuRZ5P57OAbRWl5r2.Si2RZEdQ2AM, "Thép bản móng dọc", "HT_01", v8ciCIuiIWK(double_6), double_6, num117, 0.0, 0.0, num117, num116, ((hrfXgmRZ9whhKr94mua7)object_1).StripCount);
			}
		}
		double num118 = ((hrfXgmRZ9whhKr94mua7)object_1).Width * ((hrfXgmRZ9whhKr94mua7)object_1).H1 + 0.5 * (((hrfXgmRZ9whhKr94mua7)object_1).Width + ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth) * ((hrfXgmRZ9whhKr94mua7)object_1).H2 + ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth * ((hrfXgmRZ9whhKr94mua7)object_1).H3;
		vIuBiuRZ5P57OAbRWl5r2.rYgRZk2clDI = Math.Round(num118 * ((hrfXgmRZ9whhKr94mua7)object_1).Length * 1E-09 * (double)((hrfXgmRZ9whhKr94mua7)object_1).StripCount, 3);
		double num119 = 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Length * (((hrfXgmRZ9whhKr94mua7)object_1).H1 + ((hrfXgmRZ9whhKr94mua7)object_1).H3);
		double num120 = 2.0 * num118;
		vIuBiuRZ5P57OAbRWl5r2.OVLRZAFDb9A = Math.Round((num119 + num120) * 1E-06 * (double)((hrfXgmRZ9whhKr94mua7)object_1).StripCount, 2);
		double num121 = 0.0;
		foreach (MongBangBbsItem item2 in vIuBiuRZ5P57OAbRWl5r2.N9tRZ4yrGYu)
		{
			num121 += item2.TotalWeightKg;
			vIuBiuRZ5P57OAbRWl5r2.WcvRZobk2Tx[item2.BarMark] = gtKiLyY6IQf(item2);
		}
		vIuBiuRZ5P57OAbRWl5r2.SIcRZF5urVZ = Math.Round(num121, 2);
		vIuBiuRZ5P57OAbRWl5r2.SteelRatioKgM3 = ((vIuBiuRZ5P57OAbRWl5r2.rYgRZk2clDI <= 1E-06) ? 0.0 : Math.Round(vIuBiuRZ5P57OAbRWl5r2.SIcRZF5urVZ / vIuBiuRZ5P57OAbRWl5r2.rYgRZk2clDI, 1));
		return vIuBiuRZ5P57OAbRWl5r2;
	}

	private static string gtKiLyY6IQf(MongBangBbsItem mongBangBbsItem_0)
	{
		if (mongBangBbsItem_0 != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "[SH {0}] {1} — {2} ({3}) · Lcắt = {4:0} mm · SL = {5} · KL = {6:0.00} kg", mongBangBbsItem_0.BarMark, mongBangBbsItem_0.RoleName, mongBangBbsItem_0.Diameter, mongBangBbsItem_0.ShapeCode, mongBangBbsItem_0.LengthMm, mongBangBbsItem_0.TotalCount, mongBangBbsItem_0.TotalWeightKg);
		}
		return string.Empty;
	}

	private static string s3oiLSPelxO(object object_1, int int_0, string string_0 = "", string string_1 = "")
	{
		if (object_1 == null || !((vIuBiuRZ5P57OAbRWl5r)object_1).WcvRZobk2Tx.TryGetValue(int_0, out var value))
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				return $"[SH {int_0}] {string_1} — {string_0}";
			}
			return $"[SH {int_0}] {string_1}";
		}
		return value;
	}

	private static void KtZiLWsYleO(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, object object_2)
	{
		double num = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 50.0;
		double num2 = Math.Max(num + 100.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - 50.0);
		double num3 = ((akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio <= 0.0) ? 4.0 : akwrFHC4PUYRcdoe76H6_0.BottomZoneRatio);
		for (int i = 0; i < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count; i++)
		{
			MongBangStirrupSpan mongBangStirrupSpan = ((hrfXgmRZ9whhKr94mua7)object_1).Spans[i];
			double num4 = mongBangStirrupSpan.StartStation;
			double num5 = mongBangStirrupSpan.EndStation;
			MongBangSupport mongBangSupport = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan.StartStation);
			if (mongBangSupport != null)
			{
				double num6 = ((mongBangSupport.Width <= 0.0) ? 300.0 : mongBangSupport.Width);
				num4 = mongBangSupport.Station + 0.5 * num6;
			}
			MongBangSupport mongBangSupport2 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan.EndStation);
			if (mongBangSupport2 != null)
			{
				double num7 = ((mongBangSupport2.Width <= 0.0) ? 300.0 : mongBangSupport2.Width);
				num5 = mongBangSupport2.Station - 0.5 * num7;
			}
			num4 = Math.Max(num, num4 + 50.0);
			num5 = Math.Min(num2, num5 - 50.0);
			double num8 = num5 - num4;
			if (!(num8 >= 60.0))
			{
				continue;
			}
			double num9 = vvPiCfut2Q9(mongBangStirrupSpan.Diameter, ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp);
			string y0pRZ278fYs = v8ciCIuiIWK(num9);
			double num10 = ((!(mongBangStirrupSpan.Spacing <= 20.0)) ? mongBangStirrupSpan.Spacing : 200.0);
			double num11 = ((mongBangStirrupSpan.SpacingDense <= 20.0) ? Math.Min(num10, 100.0) : mongBangStirrupSpan.SpacingDense);
			if (string.IsNullOrEmpty(mongBangStirrupSpan.LayoutType) || mongBangStirrupSpan.LayoutType.IndexOf("Zone", StringComparison.OrdinalIgnoreCase) < 0 || num8 < 900.0)
			{
				((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones.Add(new TtCNHxRZX6wbTOZQ2n3s
				{
					l96RZ0IgqsC = i,
					StartMm = num4,
					EndMm = num5,
					SpacingMm = num10,
					Y0pRZ278fYs = y0pRZ278fYs,
					DiaMm = num9,
					IVwRZftjASa = false,
					BarCount = (int)Math.Floor(num8 / num10) + 1
				});
				continue;
			}
			double num12 = TfXiCXJQqqq(num8 / num3, ((hrfXgmRZ9whhKr94mua7)object_1).ya5RZmVED3m);
			if (num12 < 200.0)
			{
				num12 = Math.Round(num8 / 4.0);
			}
			if (!(2.0 * num12 < num8 - num10))
			{
				num12 = Math.Round(num8 / 3.0);
			}
			double num13 = num4 + num12;
			double num14 = num5 - num12;
			((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones.Add(new TtCNHxRZX6wbTOZQ2n3s
			{
				l96RZ0IgqsC = i,
				StartMm = num4,
				EndMm = num13,
				SpacingMm = num11,
				Y0pRZ278fYs = y0pRZ278fYs,
				DiaMm = num9,
				IVwRZftjASa = true,
				BarCount = (int)Math.Floor((num13 - num4) / num11) + 1
			});
			double num15 = num13 + num10;
			double num16 = num14 - num10;
			if (num16 >= num15 + 40.0)
			{
				((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones.Add(new TtCNHxRZX6wbTOZQ2n3s
				{
					l96RZ0IgqsC = i,
					StartMm = num15,
					EndMm = num16,
					SpacingMm = num10,
					Y0pRZ278fYs = y0pRZ278fYs,
					DiaMm = num9,
					IVwRZftjASa = false,
					BarCount = (int)Math.Floor((num16 - num15) / num10) + 1
				});
			}
			((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones.Add(new TtCNHxRZX6wbTOZQ2n3s
			{
				l96RZ0IgqsC = i,
				StartMm = num14,
				EndMm = num5,
				SpacingMm = num11,
				Y0pRZ278fYs = y0pRZ278fYs,
				DiaMm = num9,
				IVwRZftjASa = true,
				BarCount = (int)Math.Floor((num5 - num14) / num11) + 1
			});
		}
		if (((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones.Count == 0)
		{
			double num17 = ((akwrFHC4PUYRcdoe76H6_0.MainStirrup != null && !(akwrFHC4PUYRcdoe76H6_0.MainStirrup.Spacing <= 20.0)) ? akwrFHC4PUYRcdoe76H6_0.MainStirrup.Spacing : 200.0);
			((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones.Add(new TtCNHxRZX6wbTOZQ2n3s
			{
				l96RZ0IgqsC = 0,
				StartMm = num,
				EndMm = num2,
				SpacingMm = num17,
				Y0pRZ278fYs = ((vIuBiuRZ5P57OAbRWl5r)object_2).r82RZ7NKIdB,
				DiaMm = ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp,
				IVwRZftjASa = false,
				BarCount = (int)Math.Floor((num2 - num) / num17) + 1
			});
		}
	}

	private static void cgMiL8i7Z72(List<MongBangBbsItem> list_0, int int_0, string string_0, string string_1, string string_2, double double_0, double double_1, double double_2, double double_3, double double_4, int int_1, int int_2)
	{
		double num = Math.Round(Math.PI / 4.0 * double_0 * double_0 * 0.00785, 3);
		int num2 = Math.Max(1, int_2);
		int num3 = Math.Max(0, int_1) * num2;
		double num4 = Math.Round((double)num3 * double_4 / 1000.0, 2);
		double totalWeightKg = Math.Round(num4 * num, 2);
		list_0.Add(new MongBangBbsItem
		{
			BarMark = int_0,
			RoleName = string_0,
			ShapeCode = string_1,
			Diameter = string_2,
			DiaMm = double_0,
			SegmentA = Math.Round(double_1),
			SegmentB = Math.Round(double_2),
			SegmentC = Math.Round(double_3),
			LengthMm = Math.Round(double_4),
			CountPerStrip = int_1,
			StripMultiplier = num2,
			TotalCount = num3,
			TotalLengthM = num4,
			UnitWeightKgM = num,
			TotalWeightKg = totalWeightKg
		});
	}

	private static void VoIiL5ubbDf(List<MongBangBbsItem> list_0, int int_0, int int_1, int int_2)
	{
		MongBangBbsItem mongBangBbsItem2 = list_0.FirstOrDefault((MongBangBbsItem x) => x.BarMark == int_0);
		if (mongBangBbsItem2 != null)
		{
			mongBangBbsItem2.CountPerStrip += Math.Max(0, int_1);
			mongBangBbsItem2.StripMultiplier = Math.Max(1, int_2);
			mongBangBbsItem2.TotalCount = mongBangBbsItem2.CountPerStrip * mongBangBbsItem2.StripMultiplier;
			mongBangBbsItem2.TotalLengthM = Math.Round((double)mongBangBbsItem2.TotalCount * mongBangBbsItem2.LengthMm / 1000.0, 2);
			mongBangBbsItem2.TotalWeightKg = Math.Round(mongBangBbsItem2.TotalLengthM * mongBangBbsItem2.UnitWeightKgM, 2);
		}
	}

	private static List<SectionCutInfo> AxHiLuBsvAG(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, List<ow66L2RZPou06s2hUWo9> list_0)
	{
		List<Lx7cmpRZYvAmtb0pC99f> list = new List<Lx7cmpRZYvAmtb0pC99f>();
		if (akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations == null || akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations.Count <= 0)
		{
			List<Lx7cmpRZYvAmtb0pC99f> list2 = iToiL194fp1(akwrFHC4PUYRcdoe76H6_0, object_1, list_0);
			if (akwrFHC4PUYRcdoe76H6_0.SectionCutMode != MongBangSectionCutMode.RepresentativeTwoCuts)
			{
				if (akwrFHC4PUYRcdoe76H6_0.SectionCutMode != MongBangSectionCutMode.SupportAndMidAutoMerge)
				{
					list.AddRange(list2);
				}
				else
				{
					HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
					foreach (Lx7cmpRZYvAmtb0pC99f item in list2)
					{
						if (hashSet.Add(item.oPkRZzmKKtt))
						{
							list.Add(item);
						}
					}
				}
			}
			else
			{
				Lx7cmpRZYvAmtb0pC99f lx7cmpRZYvAmtb0pC99f = null;
				if (((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count > 0)
				{
					int num = ((((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count >= 3) ? 1 : 0);
					MongBangSupport mongBangSupport = ((hrfXgmRZ9whhKr94mua7)object_1).Supports[num];
					double num2 = double.MaxValue;
					foreach (Lx7cmpRZYvAmtb0pC99f item2 in list2)
					{
						if (item2.V8FRZpGUiwS)
						{
							double num3 = Math.Abs(item2.ORuRZd84YJW - mongBangSupport.Station);
							if (num3 < num2)
							{
								num2 = num3;
								lx7cmpRZYvAmtb0pC99f = item2;
							}
						}
					}
					if (lx7cmpRZYvAmtb0pC99f == null)
					{
						lx7cmpRZYvAmtb0pC99f = list2.FirstOrDefault((Lx7cmpRZYvAmtb0pC99f c) => c.V8FRZpGUiwS);
					}
					if (lx7cmpRZYvAmtb0pC99f == null)
					{
						double num4 = ((mongBangSupport.Width <= 0.0) ? 300.0 : mongBangSupport.Width);
						double double_ = bnriLgjXl5H(mongBangSupport.Station + 0.5 * num4 + 220.0, (List<MongBangSupport>)object_1, 90.0);
						lx7cmpRZYvAmtb0pC99f = m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, double_, true, "GỐI " + GPKiLa9xq8t(mongBangSupport, num + 1), 1, XqRiC8R7wG4((List<MongBangStirrupSpan>)object_1, double_));
					}
				}
				Lx7cmpRZYvAmtb0pC99f lx7cmpRZYvAmtb0pC99f2 = null;
				if (((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count > 0)
				{
					int eRJRRAEjd5h = 0;
					for (int num5 = 1; num5 < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count; num5++)
					{
						if (!(((hrfXgmRZ9whhKr94mua7)object_1).Spans[num5].Length <= ((hrfXgmRZ9whhKr94mua7)object_1).Spans[eRJRRAEjd5h].Length))
						{
							eRJRRAEjd5h = num5;
						}
					}
					lx7cmpRZYvAmtb0pC99f2 = list2.FirstOrDefault((Lx7cmpRZYvAmtb0pC99f c) => !c.V8FRZpGUiwS && c.GvjRPn3ZJ8b == eRJRRAEjd5h) ?? list2.FirstOrDefault((Lx7cmpRZYvAmtb0pC99f c) => !c.V8FRZpGUiwS);
				}
				if (lx7cmpRZYvAmtb0pC99f2 == null)
				{
					double double_2 = bnriLgjXl5H(0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).Length, (List<MongBangSupport>)object_1, 100.0);
					lx7cmpRZYvAmtb0pC99f2 = m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, double_2, false, "GIỮA MÓNG", -1, 0);
				}
				if (lx7cmpRZYvAmtb0pC99f != null)
				{
					list.Add(lx7cmpRZYvAmtb0pC99f);
				}
				if (lx7cmpRZYvAmtb0pC99f2 != null && (lx7cmpRZYvAmtb0pC99f == null || Math.Abs(lx7cmpRZYvAmtb0pC99f2.ORuRZd84YJW - lx7cmpRZYvAmtb0pC99f.ORuRZd84YJW) > 20.0))
				{
					list.Add(lx7cmpRZYvAmtb0pC99f2);
				}
				list.Sort((Lx7cmpRZYvAmtb0pC99f a, Lx7cmpRZYvAmtb0pC99f b) => a.ORuRZd84YJW.CompareTo(b.ORuRZd84YJW));
			}
		}
		else
		{
			foreach (double customSectionCutStation in akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations)
			{
				double double_3 = S73iCr2GJJM(customSectionCutStation, 40.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 40.0);
				list.Add(m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, double_3));
			}
		}
		List<SectionCutInfo> list3 = new List<SectionCutInfo>(list.Count);
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			int num7 = num6 + 1;
			list3.Add(new SectionCutInfo
			{
				CutIndex = num7,
				Label = $"{num7}-{num7}",
				StationMm = list[num6].ORuRZd84YJW,
				RoleTitle = list[num6].uYORZtYwEht,
				IsSupportCut = list[num6].V8FRZpGUiwS,
				SignatureKey = list[num6].oPkRZzmKKtt
			});
		}
		return list3;
	}

	private static List<Lx7cmpRZYvAmtb0pC99f> iToiL194fp1(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, List<ow66L2RZPou06s2hUWo9> list_0)
	{
		List<Lx7cmpRZYvAmtb0pC99f> list = new List<Lx7cmpRZYvAmtb0pC99f>();
		for (int i = 0; i < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count; i++)
		{
			MongBangStirrupSpan mongBangStirrupSpan = ((hrfXgmRZ9whhKr94mua7)object_1).Spans[i];
			MongBangSupport mongBangSupport = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan.StartStation);
			MongBangSupport mongBangSupport2 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, mongBangStirrupSpan.EndStation);
			double num;
			if (mongBangSupport == null)
			{
				num = 0.0;
			}
			else
			{
				num = ((mongBangSupport.Width <= 0.0) ? 300.0 : mongBangSupport.Width);
			}
			double num2;
			if (mongBangSupport2 == null)
			{
				num2 = 0.0;
			}
			else
			{
				num2 = ((mongBangSupport2.Width <= 0.0) ? 300.0 : mongBangSupport2.Width);
			}
			double num3 = ((mongBangSupport == null) ? mongBangStirrupSpan.StartStation : Math.Max(mongBangStirrupSpan.StartStation, mongBangSupport.Station + 0.5 * num));
			double num4 = ((mongBangSupport2 == null) ? mongBangStirrupSpan.EndStation : Math.Min(mongBangStirrupSpan.EndStation, mongBangSupport2.Station - 0.5 * num2));
			double num5 = num4 - num3;
			if (!(num5 >= 100.0))
			{
				continue;
			}
			double double_ = ((num5 < 1100.0) ? Math.Max(160.0, 0.22 * num5) : S73iCr2GJJM(0.11 * num5, 300.0, 500.0));
			if (mongBangSupport != null && num5 >= 800.0)
			{
				double num6 = brUiLON7DFv(double_, list_0, num3, bool_0: true);
				double double_2 = S73iCr2GJJM(Math.Round(num3 + num6), 40.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 40.0);
				double_2 = bnriLgjXl5H(double_2, (List<MongBangSupport>)object_1, 70.0);
				int int_ = ((hrfXgmRZ9whhKr94mua7)object_1).Supports.IndexOf(mongBangSupport) + 1;
				list.Add(m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, double_2, true, "GỐI " + GPKiLa9xq8t(mongBangSupport, int_), 1, i));
			}
			double double_3 = S73iCr2GJJM(Math.Round(0.5 * (num3 + num4)), 40.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 40.0);
			double_3 = bnriLgjXl5H(double_3, (List<MongBangSupport>)object_1, 70.0);
			int int_2 = ((mongBangSupport == null && !(double_3 >= 0.14 * ((hrfXgmRZ9whhKr94mua7)object_1).Length)) ? 1 : (-1));
			list.Add(m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, double_3, false, $"NHỊP N{mongBangStirrupSpan.Index}", int_2, i));
			if ((mongBangSupport2 != null && !(num5 < 1300.0)) || (mongBangSupport2 != null && mongBangSupport == null && num5 >= 800.0 && EeIiLq60rQ8(list_0, num4, bool_0: false)))
			{
				double num7 = brUiLON7DFv(double_, list_0, num4, bool_0: false);
				double double_4 = S73iCr2GJJM(Math.Round(num4 - num7), 40.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 40.0);
				double_4 = bnriLgjXl5H(double_4, (List<MongBangSupport>)object_1, 70.0);
				if (Math.Abs(double_4 - double_3) >= 120.0)
				{
					int int_3 = ((hrfXgmRZ9whhKr94mua7)object_1).Supports.IndexOf(mongBangSupport2) + 1;
					list.Add(m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, double_4, true, "GỐI " + GPKiLa9xq8t(mongBangSupport2, int_3), -1, i));
				}
			}
		}
		if (list.Count == 0)
		{
			double num8 = bnriLgjXl5H(0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).Length, (List<MongBangSupport>)object_1, 90.0);
			list.Add(m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, num8, false, "GIỮA MÓNG", (!(num8 >= 0.25 * ((hrfXgmRZ9whhKr94mua7)object_1).Length)) ? 1 : (-1), 0));
			if (list_0 != null && ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3 != null)
			{
				foreach (ow66L2RZPou06s2hUWo9 item in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3)
				{
					if (item != null && item.xlMRZw3K2mV && !item.h2WRZhAFvNb && (num8 < item.S9kRZDIyo7t - 15.0 || !(num8 <= item.YsJRZb062uV + 15.0)))
					{
						double num9 = bnriLgjXl5H(0.5 * (item.S9kRZDIyo7t + item.YsJRZb062uV), (List<MongBangSupport>)object_1, 70.0);
						if (num9 >= item.S9kRZDIyo7t - 15.0 && num9 <= item.YsJRZb062uV + 15.0 && !(Math.Abs(num9 - num8) < 120.0))
						{
							list.Add(m8aiLKu3bjV(akwrFHC4PUYRcdoe76H6_0, object_1, list_0, num9, true, "VÙNG GỐI", (!(num9 >= num8)) ? 1 : (-1), 0));
							break;
						}
					}
				}
			}
		}
		list.Sort((Lx7cmpRZYvAmtb0pC99f a, Lx7cmpRZYvAmtb0pC99f b) => a.ORuRZd84YJW.CompareTo(b.ORuRZd84YJW));
		return list;
	}

	private static List<klDat5RPsMncm010f2Hl> caMiL7uCb6E(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, List<MongBangStirrupSpan> list_0, List<ow66L2RZPou06s2hUWo9> list_1, List<SectionCutInfo> list_2)
	{
		List<klDat5RPsMncm010f2Hl> list = new List<klDat5RPsMncm010f2Hl>();
		if (list_2 == null || list_2.Count == 0)
		{
			return list;
		}
		List<Lx7cmpRZYvAmtb0pC99f> list2 = iToiL194fp1(akwrFHC4PUYRcdoe76H6_0, list_0, list_1);
		if ((akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations != null && akwrFHC4PUYRcdoe76H6_0.CustomSectionCutStations.Count > 0) || akwrFHC4PUYRcdoe76H6_0.SectionCutMode == MongBangSectionCutMode.RepresentativeTwoCuts)
		{
			for (int i = 0; i < list_2.Count; i++)
			{
				SectionCutInfo CUNRRYYJsQL = list_2[i];
				int num = XqRiC8R7wG4(list_0, CUNRRYYJsQL.StationMm);
				int num2 = -1;
				Lx7cmpRZYvAmtb0pC99f lx7cmpRZYvAmtb0pC99f = list2.FirstOrDefault((Lx7cmpRZYvAmtb0pC99f c) => Math.Abs(c.ORuRZd84YJW - CUNRRYYJsQL.StationMm) <= 25.0);
				if (lx7cmpRZYvAmtb0pC99f == null)
				{
					double num3 = ((num >= 0 && num < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans.Count) ? ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans[num].StartStation : 0.0);
					double num4 = ((num >= 0 && num < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans.Count) ? ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans[num].EndStation : ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length);
					num2 = ((!(CUNRRYYJsQL.StationMm >= 0.5 * (num3 + num4) - 1.0)) ? 1 : (-1));
				}
				else
				{
					num2 = lx7cmpRZYvAmtb0pC99f.kcmRPVuYd1F;
				}
				list.Add(new klDat5RPsMncm010f2Hl
				{
					ir5RPHstMl4 = list.Count + 1,
					K6IRPU83Tjm = CUNRRYYJsQL.StationMm,
					nAcRPLyok2K = CUNRRYYJsQL.CutIndex,
					z7ORPChjOrF = CUNRRYYJsQL.Label,
					y48RPiRShyw = num2,
					EgLRPehjQ23 = num,
					V1gRPlZyISf = CUNRRYYJsQL.SignatureKey
				});
			}
			return list;
		}
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			Lx7cmpRZYvAmtb0pC99f u0CRRtvcKuc = list2[num5];
			SectionCutInfo sectionCutInfo = null;
			if (akwrFHC4PUYRcdoe76H6_0.SectionCutMode == MongBangSectionCutMode.AllSupportsAndMidSpans)
			{
				sectionCutInfo = list_2.FirstOrDefault((SectionCutInfo c) => Math.Abs(c.StationMm - u0CRRtvcKuc.ORuRZd84YJW) < 5.0);
			}
			if (sectionCutInfo == null)
			{
				sectionCutInfo = list_2.FirstOrDefault((SectionCutInfo c) => string.Equals(c.SignatureKey, u0CRRtvcKuc.oPkRZzmKKtt, StringComparison.Ordinal));
			}
			if (sectionCutInfo == null)
			{
				double num6 = double.MaxValue;
				foreach (SectionCutInfo item in list_2)
				{
					double num7 = Math.Abs(item.StationMm - u0CRRtvcKuc.ORuRZd84YJW);
					if (num7 < num6)
					{
						num6 = num7;
						sectionCutInfo = item;
					}
				}
			}
			if (sectionCutInfo == null)
			{
				sectionCutInfo = list_2[0];
			}
			list.Add(new klDat5RPsMncm010f2Hl
			{
				ir5RPHstMl4 = list.Count + 1,
				K6IRPU83Tjm = u0CRRtvcKuc.ORuRZd84YJW,
				nAcRPLyok2K = sectionCutInfo.CutIndex,
				z7ORPChjOrF = sectionCutInfo.Label,
				y48RPiRShyw = u0CRRtvcKuc.kcmRPVuYd1F,
				EgLRPehjQ23 = ((u0CRRtvcKuc.GvjRPn3ZJ8b < 0) ? XqRiC8R7wG4(list_0, u0CRRtvcKuc.ORuRZd84YJW) : u0CRRtvcKuc.GvjRPn3ZJ8b),
				V1gRPlZyISf = u0CRRtvcKuc.oPkRZzmKKtt
			});
		}
		return list;
	}

	private static double brUiLON7DFv(double double_0, List<ow66L2RZPou06s2hUWo9> list_0, double double_1, bool bool_0)
	{
		double num = double_0;
		if (list_0 == null || ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3 == null)
		{
			return num;
		}
		foreach (ow66L2RZPou06s2hUWo9 item in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3)
		{
			if (item == null || !item.xlMRZw3K2mV || item.h2WRZhAFvNb)
			{
				continue;
			}
			if (!bool_0)
			{
				if (item.YsJRZb062uV >= double_1 - 20.0 && item.S9kRZDIyo7t < double_1 - 20.0)
				{
					double num2 = double_1 - item.S9kRZDIyo7t;
					if (num2 >= 220.0)
					{
						num = Math.Min(num, Math.Max(140.0, num2 - 80.0));
					}
				}
			}
			else if (item.S9kRZDIyo7t <= double_1 + 20.0 && item.YsJRZb062uV > double_1 + 20.0)
			{
				double num3 = item.YsJRZb062uV - double_1;
				if (num3 >= 220.0)
				{
					num = Math.Min(num, Math.Max(140.0, num3 - 80.0));
				}
			}
		}
		return num;
	}

	private static bool EeIiLq60rQ8(List<ow66L2RZPou06s2hUWo9> list_0, double double_0, bool bool_0)
	{
		if (list_0 == null || ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3 == null)
		{
			return false;
		}
		foreach (ow66L2RZPou06s2hUWo9 item in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3)
		{
			if (item != null && item.xlMRZw3K2mV && !item.h2WRZhAFvNb)
			{
				if (bool_0 && !(item.S9kRZDIyo7t > double_0 + 20.0) && item.YsJRZb062uV > double_0 + 120.0)
				{
					return true;
				}
				if (!bool_0 && item.YsJRZb062uV >= double_0 - 20.0 && !(item.S9kRZDIyo7t >= double_0 - 120.0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static double bnriLgjXl5H(double double_0, List<MongBangSupport> list_0, double double_1)
	{
		double num = S73iCr2GJJM(double_0, 40.0, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length - 40.0);
		if (((hrfXgmRZ9whhKr94mua7)(object)list_0)?.Supports == null || ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports.Count == 0)
		{
			return num;
		}
		foreach (MongBangSupport support in ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports)
		{
			double num2 = ((support.Width <= 0.0) ? 300.0 : support.Width);
			double num3 = support.Station - 0.5 * num2 - double_1;
			double num4 = support.Station + 0.5 * num2 + double_1;
			if (num > num3 && num < num4)
			{
				num = (((!(num < support.Station) || !(num3 >= 40.0)) && num4 <= ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length - 40.0) ? num4 : Math.Max(40.0, num3));
			}
		}
		return S73iCr2GJJM(Math.Round(num), 40.0, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length - 40.0);
	}

	private static string GPKiLa9xq8t(MongBangSupport mongBangSupport_0, int int_0)
	{
		if (mongBangSupport_0 == null || string.IsNullOrWhiteSpace(mongBangSupport_0.ElementName))
		{
			return $"TRỤC {Math.Max(1, int_0)}";
		}
		return mongBangSupport_0.ElementName.Trim().ToUpperInvariant();
	}

	private static Lx7cmpRZYvAmtb0pC99f m8aiLKu3bjV(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, object object_2, double double_0, bool? nullable_0 = null, string string_0 = null, int int_0 = -1, int int_1 = -1)
	{
		double ehwRJVhfjOl = S73iCr2GJJM(double_0, 30.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length - 30.0);
		bool v8FRZpGUiwS = nullable_0 == true;
		string text = string_0;
		if (string.IsNullOrEmpty(text))
		{
			int num = -1;
			for (int i = 0; i < ((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count; i++)
			{
				double num2 = ((((hrfXgmRZ9whhKr94mua7)object_1).Supports[i].Width <= 0.0) ? 300.0 : ((hrfXgmRZ9whhKr94mua7)object_1).Supports[i].Width);
				if (!(Math.Abs(ehwRJVhfjOl - ((hrfXgmRZ9whhKr94mua7)object_1).Supports[i].Station) > 0.5 * num2 + 35.0))
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				v8FRZpGUiwS = false;
				MongBangStirrupSpan mongBangStirrupSpan = ((hrfXgmRZ9whhKr94mua7)object_1).Spans.FirstOrDefault((MongBangStirrupSpan s) => !(ehwRJVhfjOl < s.StartStation - 10.0) && ehwRJVhfjOl <= s.EndStation + 10.0);
				text = ((mongBangStirrupSpan == null) ? $"X={ehwRJVhfjOl:0}" : $"NHỊP N{mongBangStirrupSpan.Index}");
			}
			else
			{
				v8FRZpGUiwS = true;
				MongBangSupport mongBangSupport = ((hrfXgmRZ9whhKr94mua7)object_1).Supports[num];
				string text2 = (string.IsNullOrWhiteSpace(mongBangSupport.ElementName) ? $"TRỤC {num + 1}" : mongBangSupport.ElementName.ToUpperInvariant());
				text = "GỐI " + text2;
			}
		}
		List<ow66L2RZPou06s2hUWo9> source = QdxiLE0bWqD((List<ow66L2RZPou06s2hUWo9>)object_2, ehwRJVhfjOl);
		TtCNHxRZX6wbTOZQ2n3s ttCNHxRZX6wbTOZQ2n3s = AE9iL4YKZn8((List<TtCNHxRZX6wbTOZQ2n3s>)object_2, ehwRJVhfjOl);
		string text3 = ((ttCNHxRZX6wbTOZQ2n3s == null) ? (((vIuBiuRZ5P57OAbRWl5r)object_2).r82RZ7NKIdB ?? "") : $"{ttCNHxRZX6wbTOZQ2n3s.Y0pRZ278fYs}a{ttCNHxRZX6wbTOZQ2n3s.SpacingMm:0}");
		string text4 = string.Join(",", source.Select((ow66L2RZPou06s2hUWo9 b) => $"{b.Oa8RZRdrE7l}:{b.BarMark}:{b.Quantity}{b.zNtRZJixmfw}").ToArray());
		string text5 = ((akwrFHC4PUYRcdoe76H6_0.HasSingleLegStirrup && ((vIuBiuRZ5P57OAbRWl5r)object_2).QvMRZqilGcM.Count > 0) ? string.Join(";", ((vIuBiuRZ5P57OAbRWl5r)object_2).QvMRZqilGcM.Select((meYq2ARZIIdBI4qRGXZo t) => $"{t.dY4RZyQaC21}-{t.jJpRZS1GU7g}:{t.jAdRZW8uF3a}").ToArray()) : "NONE");
		string oPkRZzmKKtt = string.Format(CultureInfo.InvariantCulture, "{0:0}x{1:0}|B1:{2:0}|B2:{3:0}|H:{4:0}+{5:0}+{6:0}|{7}|ST:{8}|TIE:{9}", ((hrfXgmRZ9whhKr94mua7)object_1).Width, ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth, ((hrfXgmRZ9whhKr94mua7)object_1).B1, ((hrfXgmRZ9whhKr94mua7)object_1).B2, ((hrfXgmRZ9whhKr94mua7)object_1).H1, ((hrfXgmRZ9whhKr94mua7)object_1).H2, ((hrfXgmRZ9whhKr94mua7)object_1).H3, text4, text3, text5);
		return new Lx7cmpRZYvAmtb0pC99f
		{
			ORuRZd84YJW = ehwRJVhfjOl,
			V8FRZpGUiwS = v8FRZpGUiwS,
			uYORZtYwEht = text,
			oPkRZzmKKtt = oPkRZzmKKtt,
			kcmRPVuYd1F = int_0,
			GvjRPn3ZJ8b = int_1
		};
	}

	private static List<ow66L2RZPou06s2hUWo9> QdxiLE0bWqD(List<ow66L2RZPou06s2hUWo9> list_0, double double_0)
	{
		List<ow66L2RZPou06s2hUWo9> list = new List<ow66L2RZPou06s2hUWo9>();
		foreach (ow66L2RZPou06s2hUWo9 item in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3)
		{
			if ((!item.bfARZQCxGNh || item.IE8RZ6asAYS <= 0) && double_0 >= item.S9kRZDIyo7t - 15.0 && double_0 <= item.YsJRZb062uV + 15.0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static TtCNHxRZX6wbTOZQ2n3s AE9iL4YKZn8(List<TtCNHxRZX6wbTOZQ2n3s> list_0, double double_0)
	{
		if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).StirrupZones == null || ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).StirrupZones.Count == 0)
		{
			return null;
		}
		foreach (TtCNHxRZX6wbTOZQ2n3s stirrupZone in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).StirrupZones)
		{
			if (double_0 >= stirrupZone.StartMm - 25.0 && !(double_0 > stirrupZone.EndMm + 25.0))
			{
				return stirrupZone;
			}
		}
		TtCNHxRZX6wbTOZQ2n3s result = ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).StirrupZones[0];
		double num = double.MaxValue;
		foreach (TtCNHxRZX6wbTOZQ2n3s stirrupZone2 in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).StirrupZones)
		{
			double num2;
			if (double_0 >= stirrupZone2.StartMm)
			{
				num2 = ((double_0 <= stirrupZone2.EndMm) ? 0.0 : (double_0 - stirrupZone2.EndMm));
			}
			else
			{
				num2 = stirrupZone2.StartMm - double_0;
			}
			if (num2 < num)
			{
				num = num2;
				result = stirrupZone2;
			}
		}
		return result;
	}

	private static double TneiLots092(object object_1, int int_0)
	{
		if (int_0 > 3 || !(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG <= 500.0) || !(((hrfXgmRZ9whhKr94mua7)object_1).Width <= 1100.0))
		{
			return 25.0;
		}
		return 20.0;
	}

	private static double WIFiLkSQsGA(object object_1, object object_2, double double_0, double double_1, double double_2)
	{
		double num = Math.Max(140.0, double_0 - 44.0);
		double num2 = ((hrfXgmRZ9whhKr94mua7)object_2).Length / num;
		double num3 = Math.Max(25.0, double_2);
		double[] array = new double[5] { 25.0, 30.0, 35.0, 40.0, 50.0 };
		foreach (double num4 in array)
		{
			if (!(num4 < num3 - 0.1) && num4 >= num2 - 0.5)
			{
				return num4;
			}
		}
		if (!(num2 <= 55.0))
		{
			return Math.Max(num3, 35.0);
		}
		return 50.0;
	}

	private static List<D2o057RRGDgSORPUfxhV> updiLARpgL5(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, List<MongBangSupport> list_0, double double_0, double double_1)
	{
		List<D2o057RRGDgSORPUfxhV> list = new List<D2o057RRGDgSORPUfxhV>();
		double num = Math.Max(140.0, double_0 - 44.0) * Math.Max(10.0, double_1);
		if (!akwrFHC4PUYRcdoe76H6_0.ShowTitleBlock || !(((hrfXgmRZ9whhKr94mua7)(object)list_0).Length > num * 1.02))
		{
			list.Add(new D2o057RRGDgSORPUfxhV
			{
				StartMm = 0.0,
				EndMm = ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length,
				t2GRRhjbVPD = false,
				I89RRwZf5g6 = false,
				q6hRRQKCZrJ = 1,
				SegmentCount = 1
			});
			return list;
		}
		List<double> list2 = new List<double> { 0.0 };
		if (((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports != null)
		{
			foreach (MongBangSupport item in ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports.OrderBy((MongBangSupport s) => s.Station))
			{
				double num2 = S73iCr2GJJM(item.Station, 0.0, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length);
				if (num2 > 200.0 && num2 < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length - 200.0 && Math.Abs(num2 - list2[list2.Count - 1]) > 200.0)
				{
					list2.Add(num2);
				}
			}
		}
		if (!(((hrfXgmRZ9whhKr94mua7)(object)list_0).Length - list2[list2.Count - 1] <= 50.0))
		{
			list2.Add(((hrfXgmRZ9whhKr94mua7)(object)list_0).Length);
		}
		List<double> list3 = new List<double> { list2[0] };
		double num3 = Math.Max(2500.0, num * 0.92);
		for (int num4 = 0; num4 + 1 < list2.Count; num4++)
		{
			double num5 = list2[num4];
			double num6 = list2[num4 + 1];
			double num7 = num6 - num5;
			if (!(num7 <= num * 1.02))
			{
				int num8 = Math.Max(2, (int)Math.Ceiling(num7 / num3));
				for (int num9 = 1; num9 < num8; num9++)
				{
					double num10 = Math.Round((num5 + num7 * (double)num9 / (double)num8) / 50.0) * 50.0;
					if (!(num10 <= list3[list3.Count - 1] + 200.0) && num10 < num6 - 200.0)
					{
						list3.Add(num10);
					}
				}
			}
			if (!(num6 <= list3[list3.Count - 1] + 50.0))
			{
				list3.Add(num6);
			}
		}
		int num11 = 0;
		while (num11 < list3.Count - 1)
		{
			double num12 = list3[num11];
			int num13 = num11 + 1;
			for (int num14 = num11 + 1; num14 < list3.Count && !(list3[num14] - num12 > num * 1.02); num14++)
			{
				num13 = num14;
			}
			double num15 = list3[num13];
			list.Add(new D2o057RRGDgSORPUfxhV
			{
				StartMm = num12,
				EndMm = num15,
				t2GRRhjbVPD = (num12 > 10.0),
				I89RRwZf5g6 = (num15 < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length - 10.0)
			});
			num11 = num13;
		}
		if (list.Count == 0)
		{
			list.Add(new D2o057RRGDgSORPUfxhV
			{
				StartMm = 0.0,
				EndMm = ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length
			});
		}
		for (int num16 = 0; num16 < list.Count; num16++)
		{
			list[num16].q6hRRQKCZrJ = num16 + 1;
			list[num16].SegmentCount = list.Count;
			nGBiLFUtGTu(akwrFHC4PUYRcdoe76H6_0, list_0, list[num16]);
		}
		return list;
	}

	private static void nGBiLFUtGTu(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, List<MongBangSupport> list_0, D2o057RRGDgSORPUfxhV d2o057RRGDgSORPUfxhV_0)
	{
		if (((hrfXgmRZ9whhKr94mua7)(object)list_0)?.Supports == null || ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports.Count == 0 || d2o057RRGDgSORPUfxhV_0 == null)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports.Count; i++)
		{
			double num3 = S73iCr2GJJM(((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports[i].Station, 0.0, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length);
			if (!(num3 < d2o057RRGDgSORPUfxhV_0.StartMm - 50.0) && num3 <= d2o057RRGDgSORPUfxhV_0.EndMm + 50.0)
			{
				if (num < 0)
				{
					num = i;
				}
				num2 = i;
			}
		}
		if (num >= 0)
		{
			d2o057RRGDgSORPUfxhV_0.GqDRR67mdYp = lK5iCWqvLj1(((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports[num].ElementName, num + 1, akwrFHC4PUYRcdoe76H6_0.AxisLabel, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports.Count);
			d2o057RRGDgSORPUfxhV_0.e92RRr3MAor = lK5iCWqvLj1(((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports[num2].ElementName, num2 + 1, akwrFHC4PUYRcdoe76H6_0.AxisLabel, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports.Count);
		}
	}

	private static BL5K7VRPMCCiqcolXd78 hnSiLYrFbqI(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, object object_2, List<SectionCutInfo> list_0, double double_0, double double_1, double double_2, D2o057RRGDgSORPUfxhV d2o057RRGDgSORPUfxhV_0 = null)
	{
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1389: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f07: Unknown result type (might be due to invalid IL or missing references)
		//IL_3463: Unknown result type (might be due to invalid IL or missing references)
		//IL_3483: Unknown result type (might be due to invalid IL or missing references)
		//IL_3488: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e9: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass57_0 CS_0024_003C_003E8__locals216 = new _003C_003Ec__DisplayClass57_0();
		CS_0024_003C_003E8__locals216.k = double_1;
		CS_0024_003C_003E8__locals216.F = double_0;
		if (d2o057RRGDgSORPUfxhV_0 == null)
		{
			d2o057RRGDgSORPUfxhV_0 = new D2o057RRGDgSORPUfxhV
			{
				StartMm = 0.0,
				EndMm = ((hrfXgmRZ9whhKr94mua7)object_1).Length,
				t2GRRhjbVPD = false,
				I89RRwZf5g6 = false,
				q6hRRQKCZrJ = 1,
				SegmentCount = 1
			};
		}
		BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd = new BL5K7VRPMCCiqcolXd78();
		DrawingScene scene = bL5K7VRPMCCiqcolXd.Scene;
		double num = 2.0 * CS_0024_003C_003E8__locals216.F;
		double height = 2.8 * CS_0024_003C_003E8__locals216.F;
		CS_0024_003C_003E8__locals216.pEXRJeKbDQu = d2o057RRGDgSORPUfxhV_0.StartMm;
		CS_0024_003C_003E8__locals216.X6cRJlMJVex = d2o057RRGDgSORPUfxhV_0.EndMm;
		double value = Math.Max(100.0, CS_0024_003C_003E8__locals216.X6cRJlMJVex - CS_0024_003C_003E8__locals216.pEXRJeKbDQu);
		double num2 = Math.Max(320.0, 5.0 * CS_0024_003C_003E8__locals216.F / Math.Max(0.1, CS_0024_003C_003E8__locals216.k));
		double num3 = Math.Max(280.0, 4.5 * CS_0024_003C_003E8__locals216.F / Math.Max(0.1, CS_0024_003C_003E8__locals216.k));
		MongBangSupport mongBangSupport = ((!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD) ? null : Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, CS_0024_003C_003E8__locals216.pEXRJeKbDQu));
		MongBangSupport mongBangSupport2 = ((!d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6) ? null : Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, CS_0024_003C_003E8__locals216.X6cRJlMJVex));
		double num4;
		if (d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD)
		{
			num4 = ((mongBangSupport == null) ? num3 : (0.5 * ((mongBangSupport.Width <= 0.0) ? 300.0 : mongBangSupport.Width) + num2));
		}
		else
		{
			num4 = 0.0;
		}
		double num5;
		if (d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6)
		{
			num5 = ((mongBangSupport2 == null) ? num3 : (0.5 * ((mongBangSupport2.Width <= 0.0) ? 300.0 : mongBangSupport2.Width) + num2));
		}
		else
		{
			num5 = 0.0;
		}
		double yMm = ((!((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw) ? 0.0 : (0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d));
		double num6 = Math.Max(220.0, Math.Min(400.0, Math.Max(9.5 * CS_0024_003C_003E8__locals216.F / Math.Max(0.2, CS_0024_003C_003E8__locals216.k), ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG * 0.45)));
		double yMm2 = ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG + num6;
		double num7 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(CS_0024_003C_003E8__locals216.pEXRJeKbDQu);
		double num8 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(CS_0024_003C_003E8__locals216.X6cRJlMJVex);
		double num9 = ((!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD) ? num7 : CS_0024_003C_003E8__locals216.A6yRJnj4MPu(CS_0024_003C_003E8__locals216.pEXRJeKbDQu - num4));
		double num10 = ((!d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6) ? num8 : CS_0024_003C_003E8__locals216.A6yRJnj4MPu(CS_0024_003C_003E8__locals216.X6cRJlMJVex + num5));
		double num11 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(0.0);
		double num12 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG);
		double num13 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(yMm2);
		double num14 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(yMm);
		if (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw)
		{
			double num15 = ((!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD) ? CS_0024_003C_003E8__locals216.A6yRJnj4MPu(CS_0024_003C_003E8__locals216.pEXRJeKbDQu - ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q) : num9);
			double num16 = ((!d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6) ? CS_0024_003C_003E8__locals216.A6yRJnj4MPu(CS_0024_003C_003E8__locals216.X6cRJlMJVex + ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q) : num10);
			scene.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_net manh",
				Fill = "HATCH_CONCRETE",
				pFcsmSeRDuS = "LEAN_CONC",
				gl8sm2foyLO = new List<Point>
				{
					new Point(num15, num14),
					new Point(num16, num14),
					new Point(num16, num11),
					new Point(num15, num11)
				}
			});
		}
		scene.Lines.Add(new SceneLine
		{
			X1 = num9,
			Y1 = num11,
			X2 = num10,
			Y2 = num11,
			Layer = "HT_net thay"
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = num9,
			Y1 = num12,
			X2 = num10,
			Y2 = num12,
			Layer = "HT_net thay"
		});
		if (!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD)
		{
			scene.Lines.Add(new SceneLine
			{
				X1 = num7,
				Y1 = num11,
				X2 = num7,
				Y2 = num12,
				Layer = "HT_net thay"
			});
		}
		else
		{
			NbEiCw7vrcr(scene, num9, num14 - 2.2 * CS_0024_003C_003E8__locals216.F, num12 + 2.4 * CS_0024_003C_003E8__locals216.F, CS_0024_003C_003E8__locals216.F);
		}
		if (!d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6)
		{
			scene.Lines.Add(new SceneLine
			{
				X1 = num8,
				Y1 = num11,
				X2 = num8,
				Y2 = num12,
				Layer = "HT_net thay"
			});
		}
		else
		{
			NbEiCw7vrcr(scene, num10, num14 - 2.2 * CS_0024_003C_003E8__locals216.F, num12 + 2.4 * CS_0024_003C_003E8__locals216.F, CS_0024_003C_003E8__locals216.F);
		}
		List<Tuple<int, MongBangSupport>> list = new List<Tuple<int, MongBangSupport>>();
		List<Tuple<double, double>> list2 = new List<Tuple<double, double>>();
		List<double> list3 = new List<double>();
		for (int i = 0; i < ((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count; i++)
		{
			MongBangSupport mongBangSupport3 = ((hrfXgmRZ9whhKr94mua7)object_1).Supports[i];
			double num17 = S73iCr2GJJM(mongBangSupport3.Station, 0.0, ((hrfXgmRZ9whhKr94mua7)object_1).Length);
			if (num17 >= CS_0024_003C_003E8__locals216.pEXRJeKbDQu - 50.0 && !(num17 > CS_0024_003C_003E8__locals216.X6cRJlMJVex + 50.0))
			{
				list.Add(Tuple.Create(i, mongBangSupport3));
				double num18 = ((mongBangSupport3.Width <= 0.0) ? 300.0 : mongBangSupport3.Width);
				double num19 = S73iCr2GJJM(mongBangSupport3.Station - 0.5 * num18, CS_0024_003C_003E8__locals216.pEXRJeKbDQu - num4, CS_0024_003C_003E8__locals216.X6cRJlMJVex + num5);
				double num20 = S73iCr2GJJM(mongBangSupport3.Station + 0.5 * num18, CS_0024_003C_003E8__locals216.pEXRJeKbDQu - num4, CS_0024_003C_003E8__locals216.X6cRJlMJVex + num5);
				double num21 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num19);
				double num22 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num20);
				scene.Lines.Add(new SceneLine
				{
					X1 = num21,
					Y1 = num12,
					X2 = num21,
					Y2 = num13,
					Layer = "HT_net thay"
				});
				scene.Lines.Add(new SceneLine
				{
					X1 = num22,
					Y1 = num12,
					X2 = num22,
					Y2 = num13,
					Layer = "HT_net thay"
				});
				TQviChmvI0p(scene, num21 - 1.1 * CS_0024_003C_003E8__locals216.F, num22 + 1.1 * CS_0024_003C_003E8__locals216.F, num13, CS_0024_003C_003E8__locals216.F);
				list2.Add(Tuple.Create(num21, num22));
				if (!(num19 < CS_0024_003C_003E8__locals216.pEXRJeKbDQu - 5.0) && num19 <= CS_0024_003C_003E8__locals216.X6cRJlMJVex + 5.0)
				{
					list3.Add(num21);
				}
				if (num20 >= CS_0024_003C_003E8__locals216.pEXRJeKbDQu - 5.0 && num20 <= CS_0024_003C_003E8__locals216.X6cRJlMJVex + 5.0)
				{
					list3.Add(num22);
				}
			}
		}
		double num23 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).Cover);
		double num24 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
		List<double> list4 = new List<double>();
		string text = s3oiLSPelxO(object_2, ((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5, ((vIuBiuRZ5P57OAbRWl5r)object_2).r82RZ7NKIdB, "Đai chính dầm");
		foreach (TtCNHxRZX6wbTOZQ2n3s stirrupZone in ((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones)
		{
			double num25 = Math.Max(stirrupZone.StartMm, CS_0024_003C_003E8__locals216.pEXRJeKbDQu);
			double num26 = Math.Min(stirrupZone.EndMm, CS_0024_003C_003E8__locals216.X6cRJlMJVex);
			if (num26 <= num25 + 20.0)
			{
				continue;
			}
			double num27 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num25);
			double num28 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num26);
			if (num28 - num27 < 1.0)
			{
				continue;
			}
			List<double> list5 = new List<double> { num27 };
			if (!(num28 - num27 < 1.2 * CS_0024_003C_003E8__locals216.F))
			{
				list5.Add(num28);
			}
			using List<double>.Enumerator enumerator2 = list5.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				_003C_003Ec__DisplayClass57_0 ik6RJjHgjhS = CS_0024_003C_003E8__locals216;
				double CKRRJmH8Vtw = enumerator2.Current;
				if (!list4.Any((double old) => Math.Abs(old - CKRRJmH8Vtw) < 0.35 * ik6RJjHgjhS.F))
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = CKRRJmH8Vtw,
						Y1 = num23,
						X2 = CKRRJmH8Vtw,
						Y2 = num24,
						Layer = "HT_thep dai"
					});
					list4.Add(CKRRJmH8Vtw);
					if (((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5 > 0)
					{
						MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5, "MCD", -1, stirrupZone.l96RZ0IgqsC, new Point(CKRRJmH8Vtw, num23), new Point(CKRRJmH8Vtw, num24), 1.1 * ik6RJjHgjhS.F, text);
					}
				}
			}
		}
		double val = Math.Max(40.0, ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover - 20.0);
		double val2 = ((!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD) ? CS_0024_003C_003E8__locals216.pEXRJeKbDQu : (CS_0024_003C_003E8__locals216.pEXRJeKbDQu - num4));
		double val3 = ((!d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6) ? CS_0024_003C_003E8__locals216.X6cRJlMJVex : (CS_0024_003C_003E8__locals216.X6cRJlMJVex + num5));
		for (int num29 = 0; num29 < ((vIuBiuRZ5P57OAbRWl5r)object_2).yeyRZugYbh3.Count; num29++)
		{
			ow66L2RZPou06s2hUWo9 H11RJc9HlZD = ((vIuBiuRZ5P57OAbRWl5r)object_2).yeyRZugYbh3[num29];
			if (!(H11RJc9HlZD.YsJRZb062uV > CS_0024_003C_003E8__locals216.pEXRJeKbDQu + 5.0) || H11RJc9HlZD.S9kRZDIyo7t >= CS_0024_003C_003E8__locals216.X6cRJlMJVex - 5.0)
			{
				continue;
			}
			bool flag = d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD && H11RJc9HlZD.S9kRZDIyo7t < CS_0024_003C_003E8__locals216.pEXRJeKbDQu - 5.0;
			bool flag2 = d2o057RRGDgSORPUfxhV_0.I89RRwZf5g6 && H11RJc9HlZD.YsJRZb062uV > CS_0024_003C_003E8__locals216.X6cRJlMJVex + 5.0;
			double num30 = Math.Max(H11RJc9HlZD.S9kRZDIyo7t, val2);
			double num31 = Math.Min(H11RJc9HlZD.YsJRZb062uV, val3);
			if (num31 <= num30 + 5.0)
			{
				continue;
			}
			double num32 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num30);
			double num33 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num31);
			double num34 = CS_0024_003C_003E8__locals216.BnaRJs5tD9U(H11RJc9HlZD.wgyRZruLQvV);
			if (H11RJc9HlZD.IE8RZ6asAYS != 1 || H11RJc9HlZD.bfARZQCxGNh)
			{
				if (H11RJc9HlZD.IE8RZ6asAYS >= 2 && !H11RJc9HlZD.bfARZQCxGNh)
				{
					double num35 = ((!H11RJc9HlZD.h2WRZhAFvNb) ? CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).Cover + ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp + 0.5 * H11RJc9HlZD.DiaMm) : CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp - 0.5 * H11RJc9HlZD.DiaMm));
					double num36 = ((!((vIuBiuRZ5P57OAbRWl5r)object_2).yeyRZugYbh3.Any((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo13) => ow66L2RZPou06s2hUWo13.h2WRZhAFvNb == H11RJc9HlZD.h2WRZhAFvNb && ow66L2RZPou06s2hUWo13.IE8RZ6asAYS == 1)) ? 1.35 : 2.7);
					num34 = ((!H11RJc9HlZD.h2WRZhAFvNb) ? Math.Max(num34, num35 + num36 * CS_0024_003C_003E8__locals216.F) : Math.Min(num34, num35 - num36 * CS_0024_003C_003E8__locals216.F));
				}
			}
			else
			{
				double num37 = ((!H11RJc9HlZD.h2WRZhAFvNb) ? CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).Cover + ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp + 0.5 * H11RJc9HlZD.DiaMm) : CS_0024_003C_003E8__locals216.BnaRJs5tD9U(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp - 0.5 * H11RJc9HlZD.DiaMm));
				num34 = ((!H11RJc9HlZD.h2WRZhAFvNb) ? Math.Max(num34, num37 + 1.35 * CS_0024_003C_003E8__locals216.F) : Math.Min(num34, num37 - 1.35 * CS_0024_003C_003E8__locals216.F));
			}
			List<Point> list6 = new List<Point>();
			if (!flag && H11RJc9HlZD.HBGRZv8b3ZH > 1.0)
			{
				double num38 = Math.Min(H11RJc9HlZD.HBGRZv8b3ZH, val) * CS_0024_003C_003E8__locals216.k;
				list6.Add(new Point(num32, (!H11RJc9HlZD.yTVRZGZVkEt) ? (num34 + num38) : (num34 - num38)));
			}
			list6.Add(new Point(num32, num34));
			list6.Add(new Point(num33, num34));
			if (!flag2 && H11RJc9HlZD.VrqRZBaNHct > 1.0)
			{
				double num39 = Math.Min(H11RJc9HlZD.VrqRZBaNHct, val) * CS_0024_003C_003E8__locals216.k;
				list6.Add(new Point(num33, (!H11RJc9HlZD.yTVRZGZVkEt) ? (num34 + num39) : (num34 - num39)));
			}
			List<Point> list_1;
			List<KeyValuePair<int, double>> list_2;
			if (list6.Count < 3)
			{
				list_1 = list6;
				list_2 = new List<KeyValuePair<int, double>>();
			}
			else
			{
				double double_3 = Math.Max(0.65 * CS_0024_003C_003E8__locals216.F, 2.2 * H11RJc9HlZD.DiaMm * CS_0024_003C_003E8__locals216.k);
				G0miCPSpQme(list6, double_3, out list_1, out list_2);
			}
			scene.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = ((!H11RJc9HlZD.bfARZQCxGNh) ? "HT_thep chu" : "HT_Link"),
				JSxsmINC5fp = "SOLID",
				gl8sm2foyLO = list_1,
				PeIsmy7IOYS = list_2
			});
			if (H11RJc9HlZD.xlMRZw3K2mV)
			{
				double num40 = 0.95 * CS_0024_003C_003E8__locals216.F;
				double num41 = ((!H11RJc9HlZD.h2WRZhAFvNb) ? 1.0 : (-1.0));
				if (!flag && H11RJc9HlZD.HBGRZv8b3ZH <= 1.0)
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = num32,
						Y1 = num34,
						X2 = num32 + num40,
						Y2 = num34 + num41 * num40,
						Layer = "HT_thep chu",
						Symbol = true
					});
				}
				if (!flag2 && H11RJc9HlZD.VrqRZBaNHct <= 1.0)
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = num33,
						Y1 = num34,
						X2 = num33 - num40,
						Y2 = num34 + num41 * num40,
						Layer = "HT_thep chu",
						Symbol = true
					});
				}
			}
			int int_ = XqRiC8R7wG4((List<MongBangStirrupSpan>)object_1, 0.5 * (num30 + num31));
			string string_ = s3oiLSPelxO(object_2, H11RJc9HlZD.BarMark, H11RJc9HlZD.zNtRZJixmfw, H11RJc9HlZD.RoleName);
			for (int num42 = 0; num42 + 1 < list6.Count; num42++)
			{
				MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, H11RJc9HlZD.BarMark, "MCD", -1, int_, list6[num42], list6[num42 + 1], 1.4 * CS_0024_003C_003E8__locals216.F, string_);
			}
		}
		List<klDat5RPsMncm010f2Hl> list7 = (from sl in caMiL7uCb6E(akwrFHC4PUYRcdoe76H6_0, (List<MongBangStirrupSpan>)object_1, (List<ow66L2RZPou06s2hUWo9>)object_2, list_0)
			where sl != null && !(sl.K6IRPU83Tjm < CS_0024_003C_003E8__locals216.pEXRJeKbDQu + 15.0) && sl.K6IRPU83Tjm <= CS_0024_003C_003E8__locals216.X6cRJlMJVex - 15.0
			select sl).ToList();
		ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10 = ((vIuBiuRZ5P57OAbRWl5r)object_2).yeyRZugYbh3.FirstOrDefault((ow66L2RZPou06s2hUWo9 b) => b.bfARZQCxGNh && b.Quantity > 0);
		CS_0024_003C_003E8__locals216.cIgRJM7ADSe = 0;
		if (((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count > 1)
		{
			double num43 = -1.0;
			for (int num44 = 0; num44 < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count; num44++)
			{
				if (!(((hrfXgmRZ9whhKr94mua7)object_1).Spans[num44].Length <= num43))
				{
					num43 = ((hrfXgmRZ9whhKr94mua7)object_1).Spans[num44].Length;
					CS_0024_003C_003E8__locals216.cIgRJM7ADSe = num44;
				}
			}
		}
		double num45 = ((CS_0024_003C_003E8__locals216.cIgRJM7ADSe >= ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count) ? 0.0 : ((hrfXgmRZ9whhKr94mua7)object_1).Spans[CS_0024_003C_003E8__locals216.cIgRJM7ADSe].StartStation);
		double num46 = ((CS_0024_003C_003E8__locals216.cIgRJM7ADSe >= ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count) ? ((hrfXgmRZ9whhKr94mua7)object_1).Length : ((hrfXgmRZ9whhKr94mua7)object_1).Spans[CS_0024_003C_003E8__locals216.cIgRJM7ADSe].EndStation);
		MongBangSupport mongBangSupport4 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, num45);
		MongBangSupport mongBangSupport5 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_1).Supports, num46);
		if (mongBangSupport4 != null)
		{
			double num47 = ((mongBangSupport4.Width <= 0.0) ? 300.0 : mongBangSupport4.Width);
			num45 = Math.Max(num45, mongBangSupport4.Station + 0.5 * num47);
		}
		if (mongBangSupport5 != null)
		{
			double num48 = ((mongBangSupport5.Width <= 0.0) ? 300.0 : mongBangSupport5.Width);
			num46 = Math.Min(num46, mongBangSupport5.Station - 0.5 * num48);
		}
		if (!(num46 > num45 + 120.0))
		{
			num45 = 0.0;
			num46 = ((hrfXgmRZ9whhKr94mua7)object_1).Length;
		}
		double num49 = 0.5 * (num45 + num46);
		klDat5RPsMncm010f2Hl klDat5RPsMncm010f2Hl2 = null;
		if (list7.Count > 0)
		{
			List<klDat5RPsMncm010f2Hl> list8 = list7.Where((klDat5RPsMncm010f2Hl sl) => sl.EgLRPehjQ23 == CS_0024_003C_003E8__locals216.cIgRJM7ADSe).ToList();
			List<klDat5RPsMncm010f2Hl> list9 = ((list8.Count <= 0) ? list7 : list8);
			double num50 = double.MaxValue;
			foreach (klDat5RPsMncm010f2Hl item9 in list9)
			{
				double num51 = Math.Abs(item9.K6IRPU83Tjm - num49);
				if (num51 < num50)
				{
					num50 = num51;
					klDat5RPsMncm010f2Hl2 = item9;
				}
			}
		}
		bool flag3 = false;
		double double_4 = 0.0;
		int int_2 = -1;
		double double_5 = 8.6;
		double num52 = 5.0 * CS_0024_003C_003E8__locals216.F;
		double num53 = num12 + 3.4 * CS_0024_003C_003E8__locals216.F;
		double num54 = num14 - 1.2 * CS_0024_003C_003E8__locals216.F;
		if (akwrFHC4PUYRcdoe76H6_0.ShowAnnotations && list7.Count > 0)
		{
			List<Tuple<double, double, double, double>> list10 = new List<Tuple<double, double, double, double>>();
			List<Tuple<double, double, double, double>> list11 = new List<Tuple<double, double, double, double>>();
			foreach (klDat5RPsMncm010f2Hl item10 in list7)
			{
				double num55 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(item10.K6IRPU83Tjm);
				int num56 = ((item10.EgLRPehjQ23 < 0) ? XqRiC8R7wG4((List<MongBangStirrupSpan>)object_1, item10.K6IRPU83Tjm) : item10.EgLRPehjQ23);
				double xMm = ((num56 >= 0 && num56 < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count) ? ((hrfXgmRZ9whhKr94mua7)object_1).Spans[num56].StartStation : 0.0);
				double xMm2 = ((num56 >= 0 && num56 < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count) ? ((hrfXgmRZ9whhKr94mua7)object_1).Spans[num56].EndStation : ((hrfXgmRZ9whhKr94mua7)object_1).Length);
				double num57 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(xMm);
				double num58 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(xMm2);
				List<ow66L2RZPou06s2hUWo9> source = (from b in QdxiLE0bWqD((List<ow66L2RZPou06s2hUWo9>)object_2, item10.K6IRPU83Tjm)
					where !b.bfARZQCxGNh && b.Quantity > 0
					select b).ToList();
				List<ow66L2RZPou06s2hUWo9> list12 = (from b in source
					where b.h2WRZhAFvNb
					orderby b.IE8RZ6asAYS, b.wgyRZruLQvV descending
					select b).ToList();
				List<ow66L2RZPou06s2hUWo9> list13 = (from b in source
					where !b.h2WRZhAFvNb
					orderby b.IE8RZ6asAYS, b.wgyRZruLQvV
					select b).ToList();
				string object_3 = TdJiCSgDFvq(item10.z7ORPChjOrF);
				int num59 = ((item10.y48RPiRShyw >= 0) ? 1 : (-1));
				double num60 = ((num59 <= 0) ? Math.Max(5.2, 2.8 + qtDiC0ESVWo(object_3, 2.0)) : 4.4);
				double num61 = num55 + (double)num59 * num60 * CS_0024_003C_003E8__locals216.F;
				double num62 = ((num58 - num57 <= 4.0 * CS_0024_003C_003E8__locals216.F) ? num61 : S73iCr2GJJM(num61, num57 + 1.2 * CS_0024_003C_003E8__locals216.F, num58 - 1.2 * CS_0024_003C_003E8__locals216.F));
				double num63 = ((list12.Count <= 0) ? 6.5 : list12.Max((ow66L2RZPou06s2hUWo9 b) => qtDiC0ESVWo($"{b.Quantity}Ø{b.DiaMm:0}", 2.0)));
				double val4 = Math.Max(8.6, num63 + 0.65 + 2.2);
				double num64 = ((list13.Count <= 0) ? 6.5 : list13.Max((ow66L2RZPou06s2hUWo9 b) => qtDiC0ESVWo($"{b.Quantity}Ø{b.DiaMm:0}", 2.0)));
				double val5 = Math.Max(8.6, num64 + 0.65 + 2.2);
				double num65 = Math.Max(val4, val5);
				if (ow66L2RZPou06s2hUWo10 != null && item10 == klDat5RPsMncm010f2Hl2)
				{
					string object_4 = $"{ow66L2RZPou06s2hUWo10.Quantity}Ø{ow66L2RZPou06s2hUWo10.DiaMm:0}";
					double val6 = Math.Max(8.6, qtDiC0ESVWo(object_4, 2.0) + 0.65 + 2.2);
					num65 = Math.Max(num65, val6);
				}
				if (item10 == klDat5RPsMncm010f2Hl2)
				{
					flag3 = true;
					double_4 = num62;
					int_2 = num59;
					double_5 = num65;
				}
				double val7 = num62 + (double)num59 * (num65 + 4.18) * CS_0024_003C_003E8__locals216.F;
				double num66 = Math.Min(num62, val7);
				double num67 = Math.Max(num62, val7);
				bool flag4 = false;
				foreach (Tuple<double, double> item11 in list2)
				{
					if (!(WfViC2T7Iv1(num66, num67, item11.Item1, item11.Item2) >= 0.8 * CS_0024_003C_003E8__locals216.F))
					{
						flag4 = true;
						break;
					}
				}
				double num68 = ((!flag4) ? (num12 + 4.4 * CS_0024_003C_003E8__locals216.F) : Math.Max(num12 + 5.2 * CS_0024_003C_003E8__locals216.F, num13 + 2.2 * CS_0024_003C_003E8__locals216.F));
				foreach (Tuple<double, double, double, double> item12 in list10)
				{
					if (WfViC2T7Iv1(num66, num67, item12.Item1, item12.Item2) < 1.2 * CS_0024_003C_003E8__locals216.F)
					{
						num68 = Math.Max(num68, item12.Item4 + num52);
					}
				}
				double num69 = num14 - 5.2 * CS_0024_003C_003E8__locals216.F;
				foreach (Tuple<double, double, double, double> item13 in list11)
				{
					if (WfViC2T7Iv1(num66, num67, item13.Item1, item13.Item2) < 1.2 * CS_0024_003C_003E8__locals216.F)
					{
						num69 = Math.Min(num69, item13.Item3 - num52);
					}
				}
				double? num70 = null;
				double? num71 = null;
				double num72 = num68;
				for (int num73 = 0; num73 < list12.Count; num73++)
				{
					ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo11 = list12[num73];
					double num74 = bZQiLdQ35CC(object_1, (List<ow66L2RZPou06s2hUWo9>)object_2, ow66L2RZPou06s2hUWo11, CS_0024_003C_003E8__locals216.k, CS_0024_003C_003E8__locals216.F);
					double num75 = num68 + (double)num73 * num52;
					int num76 = ((item10.ir5RPHstMl4 <= 0) ? ow66L2RZPou06s2hUWo11.BarMark : (item10.ir5RPHstMl4 * 1000 + ow66L2RZPou06s2hUWo11.BarMark));
					double num77 = num62;
					double num78 = num75;
					if (akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene != null && (akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene.TryGetValue(num76, out var value2) || (item10.ir5RPHstMl4 <= 1 && akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene.TryGetValue(ow66L2RZPou06s2hUWo11.BarMark, out value2))))
					{
						num77 += value2.X;
						num78 += value2.Y;
					}
					if (num78 > num53)
					{
						num53 = num78;
					}
					if (!(num78 <= num72))
					{
						num72 = num78;
					}
					bool flag5 = num70.HasValue && Math.Abs(num74 - num70.Value) < 2.1 * CS_0024_003C_003E8__locals216.F;
					string string_2 = $"{ow66L2RZPou06s2hUWo11.Quantity}Ø{ow66L2RZPou06s2hUWo11.DiaMm:0}";
					QKhiLp9PLhn(bL5K7VRPMCCiqcolXd, object_2, num77, num74, num78, num65, string_2, ow66L2RZPou06s2hUWo11.BarMark, num59, num56, CS_0024_003C_003E8__locals216.F, num, (!flag5) ? ((double?)null) : num71, num76);
					if (!flag5)
					{
						num70 = num74;
					}
					num71 = num78;
				}
				if (list12.Count > 0)
				{
					list10.Add(Tuple.Create(num66, num67, num68, num72));
				}
				double? num79 = null;
				double? num80 = null;
				double num81 = num69;
				for (int num82 = 0; num82 < list13.Count; num82++)
				{
					ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo12 = list13[num82];
					double num83 = bZQiLdQ35CC(object_1, (List<ow66L2RZPou06s2hUWo9>)object_2, ow66L2RZPou06s2hUWo12, CS_0024_003C_003E8__locals216.k, CS_0024_003C_003E8__locals216.F);
					double num84 = num69 - (double)num82 * num52;
					int num85 = ((item10.ir5RPHstMl4 <= 0) ? ow66L2RZPou06s2hUWo12.BarMark : (item10.ir5RPHstMl4 * 1000 + ow66L2RZPou06s2hUWo12.BarMark));
					double num86 = num62;
					double num87 = num84;
					if (akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene != null && (akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene.TryGetValue(num85, out var value3) || (item10.ir5RPHstMl4 <= 1 && akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene.TryGetValue(ow66L2RZPou06s2hUWo12.BarMark, out value3))))
					{
						num86 += value3.X;
						num87 += value3.Y;
					}
					if (num87 < num54)
					{
						num54 = num87;
					}
					if (!(num87 >= num81))
					{
						num81 = num87;
					}
					bool flag6 = num79.HasValue && Math.Abs(num83 - num79.Value) < 2.1 * CS_0024_003C_003E8__locals216.F;
					string string_3 = $"{ow66L2RZPou06s2hUWo12.Quantity}Ø{ow66L2RZPou06s2hUWo12.DiaMm:0}";
					QKhiLp9PLhn(bL5K7VRPMCCiqcolXd, object_2, num86, num83, num87, num65, string_3, ow66L2RZPou06s2hUWo12.BarMark, num59, num56, CS_0024_003C_003E8__locals216.F, num, (!flag6) ? ((double?)null) : num80, num85);
					if (!flag6)
					{
						num79 = num83;
					}
					num80 = num87;
				}
				if (list13.Count > 0)
				{
					list11.Add(Tuple.Create(num66, num67, num81, num69));
				}
			}
		}
		bool flag7 = ow66L2RZPou06s2hUWo10 != null && (((d2o057RRGDgSORPUfxhV_0.SegmentCount <= 1) | flag3) || d2o057RRGDgSORPUfxhV_0.q6hRRQKCZrJ == 1);
		if (akwrFHC4PUYRcdoe76H6_0.ShowAnnotations & flag7)
		{
			v67iLt33OdH(bL5K7VRPMCCiqcolXd, akwrFHC4PUYRcdoe76H6_0, object_1, (List<ow66L2RZPou06s2hUWo9>)object_2, (string)(object)ow66L2RZPou06s2hUWo10, list7, list4, CS_0024_003C_003E8__locals216.F, CS_0024_003C_003E8__locals216.k, num, flag3, double_4, int_2, double_5, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex);
		}
		foreach (klDat5RPsMncm010f2Hl item14 in list7)
		{
			double num88 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(item14.K6IRPU83Tjm);
			double num89 = num14 - 3.2 * CS_0024_003C_003E8__locals216.F;
			double num90 = num12 + 3.2 * CS_0024_003C_003E8__locals216.F;
			string string_4 = TdJiCSgDFvq(item14.z7ORPChjOrF);
			T0piCDe2aDI(scene, num88, num89, num90, string_4, CS_0024_003C_003E8__locals216.F);
			bL5K7VRPMCCiqcolXd.wqlRP9D7NJG.Add(new SectionCutHitTarget
			{
				CutIndex = item14.nAcRPLyok2K,
				StationMm = item14.K6IRPU83Tjm,
				HitBoundsScene = new Rect(new Point(num88 - 4.0 * CS_0024_003C_003E8__locals216.F, num89 - 2.5 * CS_0024_003C_003E8__locals216.F), new Point(num88 + 4.0 * CS_0024_003C_003E8__locals216.F, num90 + 2.5 * CS_0024_003C_003E8__locals216.F))
			});
		}
		List<ow66L2RZPou06s2hUWo9> list14 = ((vIuBiuRZ5P57OAbRWl5r)object_2).yeyRZugYbh3.Where((ow66L2RZPou06s2hUWo9 b) => b.xlMRZw3K2mV && b.h2WRZhAFvNb && b.YsJRZb062uV > CS_0024_003C_003E8__locals216.pEXRJeKbDQu + 10.0 && b.S9kRZDIyo7t < CS_0024_003C_003E8__locals216.X6cRJlMJVex - 10.0).ToList();
		double num91 = Math.Max(num13 + 3.2 * CS_0024_003C_003E8__locals216.F, num53 + 4.4 * CS_0024_003C_003E8__locals216.F);
		List<double> list15 = new List<double> { num7, num8 };
		List<double> list16 = new List<double> { num7, num8 };
		list15.AddRange(list3);
		list16.AddRange(list3);
		foreach (ow66L2RZPou06s2hUWo9 item15 in list14)
		{
			double item = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(S73iCr2GJJM(item15.S9kRZDIyo7t, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex));
			double item2 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(S73iCr2GJJM(item15.YsJRZb062uV, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex));
			list15.Add(item);
			list15.Add(item2);
			list16.Add(item);
			list16.Add(item2);
		}
		if ((list3.Count > 0 || list14.Count > 0) && oLRiCcDvFfp(scene, list15, num91, 1.0 / CS_0024_003C_003E8__locals216.k, CS_0024_003C_003E8__locals216.F, list16, num12) > 0)
		{
			num91 += 4.8 * CS_0024_003C_003E8__locals216.F;
		}
		List<double> list17 = list.Select((Tuple<int, MongBangSupport> t) => CS_0024_003C_003E8__locals216.A6yRJnj4MPu(S73iCr2GJJM(t.Item2.Station, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex))).ToList();
		bool flag8 = false;
		if (list.Count < 3)
		{
			if (list.Count >= 1)
			{
				MongBangSupport item3 = list[0].Item2;
				MongBangSupport item4 = list[list.Count - 1].Item2;
				double num92 = S73iCr2GJJM(item3.Station - 0.5 * ((item3.Width <= 0.0) ? 300.0 : item3.Width), CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex);
				double num93 = S73iCr2GJJM(item4.Station + 0.5 * ((item4.Width <= 0.0) ? 300.0 : item4.Width), CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex);
				if (!(num92 - CS_0024_003C_003E8__locals216.pEXRJeKbDQu <= 50.0) || CS_0024_003C_003E8__locals216.X6cRJlMJVex - num93 > 50.0)
				{
					flag8 = true;
				}
			}
		}
		else
		{
			flag8 = true;
		}
		if (flag8 && list.Count >= 1)
		{
			List<double> list18 = new List<double>();
			double num94 = S73iCr2GJJM(list[0].Item2.Station, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex);
			double num95 = S73iCr2GJJM(list[list.Count - 1].Item2.Station, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex);
			if (!(num94 - CS_0024_003C_003E8__locals216.pEXRJeKbDQu <= 20.0))
			{
				list18.Add(num7);
			}
			list18.AddRange(list17);
			if (!(CS_0024_003C_003E8__locals216.X6cRJlMJVex - num95 <= 20.0))
			{
				list18.Add(num8);
			}
			if (list18.Count >= 2 && oLRiCcDvFfp(scene, list18, num91, 1.0 / CS_0024_003C_003E8__locals216.k, CS_0024_003C_003E8__locals216.F, list17, num12) > 0)
			{
				num91 += 4.8 * CS_0024_003C_003E8__locals216.F;
			}
		}
		scene.Dims.Add(new SceneDimension
		{
			X1 = num7,
			Y1 = num12,
			X2 = num8,
			Y2 = num12,
			N0AsmoeEyRh = num91,
			Orientation = "H",
			Layer = "HT_dim",
			XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals216.k,
			Text = $"{value:0}"
		});
		double num96 = num91;
		double num97 = Math.Min(num14 - 4.8 * CS_0024_003C_003E8__locals216.F, num54 - 4.4 * CS_0024_003C_003E8__locals216.F);
		List<double> list19 = new List<double> { num7, num8 };
		List<double> list20 = new List<double> { num7, num8 };
		list19.AddRange(list3);
		list20.AddRange(list3);
		List<Tuple<double, TtCNHxRZX6wbTOZQ2n3s>> list21 = new List<Tuple<double, TtCNHxRZX6wbTOZQ2n3s>>();
		foreach (IGrouping<int, TtCNHxRZX6wbTOZQ2n3s> item16 in from z in ((vIuBiuRZ5P57OAbRWl5r)object_2).StirrupZones
			group z by z.l96RZ0IgqsC)
		{
			List<TtCNHxRZX6wbTOZQ2n3s> list22 = (from z in item16
				where !(z.EndMm <= CS_0024_003C_003E8__locals216.pEXRJeKbDQu + 20.0) && z.StartMm < CS_0024_003C_003E8__locals216.X6cRJlMJVex - 20.0
				orderby z.StartMm
				select z).ToList();
			if (list22.Count == 0)
			{
				continue;
			}
			List<double> list23 = new List<double> { CS_0024_003C_003E8__locals216.A6yRJnj4MPu(Math.Max(CS_0024_003C_003E8__locals216.pEXRJeKbDQu, list22[0].StartMm)) };
			for (int num98 = 0; num98 + 1 < list22.Count; num98++)
			{
				double double_6 = 0.5 * (list22[num98].EndMm + list22[num98 + 1].StartMm);
				list23.Add(CS_0024_003C_003E8__locals216.A6yRJnj4MPu(S73iCr2GJJM(double_6, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex)));
			}
			list23.Add(CS_0024_003C_003E8__locals216.A6yRJnj4MPu(Math.Min(CS_0024_003C_003E8__locals216.X6cRJlMJVex, list22[list22.Count - 1].EndMm)));
			list19.AddRange(list23);
			list20.AddRange(list23);
			for (int num99 = 0; num99 < list22.Count; num99++)
			{
				double num100 = list23[num99];
				double num101 = list23[num99 + 1];
				if (num101 - num100 >= 2.0 * CS_0024_003C_003E8__locals216.F)
				{
					list21.Add(Tuple.Create(0.5 * (num100 + num101), list22[num99]));
				}
			}
		}
		oLRiCcDvFfp(scene, list19, num97, 1.0 / CS_0024_003C_003E8__locals216.k, CS_0024_003C_003E8__locals216.F, list20, num11);
		double num102 = 1.6 * CS_0024_003C_003E8__locals216.F;
		double num103 = num97 - (num102 + 0.55 * CS_0024_003C_003E8__locals216.F);
		if (akwrFHC4PUYRcdoe76H6_0.ShowAnnotations)
		{
			double num104 = double.MinValue;
			foreach (Tuple<double, TtCNHxRZX6wbTOZQ2n3s> item17 in list21.OrderBy((Tuple<double, TtCNHxRZX6wbTOZQ2n3s> tuple) => tuple.Item1))
			{
				double item5 = item17.Item1;
				TtCNHxRZX6wbTOZQ2n3s item6 = item17.Item2;
				string text2 = $"Ø{item6.DiaMm:0}a{item6.SpacingMm:0}";
				double num105 = qtDiC0ESVWo(text2, 2.0);
				double num106 = (3.85 + num105) * CS_0024_003C_003E8__locals216.F;
				double num107 = item5 - 0.5 * num106;
				if (!(num107 < num104 + 0.8 * CS_0024_003C_003E8__locals216.F))
				{
					if (((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5 > 0)
					{
						dnriCGBFj3M(scene, num107 + num102, num103, ((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5, CS_0024_003C_003E8__locals216.F, num102);
						DeXiC9gCoel((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5, "MCD", -1, item6.l96RZ0IgqsC, new Point(num107 + num102, num103), num102, text);
					}
					scene.Texts.Add(new SceneText
					{
						X = num107 + ((((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5 <= 0) ? 0.0 : (2.0 * num102 + 0.65 * CS_0024_003C_003E8__locals216.F)),
						Y = num103,
						Text = text2,
						Height = num,
						Layer = "HT_text",
						Align = "LEFT"
					});
					num104 = num107 + num106;
				}
			}
		}
		double num108 = num96 + 5.2 * CS_0024_003C_003E8__locals216.F;
		double num109 = 3.5 * CS_0024_003C_003E8__locals216.F;
		double y = num97 - 2.2 * CS_0024_003C_003E8__locals216.F;
		foreach (Tuple<int, MongBangSupport> item18 in list)
		{
			int item7 = item18.Item1;
			MongBangSupport item8 = item18.Item2;
			double num110 = CS_0024_003C_003E8__locals216.A6yRJnj4MPu(S73iCr2GJJM(item8.Station, CS_0024_003C_003E8__locals216.pEXRJeKbDQu, CS_0024_003C_003E8__locals216.X6cRJlMJVex));
			scene.Lines.Add(new SceneLine
			{
				X1 = num110,
				Y1 = y,
				X2 = num110,
				Y2 = num108,
				Layer = "HT_grid",
				fswsmQdDQEI = "DASHED"
			});
			double num111 = num108 + num109;
			scene.Circles.Add(new SceneCircle
			{
				CX = num110,
				CY = num111,
				R = num109,
				Layer = "HT_grid",
				FYQsm1I9AK3 = "SOLID",
				Symbol = true
			});
			string text3 = lK5iCWqvLj1(item8.ElementName, item7 + 1, akwrFHC4PUYRcdoe76H6_0.AxisLabel, ((hrfXgmRZ9whhKr94mua7)object_1).Supports.Count);
			scene.Texts.Add(new SceneText
			{
				X = num110,
				Y = num111,
				Text = text3,
				Height = 2.4 * CS_0024_003C_003E8__locals216.F,
				Layer = "HT_Name",
				Align = "CENTER"
			});
		}
		double num112 = ((!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD) ? (num7 - ((!((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw) ? 0.0 : (((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q * CS_0024_003C_003E8__locals216.k))) : num9) - 5.2 * CS_0024_003C_003E8__locals216.F;
		double num113 = num112;
		if (!((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw)
		{
			scene.Dims.Add(new SceneDimension
			{
				X1 = num9,
				Y1 = num11,
				X2 = num9,
				Y2 = num12,
				N0AsmoeEyRh = num112,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals216.k,
				Text = $"{Math.Round(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG):0}"
			});
		}
		else
		{
			double num114 = ((!d2o057RRGDgSORPUfxhV_0.t2GRRhjbVPD) ? (num7 - ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q * CS_0024_003C_003E8__locals216.k) : num9);
			scene.Dims.Add(new SceneDimension
			{
				X1 = num114,
				Y1 = num14,
				X2 = num114,
				Y2 = num11,
				N0AsmoeEyRh = num112,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals216.k,
				Text = $"{Math.Round(((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d):0}"
			});
			scene.Dims.Add(new SceneDimension
			{
				X1 = num9,
				Y1 = num11,
				X2 = num9,
				Y2 = num12,
				N0AsmoeEyRh = num112,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals216.k,
				Text = $"{Math.Round(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG):0}"
			});
			double num115 = num112 - 5.2 * CS_0024_003C_003E8__locals216.F;
			scene.Dims.Add(new SceneDimension
			{
				X1 = num114,
				Y1 = num14,
				X2 = num9,
				Y2 = num12,
				N0AsmoeEyRh = num115,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / CS_0024_003C_003E8__locals216.k,
				Text = $"{Math.Round(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG + ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d):0}"
			});
			num113 = num115;
		}
		double num116 = num113 - 3.6 * CS_0024_003C_003E8__locals216.F;
		AKqiCvHxZF8(scene, num116 + 1.8 * CS_0024_003C_003E8__locals216.F, num116, num12, nBMiC1hOMME(((hrfXgmRZ9whhKr94mua7)object_1).tsfRZ3Bx34X), CS_0024_003C_003E8__locals216.F, bool_0: false);
		AKqiCvHxZF8(scene, num116 + 1.8 * CS_0024_003C_003E8__locals216.F, num116, num11, nBMiC1hOMME(((hrfXgmRZ9whhKr94mua7)object_1).KgnRZZ3EUr3), CS_0024_003C_003E8__locals216.F, bool_0: false);
		double num117 = ((akwrFHC4PUYRcdoe76H6_0.ShowAnnotations && list21.Count > 0) ? num103 : num97) - 5.8 * CS_0024_003C_003E8__locals216.F;
		double x = 0.5 * (num7 + num8);
		string text4;
		if (d2o057RRGDgSORPUfxhV_0.SegmentCount <= 1)
		{
			text4 = "CHI TIẾT MÓNG BĂNG " + akwrFHC4PUYRcdoe76H6_0.StripMark + ((((hrfXgmRZ9whhKr94mua7)object_1).StripCount <= 1) ? string.Empty : $" (SL: {((hrfXgmRZ9whhKr94mua7)object_1).StripCount} MB)");
		}
		else
		{
			string value4 = ((!string.IsNullOrWhiteSpace(d2o057RRGDgSORPUfxhV_0.GqDRR67mdYp) && !string.IsNullOrWhiteSpace(d2o057RRGDgSORPUfxhV_0.e92RRr3MAor) && !string.Equals(d2o057RRGDgSORPUfxhV_0.GqDRR67mdYp, d2o057RRGDgSORPUfxhV_0.e92RRr3MAor, StringComparison.OrdinalIgnoreCase)) ? $"TRỤC {d2o057RRGDgSORPUfxhV_0.GqDRR67mdYp}-{d2o057RRGDgSORPUfxhV_0.e92RRr3MAor}; " : string.Empty);
			string value5 = ((((hrfXgmRZ9whhKr94mua7)object_1).StripCount <= 1) ? string.Empty : $"SL: {((hrfXgmRZ9whhKr94mua7)object_1).StripCount} MB; ");
			text4 = $"CHI TIẾT MÓNG BĂNG {akwrFHC4PUYRcdoe76H6_0.StripMark} - ĐOẠN {d2o057RRGDgSORPUfxhV_0.q6hRRQKCZrJ}/{d2o057RRGDgSORPUfxhV_0.SegmentCount} ({value4}{value5}L={((hrfXgmRZ9whhKr94mua7)object_1).Length / 1000.0:0.00}M)";
		}
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = num117,
			Text = text4,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = num117 - 3.4 * CS_0024_003C_003E8__locals216.F,
			Text = $"TL 1 : {double_2:0}",
			Height = num,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (d2o057RRGDgSORPUfxhV_0.q6hRRQKCZrJ == 1 || d2o057RRGDgSORPUfxhV_0.SegmentCount <= 1)
		{
			string text5 = string.Format(CultureInfo.InvariantCulture, "BT {0}: {1:0.00} m³   |   VK: {2:0.00} m²   |   Thép: {3:0.0} kg ({4:0.0} kg/m³)", (!string.IsNullOrWhiteSpace(akwrFHC4PUYRcdoe76H6_0.ConcreteGrade)) ? akwrFHC4PUYRcdoe76H6_0.ConcreteGrade.Trim() : "B25", ((vIuBiuRZ5P57OAbRWl5r)object_2).rYgRZk2clDI, ((vIuBiuRZ5P57OAbRWl5r)object_2).OVLRZAFDb9A, ((vIuBiuRZ5P57OAbRWl5r)object_2).SIcRZF5urVZ, ((vIuBiuRZ5P57OAbRWl5r)object_2).SteelRatioKgM3);
			scene.Texts.Add(new SceneText
			{
				X = x,
				Y = num117 - 6.6 * CS_0024_003C_003E8__locals216.F,
				Text = text5,
				Height = Math.Max(1.8 * CS_0024_003C_003E8__locals216.F, num * 0.9),
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
		for (int num118 = 0; num118 < ((hrfXgmRZ9whhKr94mua7)object_1).Spans.Count; num118++)
		{
			MongBangStirrupSpan mongBangStirrupSpan = ((hrfXgmRZ9whhKr94mua7)object_1).Spans[num118];
			double num119 = Math.Max(CS_0024_003C_003E8__locals216.pEXRJeKbDQu, mongBangStirrupSpan.StartStation);
			double num120 = Math.Min(CS_0024_003C_003E8__locals216.X6cRJlMJVex, mongBangStirrupSpan.EndStation);
			if (num120 > num119 + 20.0)
			{
				bL5K7VRPMCCiqcolXd.OsgRPcRp0Xr.Add(new SpanLabelHitTarget
				{
					SpanIndex = num118,
					Label = $"NHỊP {mongBangStirrupSpan.Index} · L = {mongBangStirrupSpan.Length:0} mm · {((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth:0}×{((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG:0} · Đai {mongBangStirrupSpan.Diameter} {mongBangStirrupSpan.SpacingDisplay}",
					BoundsScene = new Rect(new Point(CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num119), num11 - 1.5 * CS_0024_003C_003E8__locals216.F), new Point(CS_0024_003C_003E8__locals216.A6yRJnj4MPu(num120), num12 + 1.5 * CS_0024_003C_003E8__locals216.F))
				});
			}
		}
		iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd, CS_0024_003C_003E8__locals216.F);
		bL5K7VRPMCCiqcolXd.apvRPmtbGTQ.Add(new ViewBlockHitTarget
		{
			Kind = "MCD",
			CutIndex = -1,
			BoundsScene = new Rect(new Point(bL5K7VRPMCCiqcolXd.QJaRPTV3Hav, bL5K7VRPMCCiqcolXd.YO5RP3E4NEp), new Point(bL5K7VRPMCCiqcolXd.qVQRPZifgwF, bL5K7VRPMCCiqcolXd.Cx6RPPNV1jN))
		});
		return bL5K7VRPMCCiqcolXd;
	}

	private static double bZQiLdQ35CC(object object_1, List<ow66L2RZPou06s2hUWo9> list_0, ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo9_0, double double_0, double double_1)
	{
		double num = ow66L2RZPou06s2hUWo9_0.wgyRZruLQvV * double_0;
		if (ow66L2RZPou06s2hUWo9_0.IE8RZ6asAYS != 1 || ow66L2RZPou06s2hUWo9_0.bfARZQCxGNh)
		{
			if (ow66L2RZPou06s2hUWo9_0.IE8RZ6asAYS >= 2 && !ow66L2RZPou06s2hUWo9_0.bfARZQCxGNh)
			{
				double num2 = ((!ow66L2RZPou06s2hUWo9_0.h2WRZhAFvNb) ? (((hrfXgmRZ9whhKr94mua7)object_1).Cover + ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp + 0.5 * ow66L2RZPou06s2hUWo9_0.DiaMm) : (((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp - 0.5 * ow66L2RZPou06s2hUWo9_0.DiaMm)) * double_0;
				double num3 = (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3.Any((ow66L2RZPou06s2hUWo9 x) => x.h2WRZhAFvNb == ow66L2RZPou06s2hUWo9_0.h2WRZhAFvNb && x.IE8RZ6asAYS == 1) ? 2.7 : 1.35);
				num = (ow66L2RZPou06s2hUWo9_0.h2WRZhAFvNb ? Math.Min(num, num2 - num3 * double_1) : Math.Max(num, num2 + num3 * double_1));
			}
		}
		else
		{
			double num4 = ((!ow66L2RZPou06s2hUWo9_0.h2WRZhAFvNb) ? (((hrfXgmRZ9whhKr94mua7)object_1).Cover + ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp + 0.5 * ow66L2RZPou06s2hUWo9_0.DiaMm) : (((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover - ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp - 0.5 * ow66L2RZPou06s2hUWo9_0.DiaMm)) * double_0;
			num = ((!ow66L2RZPou06s2hUWo9_0.h2WRZhAFvNb) ? Math.Max(num, num4 + 1.35 * double_1) : Math.Min(num, num4 - 1.35 * double_1));
		}
		return num;
	}

	private static void QKhiLp9PLhn(object object_1, object object_2, double double_0, double double_1, double double_2, double double_3, string string_0, int int_0, int int_1, int int_2, double double_4, double double_5, double? nullable_0, int int_3 = 0)
	{
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = ((BL5K7VRPMCCiqcolXd78)object_1).Scene;
		double num = double_0 + (double)int_1 * double_3 * double_4;
		if (!nullable_0.HasValue)
		{
			scene.Leaders.Add(new SceneLeader
			{
				Layer = "HT_Link",
				zvmsmpKLeg6 = "_MT",
				gY6smd5Z7uL = new List<Point>
				{
					new Point(double_0, double_1),
					new Point(double_0, double_2),
					new Point(num, double_2)
				}
			});
		}
		else
		{
			scene.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = "HT_net manh",
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(double_0, nullable_0.Value),
					new Point(double_0, double_2),
					new Point(num, double_2)
				}
			});
		}
		double x = ((int_1 <= 0) ? (num + 0.65 * double_4) : (num - 0.65 * double_4));
		double y = double_2 + 0.6 * double_4 + 0.5 * double_5;
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = y,
			Text = string_0,
			Height = double_5,
			Layer = "HT_text",
			Align = ((int_1 <= 0) ? "LEFT" : "RIGHT")
		});
		double num2 = 1.9 * double_4;
		double num3 = num + (double)int_1 * num2;
		dnriCGBFj3M(scene, num3, double_2, int_0, double_4, num2);
		string object_3 = s3oiLSPelxO(object_2, int_0, string_0);
		DeXiC9gCoel((List<DetailRebarHitTarget>)object_1, int_0, "MCD", -1, int_2, new Point(num3, double_2), num2, object_3);
		double num4 = Math.Min(double_0, num3 - num2) - 1.2 * double_4;
		double num5 = Math.Max(double_0, num3 + num2) + 1.2 * double_4;
		double num6 = double_2 - 2.2 * double_4;
		double num7 = double_2 + 3.2 * double_4;
		((BL5K7VRPMCCiqcolXd78)object_1).P40RPxcCLOq.Add(new RebarMarkHitTarget
		{
			BarMark = ((int_3 <= 0) ? int_0 : int_3),
			AnchorScene = new Point(double_0, double_1),
			HitBoundsScene = new Rect(new Point(num4, num6), new Point(num5, num7))
		});
	}

	private static void v67iLt33OdH(object object_1, MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_2, List<ow66L2RZPou06s2hUWo9> list_0, string string_0, List<klDat5RPsMncm010f2Hl> list_1, List<double> list_2, double double_0, double double_1, double double_2, bool bool_0, double double_3, int int_0, double double_4, double double_5 = 0.0, double double_6 = 0.0)
	{
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = ((BL5K7VRPMCCiqcolXd78)object_1).Scene;
		List<ow66L2RZPou06s2hUWo9> list = (from b in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).yeyRZugYbh3
			where b.bfARZQCxGNh
			orderby b.wgyRZruLQvV
			select b).ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = ((double_6 <= double_5 + 50.0) ? ((hrfXgmRZ9whhKr94mua7)object_2).Length : double_6);
		int num2 = 0;
		double num3 = -1.0;
		for (int num4 = 0; num4 < ((hrfXgmRZ9whhKr94mua7)object_2).Spans.Count; num4++)
		{
			double num5 = Math.Max(double_5, ((hrfXgmRZ9whhKr94mua7)object_2).Spans[num4].StartStation);
			double num6 = Math.Min(num, ((hrfXgmRZ9whhKr94mua7)object_2).Spans[num4].EndStation) - num5;
			if (!(num6 <= num3))
			{
				num3 = num6;
				num2 = num4;
			}
		}
		double num7 = ((num2 >= ((hrfXgmRZ9whhKr94mua7)object_2).Spans.Count) ? double_5 : Math.Max(double_5, ((hrfXgmRZ9whhKr94mua7)object_2).Spans[num2].StartStation));
		double num8 = ((num2 >= ((hrfXgmRZ9whhKr94mua7)object_2).Spans.Count) ? num : Math.Min(num, ((hrfXgmRZ9whhKr94mua7)object_2).Spans[num2].EndStation));
		MongBangSupport mongBangSupport = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_2).Supports, num7);
		MongBangSupport mongBangSupport2 = Sc3iC5MGqIM(((hrfXgmRZ9whhKr94mua7)object_2).Supports, num8);
		if (mongBangSupport != null)
		{
			double num9 = ((mongBangSupport.Width <= 0.0) ? 300.0 : mongBangSupport.Width);
			num7 = Math.Max(num7, mongBangSupport.Station + 0.5 * num9);
		}
		if (mongBangSupport2 != null)
		{
			double num10 = ((mongBangSupport2.Width <= 0.0) ? 300.0 : mongBangSupport2.Width);
			num8 = Math.Min(num8, mongBangSupport2.Station - 0.5 * num10);
		}
		if (!(num8 > num7 + 120.0))
		{
			num7 = double_5;
			num8 = num;
		}
		double num11 = (num7 - double_5) * double_1 + 2.5 * double_0;
		double num12 = (num8 - double_5) * double_1 - 2.5 * double_0;
		double num13 = 0.5 * (num11 + num12);
		string text = $"{((ow66L2RZPou06s2hUWo9)(object)string_0).Quantity}Ø{((ow66L2RZPou06s2hUWo9)(object)string_0).DiaMm:0}";
		double num14 = Math.Max(8.6, qtDiC0ESVWo(text, 2.0) + 0.65 + 2.2);
		if (bool_0)
		{
			num14 = Math.Max(num14, double_4);
		}
		double num15 = (num14 + 3.9899999999999998) * double_0;
		double num18;
		int num19;
		if (!bool_0)
		{
			List<Tuple<double, double>> list2 = new List<Tuple<double, double>>();
			if (list_1 != null)
			{
				foreach (klDat5RPsMncm010f2Hl item in list_1)
				{
					double num16 = (item.K6IRPU83Tjm - double_5) * double_1;
					list2.Add(Tuple.Create(num16 - 5.2 * double_0, num16 + 5.2 * double_0));
				}
			}
			if (list_2 != null)
			{
				foreach (double item2 in list_2)
				{
					list2.Add(Tuple.Create(item2 - 1.2 * double_0, item2 + 1.2 * double_0));
				}
			}
			foreach (MongBangSupport support in ((hrfXgmRZ9whhKr94mua7)object_2).Supports)
			{
				double num17 = ((support.Width <= 0.0) ? 300.0 : support.Width);
				list2.Add(Tuple.Create((support.Station - 0.5 * num17 - double_5) * double_1 - 1.0 * double_0, (support.Station + 0.5 * num17 - double_5) * double_1 + 1.0 * double_0));
			}
			num18 = S73iCr2GJJM(num13 + 6.0 * double_0, Math.Min(num11, num12), Math.Max(num11, num12));
			num19 = ((!(num18 + num15 > num12)) ? 1 : (-1));
			double num20 = -1000000000.0;
			List<double> list3 = new List<double>
			{
				num13,
				num13 + 6.0 * double_0,
				num13 - 6.0 * double_0
			};
			for (int num21 = 1; num21 <= 15; num21++)
			{
				list3.Add(num11 + (num12 - num11) * (double)num21 / 16.0);
			}
			foreach (double item3 in list3)
			{
				if (item3 < num11 || !(item3 <= num12))
				{
					continue;
				}
				int[] array = new int[2] { 1, -1 };
				foreach (int num23 in array)
				{
					double num24 = ((num23 <= 0) ? (item3 - num15) : item3);
					double num25 = ((num23 <= 0) ? item3 : (item3 + num15));
					if (!(num24 >= (num7 - double_5) * double_1 + 1.2 * double_0) || num25 > (num8 - double_5) * double_1 - 1.2 * double_0)
					{
						continue;
					}
					double val = 40.0 * double_0;
					foreach (Tuple<double, double> item4 in list2)
					{
						val = Math.Min(val, WfViC2T7Iv1(num24, num25, item4.Item1, item4.Item2));
					}
					double num26 = Math.Min(val, 12.0 * double_0) * 100.0 - 0.01 * Math.Abs(item3 - num13) + ((num23 <= 0) ? 0.0 : 1.0);
					if (num26 > num20)
					{
						num20 = num26;
						num18 = item3;
						num19 = num23;
					}
				}
			}
		}
		else
		{
			num18 = double_3;
			num19 = ((int_0 >= 0) ? 1 : (-1));
		}
		double num27 = (((hrfXgmRZ9whhKr94mua7)object_2).Cover + ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp + 30.0) * double_1;
		double num28 = (((hrfXgmRZ9whhKr94mua7)object_2).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_2).Cover - ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp - 30.0) * double_1;
		double num29 = list[0].wgyRZruLQvV * double_1;
		double num30 = list[list.Count - 1].wgyRZruLQvV * double_1;
		double num31 = num29 - num27;
		double num32 = num28 - num30;
		int num33;
		double num34;
		if (num31 >= 3.0 * double_0)
		{
			num33 = 0;
		}
		else
		{
			num33 = ((num32 > num31) ? 1 : 0);
			if (num33 != 0)
			{
				num34 = Math.Min(num28 - 1.2 * double_0, num30 + 2.6 * double_0);
				goto IL_055e;
			}
		}
		num34 = Math.Max(num27 + 1.6 * double_0, num29 - 3.0 * double_0);
		goto IL_055e;
		IL_055e:
		double num35 = num34;
		if (akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene != null && akwrFHC4PUYRcdoe76H6_0.CustomTagOffsetsScene.TryGetValue(((ow66L2RZPou06s2hUWo9)(object)string_0).BarMark, out var value))
		{
			num18 += value.X;
			num35 += value.Y;
		}
		double num36 = ((num33 == 0) ? num30 : num29);
		double num37 = num18 + (double)num19 * num14 * double_0;
		scene.Leaders.Add(new SceneLeader
		{
			Layer = "HT_Link",
			zvmsmpKLeg6 = "_MT",
			gY6smd5Z7uL = new List<Point>
			{
				new Point(num18, num36),
				new Point(num18, num35),
				new Point(num37, num35)
			}
		});
		double x = ((num19 <= 0) ? (num37 + 0.65 * double_0) : (num37 - 0.65 * double_0));
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = num35 + 0.6 * double_0 + 0.5 * double_2,
			Text = text,
			Height = double_2,
			Layer = "HT_text",
			Align = ((num19 <= 0) ? "LEFT" : "RIGHT")
		});
		double num38 = 1.9 * double_0;
		double num39 = num37 + (double)num19 * num38;
		dnriCGBFj3M(scene, num39, num35, ((ow66L2RZPou06s2hUWo9)(object)string_0).BarMark, double_0, num38);
		string object_3 = s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)(object)string_0).BarMark, text, ((ow66L2RZPou06s2hUWo9)(object)string_0).RoleName);
		DeXiC9gCoel((List<DetailRebarHitTarget>)object_1, ((ow66L2RZPou06s2hUWo9)(object)string_0).BarMark, "MCD", -1, num2, new Point(num39, num35), num38, object_3);
		((BL5K7VRPMCCiqcolXd78)object_1).P40RPxcCLOq.Add(new RebarMarkHitTarget
		{
			BarMark = ((ow66L2RZPou06s2hUWo9)(object)string_0).BarMark,
			AnchorScene = new Point(num18, num36),
			HitBoundsScene = new Rect(new Point(Math.Min(num18, num39 - num38) - 1.0 * double_0, num35 - 2.0 * double_0), new Point(Math.Max(num18, num39 + num38) + 1.0 * double_0, num35 + 3.0 * double_0))
		});
	}

	private static bool cKgiLzBqBgi(double double_0, List<MongBangSupport> list_0, double double_1)
	{
		if (list_0 != null)
		{
			foreach (MongBangSupport item in list_0)
			{
				double num = ((item.Width <= 0.0) ? 300.0 : item.Width);
				double num2 = item.Station - 0.5 * num;
				double num3 = item.Station + 0.5 * num;
				if (!(Math.Abs(double_0 - num2) > double_1) || Math.Abs(double_0 - num3) <= double_1)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private static BL5K7VRPMCCiqcolXd78 qwaiCVWXPT4(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, List<MongBangSupport> list_0, List<ow66L2RZPou06s2hUWo9> list_1, double double_0, double double_1, double double_2)
	{
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
		BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd = new BL5K7VRPMCCiqcolXd78();
		DrawingScene scene = bL5K7VRPMCCiqcolXd.Scene;
		double num = 2.0 * double_0;
		double height = Math.Max(1.65 * double_0, num * 0.84);
		double height2 = 2.8 * double_0;
		List<ow66L2RZPou06s2hUWo9> list = ((vIuBiuRZ5P57OAbRWl5r)(object)list_1).yeyRZugYbh3.Where((ow66L2RZPou06s2hUWo9 b) => !b.bfARZQCxGNh || b.IE8RZ6asAYS == 0).OrderBy((Func<ow66L2RZPou06s2hUWo9, int>)((ow66L2RZPou06s2hUWo9 b) => jFTiCnbeXgd((string)(object)b))).ThenBy((ow66L2RZPou06s2hUWo9 b) => b.S9kRZDIyo7t)
			.ToList();
		if (list.Count != 0)
		{
			double num2 = 0.0;
			double num3 = 10.5 * double_0;
			double y = 4.0 * double_0;
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10 = list[num4];
				double num5 = jggiCOus6Er(ow66L2RZPou06s2hUWo10.S9kRZDIyo7t);
				double num6 = jggiCOus6Er(ow66L2RZPou06s2hUWo10.YsJRZb062uV);
				double num7 = ((ow66L2RZPou06s2hUWo10.HBGRZv8b3ZH <= 1.0) ? 0.0 : S73iCr2GJJM(ow66L2RZPou06s2hUWo10.HBGRZv8b3ZH * double_1 * 0.65, 2.4 * double_0, 5.2 * double_0));
				double num8 = ((ow66L2RZPou06s2hUWo10.VrqRZBaNHct <= 1.0) ? 0.0 : S73iCr2GJJM(ow66L2RZPou06s2hUWo10.VrqRZBaNHct * double_1 * 0.65, 2.4 * double_0, 5.2 * double_0));
				double num9 = Math.Max(num7, num8);
				if (num4 > 0)
				{
					num2 -= num3 + num9 * 0.65;
				}
				double num10 = num2;
				List<Point> list2 = new List<Point>();
				if (!(num7 <= 0.001))
				{
					list2.Add(new Point(num5, (!ow66L2RZPou06s2hUWo10.yTVRZGZVkEt) ? (num10 + num7) : (num10 - num7)));
				}
				list2.Add(new Point(num5, num10));
				list2.Add(new Point(num6, num10));
				if (!(num8 <= 0.001))
				{
					list2.Add(new Point(num6, ow66L2RZPou06s2hUWo10.yTVRZGZVkEt ? (num10 - num8) : (num10 + num8)));
				}
				List<Point> list_2;
				List<KeyValuePair<int, double>> list_3;
				if (list2.Count < 3)
				{
					list_2 = list2;
					list_3 = new List<KeyValuePair<int, double>>();
				}
				else
				{
					double double_3 = Math.Max(0.65 * double_0, 2.2 * ow66L2RZPou06s2hUWo10.DiaMm * double_1);
					G0miCPSpQme(list2, double_3, out list_2, out list_3);
				}
				scene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					JSxsmINC5fp = (ow66L2RZPou06s2hUWo10.bfARZQCxGNh ? "DASHED" : "SOLID"),
					gl8sm2foyLO = list_2,
					PeIsmy7IOYS = list_3
				});
				if (!(num7 > 0.001))
				{
					double num11 = (ow66L2RZPou06s2hUWo10.h2WRZhAFvNb ? (-1.0) : 1.0);
					scene.Lines.Add(new SceneLine
					{
						X1 = num5,
						Y1 = num10,
						X2 = num5 + 1.1 * double_0,
						Y2 = num10 + num11 * 1.1 * double_0,
						Layer = "HT_thep chu",
						Symbol = true
					});
				}
				if (!(num8 > 0.001))
				{
					double num12 = (ow66L2RZPou06s2hUWo10.h2WRZhAFvNb ? (-1.0) : 1.0);
					scene.Lines.Add(new SceneLine
					{
						X1 = num6,
						Y1 = num10,
						X2 = num6 - 1.1 * double_0,
						Y2 = num10 + num12 * 1.1 * double_0,
						Layer = "HT_thep chu",
						Symbol = true
					});
				}
				double num13 = 0.5 * (num5 + num6);
				double value = Math.Round(ow66L2RZPou06s2hUWo10.YsJRZb062uV - ow66L2RZPou06s2hUWo10.S9kRZDIyo7t);
				scene.Texts.Add(new SceneText
				{
					X = num13,
					Y = num10 - 2.2 * double_0,
					Text = $"{value:0}",
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				if (!(num7 <= 0.001))
				{
					double y2 = (ow66L2RZPou06s2hUWo10.yTVRZGZVkEt ? (num10 - 0.5 * num7) : (num10 + 0.5 * num7));
					scene.Texts.Add(new SceneText
					{
						X = num5 - 1.4 * double_0,
						Y = y2,
						Text = $"{ow66L2RZPou06s2hUWo10.HBGRZv8b3ZH:0}",
						Height = height,
						Layer = "HT_text",
						Align = "CENTER",
						omusmaMeFcL = 90.0
					});
				}
				if (!(num8 <= 0.001))
				{
					double y3 = ((!ow66L2RZPou06s2hUWo10.yTVRZGZVkEt) ? (num10 + 0.5 * num8) : (num10 - 0.5 * num8));
					scene.Texts.Add(new SceneText
					{
						X = num6 + 1.4 * double_0,
						Y = y3,
						Text = $"{ow66L2RZPou06s2hUWo10.VrqRZBaNHct:0}",
						Height = height,
						Layer = "HT_text",
						Align = "CENTER",
						omusmaMeFcL = 90.0
					});
				}
				string text = $"{ow66L2RZPou06s2hUWo10.Quantity}Ø{ow66L2RZPou06s2hUWo10.DiaMm:0}   L={ow66L2RZPou06s2hUWo10.LengthMm:0}";
				double num14 = qtDiC0ESVWo(text, 2.0) * double_0;
				double num15 = 1.65 * double_0;
				double num16 = num14 + 1.0 * double_0 + 2.0 * num15;
				double num17 = num13 - 0.5 * num16;
				double num18 = num10 + 2.4 * double_0;
				scene.Texts.Add(new SceneText
				{
					X = num17,
					Y = num18,
					Text = text,
					Height = num,
					Layer = "HT_text",
					Align = "LEFT"
				});
				double num19 = num17 + num14 + 1.0 * double_0 + num15;
				dnriCGBFj3M(scene, num19, num18, ow66L2RZPou06s2hUWo10.BarMark, double_0, num15);
				int int_ = XqRiC8R7wG4((List<MongBangStirrupSpan>)(object)list_0, 0.5 * (ow66L2RZPou06s2hUWo10.S9kRZDIyo7t + ow66L2RZPou06s2hUWo10.YsJRZb062uV));
				string text2 = s3oiLSPelxO(list_1, ow66L2RZPou06s2hUWo10.BarMark, ow66L2RZPou06s2hUWo10.zNtRZJixmfw, ow66L2RZPou06s2hUWo10.RoleName);
				for (int num20 = 0; num20 + 1 < list2.Count; num20++)
				{
					MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ow66L2RZPou06s2hUWo10.BarMark, "EXPLODED", -1, int_, list2[num20], list2[num20 + 1], 1.4 * double_0, text2);
				}
				DeXiC9gCoel((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ow66L2RZPou06s2hUWo10.BarMark, "EXPLODED", -1, int_, new Point(num19, num18), num15, text2);
				num2 -= num9 * 0.5;
			}
			double num21 = num2 - 5.5 * double_0;
			foreach (MongBangSupport support in ((hrfXgmRZ9whhKr94mua7)(object)list_0).Supports)
			{
				double num22 = jggiCOus6Er(S73iCr2GJJM(support.Station, 0.0, ((hrfXgmRZ9whhKr94mua7)(object)list_0).Length));
				scene.Lines.Add(new SceneLine
				{
					X1 = num22,
					Y1 = num21,
					X2 = num22,
					Y2 = y,
					Layer = "HT_grid",
					fswsmQdDQEI = "DASHED"
				});
			}
			double num23 = num21 - 3.6 * double_0;
			double x = 0.5 * (jggiCOus6Er(0.0) + jggiCOus6Er(((hrfXgmRZ9whhKr94mua7)(object)list_0).Length));
			scene.Texts.Add(new SceneText
			{
				X = x,
				Y = num23,
				Text = "SƠ ĐỒ TÁCH THANH MÓNG BĂNG " + akwrFHC4PUYRcdoe76H6_0.StripMark,
				Height = height2,
				Layer = "HT_Name",
				Align = "CENTER",
				Underline = true
			});
			scene.Texts.Add(new SceneText
			{
				X = x,
				Y = num23 - 3.2 * double_0,
				Text = $"TL 1 : {double_2:0}",
				Height = num,
				Layer = "HT_text",
				Align = "CENTER"
			});
			iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd, double_0);
			bL5K7VRPMCCiqcolXd.apvRPmtbGTQ.Add(new ViewBlockHitTarget
			{
				Kind = "EXPLODED",
				CutIndex = -1,
				BoundsScene = new Rect(new Point(bL5K7VRPMCCiqcolXd.QJaRPTV3Hav, bL5K7VRPMCCiqcolXd.YO5RP3E4NEp), new Point(bL5K7VRPMCCiqcolXd.qVQRPZifgwF, bL5K7VRPMCCiqcolXd.Cx6RPPNV1jN))
			});
			return bL5K7VRPMCCiqcolXd;
		}
		return bL5K7VRPMCCiqcolXd;
		double jggiCOus6Er(double num24)
		{
			return num24 * double_1;
		}
	}

	private static int jFTiCnbeXgd(string string_0)
	{
		if (!(((ow66L2RZPou06s2hUWo9)(object)string_0).Oa8RZRdrE7l == "TOP_L1"))
		{
			if (!(((ow66L2RZPou06s2hUWo9)(object)string_0).Oa8RZRdrE7l == "TOP_L2"))
			{
				if (!(((ow66L2RZPou06s2hUWo9)(object)string_0).Oa8RZRdrE7l == "TOP_EX"))
				{
					if (!((ow66L2RZPou06s2hUWo9)(object)string_0).bfARZQCxGNh)
					{
						if (!(((ow66L2RZPou06s2hUWo9)(object)string_0).Oa8RZRdrE7l == "BOT_EX"))
						{
							if (!(((ow66L2RZPou06s2hUWo9)(object)string_0).Oa8RZRdrE7l == "BOT_L2"))
							{
								return 6;
							}
							return 5;
						}
						return 4;
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}
		return 0;
	}

	private static List<BL5K7VRPMCCiqcolXd78> mdqiCsHFQRg(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, object object_2, List<SectionCutInfo> list_0, double double_0, double double_1, out double double_2)
	{
		double_2 = Math.Round(double_0 / Math.Max(0.05, double_1));
		List<Fr6LqBRPa6tVljW0fF85> list = new List<Fr6LqBRPa6tVljW0fF85>(list_0.Count);
		double num = 0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).B1;
		double b = ((hrfXgmRZ9whhKr94mua7)object_1).B2;
		double num2 = -0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
		double num3 = 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
		double double_3 = ((!((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw) ? 0.0 : (0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d));
		double e98RZOIhthp = ((vIuBiuRZ5P57OAbRWl5r)object_2).e98RZOIhthp;
		double num4 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SpreadingLow?.Diameter, 12.0);
		double num5 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SpreadingHigh?.Diameter, 12.0);
		double num6 = 1.75 * double_0;
		double num7 = EjliCggmfpJ(double_3) - 2.5 * double_0;
		for (int i = 0; i < list_0.Count; i++)
		{
			SectionCutInfo sectionCutInfo = list_0[i];
			Fr6LqBRPa6tVljW0fF85 fr6LqBRPa6tVljW0fF = new Fr6LqBRPa6tVljW0fF85
			{
				Cut = sectionCutInfo
			};
			List<ow66L2RZPou06s2hUWo9> source = QdxiLE0bWqD((List<ow66L2RZPou06s2hUWo9>)object_2, sectionCutInfo.StationMm);
			fr6LqBRPa6tVljW0fF.oNnRPFglMkF = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.Oa8RZRdrE7l == "TOP_L1");
			fr6LqBRPa6tVljW0fF.FlnRPYqwXCu = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.Oa8RZRdrE7l == "TOP_L2");
			fr6LqBRPa6tVljW0fF.LpeRPdlWoe2 = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.Oa8RZRdrE7l == "TOP_EX");
			fr6LqBRPa6tVljW0fF.h5dRPpMooHZ = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.Oa8RZRdrE7l == "BOT_L1");
			fr6LqBRPa6tVljW0fF.xDMRPteR7Dr = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.Oa8RZRdrE7l == "BOT_L2");
			fr6LqBRPa6tVljW0fF.dy2RPzXL2jH = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.Oa8RZRdrE7l == "BOT_EX");
			fr6LqBRPa6tVljW0fF.SideBar = source.FirstOrDefault((ow66L2RZPou06s2hUWo9 ow66L2RZPou06s2hUWo10) => ow66L2RZPou06s2hUWo10.bfARZQCxGNh);
			int int_;
			if (fr6LqBRPa6tVljW0fF.oNnRPFglMkF != null)
			{
				int_ = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.oNnRPFglMkF).Quantity;
			}
			else
			{
				int_ = ((akwrFHC4PUYRcdoe76H6_0.MainTop == null) ? 2 : Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainTop.Quantity));
			}
			fr6LqBRPa6tVljW0fF.A8NRRxUF51S = ((fr6LqBRPa6tVljW0fF.oNnRPFglMkF == null) ? vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainTop?.Diameter, 16.0) : ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.oNnRPFglMkF).DiaMm);
			int int_2;
			if (fr6LqBRPa6tVljW0fF.h5dRPpMooHZ != null)
			{
				int_2 = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.h5dRPpMooHZ).Quantity;
			}
			else
			{
				int_2 = ((akwrFHC4PUYRcdoe76H6_0.MainBottom == null) ? 2 : Math.Max(2, akwrFHC4PUYRcdoe76H6_0.MainBottom.Quantity));
			}
			fr6LqBRPa6tVljW0fF.Ql3RRmtEvHd = ((fr6LqBRPa6tVljW0fF.h5dRPpMooHZ == null) ? vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.MainBottom?.Diameter, 20.0) : ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.h5dRPpMooHZ).DiaMm);
			double num8 = v2giCqLN6jD(num2 + ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num9 = v2giCqLN6jD(num3 - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num10 = EjliCggmfpJ(((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num11 = EjliCggmfpJ(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double val = Math.Max(6.0, num9 - num8);
			double val2 = Math.Max(8.0, num11 - num10);
			double num12 = k5iiC3Z0II3(fr6LqBRPa6tVljW0fF.A8NRRxUF51S, double_1, double_0);
			double num13 = k5iiC3Z0II3(fr6LqBRPa6tVljW0fF.Ql3RRmtEvHd, double_1, double_0);
			double num14 = Math.Max(num12, num13);
			double num15 = Math.Max(0.32 * double_0, 0.8 * e98RZOIhthp * double_1);
			double num16 = Math.Min(num14 + 0.45 * num15, 0.25 * Math.Min(val, val2));
			fr6LqBRPa6tVljW0fF.bGDRReV3KXD = num8;
			fr6LqBRPa6tVljW0fF.Bi2RRloP66Y = num9;
			fr6LqBRPa6tVljW0fF.YGnRRMb0PO7 = num10;
			fr6LqBRPa6tVljW0fF.pXsRR9fgf3D = num11;
			fr6LqBRPa6tVljW0fF.Rb = num16;
			double double_4 = num8 + num16;
			double double_5 = num9 - num16;
			fr6LqBRPa6tVljW0fF.GhhRRVeFIIo = num11 - (num12 + 0.45 * num15);
			fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg = num10 + (num13 + 0.45 * num15);
			fr6LqBRPa6tVljW0fF.QjERPKAJI8A = s3liCQP5jFA(double_4, double_5, int_);
			fr6LqBRPa6tVljW0fF.mgSRPEMHswE = s3liCQP5jFA(double_4, double_5, int_2);
			double num17 = Math.Max(2.6 * num14, 24.0 * double_1);
			double num18 = fr6LqBRPa6tVljW0fF.GhhRRVeFIIo;
			if (fr6LqBRPa6tVljW0fF.FlnRPYqwXCu != null)
			{
				fr6LqBRPa6tVljW0fF.b4IRRsWPwYt = Math.Min(EjliCggmfpJ(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.FlnRPYqwXCu).wgyRZruLQvV), fr6LqBRPa6tVljW0fF.GhhRRVeFIIo - num17);
				fr6LqBRPa6tVljW0fF.M2vRP4BcL2m = y27iC6ZQKiy(double_4, double_5, ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.FlnRPYqwXCu).Quantity);
				num18 = fr6LqBRPa6tVljW0fF.b4IRRsWPwYt;
			}
			if (fr6LqBRPa6tVljW0fF.LpeRPdlWoe2 != null)
			{
				fr6LqBRPa6tVljW0fF.gPWRRHih9um = num18 - num17;
				fr6LqBRPa6tVljW0fF.lg5RPo9L67n = y27iC6ZQKiy(double_4, double_5, ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.LpeRPdlWoe2).Quantity);
			}
			double num19 = fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg;
			if (fr6LqBRPa6tVljW0fF.xDMRPteR7Dr != null)
			{
				fr6LqBRPa6tVljW0fF.gvlRRUEhvtK = Math.Max(EjliCggmfpJ(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.xDMRPteR7Dr).wgyRZruLQvV), fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg + num17);
				fr6LqBRPa6tVljW0fF.cIyRPkQSN5P = y27iC6ZQKiy(double_4, double_5, ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.xDMRPteR7Dr).Quantity);
				num19 = fr6LqBRPa6tVljW0fF.gvlRRUEhvtK;
			}
			if (fr6LqBRPa6tVljW0fF.dy2RPzXL2jH != null)
			{
				fr6LqBRPa6tVljW0fF.RFSRRLD2pVv = num19 + num17;
				fr6LqBRPa6tVljW0fF.GxnRPAEQaWP = y27iC6ZQKiy(double_4, double_5, ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.dy2RPzXL2jH).Quantity);
			}
			double num20 = EjliCggmfpJ(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG);
			if (fr6LqBRPa6tVljW0fF.oNnRPFglMkF != null)
			{
				fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Add(new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = fr6LqBRPa6tVljW0fF.QjERPKAJI8A,
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.GhhRRVeFIIo,
					CpbRP2nnbe8 = num20 + 3.0 * double_0,
					VPSRPf79tWq = $"{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.oNnRPFglMkF).Quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.oNnRPFglMkF).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.oNnRPFglMkF).BarMark,
					SGiRPIENmW0 = true,
					UwxRPyP3dqC = false
				});
			}
			if (fr6LqBRPa6tVljW0fF.FlnRPYqwXCu != null && fr6LqBRPa6tVljW0fF.M2vRP4BcL2m != null)
			{
				fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Add(new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = fr6LqBRPa6tVljW0fF.M2vRP4BcL2m,
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.b4IRRsWPwYt,
					CpbRP2nnbe8 = fr6LqBRPa6tVljW0fF.b4IRRsWPwYt,
					VPSRPf79tWq = $"{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.FlnRPYqwXCu).Quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.FlnRPYqwXCu).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.FlnRPYqwXCu).BarMark,
					SGiRPIENmW0 = true,
					UwxRPyP3dqC = true
				});
			}
			if (fr6LqBRPa6tVljW0fF.LpeRPdlWoe2 != null && fr6LqBRPa6tVljW0fF.lg5RPo9L67n != null)
			{
				bool flag;
				double cpbRP2nnbe = ((!(flag = fr6LqBRPa6tVljW0fF.FlnRPYqwXCu != null && fr6LqBRPa6tVljW0fF.M2vRP4BcL2m != null)) ? fr6LqBRPa6tVljW0fF.gPWRRHih9um : Math.Min(fr6LqBRPa6tVljW0fF.gPWRRHih9um - 2.6 * double_0, fr6LqBRPa6tVljW0fF.b4IRRsWPwYt - 4.3 * double_0));
				fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Add(new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = fr6LqBRPa6tVljW0fF.lg5RPo9L67n,
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.gPWRRHih9um,
					CpbRP2nnbe8 = cpbRP2nnbe,
					VPSRPf79tWq = $"{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.LpeRPdlWoe2).Quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.LpeRPdlWoe2).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.LpeRPdlWoe2).BarMark,
					SGiRPIENmW0 = true,
					UwxRPyP3dqC = !flag
				});
			}
			fr6LqBRPa6tVljW0fF.mabRRDHZfqf = ((fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Count <= 0) ? num20 : fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Max((vDkVAuRPr4nKR13C1mYw c) => c.CpbRP2nnbe8));
			if (fr6LqBRPa6tVljW0fF.SideBar != null && akwrFHC4PUYRcdoe76H6_0.HasSideConstruction && akwrFHC4PUYRcdoe76H6_0.SideBar != null && akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity > 0)
			{
				int quantity = akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity;
				double num21 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.SideBar).DiaMm, double_1, double_0);
				double item = fr6LqBRPa6tVljW0fF.bGDRReV3KXD + num21 + 0.45 * num15;
				double item2 = fr6LqBRPa6tVljW0fF.Bi2RRloP66Y - num21 - 0.45 * num15;
				fr6LqBRPa6tVljW0fF.FKtRRiaP6MD = fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg + (fr6LqBRPa6tVljW0fF.GhhRRVeFIIo - fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg) * 1.0 / ((double)quantity + 1.0);
				fr6LqBRPa6tVljW0fF.tSNRRCdaaOy = fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg + (fr6LqBRPa6tVljW0fF.GhhRRVeFIIo - fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg) * (double)quantity / ((double)quantity + 1.0);
				double num22 = ((fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Count <= 0) ? num20 : fr6LqBRPa6tVljW0fF.fdBRRjjj1dx.Min((vDkVAuRPr4nKR13C1mYw c) => c.CpbRP2nnbe8));
				double num23 = fr6LqBRPa6tVljW0fF.tSNRRCdaaOy + 1.3 * double_0;
				if (!(num23 <= num22 - 4.2 * double_0))
				{
					num23 = Math.Max(fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg + 3.8 * double_0, num22 - 4.2 * double_0);
				}
				fr6LqBRPa6tVljW0fF.YiSRRcfvr3r = new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = new List<double> { item, item2 },
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.tSNRRCdaaOy,
					CpbRP2nnbe8 = num23,
					VPSRPf79tWq = $"{2 * quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.SideBar).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.SideBar).BarMark,
					SGiRPIENmW0 = false,
					nttRPSuUtLU = true
				};
			}
			double num24 = EjliCggmfpJ(double_3) - 3.0 * double_0;
			if (fr6LqBRPa6tVljW0fF.h5dRPpMooHZ != null)
			{
				fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq.Add(new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = fr6LqBRPa6tVljW0fF.mgSRPEMHswE,
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg,
					CpbRP2nnbe8 = num24,
					VPSRPf79tWq = $"{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.h5dRPpMooHZ).Quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.h5dRPpMooHZ).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.h5dRPpMooHZ).BarMark,
					SGiRPIENmW0 = false
				});
				num24 -= 4.2 * double_0;
			}
			if (fr6LqBRPa6tVljW0fF.xDMRPteR7Dr != null && fr6LqBRPa6tVljW0fF.cIyRPkQSN5P != null)
			{
				fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq.Add(new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = fr6LqBRPa6tVljW0fF.cIyRPkQSN5P,
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.gvlRRUEhvtK,
					CpbRP2nnbe8 = num24,
					VPSRPf79tWq = $"{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.xDMRPteR7Dr).Quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.xDMRPteR7Dr).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.xDMRPteR7Dr).BarMark,
					SGiRPIENmW0 = false
				});
				num24 -= 4.2 * double_0;
			}
			if (fr6LqBRPa6tVljW0fF.dy2RPzXL2jH != null && fr6LqBRPa6tVljW0fF.GxnRPAEQaWP != null)
			{
				fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq.Add(new vDkVAuRPr4nKR13C1mYw
				{
					WZZRPX0e44s = fr6LqBRPa6tVljW0fF.GxnRPAEQaWP,
					rokRP0ZNtBf = fr6LqBRPa6tVljW0fF.RFSRRLD2pVv,
					CpbRP2nnbe8 = num24,
					VPSRPf79tWq = $"{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.dy2RPzXL2jH).Quantity}Ø{((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.dy2RPzXL2jH).DiaMm:0}",
					BarMark = ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.dy2RPzXL2jH).BarMark,
					SGiRPIENmW0 = false
				});
				num24 -= 4.2 * double_0;
			}
			fr6LqBRPa6tVljW0fF.wmERRRVtjCS = ((fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq.Count <= 0) ? EjliCggmfpJ(double_3) : fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq.Min((vDkVAuRPr4nKR13C1mYw c) => c.CpbRP2nnbe8));
			double num25 = 4.0;
			foreach (vDkVAuRPr4nKR13C1mYw item3 in fr6LqBRPa6tVljW0fF.fdBRRjjj1dx)
			{
				num25 = Math.Max(num25, qtDiC0ESVWo(item3.VPSRPf79tWq, 2.0));
			}
			foreach (vDkVAuRPr4nKR13C1mYw item4 in fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq)
			{
				num25 = Math.Max(num25, qtDiC0ESVWo(item4.VPSRPf79tWq, 2.0));
			}
			if (fr6LqBRPa6tVljW0fF.YiSRRcfvr3r != null)
			{
				num25 = Math.Max(num25, qtDiC0ESVWo(fr6LqBRPa6tVljW0fF.YiSRRcfvr3r.VPSRPf79tWq, 2.0));
			}
			fr6LqBRPa6tVljW0fF.yKcRRbbcKOw = v2giCqLN6jD(num3) + 5.5 * double_0 + num25 * double_0;
			double num26 = fr6LqBRPa6tVljW0fF.pXsRR9fgf3D - 2.2 * double_0;
			if (fr6LqBRPa6tVljW0fF.oNnRPFglMkF != null)
			{
				num26 = Math.Min(num26, fr6LqBRPa6tVljW0fF.GhhRRVeFIIo - 2.0 * double_0);
			}
			if (fr6LqBRPa6tVljW0fF.FlnRPYqwXCu != null)
			{
				num26 = Math.Min(num26, fr6LqBRPa6tVljW0fF.b4IRRsWPwYt - 2.0 * double_0);
			}
			if (fr6LqBRPa6tVljW0fF.LpeRPdlWoe2 != null)
			{
				num26 = Math.Min(num26, fr6LqBRPa6tVljW0fF.gPWRRHih9um - 2.0 * double_0);
			}
			double num27 = fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg + 4.4 * double_0;
			if (fr6LqBRPa6tVljW0fF.xDMRPteR7Dr != null)
			{
				num27 = Math.Max(num27, fr6LqBRPa6tVljW0fF.gvlRRUEhvtK + 2.2 * double_0);
			}
			if (fr6LqBRPa6tVljW0fF.dy2RPzXL2jH != null)
			{
				num27 = Math.Max(num27, fr6LqBRPa6tVljW0fF.RFSRRLD2pVv + 2.2 * double_0);
			}
			if (fr6LqBRPa6tVljW0fF.YiSRRcfvr3r != null)
			{
				num27 = Math.Max(num27, fr6LqBRPa6tVljW0fF.tSNRRCdaaOy + 2.2 * double_0);
			}
			double num28 = ((num26 < num27 + 1.0 * double_0) ? Math.Max(fr6LqBRPa6tVljW0fF.SGhRRnAZ1Yg + 4.4 * double_0, num26) : (num27 + 0.56 * (num26 - num27)));
			double value = AE9iL4YKZn8((List<TtCNHxRZX6wbTOZQ2n3s>)object_2, sectionCutInfo.StationMm)?.SpacingMm ?? 200.0;
			double num29 = double.MaxValue;
			if (((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5 > 0 && akwrFHC4PUYRcdoe76H6_0.MainStirrup != null && akwrFHC4PUYRcdoe76H6_0.MainStirrup.IsEnabled)
			{
				List<double> ujIRPvRluFr = new List<double> { fr6LqBRPa6tVljW0fF.bGDRReV3KXD, fr6LqBRPa6tVljW0fF.Bi2RRloP66Y };
				fr6LqBRPa6tVljW0fF.k4lRRTVLxVb.Add(new NcQOsiRPRJSbSCAcZ1AY
				{
					JatRPJ37jx9 = ((vIuBiuRZ5P57OAbRWl5r)object_2).r82RZ7NKIdB,
					NYuRPDSJYbP = $"a{value:0}",
					BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).febRZ1DCWh5,
					p6PRPb2hPO5 = num28,
					UjIRPvRluFr = ujIRPvRluFr,
					SNVRPBecqIT = fr6LqBRPa6tVljW0fF.Bi2RRloP66Y,
					a7jRPGAypyW = false
				});
				num29 = num28;
			}
			if (akwrFHC4PUYRcdoe76H6_0.HasSingleLegStirrup && ((vIuBiuRZ5P57OAbRWl5r)object_2).QvMRZqilGcM.Count > 0)
			{
				Dictionary<int, List<meYq2ARZIIdBI4qRGXZo>> dictionary = new Dictionary<int, List<meYq2ARZIIdBI4qRGXZo>>();
				List<int> list2 = new List<int>();
				foreach (meYq2ARZIIdBI4qRGXZo item5 in ((vIuBiuRZ5P57OAbRWl5r)object_2).QvMRZqilGcM)
				{
					if (item5.dY4RZyQaC21 < fr6LqBRPa6tVljW0fF.QjERPKAJI8A.Count && item5.jJpRZS1GU7g < fr6LqBRPa6tVljW0fF.QjERPKAJI8A.Count)
					{
						if (!dictionary.TryGetValue(item5.BarMark, out var value2))
						{
							value2 = new List<meYq2ARZIIdBI4qRGXZo>();
							dictionary[item5.BarMark] = value2;
							list2.Add(item5.BarMark);
						}
						value2.Add(item5);
					}
				}
				foreach (int item6 in list2)
				{
					List<meYq2ARZIIdBI4qRGXZo> list3 = dictionary[item6];
					meYq2ARZIIdBI4qRGXZo meYq2ARZIIdBI4qRGXZo2 = list3[0];
					double num30 = ((num29 >= double.MaxValue) ? (num28 - 5.8 * double_0) : (num29 - 5.8 * double_0));
					List<double> list4 = new List<double>();
					foreach (meYq2ARZIIdBI4qRGXZo item7 in list3)
					{
						if (!item7.jAdRZW8uF3a)
						{
							double num31 = Math.Max(0.32 * double_0, 0.8 * item7.DiaMm * double_1);
							double num32 = num14 + 0.45 * num31;
							list4.Add(fr6LqBRPa6tVljW0fF.QjERPKAJI8A[item7.dY4RZyQaC21] + num32);
						}
						else
						{
							RqoiCZiLwBQ(fr6LqBRPa6tVljW0fF, item7, num15, out var double_6, out var double_7);
							list4.Add(double_6);
							list4.Add(double_7);
						}
					}
					list4.Sort();
					List<double> list5 = new List<double>();
					foreach (double item8 in list4)
					{
						if (list5.Count == 0 || Math.Abs(item8 - list5[list5.Count - 1]) >= 0.5 * double_0)
						{
							list5.Add(item8);
						}
					}
					if (list5.Count != 0)
					{
						fr6LqBRPa6tVljW0fF.k4lRRTVLxVb.Add(new NcQOsiRPRJSbSCAcZ1AY
						{
							JatRPJ37jx9 = meYq2ARZIIdBI4qRGXZo2.KoNRZ8GBQSR,
							NYuRPDSJYbP = $"a{value:0}",
							BarMark = item6,
							p6PRPb2hPO5 = num30,
							UjIRPvRluFr = list5,
							SNVRPBecqIT = list5[list5.Count - 1],
							a7jRPGAypyW = false
						});
						num29 = num30;
					}
				}
			}
			double num33 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SideTie?.Diameter, 8.0);
			double num34 = Math.Max(0.32 * double_0, 0.8 * num33 * double_1);
			int num35 = 0;
			double num36 = 0.0;
			if (((vIuBiuRZ5P57OAbRWl5r)object_2).sCORZggeNrV <= 0 || fr6LqBRPa6tVljW0fF.SideBar == null || !akwrFHC4PUYRcdoe76H6_0.HasSideConstruction || akwrFHC4PUYRcdoe76H6_0.SideBar == null || akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity <= 0)
			{
				if (((vIuBiuRZ5P57OAbRWl5r)object_2).X8nRZaMiBPV > 0)
				{
					if (fr6LqBRPa6tVljW0fF.xDMRPteR7Dr == null)
					{
						if (fr6LqBRPa6tVljW0fF.FlnRPYqwXCu == null)
						{
							if (fr6LqBRPa6tVljW0fF.LpeRPdlWoe2 == null || ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.LpeRPdlWoe2).Quantity <= 2)
							{
								if (fr6LqBRPa6tVljW0fF.dy2RPzXL2jH != null && ((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.dy2RPzXL2jH).Quantity > 2)
								{
									double num37 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.dy2RPzXL2jH).DiaMm, double_1, double_0);
									num36 = fr6LqBRPa6tVljW0fF.RFSRRLD2pVv + (num37 + 0.45 * num34);
									num35 = ((vIuBiuRZ5P57OAbRWl5r)object_2).X8nRZaMiBPV;
								}
							}
							else
							{
								double num38 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.LpeRPdlWoe2).DiaMm, double_1, double_0);
								num36 = fr6LqBRPa6tVljW0fF.gPWRRHih9um - (num38 + 0.45 * num34);
								num35 = ((vIuBiuRZ5P57OAbRWl5r)object_2).X8nRZaMiBPV;
							}
						}
						else
						{
							double num39 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.FlnRPYqwXCu).DiaMm, double_1, double_0);
							num36 = fr6LqBRPa6tVljW0fF.b4IRRsWPwYt - (num39 + 0.45 * num34);
							num35 = ((vIuBiuRZ5P57OAbRWl5r)object_2).X8nRZaMiBPV;
						}
					}
					else
					{
						double num40 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.xDMRPteR7Dr).DiaMm, double_1, double_0);
						num36 = fr6LqBRPa6tVljW0fF.gvlRRUEhvtK + (num40 + 0.45 * num34);
						num35 = ((vIuBiuRZ5P57OAbRWl5r)object_2).X8nRZaMiBPV;
					}
				}
			}
			else
			{
				double num41 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)fr6LqBRPa6tVljW0fF.SideBar).DiaMm, double_1, double_0);
				num36 = fr6LqBRPa6tVljW0fF.FKtRRiaP6MD - (num41 + 0.45 * num34);
				num35 = ((vIuBiuRZ5P57OAbRWl5r)object_2).sCORZggeNrV;
			}
			if (num35 > 0)
			{
				double value3 = ((akwrFHC4PUYRcdoe76H6_0.SideTie != null && !(akwrFHC4PUYRcdoe76H6_0.SideTie.Spacing <= 20.0)) ? akwrFHC4PUYRcdoe76H6_0.SideTie.Spacing : 500.0);
				double num42 = EjliCggmfpJ(((hrfXgmRZ9whhKr94mua7)object_1).Cover + num4 + num5) + 2.0 * double_0;
				double num43 = ((fr6LqBRPa6tVljW0fF.k4lRRTVLxVb.Count <= 0) ? double.MaxValue : fr6LqBRPa6tVljW0fF.k4lRRTVLxVb[0].p6PRPb2hPO5);
				double num44;
				if (num43 >= double.MaxValue || !(num36 >= num43 - 1.5 * double_0))
				{
					num44 = ((num29 >= double.MaxValue) ? (num36 - 2.4 * double_0) : Math.Min(num36 - 2.4 * double_0, num29 - 5.8 * double_0));
					if (!(num44 >= num42))
					{
						double num45 = Math.Max(num36 + 2.4 * double_0, num42);
						if (!(num29 < double.MaxValue) || num45 <= num29 - 5.8 * double_0)
						{
							num44 = num45;
						}
					}
				}
				else
				{
					num44 = ((num36 - 2.4 * double_0 < num43 + 5.8 * double_0) ? Math.Max(num36 + 2.4 * double_0, num43 + 5.8 * double_0) : (num36 - 2.4 * double_0));
				}
				fr6LqBRPa6tVljW0fF.k4lRRTVLxVb.Add(new NcQOsiRPRJSbSCAcZ1AY
				{
					JatRPJ37jx9 = v8ciCIuiIWK(num33),
					NYuRPDSJYbP = $"a{value3:0}",
					BarMark = num35,
					p6PRPb2hPO5 = num44,
					a7jRPGAypyW = true,
					JJRRPhwxWZN = 0.0,
					WDdRPwy1xU8 = num36
				});
			}
			double num46 = 4.0;
			foreach (NcQOsiRPRJSbSCAcZ1AY item9 in fr6LqBRPa6tVljW0fF.k4lRRTVLxVb)
			{
				num46 = Math.Max(num46, Math.Max(qtDiC0ESVWo(item9.JatRPJ37jx9, 2.0), qtDiC0ESVWo(item9.NYuRPDSJYbP, 2.0)));
			}
			double num47 = Math.Max(7.2 * double_0, (num46 + 2.2) * double_0);
			double num48 = v2giCqLN6jD(num2) - num47;
			foreach (NcQOsiRPRJSbSCAcZ1AY item10 in fr6LqBRPa6tVljW0fF.k4lRRTVLxVb)
			{
				item10.v1IRPQVnmtx = true;
				item10.EbyRP6QJr0S = num48;
			}
			fr6LqBRPa6tVljW0fF.jQ8RRv9GEcc = num48;
			double num49 = ((hrfXgmRZ9whhKr94mua7)object_1).B1 - 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
			double num50 = ((hrfXgmRZ9whhKr94mua7)object_1).B2 - 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
			double double_8 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 0.5 * num4;
			double double_9 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + num4 + 0.5 * num5;
			if (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh != null && akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.IsEnabled)
			{
				double num51 = Math.Max(50.0, (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Spacing <= 0.0) ? 200.0 : akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Spacing);
				if (!(num49 <= 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0))
				{
					double num52 = num49 - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
					int num53 = (int)Math.Floor(num52 / num51) + 1;
					for (int num54 = 0; num54 < num53; num54++)
					{
						double double_10 = num + ((hrfXgmRZ9whhKr94mua7)object_1).Cover + ((num53 != 1) ? (num52 * (double)num54 / ((double)num53 - 1.0)) : (0.5 * num52));
						fr6LqBRPa6tVljW0fF.M1TRRZYiSFw.Add(v2giCqLN6jD(double_10));
					}
				}
				if (num50 > 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0)
				{
					double num55 = num50 - 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
					int num56 = (int)Math.Floor(num55 / num51) + 1;
					for (int num57 = 0; num57 < num56; num57++)
					{
						double double_11 = num3 + ((hrfXgmRZ9whhKr94mua7)object_1).Cover + ((num56 != 1) ? (num55 * (double)num57 / ((double)num56 - 1.0)) : (0.5 * num55));
						fr6LqBRPa6tVljW0fF.HqcRRPToauK.Add(v2giCqLN6jD(double_11));
					}
				}
			}
			bool flag2 = num49 >= num50 - 1.0;
			double num58 = EjliCggmfpJ(double_3) - 3.0 * double_0;
			if (!flag2 && fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq.Count > 0 && num50 > 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0 && ((fr6LqBRPa6tVljW0fF.HqcRRPToauK.Count <= 0) ? v2giCqLN6jD(b - ((hrfXgmRZ9whhKr94mua7)object_1).Cover) : fr6LqBRPa6tVljW0fF.HqcRRPToauK[fr6LqBRPa6tVljW0fF.HqcRRPToauK.Count - 1]) - 8.7 * double_0 - 2.0 * num6 < fr6LqBRPa6tVljW0fF.yKcRRbbcKOw + 2.5 * num6)
			{
				num58 = fr6LqBRPa6tVljW0fF.wmERRRVtjCS - 4.6 * double_0;
			}
			if (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh != null && akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.IsEnabled && ((vIuBiuRZ5P57OAbRWl5r)object_2).Si2RZEdQ2AM > 0)
			{
				List<double> list6 = ((!flag2) ? fr6LqBRPa6tVljW0fF.HqcRRPToauK : fr6LqBRPa6tVljW0fF.M1TRRZYiSFw);
				bool flag3 = flag2;
				if (list6.Count == 0)
				{
					list6 = ((!flag2) ? fr6LqBRPa6tVljW0fF.M1TRRZYiSFw : fr6LqBRPa6tVljW0fF.HqcRRPToauK);
					flag3 = !flag2;
				}
				if (list6.Count > 0)
				{
					double num59 = ((!flag3) ? list6[list6.Count - 1] : list6[0]);
					double num60 = ((!flag3) ? 1.0 : (-1.0));
					double value4 = Math.Max(50.0, (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Spacing <= 0.0) ? 200.0 : akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.Spacing);
					string text = v8ciCIuiIWK(num5);
					string text2 = $"a{value4:0}";
					double num61 = Math.Max(6.5 * double_0, (Math.Max(qtDiC0ESVWo(text, 2.0), qtDiC0ESVWo(text2, 2.0)) + 1.5) * double_0);
					fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
					{
						qZLRP8a5G8P = num59,
						QGKRP5F21O4 = EjliCggmfpJ(double_9),
						f93RPumpCiD = num58,
						rNXRP1ui0Sg = num59 + num60 * num61,
						GcGRP79ONtt = text,
						UkyRPOjOfi3 = text2,
						BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).Si2RZEdQ2AM,
						gN0RPqJvuIm = false,
						N6fRPgQr0R0 = num60
					});
				}
			}
			if (akwrFHC4PUYRcdoe76H6_0.SpreadingLow != null && akwrFHC4PUYRcdoe76H6_0.SpreadingLow.IsEnabled && ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c > 0)
			{
				string text3 = v8ciCIuiIWK(num4);
				string text4 = $"a{akwrFHC4PUYRcdoe76H6_0.SpreadingLow.Spacing:0}";
				double num62 = Math.Max(6.5 * double_0, (Math.Max(qtDiC0ESVWo(text3, 2.0), qtDiC0ESVWo(text4, 2.0)) + 1.5) * double_0);
				double f93RPumpCiD = num58;
				if (!flag2 || !(num49 > 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0))
				{
					if (flag2 || !(num50 > 2.0 * ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 20.0))
					{
						double num63 = v2giCqLN6jD(0.0);
						f93RPumpCiD = fr6LqBRPa6tVljW0fF.wmERRRVtjCS - 4.6 * double_0;
						double n6fRPgQr0R = -1.0;
						fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
						{
							qZLRP8a5G8P = num63,
							QGKRP5F21O4 = EjliCggmfpJ(double_8),
							f93RPumpCiD = f93RPumpCiD,
							rNXRP1ui0Sg = num63 - num62,
							GcGRP79ONtt = text3,
							UkyRPOjOfi3 = text4,
							BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
							gN0RPqJvuIm = true,
							N6fRPgQr0R0 = n6fRPgQr0R
						});
					}
					else
					{
						double num64 = ((fr6LqBRPa6tVljW0fF.HqcRRPToauK.Count <= 0) ? v2giCqLN6jD(b - ((hrfXgmRZ9whhKr94mua7)object_1).Cover) : fr6LqBRPa6tVljW0fF.HqcRRPToauK[fr6LqBRPa6tVljW0fF.HqcRRPToauK.Count - 1]);
						double num65 = ((fr6LqBRPa6tVljW0fF.HqcRRPToauK.Count < 2) ? Math.Max(v2giCqLN6jD(num3) + 1.2 * double_0, num64 - 4.4 * double_0) : fr6LqBRPa6tVljW0fF.HqcRRPToauK[fr6LqBRPa6tVljW0fF.HqcRRPToauK.Count - 2]);
						double num63 = 0.5 * (num64 + num65);
						num63 = S73iCr2GJJM(num63, Math.Min(num64 - 1.6 * double_0, v2giCqLN6jD(num3) + 1.2 * double_0), num64 - 1.6 * double_0);
						double n6fRPgQr0R = -1.0;
						double num66 = Math.Max(fr6LqBRPa6tVljW0fF.yKcRRbbcKOw + 2.2 * num6, (fr6LqBRPa6tVljW0fF.mgSRPEMHswE.Count <= 0) ? v2giCqLN6jD(num3) : fr6LqBRPa6tVljW0fF.mgSRPEMHswE.Max()) + 1.4 * double_0 + 2.0 * num6;
						if (num63 - num62 < num66)
						{
							if (num63 - num66 < 5.2 * double_0)
							{
								f93RPumpCiD = num58 - 4.6 * double_0;
								n6fRPgQr0R = 1.0;
								fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
								{
									qZLRP8a5G8P = num63,
									QGKRP5F21O4 = EjliCggmfpJ(double_8),
									f93RPumpCiD = f93RPumpCiD,
									rNXRP1ui0Sg = num63 + num62,
									GcGRP79ONtt = text3,
									UkyRPOjOfi3 = text4,
									BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
									gN0RPqJvuIm = true,
									N6fRPgQr0R0 = n6fRPgQr0R
								});
							}
							else
							{
								fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
								{
									qZLRP8a5G8P = num63,
									QGKRP5F21O4 = EjliCggmfpJ(double_8),
									f93RPumpCiD = f93RPumpCiD,
									rNXRP1ui0Sg = num66,
									GcGRP79ONtt = text3,
									UkyRPOjOfi3 = text4,
									BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
									gN0RPqJvuIm = true,
									N6fRPgQr0R0 = n6fRPgQr0R
								});
							}
						}
						else
						{
							fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
							{
								qZLRP8a5G8P = num63,
								QGKRP5F21O4 = EjliCggmfpJ(double_8),
								f93RPumpCiD = f93RPumpCiD,
								rNXRP1ui0Sg = num63 - num62,
								GcGRP79ONtt = text3,
								UkyRPOjOfi3 = text4,
								BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
								gN0RPqJvuIm = true,
								N6fRPgQr0R0 = n6fRPgQr0R
							});
						}
					}
				}
				else
				{
					double num67 = ((fr6LqBRPa6tVljW0fF.M1TRRZYiSFw.Count <= 0) ? v2giCqLN6jD(num + ((hrfXgmRZ9whhKr94mua7)object_1).Cover) : fr6LqBRPa6tVljW0fF.M1TRRZYiSFw[0]);
					double num68 = ((fr6LqBRPa6tVljW0fF.M1TRRZYiSFw.Count < 2) ? Math.Min(v2giCqLN6jD(num2) - 1.2 * double_0, num67 + 4.4 * double_0) : fr6LqBRPa6tVljW0fF.M1TRRZYiSFw[1]);
					double num63 = 0.5 * (num67 + num68);
					num63 = S73iCr2GJJM(num63, num67 + 1.6 * double_0, Math.Max(num67 + 1.6 * double_0, v2giCqLN6jD(num2) - 1.2 * double_0));
					double n6fRPgQr0R = 1.0;
					double num69 = ((fr6LqBRPa6tVljW0fF.mgSRPEMHswE.Count <= 0) ? v2giCqLN6jD(num2) : fr6LqBRPa6tVljW0fF.mgSRPEMHswE.Min()) - 1.4 * double_0 - 2.0 * num6;
					if (num63 + num62 > num69)
					{
						if (num69 - num63 < 5.2 * double_0)
						{
							f93RPumpCiD = num58 - 4.6 * double_0;
							n6fRPgQr0R = -1.0;
							fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
							{
								qZLRP8a5G8P = num63,
								QGKRP5F21O4 = EjliCggmfpJ(double_8),
								f93RPumpCiD = f93RPumpCiD,
								rNXRP1ui0Sg = num63 - num62,
								GcGRP79ONtt = text3,
								UkyRPOjOfi3 = text4,
								BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
								gN0RPqJvuIm = true,
								N6fRPgQr0R0 = n6fRPgQr0R
							});
						}
						else
						{
							fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
							{
								qZLRP8a5G8P = num63,
								QGKRP5F21O4 = EjliCggmfpJ(double_8),
								f93RPumpCiD = f93RPumpCiD,
								rNXRP1ui0Sg = num69,
								GcGRP79ONtt = text3,
								UkyRPOjOfi3 = text4,
								BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
								gN0RPqJvuIm = true,
								N6fRPgQr0R0 = n6fRPgQr0R
							});
						}
					}
					else
					{
						fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe.Add(new Vmr6Y9RPWjCntyjHKhHD
						{
							qZLRP8a5G8P = num63,
							QGKRP5F21O4 = EjliCggmfpJ(double_8),
							f93RPumpCiD = f93RPumpCiD,
							rNXRP1ui0Sg = num63 + num62,
							GcGRP79ONtt = text3,
							UkyRPOjOfi3 = text4,
							BarMark = ((vIuBiuRZ5P57OAbRWl5r)object_2).ofyRZKGYS0c,
							gN0RPqJvuIm = true,
							N6fRPgQr0R0 = n6fRPgQr0R
						});
					}
				}
			}
			fr6LqBRPa6tVljW0fF.rY3RRBIiHKs = fr6LqBRPa6tVljW0fF.yKcRRbbcKOw + 2.0 * num6;
			foreach (Vmr6Y9RPWjCntyjHKhHD item11 in fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe)
			{
				if (item11.N6fRPgQr0R0 > 0.0)
				{
					fr6LqBRPa6tVljW0fF.rY3RRBIiHKs = Math.Max(fr6LqBRPa6tVljW0fF.rY3RRBIiHKs, item11.rNXRP1ui0Sg + 2.0 * num6);
				}
			}
			double num70 = EjliCggmfpJ(double_3) - 2.0 * double_0;
			foreach (vDkVAuRPr4nKR13C1mYw item12 in fr6LqBRPa6tVljW0fF.ouiRRNeZ8hq)
			{
				num70 = Math.Min(num70, item12.CpbRP2nnbe8 - 1.8 * double_0);
			}
			foreach (Vmr6Y9RPWjCntyjHKhHD item13 in fr6LqBRPa6tVljW0fF.KgiRR3ZAMhe)
			{
				num70 = Math.Min(num70, item13.f93RPumpCiD - 2.6 * double_0);
			}
			fr6LqBRPa6tVljW0fF.TI2RRJMI1Jf = num70;
			if (!(fr6LqBRPa6tVljW0fF.TI2RRJMI1Jf >= num7))
			{
				num7 = fr6LqBRPa6tVljW0fF.TI2RRJMI1Jf;
			}
			list.Add(fr6LqBRPa6tVljW0fF);
		}
		double num71 = num7 - 3.8 * double_0;
		double num72 = num71 - 5.0 * double_0;
		double double_12 = num72 - 5.4 * double_0;
		List<BL5K7VRPMCCiqcolXd78> list7 = new List<BL5K7VRPMCCiqcolXd78>(list.Count);
		foreach (Fr6LqBRPa6tVljW0fF85 item14 in list)
		{
			list7.Add(VfpiCHXsWLT(akwrFHC4PUYRcdoe76H6_0, object_1, (List<meYq2ARZIIdBI4qRGXZo>)object_2, item14, double_0, double_1, double_2, num71, num72, double_12));
		}
		return list7;
		double EjliCggmfpJ(double num73)
		{
			return num73 * double_1;
		}
		double v2giCqLN6jD(double num73)
		{
			return num73 * double_1;
		}
	}

	private static BL5K7VRPMCCiqcolXd78 VfpiCHXsWLT(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, List<meYq2ARZIIdBI4qRGXZo> list_0, object object_2, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_1b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_1356: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_144d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1486: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1748: Unknown result type (might be due to invalid IL or missing references)
		//IL_1758: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_125d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11db: Unknown result type (might be due to invalid IL or missing references)
		//IL_11eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe6: Unknown result type (might be due to invalid IL or missing references)
		BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd = new BL5K7VRPMCCiqcolXd78();
		DrawingScene scene = bL5K7VRPMCCiqcolXd.Scene;
		SectionCutInfo cut = ((Fr6LqBRPa6tVljW0fF85)object_2).Cut;
		double num = 2.0 * double_0;
		double height = 2.8 * double_0;
		double num2 = 0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).B1;
		double b = ((hrfXgmRZ9whhKr94mua7)object_1).B2;
		double double_6 = -0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
		double double_7 = 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
		if (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw)
		{
			double num3 = TA1iCaEcV5Y(num2 - ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q);
			double num4 = TA1iCaEcV5Y(b + ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q);
			double num5 = h3jiCKZe8l7(0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d);
			double num6 = h3jiCKZe8l7(0.0);
			scene.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_net manh",
				Fill = "HATCH_CONCRETE",
				pFcsmSeRDuS = "LEAN_CONC",
				gl8sm2foyLO = new List<Point>
				{
					new Point(num3, num5),
					new Point(num4, num5),
					new Point(num4, num6),
					new Point(num3, num6)
				}
			});
		}
		List<Point> list = new List<Point>
		{
			new Point(TA1iCaEcV5Y(num2), h3jiCKZe8l7(0.0)),
			new Point(TA1iCaEcV5Y(b), h3jiCKZe8l7(0.0)),
			new Point(TA1iCaEcV5Y(b), h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).H1)),
			new Point(TA1iCaEcV5Y(double_7), h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).H1 + ((hrfXgmRZ9whhKr94mua7)object_1).H2)),
			new Point(TA1iCaEcV5Y(double_7), h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG)),
			new Point(TA1iCaEcV5Y(double_6), h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG)),
			new Point(TA1iCaEcV5Y(double_6), h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).H1 + ((hrfXgmRZ9whhKr94mua7)object_1).H2)),
			new Point(TA1iCaEcV5Y(num2), h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).H1))
		};
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_net thay",
			Fill = "#242A30"
		};
		foreach (Point item3 in list)
		{
			if (scenePolyline.gl8sm2foyLO.Count == 0 || IwPiC7eRj8i(scenePolyline.gl8sm2foyLO[scenePolyline.gl8sm2foyLO.Count - 1], item3) > 0.01)
			{
				scenePolyline.gl8sm2foyLO.Add(item3);
			}
		}
		if (scenePolyline.gl8sm2foyLO.Count >= 3)
		{
			scene.Polys.Add(scenePolyline);
		}
		double num7 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SpreadingLow?.Diameter, 12.0);
		double num8 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SpreadingHigh?.Diameter, 12.0);
		if (akwrFHC4PUYRcdoe76H6_0.SpreadingLow != null && akwrFHC4PUYRcdoe76H6_0.SpreadingLow.IsEnabled)
		{
			double num9 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + 0.5 * num7;
			double double_8 = num2 + ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
			double double_9 = b - ((hrfXgmRZ9whhKr94mua7)object_1).Cover;
			double val = Math.Max(40.0, ((hrfXgmRZ9whhKr94mua7)object_1).H1 - ((hrfXgmRZ9whhKr94mua7)object_1).Cover);
			double num10 = Math.Min(Math.Max(0.0, akwrFHC4PUYRcdoe76H6_0.SpreadingLowHookLength), val);
			List<Point> list2 = new List<Point>();
			if (akwrFHC4PUYRcdoe76H6_0.SpreadingLowHasLeftHook && !(num10 <= 5.0))
			{
				list2.Add(new Point(TA1iCaEcV5Y(double_8), h3jiCKZe8l7(num9 + num10)));
			}
			list2.Add(new Point(TA1iCaEcV5Y(double_8), h3jiCKZe8l7(num9)));
			list2.Add(new Point(TA1iCaEcV5Y(double_9), h3jiCKZe8l7(num9)));
			if (akwrFHC4PUYRcdoe76H6_0.SpreadingLowHasRightHook && num10 > 5.0)
			{
				list2.Add(new Point(TA1iCaEcV5Y(double_9), h3jiCKZe8l7(num9 + num10)));
			}
			List<Point> list_1;
			List<KeyValuePair<int, double>> list_2;
			if (list2.Count < 3)
			{
				list_1 = list2;
				list_2 = new List<KeyValuePair<int, double>>();
			}
			else
			{
				double double_10 = Math.Max(0.7 * double_0, 2.5 * num7 * double_1);
				G0miCPSpQme(list2, double_10, out list_1, out list_2);
			}
			ScenePolyline item = new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = "HT_thep chu",
				gl8sm2foyLO = list_1,
				PeIsmy7IOYS = list_2
			};
			scene.Polys.Add(item);
			if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).ofyRZKGYS0c > 0)
			{
				string string_ = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).ofyRZKGYS0c);
				for (int i = 0; i + 1 < list2.Count; i++)
				{
					MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).ofyRZKGYS0c, "MCN", cut.CutIndex, -1, list2[i], list2[i + 1], 1.2 * double_0, string_);
				}
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.SpreadingHigh != null && akwrFHC4PUYRcdoe76H6_0.SpreadingHigh.IsEnabled)
		{
			double double_11 = ((hrfXgmRZ9whhKr94mua7)object_1).Cover + num7 + 0.5 * num8;
			double num11 = k5iiC3Z0II3(num8, double_1, double_0);
			double num12 = h3jiCKZe8l7(double_11);
			string string_2 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).Si2RZEdQ2AM);
			foreach (double item4 in ((Fr6LqBRPa6tVljW0fF85)object_2).M1TRRZYiSFw)
			{
				s8yiCB0iUcf(scene, item4, num12, num11);
				if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).Si2RZEdQ2AM > 0)
				{
					RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).Si2RZEdQ2AM, "MCN", cut.CutIndex, -1, new Point(item4, num12), num11, string_2);
				}
			}
			foreach (double item5 in ((Fr6LqBRPa6tVljW0fF85)object_2).HqcRRPToauK)
			{
				s8yiCB0iUcf(scene, item5, num12, num11);
				if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).Si2RZEdQ2AM > 0)
				{
					RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).Si2RZEdQ2AM, "MCN", cut.CutIndex, -1, new Point(item5, num12), num11, string_2);
				}
			}
		}
		double double_12 = Math.Max(6.0, ((Fr6LqBRPa6tVljW0fF85)object_2).Bi2RRloP66Y - ((Fr6LqBRPa6tVljW0fF85)object_2).bGDRReV3KXD);
		double num13 = Math.Max(8.0, ((Fr6LqBRPa6tVljW0fF85)object_2).pXsRR9fgf3D - ((Fr6LqBRPa6tVljW0fF85)object_2).YGnRRMb0PO7);
		if (akwrFHC4PUYRcdoe76H6_0.MainStirrup != null && akwrFHC4PUYRcdoe76H6_0.MainStirrup.IsEnabled)
		{
			ScenePolyline scenePolyline2 = m7riCTdHEoq(scene, ((Fr6LqBRPa6tVljW0fF85)object_2).bGDRReV3KXD, ((Fr6LqBRPa6tVljW0fF85)object_2).YGnRRMb0PO7, double_12, num13, ((Fr6LqBRPa6tVljW0fF85)object_2).Rb, double_0, "HT_thep dai");
			if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).febRZ1DCWh5 > 0 && scenePolyline2 != null)
			{
				string string_3 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).febRZ1DCWh5);
				for (int j = 0; j + 1 < scenePolyline2.gl8sm2foyLO.Count; j++)
				{
					MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).febRZ1DCWh5, "MCN", cut.CutIndex, -1, scenePolyline2.gl8sm2foyLO[j], scenePolyline2.gl8sm2foyLO[j + 1], 1.1 * double_0, string_3);
				}
			}
		}
		double num14 = k5iiC3Z0II3(((Fr6LqBRPa6tVljW0fF85)object_2).A8NRRxUF51S, double_1, double_0);
		double num15 = k5iiC3Z0II3(((Fr6LqBRPa6tVljW0fF85)object_2).Ql3RRmtEvHd, double_1, double_0);
		double double_13 = Math.Max(num14, num15);
		double num16 = Math.Max(0.32 * double_0, 0.8 * ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).e98RZOIhthp * double_1);
		string string_4 = ((((Fr6LqBRPa6tVljW0fF85)object_2).oNnRPFglMkF != null) ? s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).oNnRPFglMkF).BarMark) : "Thép chủ trên L1");
		string string_5 = ((((Fr6LqBRPa6tVljW0fF85)object_2).h5dRPpMooHZ == null) ? "Thép chủ dưới L1" : s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).h5dRPpMooHZ).BarMark));
		for (int k = 0; k < ((Fr6LqBRPa6tVljW0fF85)object_2).QjERPKAJI8A.Count; k++)
		{
			double num17 = ((Fr6LqBRPa6tVljW0fF85)object_2).QjERPKAJI8A[k];
			s8yiCB0iUcf(scene, num17, ((Fr6LqBRPa6tVljW0fF85)object_2).GhhRRVeFIIo, num14);
			double num18 = Math.Max(num14 * 2.2, 1.7 * double_0);
			bL5K7VRPMCCiqcolXd.Gc5RPjZ9toY.Add(new SectionBarDotHitTarget
			{
				CutIndex = cut.CutIndex,
				ColumnIndex = k,
				IsTopRow = true,
				CenterScene = new Point(num17, ((Fr6LqBRPa6tVljW0fF85)object_2).GhhRRVeFIIo),
				RadiusScene = num14,
				HitBoundsScene = new Rect(num17 - num18, ((Fr6LqBRPa6tVljW0fF85)object_2).GhhRRVeFIIo - num18, 2.0 * num18, 2.0 * num18)
			});
			if (((Fr6LqBRPa6tVljW0fF85)object_2).oNnRPFglMkF != null)
			{
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).oNnRPFglMkF).BarMark, "MCN", cut.CutIndex, -1, new Point(num17, ((Fr6LqBRPa6tVljW0fF85)object_2).GhhRRVeFIIo), num14, string_4);
			}
		}
		for (int l = 0; l < ((Fr6LqBRPa6tVljW0fF85)object_2).mgSRPEMHswE.Count; l++)
		{
			double num19 = ((Fr6LqBRPa6tVljW0fF85)object_2).mgSRPEMHswE[l];
			s8yiCB0iUcf(scene, num19, ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg, num15);
			double num20 = Math.Max(num15 * 2.2, 1.7 * double_0);
			bL5K7VRPMCCiqcolXd.Gc5RPjZ9toY.Add(new SectionBarDotHitTarget
			{
				CutIndex = cut.CutIndex,
				ColumnIndex = 1000 + l,
				IsTopRow = false,
				CenterScene = new Point(num19, ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg),
				RadiusScene = num15,
				HitBoundsScene = new Rect(num19 - num20, ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg - num20, 2.0 * num20, 2.0 * num20)
			});
			if (((Fr6LqBRPa6tVljW0fF85)object_2).h5dRPpMooHZ != null)
			{
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).h5dRPpMooHZ).BarMark, "MCN", cut.CutIndex, -1, new Point(num19, ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg), num15, string_5);
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.HasSingleLegStirrup && ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).QvMRZqilGcM.Count > 0)
		{
			foreach (meYq2ARZIIdBI4qRGXZo item6 in ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).QvMRZqilGcM)
			{
				if (item6.dY4RZyQaC21 >= ((Fr6LqBRPa6tVljW0fF85)object_2).QjERPKAJI8A.Count || item6.jJpRZS1GU7g >= ((Fr6LqBRPa6tVljW0fF85)object_2).QjERPKAJI8A.Count)
				{
					continue;
				}
				string string_6 = s3oiLSPelxO(list_0, item6.BarMark);
				if (!item6.jAdRZW8uF3a)
				{
					double double_14 = ((Fr6LqBRPa6tVljW0fF85)object_2).QjERPKAJI8A[item6.dY4RZyQaC21];
					double double_15 = Math.Max(0.32 * double_0, 0.8 * item6.DiaMm * double_1);
					ScenePolyline scenePolyline3 = vbriCRfyt3i(scene, double_14, ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg, ((Fr6LqBRPa6tVljW0fF85)object_2).GhhRRVeFIIo, double_13, double_15, double_0, "HT_Link", out var _);
					if (scenePolyline3 != null)
					{
						for (int m = 0; m + 1 < scenePolyline3.gl8sm2foyLO.Count; m++)
						{
							MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, item6.BarMark, "MCN", cut.CutIndex, -1, scenePolyline3.gl8sm2foyLO[m], scenePolyline3.gl8sm2foyLO[m + 1], 1.1 * double_0, string_6);
						}
					}
					continue;
				}
				RqoiCZiLwBQ(object_2, item6, num16, out var double_17, out var double_18);
				double num21 = Math.Max(3.0 * double_0, double_18 - double_17);
				double double_19 = Math.Min(((Fr6LqBRPa6tVljW0fF85)object_2).Rb, 0.25 * Math.Min(num21, num13));
				ScenePolyline scenePolyline4 = m7riCTdHEoq(scene, double_17, ((Fr6LqBRPa6tVljW0fF85)object_2).YGnRRMb0PO7, num21, num13, double_19, double_0 * 0.85, "HT_Link");
				if (scenePolyline4 != null)
				{
					for (int n = 0; n + 1 < scenePolyline4.gl8sm2foyLO.Count; n++)
					{
						MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, item6.BarMark, "MCN", cut.CutIndex, -1, scenePolyline4.gl8sm2foyLO[n], scenePolyline4.gl8sm2foyLO[n + 1], 1.1 * double_0, string_6);
					}
				}
			}
		}
		double num22 = vvPiCfut2Q9(akwrFHC4PUYRcdoe76H6_0.SideTie?.Diameter, 8.0);
		double double_20 = Math.Max(0.32 * double_0, 0.8 * num22 * double_1);
		double num23 = ((Fr6LqBRPa6tVljW0fF85)object_2).bGDRReV3KXD + ((Fr6LqBRPa6tVljW0fF85)object_2).Rb;
		double num24 = ((Fr6LqBRPa6tVljW0fF85)object_2).Bi2RRloP66Y - ((Fr6LqBRPa6tVljW0fF85)object_2).Rb;
		if (((Fr6LqBRPa6tVljW0fF85)object_2).FlnRPYqwXCu != null && ((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m != null)
		{
			double num25 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).FlnRPYqwXCu).DiaMm, double_1, double_0);
			string string_7 = s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).FlnRPYqwXCu).BarMark);
			foreach (double item7 in ((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m)
			{
				s8yiCB0iUcf(scene, item7, ((Fr6LqBRPa6tVljW0fF85)object_2).b4IRRsWPwYt, num25);
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).FlnRPYqwXCu).BarMark, "MCN", cut.CutIndex, -1, new Point(item7, ((Fr6LqBRPa6tVljW0fF85)object_2).b4IRRsWPwYt), num25, string_7);
			}
			double double_21 = ((((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m.Count <= 0) ? num23 : ((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m[0]);
			double double_22 = ((((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m.Count > 0) ? ((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m[((Fr6LqBRPa6tVljW0fF85)object_2).M2vRP4BcL2m.Count - 1] : num24);
			ScenePolyline scenePolyline5 = T1PiCJWyWxh(scene, double_21, double_22, ((Fr6LqBRPa6tVljW0fF85)object_2).b4IRRsWPwYt, num25, bool_0: true, double_20, double_0, "HT_Link");
			if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV > 0 && scenePolyline5 != null)
			{
				string string_8 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV);
				for (int num26 = 0; num26 + 1 < scenePolyline5.gl8sm2foyLO.Count; num26++)
				{
					MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV, "MCN", cut.CutIndex, -1, scenePolyline5.gl8sm2foyLO[num26], scenePolyline5.gl8sm2foyLO[num26 + 1], 1.0 * double_0, string_8);
				}
			}
		}
		if (((Fr6LqBRPa6tVljW0fF85)object_2).LpeRPdlWoe2 != null && ((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n != null)
		{
			double num27 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).LpeRPdlWoe2).DiaMm, double_1, double_0);
			string string_9 = s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).LpeRPdlWoe2).BarMark);
			foreach (double item8 in ((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n)
			{
				s8yiCB0iUcf(scene, item8, ((Fr6LqBRPa6tVljW0fF85)object_2).gPWRRHih9um, num27);
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).LpeRPdlWoe2).BarMark, "MCN", cut.CutIndex, -1, new Point(item8, ((Fr6LqBRPa6tVljW0fF85)object_2).gPWRRHih9um), num27, string_9);
			}
			if (((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).LpeRPdlWoe2).Quantity > 2)
			{
				double double_23 = ((((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n.Count <= 0) ? num23 : ((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n[0]);
				double double_24 = ((((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n.Count <= 0) ? num24 : ((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n[((Fr6LqBRPa6tVljW0fF85)object_2).lg5RPo9L67n.Count - 1]);
				ScenePolyline scenePolyline6 = T1PiCJWyWxh(scene, double_23, double_24, ((Fr6LqBRPa6tVljW0fF85)object_2).gPWRRHih9um, num27, bool_0: true, double_20, double_0, "HT_Link");
				if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV > 0 && scenePolyline6 != null)
				{
					string string_10 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV);
					for (int num28 = 0; num28 + 1 < scenePolyline6.gl8sm2foyLO.Count; num28++)
					{
						MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV, "MCN", cut.CutIndex, -1, scenePolyline6.gl8sm2foyLO[num28], scenePolyline6.gl8sm2foyLO[num28 + 1], 1.0 * double_0, string_10);
					}
				}
			}
		}
		if (((Fr6LqBRPa6tVljW0fF85)object_2).SideBar != null && akwrFHC4PUYRcdoe76H6_0.HasSideConstruction && akwrFHC4PUYRcdoe76H6_0.SideBar != null && akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity > 0)
		{
			double num29 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).SideBar).DiaMm, double_1, double_0);
			int quantity = akwrFHC4PUYRcdoe76H6_0.SideBar.Quantity;
			double num30 = ((Fr6LqBRPa6tVljW0fF85)object_2).bGDRReV3KXD + num29 + 0.45 * num16;
			double num31 = ((Fr6LqBRPa6tVljW0fF85)object_2).Bi2RRloP66Y - num29 - 0.45 * num16;
			string string_11 = s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).SideBar).BarMark);
			for (int num32 = 1; num32 <= quantity; num32++)
			{
				double num33 = ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg + (((Fr6LqBRPa6tVljW0fF85)object_2).GhhRRVeFIIo - ((Fr6LqBRPa6tVljW0fF85)object_2).SGhRRnAZ1Yg) * (double)num32 / ((double)quantity + 1.0);
				s8yiCB0iUcf(scene, num30, num33, num29);
				s8yiCB0iUcf(scene, num31, num33, num29);
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).SideBar).BarMark, "MCN", cut.CutIndex, -1, new Point(num30, num33), num29, string_11);
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).SideBar).BarMark, "MCN", cut.CutIndex, -1, new Point(num31, num33), num29, string_11);
				ScenePolyline scenePolyline7 = T1PiCJWyWxh(scene, num30, num31, num33, num29, bool_0: true, double_20, double_0, "HT_Link");
				if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).sCORZggeNrV > 0 && scenePolyline7 != null)
				{
					string string_12 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).sCORZggeNrV);
					for (int num34 = 0; num34 + 1 < scenePolyline7.gl8sm2foyLO.Count; num34++)
					{
						MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).sCORZggeNrV, "MCN", cut.CutIndex, -1, scenePolyline7.gl8sm2foyLO[num34], scenePolyline7.gl8sm2foyLO[num34 + 1], 1.0 * double_0, string_12);
					}
				}
			}
		}
		if (((Fr6LqBRPa6tVljW0fF85)object_2).xDMRPteR7Dr != null && ((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P != null)
		{
			double num35 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).xDMRPteR7Dr).DiaMm, double_1, double_0);
			string string_13 = s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).xDMRPteR7Dr).BarMark);
			foreach (double item9 in ((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P)
			{
				s8yiCB0iUcf(scene, item9, ((Fr6LqBRPa6tVljW0fF85)object_2).gvlRRUEhvtK, num35);
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).xDMRPteR7Dr).BarMark, "MCN", cut.CutIndex, -1, new Point(item9, ((Fr6LqBRPa6tVljW0fF85)object_2).gvlRRUEhvtK), num35, string_13);
			}
			double double_25 = ((((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P.Count <= 0) ? num23 : ((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P[0]);
			double double_26 = ((((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P.Count <= 0) ? num24 : ((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P[((Fr6LqBRPa6tVljW0fF85)object_2).cIyRPkQSN5P.Count - 1]);
			ScenePolyline scenePolyline8 = T1PiCJWyWxh(scene, double_25, double_26, ((Fr6LqBRPa6tVljW0fF85)object_2).gvlRRUEhvtK, num35, bool_0: false, double_20, double_0, "HT_Link");
			if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV > 0 && scenePolyline8 != null)
			{
				string string_14 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV);
				for (int num36 = 0; num36 + 1 < scenePolyline8.gl8sm2foyLO.Count; num36++)
				{
					MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV, "MCN", cut.CutIndex, -1, scenePolyline8.gl8sm2foyLO[num36], scenePolyline8.gl8sm2foyLO[num36 + 1], 1.0 * double_0, string_14);
				}
			}
		}
		if (((Fr6LqBRPa6tVljW0fF85)object_2).dy2RPzXL2jH != null && ((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP != null)
		{
			double num37 = k5iiC3Z0II3(((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).dy2RPzXL2jH).DiaMm, double_1, double_0);
			string string_15 = s3oiLSPelxO(list_0, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).dy2RPzXL2jH).BarMark);
			foreach (double item10 in ((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP)
			{
				s8yiCB0iUcf(scene, item10, ((Fr6LqBRPa6tVljW0fF85)object_2).RFSRRLD2pVv, num37);
				RSYiCMs30HC((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).dy2RPzXL2jH).BarMark, "MCN", cut.CutIndex, -1, new Point(item10, ((Fr6LqBRPa6tVljW0fF85)object_2).RFSRRLD2pVv), num37, string_15);
			}
			if (((ow66L2RZPou06s2hUWo9)((Fr6LqBRPa6tVljW0fF85)object_2).dy2RPzXL2jH).Quantity > 2)
			{
				double double_27 = ((((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP.Count <= 0) ? num23 : ((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP[0]);
				double double_28 = ((((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP.Count <= 0) ? num24 : ((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP[((Fr6LqBRPa6tVljW0fF85)object_2).GxnRPAEQaWP.Count - 1]);
				ScenePolyline scenePolyline9 = T1PiCJWyWxh(scene, double_27, double_28, ((Fr6LqBRPa6tVljW0fF85)object_2).RFSRRLD2pVv, num37, bool_0: false, double_20, double_0, "HT_Link");
				if (((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV > 0 && scenePolyline9 != null)
				{
					string string_16 = s3oiLSPelxO(list_0, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV);
					for (int num38 = 0; num38 + 1 < scenePolyline9.gl8sm2foyLO.Count; num38++)
					{
						MjRiCla2Lw1((List<DetailRebarHitTarget>)(object)bL5K7VRPMCCiqcolXd, ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).X8nRZaMiBPV, "MCN", cut.CutIndex, -1, scenePolyline9.gl8sm2foyLO[num38], scenePolyline9.gl8sm2foyLO[num38 + 1], 1.0 * double_0, string_16);
					}
				}
			}
		}
		if (akwrFHC4PUYRcdoe76H6_0.ShowAnnotations)
		{
			double yKcRRbbcKOw = ((Fr6LqBRPa6tVljW0fF85)object_2).yKcRRbbcKOw;
			double num39 = 1.75 * double_0;
			foreach (vDkVAuRPr4nKR13C1mYw item11 in ((Fr6LqBRPa6tVljW0fF85)object_2).fdBRRjjj1dx)
			{
				Jg9iCUFKqMo((DrawingScene)(object)bL5K7VRPMCCiqcolXd, list_0, cut.CutIndex, (string)(object)item11, yKcRRbbcKOw, num39, double_0, num);
			}
			if (((Fr6LqBRPa6tVljW0fF85)object_2).YiSRRcfvr3r != null)
			{
				Jg9iCUFKqMo((DrawingScene)(object)bL5K7VRPMCCiqcolXd, list_0, cut.CutIndex, (string)(object)((Fr6LqBRPa6tVljW0fF85)object_2).YiSRRcfvr3r, yKcRRbbcKOw, num39, double_0, num);
			}
			foreach (vDkVAuRPr4nKR13C1mYw item12 in ((Fr6LqBRPa6tVljW0fF85)object_2).ouiRRNeZ8hq)
			{
				Jg9iCUFKqMo((DrawingScene)(object)bL5K7VRPMCCiqcolXd, list_0, cut.CutIndex, (string)(object)item12, yKcRRbbcKOw, num39, double_0, num);
			}
			foreach (NcQOsiRPRJSbSCAcZ1AY item13 in ((Fr6LqBRPa6tVljW0fF85)object_2).k4lRRTVLxVb)
			{
				zUAiCLbNoqP((DrawingScene)(object)bL5K7VRPMCCiqcolXd, list_0, cut.CutIndex, (string)(object)item13, ((Fr6LqBRPa6tVljW0fF85)object_2).jQ8RRv9GEcc, num39, double_0, num);
			}
			foreach (Vmr6Y9RPWjCntyjHKhHD item14 in ((Fr6LqBRPa6tVljW0fF85)object_2).KgiRR3ZAMhe)
			{
				JpoiCC46WFA((DrawingScene)(object)bL5K7VRPMCCiqcolXd, list_0, cut.CutIndex, (string)(object)item14, num39, double_0, num);
			}
		}
		double num40 = TA1iCaEcV5Y(num2);
		double num41 = TA1iCaEcV5Y(b);
		double item2 = TA1iCaEcV5Y(double_6);
		double num42 = TA1iCaEcV5Y(double_7);
		double num43 = ((hrfXgmRZ9whhKr94mua7)object_1).B1 - 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
		double num44 = ((hrfXgmRZ9whhKr94mua7)object_1).B2 - 0.5 * ((hrfXgmRZ9whhKr94mua7)object_1).BeamWidth;
		List<double> list3 = new List<double>();
		if (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw && ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q > 5.0)
		{
			list3.Add(TA1iCaEcV5Y(num2 - ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q));
		}
		list3.Add(num40);
		if (!(num43 <= 5.0))
		{
			list3.Add(item2);
		}
		if (!(num44 <= 5.0))
		{
			list3.Add(num42);
		}
		list3.Add(num41);
		if (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw && !(((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q <= 5.0))
		{
			list3.Add(TA1iCaEcV5Y(b + ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q));
		}
		oLRiCcDvFfp(double_3: h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw ? (0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d) : 0.0), drawingScene_0: scene, list_0: list3, double_0: double_3, double_1: 1.0 / double_1, double_2: double_0, icollection_0: list3);
		if (!(num43 <= 5.0) || num44 > 5.0 || (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw && ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q > 5.0))
		{
			scene.Dims.Add(new SceneDimension
			{
				X1 = num40,
				Y1 = h3jiCKZe8l7(0.0),
				X2 = num41,
				Y2 = h3jiCKZe8l7(0.0),
				N0AsmoeEyRh = double_4,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / double_1,
				Text = $"{((hrfXgmRZ9whhKr94mua7)object_1).Width:0}"
			});
		}
		double num45 = Math.Max(TA1iCaEcV5Y(b + ((!((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw) ? 0.0 : ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q)), ((Fr6LqBRPa6tVljW0fF85)object_2).rY3RRBIiHKs) + 4.5 * double_0;
		double num46 = num45 + 4.8 * double_0;
		List<double> list4 = new List<double>();
		if (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw)
		{
			list4.Add(0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d);
		}
		list4.Add(0.0);
		if (!(((hrfXgmRZ9whhKr94mua7)object_1).H1 <= 1.0))
		{
			list4.Add(((hrfXgmRZ9whhKr94mua7)object_1).H1);
		}
		if (!(((hrfXgmRZ9whhKr94mua7)object_1).H2 <= 1.0))
		{
			list4.Add(((hrfXgmRZ9whhKr94mua7)object_1).H1 + ((hrfXgmRZ9whhKr94mua7)object_1).H2);
		}
		if (!(((hrfXgmRZ9whhKr94mua7)object_1).H3 <= 1.0) || list4[list4.Count - 1] < ((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - 1.0)
		{
			list4.Add(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG);
		}
		for (int num47 = 0; num47 + 1 < list4.Count; num47++)
		{
			double num48 = list4[num47];
			double num49 = list4[num47 + 1];
			if (num49 - num48 >= 5.0)
			{
				double num50;
				if (num49 > 1.0)
				{
					num50 = ((!(num49 <= ((hrfXgmRZ9whhKr94mua7)object_1).H1 + 1.0)) ? num42 : num41);
				}
				else
				{
					num50 = TA1iCaEcV5Y(b + (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw ? ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q : 0.0));
				}
				scene.Dims.Add(new SceneDimension
				{
					X1 = num50,
					Y1 = h3jiCKZe8l7(num48),
					X2 = num50,
					Y2 = h3jiCKZe8l7(num49),
					N0AsmoeEyRh = num45,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / double_1,
					Text = $"{Math.Round(num49 - num48):0}"
				});
			}
		}
		double num51 = (((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw ? (0.0 - ((hrfXgmRZ9whhKr94mua7)object_1).xi8RZjmSd4d) : 0.0);
		double x = ((!((hrfXgmRZ9whhKr94mua7)object_1).gdFRZcusJqw) ? num41 : TA1iCaEcV5Y(b + ((hrfXgmRZ9whhKr94mua7)object_1).eEcRZNAbO6q));
		scene.Dims.Add(new SceneDimension
		{
			X1 = x,
			Y1 = h3jiCKZe8l7(num51),
			X2 = num42,
			Y2 = h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG),
			N0AsmoeEyRh = num46,
			Orientation = "V",
			Layer = "HT_dim",
			XYSsmklBOOc = 1.0 / double_1,
			Text = $"{Math.Round(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG - num51):0}"
		});
		double double_29 = num46 + 3.0 * double_0;
		AKqiCvHxZF8(scene, num42, double_29, h3jiCKZe8l7(((hrfXgmRZ9whhKr94mua7)object_1).iK8RZxVjQrG), nBMiC1hOMME(((hrfXgmRZ9whhKr94mua7)object_1).tsfRZ3Bx34X), double_0, bool_0: true);
		double x2 = 0.5 * (num40 + num41);
		scene.Texts.Add(new SceneText
		{
			X = x2,
			Y = double_5,
			Text = "MC: " + cut.Label,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		scene.Texts.Add(new SceneText
		{
			X = x2,
			Y = double_5 - 3.3 * double_0,
			Text = $"TL 1 : {double_2:0}",
			Height = num,
			Layer = "HT_text",
			Align = "CENTER"
		});
		iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd, double_0);
		bL5K7VRPMCCiqcolXd.apvRPmtbGTQ.Add(new ViewBlockHitTarget
		{
			Kind = "MCN",
			CutIndex = cut.CutIndex,
			BoundsScene = new Rect(new Point(bL5K7VRPMCCiqcolXd.QJaRPTV3Hav, bL5K7VRPMCCiqcolXd.YO5RP3E4NEp), new Point(bL5K7VRPMCCiqcolXd.qVQRPZifgwF, bL5K7VRPMCCiqcolXd.Cx6RPPNV1jN))
		});
		return bL5K7VRPMCCiqcolXd;
		double TA1iCaEcV5Y(double num52)
		{
			return num52 * double_1;
		}
		double h3jiCKZe8l7(double num52)
		{
			return num52 * double_1;
		}
	}

	private static void Jg9iCUFKqMo(DrawingScene drawingScene_0, object object_1, int int_0, string string_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		if (((vDkVAuRPr4nKR13C1mYw)(object)string_0).WZZRPX0e44s == null || ((vDkVAuRPr4nKR13C1mYw)(object)string_0).WZZRPX0e44s.Count == 0)
		{
			return;
		}
		DrawingScene scene = ((BL5K7VRPMCCiqcolXd78)(object)drawingScene_0).Scene;
		if (!((vDkVAuRPr4nKR13C1mYw)(object)string_0).UwxRPyP3dqC)
		{
			foreach (double wZZRPX0e in ((vDkVAuRPr4nKR13C1mYw)(object)string_0).WZZRPX0e44s)
			{
				if (!(Math.Abs(((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8 - ((vDkVAuRPr4nKR13C1mYw)(object)string_0).rokRP0ZNtBf) < 0.05 * double_2))
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = wZZRPX0e,
						Y1 = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).rokRP0ZNtBf,
						X2 = wZZRPX0e,
						Y2 = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8,
						Layer = "HT_net manh",
						Symbol = true
					});
				}
			}
		}
		double x = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).WZZRPX0e44s.Min();
		scene.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8,
			X2 = double_0,
			Y2 = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8,
			Layer = "HT_net manh",
			Symbol = true
		});
		scene.Texts.Add(new SceneText
		{
			X = double_0 - 0.65 * double_2,
			Y = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8 + 0.6 * double_2 + 0.5 * double_3,
			Text = ((vDkVAuRPr4nKR13C1mYw)(object)string_0).VPSRPf79tWq,
			Height = double_3,
			Layer = "HT_text",
			Align = "RIGHT"
		});
		if (((vDkVAuRPr4nKR13C1mYw)(object)string_0).BarMark > 0)
		{
			double num = double_0 + double_1;
			dnriCGBFj3M(scene, num, ((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8, ((vDkVAuRPr4nKR13C1mYw)(object)string_0).BarMark, double_2, double_1);
			DeXiC9gCoel((List<DetailRebarHitTarget>)(object)drawingScene_0, ((vDkVAuRPr4nKR13C1mYw)(object)string_0).BarMark, "MCN", int_0, -1, new Point(num, ((vDkVAuRPr4nKR13C1mYw)(object)string_0).CpbRP2nnbe8), double_1, s3oiLSPelxO(object_1, ((vDkVAuRPr4nKR13C1mYw)(object)string_0).BarMark, ((vDkVAuRPr4nKR13C1mYw)(object)string_0).VPSRPf79tWq));
		}
	}

	private static void zUAiCLbNoqP(DrawingScene drawingScene_0, object object_1, int int_0, string string_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = ((BL5K7VRPMCCiqcolXd78)(object)drawingScene_0).Scene;
		double num = (((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).v1IRPQVnmtx ? ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).EbyRP6QJr0S : double_0);
		if (!((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).a7jRPGAypyW)
		{
			scene.Lines.Add(new SceneLine
			{
				X1 = num,
				Y1 = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5,
				X2 = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).SNVRPBecqIT,
				Y2 = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5,
				Layer = "HT_net manh",
				Symbol = true
			});
			foreach (double item in ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).UjIRPvRluFr)
			{
				A8NiCbYYQba(scene, item, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5, 1.0, 0.0, 0.0, 1.0, double_2 * 0.72, "HT_net manh", "#93A1B2");
			}
		}
		else
		{
			List<Point> gY6smd5Z7uL = new List<Point>
			{
				new Point(((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).JJRRPhwxWZN, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).WDdRPwy1xU8),
				new Point(((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).JJRRPhwxWZN, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5),
				new Point(num, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5)
			};
			scene.Leaders.Add(new SceneLeader
			{
				Layer = "HT_net manh",
				zvmsmpKLeg6 = "_MT",
				gY6smd5Z7uL = gY6smd5Z7uL
			});
			double double_4 = ((((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).WDdRPwy1xU8 < ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5) ? (-1.0) : 1.0);
			A8NiCbYYQba(scene, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).JJRRPhwxWZN, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).WDdRPwy1xU8, 0.0, double_4, 1.0, 0.0, double_2 * 0.72, "HT_net manh", "#93A1B2", bool_0: true);
		}
		double x = num + 0.65 * double_2;
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5 + 0.6 * double_2 + 0.5 * double_3,
			Text = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).JatRPJ37jx9,
			Height = double_3,
			Layer = "HT_text",
			Align = "LEFT"
		});
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5 - 0.6 * double_2 - 0.5 * double_3,
			Text = ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).NYuRPDSJYbP,
			Height = double_3,
			Layer = "HT_text",
			Align = "LEFT"
		});
		if (((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).BarMark > 0)
		{
			double num2 = num - double_1;
			dnriCGBFj3M(scene, num2, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).BarMark, double_2, double_1);
			string object_2 = s3oiLSPelxO(object_1, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).BarMark, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).JatRPJ37jx9 + ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).NYuRPDSJYbP);
			DeXiC9gCoel((List<DetailRebarHitTarget>)(object)drawingScene_0, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).BarMark, "MCN", int_0, -1, new Point(num2, ((NcQOsiRPRJSbSCAcZ1AY)(object)string_0).p6PRPb2hPO5), double_1, object_2);
		}
	}

	private static void JpoiCC46WFA(DrawingScene drawingScene_0, object object_1, int int_0, string string_0, double double_0, double double_1, double double_2)
	{
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = ((BL5K7VRPMCCiqcolXd78)(object)drawingScene_0).Scene;
		if (!((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).gN0RPqJvuIm)
		{
			scene.Lines.Add(new SceneLine
			{
				X1 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).qZLRP8a5G8P,
				Y1 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).QGKRP5F21O4,
				X2 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).qZLRP8a5G8P,
				Y2 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD,
				Layer = "HT_net manh",
				Symbol = true
			});
			scene.Lines.Add(new SceneLine
			{
				X1 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).qZLRP8a5G8P,
				Y1 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD,
				X2 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).rNXRP1ui0Sg,
				Y2 = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD,
				Layer = "HT_net manh",
				Symbol = true
			});
		}
		else
		{
			scene.Leaders.Add(new SceneLeader
			{
				Layer = "HT_net manh",
				zvmsmpKLeg6 = "_MT",
				gY6smd5Z7uL = new List<Point>
				{
					new Point(((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).qZLRP8a5G8P, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).QGKRP5F21O4),
					new Point(((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).qZLRP8a5G8P, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD),
					new Point(((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).rNXRP1ui0Sg, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD)
				}
			});
			A8NiCbYYQba(scene, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).qZLRP8a5G8P, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).QGKRP5F21O4, 0.0, 1.0, 1.0, 0.0, double_1 * 0.72, "HT_net manh", "#93A1B2", bool_0: true);
		}
		bool flag;
		double x = ((!(flag = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).N6fRPgQr0R0 < 0.0)) ? (((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).rNXRP1ui0Sg - 0.65 * double_1) : (((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).rNXRP1ui0Sg + 0.65 * double_1));
		string align = ((!flag) ? "RIGHT" : "LEFT");
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD + 0.6 * double_1 + 0.5 * double_2,
			Text = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).GcGRP79ONtt,
			Height = double_2,
			Layer = "HT_text",
			Align = align
		});
		scene.Texts.Add(new SceneText
		{
			X = x,
			Y = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD - 0.6 * double_1 - 0.5 * double_2,
			Text = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).UkyRPOjOfi3,
			Height = double_2,
			Layer = "HT_text",
			Align = align
		});
		if (((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).BarMark > 0)
		{
			double num = ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).rNXRP1ui0Sg + ((!flag) ? double_0 : (0.0 - double_0));
			dnriCGBFj3M(scene, num, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).BarMark, double_1, double_0);
			string object_2 = s3oiLSPelxO(object_1, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).BarMark, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).GcGRP79ONtt + ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).UkyRPOjOfi3);
			DeXiC9gCoel((List<DetailRebarHitTarget>)(object)drawingScene_0, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).BarMark, "MCN", int_0, -1, new Point(num, ((Vmr6Y9RPWjCntyjHKhHD)(object)string_0).f93RPumpCiD), double_0, object_2);
		}
	}

	private static BL5K7VRPMCCiqcolXd78 cfKiCi1h5OO(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, List<MongBangBbsItem> list_0, double double_0, double double_1)
	{
		//IL_0dff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		BL5K7VRPMCCiqcolXd78 bL5K7VRPMCCiqcolXd = new BL5K7VRPMCCiqcolXd78();
		DrawingScene scene = bL5K7VRPMCCiqcolXd.Scene;
		List<MongBangBbsItem> n9tRZ4yrGYu = ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).N9tRZ4yrGYu;
		if (n9tRZ4yrGYu == null || n9tRZ4yrGYu.Count == 0)
		{
			return bL5K7VRPMCCiqcolXd;
		}
		double num = 2.0 * double_0;
		double height = 2.8 * double_0;
		double[] array = new double[9] { 0.065, 0.075, 0.295, 0.095, 0.085, 0.075, 0.085, 0.11, 0.115 };
		double[] array2 = new double[10] { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
		for (int i = 0; i < 9; i++)
		{
			array2[i + 1] = array2[i] + array[i] * double_1;
		}
		double num2 = 8.0 * double_0;
		double num3 = 9.5 * double_0;
		double num4 = 8.2 * double_0;
		double num5 = 0.0;
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * double_1,
			Y = num5 - 1.8 * double_0,
			Text = "BẢNG THỐNG KÊ CỐT THÉP",
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * double_1,
			Y = num5 - 5.2 * double_0,
			Text = $"{akwrFHC4PUYRcdoe76H6_0.StripMark} (SL: {((hrfXgmRZ9whhKr94mua7)object_1).StripCount} MB)  |  BT={((vIuBiuRZ5P57OAbRWl5r)(object)list_0).rYgRZk2clDI:0.00} m³  |  VK={((vIuBiuRZ5P57OAbRWl5r)(object)list_0).OVLRZAFDb9A:0.00} m²",
			Height = num * 0.9,
			Layer = "HT_text",
			Align = "CENTER"
		});
		double num6 = num5 - num2;
		double num7 = num6 - num3;
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[0],
			Y1 = num6,
			X2 = array2[9],
			Y2 = num6,
			Layer = "HT_net thay",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[0],
			Y1 = num7,
			X2 = array2[9],
			Y2 = num7,
			Layer = "HT_net thay",
			Symbol = true
		});
		for (int j = 0; j <= 9; j++)
		{
			string layer = ((j != 0 && j != 9) ? "HT_net manh" : "HT_net thay");
			scene.Lines.Add(new SceneLine
			{
				X1 = array2[j],
				Y1 = num6,
				X2 = array2[j],
				Y2 = num7,
				Layer = layer,
				Symbol = true
			});
		}
		string[] array3 = new string[9] { "SH", "ĐK", "HÌNH DẠNG", "DÀI", "SL/", "SL", "TỔNG", "TỔNG DÀI", "KL" };
		string[] array4 = new string[9] { "", "(mm)", "& KÍCH THƯỚC", "(mm)", "1 MB", "CK", "SL", "(m)", "(kg)" };
		double height2 = Math.Min(num * 0.88, double_1 * 0.0148);
		for (int k = 0; k < 9; k++)
		{
			double x = 0.5 * (array2[k] + array2[k + 1]);
			if (string.IsNullOrEmpty(array4[k]))
			{
				scene.Texts.Add(new SceneText
				{
					X = x,
					Y = 0.5 * (num6 + num7),
					Text = array3[k],
					Height = height2,
					Layer = "HT_text",
					Align = "CENTER"
				});
				continue;
			}
			scene.Texts.Add(new SceneText
			{
				X = x,
				Y = num7 + 0.66 * num3,
				Text = array3[k],
				Height = height2,
				Layer = "HT_text",
				Align = "CENTER"
			});
			scene.Texts.Add(new SceneText
			{
				X = x,
				Y = num7 + 0.3 * num3,
				Text = array4[k],
				Height = height2,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
		double num8 = num7;
		double num9 = Math.Min(num * 0.9, double_1 * 0.0148);
		for (int l = 0; l < n9tRZ4yrGYu.Count; l++)
		{
			MongBangBbsItem mongBangBbsItem2 = n9tRZ4yrGYu[l];
			double num10 = num8 - num4;
			double num11 = 0.5 * (num8 + num10);
			bool flag = l == n9tRZ4yrGYu.Count - 1;
			scene.Lines.Add(new SceneLine
			{
				X1 = array2[0],
				Y1 = num10,
				X2 = array2[9],
				Y2 = num10,
				Layer = ((!flag) ? "HT_net manh" : "HT_net thay"),
				Symbol = true
			});
			for (int m = 0; m <= 9; m++)
			{
				string layer2 = ((m != 0 && m != 9) ? "HT_net manh" : "HT_net thay");
				scene.Lines.Add(new SceneLine
				{
					X1 = array2[m],
					Y1 = num8,
					X2 = array2[m],
					Y2 = num10,
					Layer = layer2,
					Symbol = true
				});
			}
			double num12 = 0.5 * (array2[0] + array2[1]);
			dnriCGBFj3M(scene, num12, num11, mongBangBbsItem2.BarMark, double_0, 1.4 * double_0);
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[1] + array2[2]),
				Y = num11,
				Text = mongBangBbsItem2.Diameter,
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			A22iCeI2YsA(scene, mongBangBbsItem2, array2[2], array2[3], num10, num8, num9 * 0.86);
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[3] + array2[4]),
				Y = num11,
				Text = $"{mongBangBbsItem2.LengthMm:0}",
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[4] + array2[5]),
				Y = num11,
				Text = $"{mongBangBbsItem2.CountPerStrip}",
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[5] + array2[6]),
				Y = num11,
				Text = $"{Math.Max(1, mongBangBbsItem2.StripMultiplier)}",
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[6] + array2[7]),
				Y = num11,
				Text = $"{mongBangBbsItem2.TotalCount}",
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[7] + array2[8]),
				Y = num11,
				Text = mongBangBbsItem2.TotalLengthM.ToString("0.00", CultureInfo.InvariantCulture),
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (array2[8] + array2[9]),
				Y = num11,
				Text = mongBangBbsItem2.TotalWeightKg.ToString("0.00", CultureInfo.InvariantCulture),
				Height = num9,
				Layer = "HT_text",
				Align = "CENTER"
			});
			bL5K7VRPMCCiqcolXd.itfRPNjDtIp.Add(new DetailRebarHitTarget
			{
				BarMark = mongBangBbsItem2.BarMark,
				ViewKind = "BBS",
				CutIndex = -1,
				SpanIndex = -1,
				IsPointDot = false,
				P1Scene = new Point(num12, num11),
				P2Scene = new Point(array2[9], num11),
				RadiusScene = 1.5 * double_0,
				BoundsScene = new Rect(new Point(array2[0], num10), new Point(array2[9], num8)),
				TooltipText = s3oiLSPelxO(list_0, mongBangBbsItem2.BarMark, mongBangBbsItem2.Diameter, mongBangBbsItem2.RoleName)
			});
			num8 = num10;
		}
		double num13 = num8 - num4;
		double y = 0.5 * (num8 + num13);
		double num14 = n9tRZ4yrGYu.Sum((MongBangBbsItem mongBangBbsItem3) => mongBangBbsItem3.TotalLengthM);
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[0],
			Y1 = num13,
			X2 = array2[9],
			Y2 = num13,
			Layer = "HT_net thay",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[0],
			Y1 = num8,
			X2 = array2[0],
			Y2 = num13,
			Layer = "HT_net thay",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[7],
			Y1 = num8,
			X2 = array2[7],
			Y2 = num13,
			Layer = "HT_net manh",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[8],
			Y1 = num8,
			X2 = array2[8],
			Y2 = num13,
			Layer = "HT_net manh",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = array2[9],
			Y1 = num8,
			X2 = array2[9],
			Y2 = num13,
			Layer = "HT_net thay",
			Symbol = true
		});
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * (array2[0] + array2[7]),
			Y = y,
			Text = $"TỔNG CỘNG (Hàm lượng: {((vIuBiuRZ5P57OAbRWl5r)(object)list_0).SteelRatioKgM3:0.0} kg/m³)",
			Height = num9,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * (array2[7] + array2[8]),
			Y = y,
			Text = num14.ToString("0.00", CultureInfo.InvariantCulture),
			Height = num9,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * (array2[8] + array2[9]),
			Y = y,
			Text = ((vIuBiuRZ5P57OAbRWl5r)(object)list_0).SIcRZF5urVZ.ToString("0.00", CultureInfo.InvariantCulture),
			Height = num9,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		iCWiCxDy3Mk(bL5K7VRPMCCiqcolXd, double_0);
		bL5K7VRPMCCiqcolXd.apvRPmtbGTQ.Add(new ViewBlockHitTarget
		{
			Kind = "BOM",
			CutIndex = -1,
			BoundsScene = new Rect(new Point(array2[0], num13), new Point(array2[9], num5))
		});
		return bL5K7VRPMCCiqcolXd;
	}

	private static void A22iCeI2YsA(DrawingScene drawingScene_0, MongBangBbsItem mongBangBbsItem_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		double num = double_1 - double_0;
		double num2 = double_3 - double_2;
		double x = 0.5 * (double_0 + double_1);
		double num3 = 0.5 * (double_2 + double_3);
		if (!(mongBangBbsItem_0.ShapeCode == "HT_22"))
		{
			if (mongBangBbsItem_0.ShapeCode == "HT_16")
			{
				double num4 = double_0 + 0.18 * num;
				double num5 = double_1 - 0.18 * num;
				double num6 = num3 + 0.08 * num2;
				double num7 = 0.2 * num2;
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep dai",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(num4 + 0.08 * num, num6 - num7),
						new Point(num4, num6 - num7),
						new Point(num4, num6),
						new Point(num5, num6),
						new Point(num5, num6 - num7),
						new Point(num5 - 0.08 * num, num6 - num7)
					}
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = x,
					Y = num6 + 0.18 * num2,
					Text = $"{mongBangBbsItem_0.SegmentA:0}",
					Height = double_4,
					Layer = "HT_text",
					Align = "CENTER"
				});
			}
			else if (!(mongBangBbsItem_0.ShapeCode == "HT_04") && !(mongBangBbsItem_0.ShapeCode == "HT_04_DOWN"))
			{
				if (mongBangBbsItem_0.ShapeCode == "HT_02")
				{
					double num8 = double_0 + 0.16 * num;
					double num9 = double_1 - 0.16 * num;
					double num10 = double_2 + 0.28 * num2;
					double num11 = double_3 - 0.28 * num2;
					drawingScene_0.Polys.Add(new ScenePolyline
					{
						kjdsmf7ri0R = false,
						Layer = "HT_thep chu",
						Symbol = true,
						gl8sm2foyLO = new List<Point>
						{
							new Point(num8, num11),
							new Point(num8, num10),
							new Point(num9, num10)
						}
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = num8 - 0.08 * num,
						Y = num3,
						Text = $"{mongBangBbsItem_0.SegmentA:0}",
						Height = double_4 * 0.92,
						Layer = "HT_text",
						Align = "CENTER"
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = x,
						Y = num10 + 0.22 * num2,
						Text = $"{mongBangBbsItem_0.SegmentB:0}",
						Height = double_4,
						Layer = "HT_text",
						Align = "CENTER"
					});
				}
				else
				{
					double x2 = double_0 + 0.14 * num;
					double x3 = double_1 - 0.14 * num;
					double num12 = double_2 + 0.34 * num2;
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = x2,
						Y1 = num12,
						X2 = x3,
						Y2 = num12,
						Layer = "HT_thep chu",
						Symbol = true
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = x,
						Y = num12 + 0.26 * num2,
						Text = $"{mongBangBbsItem_0.LengthMm:0}",
						Height = double_4,
						Layer = "HT_text",
						Align = "CENTER"
					});
				}
			}
			else
			{
				bool flag = mongBangBbsItem_0.ShapeCode == "HT_04_DOWN";
				double num13 = double_0 + 0.16 * num;
				double num14 = double_1 - 0.16 * num;
				double num15 = (flag ? (double_3 - 0.3 * num2) : (double_2 + 0.28 * num2));
				double num16 = (flag ? (double_2 + 0.26 * num2) : (double_3 - 0.28 * num2));
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(num13, num16),
						new Point(num13, num15),
						new Point(num14, num15),
						new Point(num14, num16)
					}
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = num13 - 0.08 * num,
					Y = num3,
					Text = $"{mongBangBbsItem_0.SegmentA:0}",
					Height = double_4 * 0.92,
					Layer = "HT_text",
					Align = "CENTER"
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = x,
					Y = (flag ? (num15 - 0.2 * num2) : (num15 + 0.22 * num2)),
					Text = $"{mongBangBbsItem_0.SegmentB:0}",
					Height = double_4,
					Layer = "HT_text",
					Align = "CENTER"
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = num14 + 0.08 * num,
					Y = num3,
					Text = $"{mongBangBbsItem_0.SegmentC:0}",
					Height = double_4 * 0.92,
					Layer = "HT_text",
					Align = "CENTER"
				});
			}
		}
		else
		{
			double num17 = double_0 + 0.24 * num;
			double num18 = double_1 - 0.24 * num;
			double num19 = double_2 + 0.28 * num2;
			double num20 = double_3 - 0.28 * num2;
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_thep dai",
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(num17, num19),
					new Point(num18, num19),
					new Point(num18, num20),
					new Point(num17, num20)
				}
			});
			double num21 = Math.Min(0.14 * num, 0.2 * num2);
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = num18,
				Y1 = num20,
				X2 = num18 - num21,
				Y2 = num20 - num21,
				Layer = "HT_thep dai",
				Symbol = true
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = x,
				Y = num20 + 0.14 * num2,
				Text = $"{mongBangBbsItem_0.SegmentA:0}",
				Height = double_4,
				Layer = "HT_text",
				Align = "CENTER"
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = num18 + 0.12 * num,
				Y = num3,
				Text = $"{mongBangBbsItem_0.SegmentB:0}",
				Height = double_4,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
	}

	private static void MjRiCla2Lw1(List<DetailRebarHitTarget> list_0, int int_0, string string_0, int int_1, int int_2, Point point_0, Point point_1, double double_0, string string_1)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (int_0 > 0)
		{
			double num = Math.Min(point_0.X, point_1.X) - double_0;
			double num2 = Math.Min(point_0.Y, point_1.Y) - double_0;
			double num3 = Math.Max(point_0.X, point_1.X) + double_0;
			double num4 = Math.Max(point_0.Y, point_1.Y) + double_0;
			((BL5K7VRPMCCiqcolXd78)(object)list_0).itfRPNjDtIp.Add(new DetailRebarHitTarget
			{
				BarMark = int_0,
				ViewKind = string_0,
				CutIndex = int_1,
				SpanIndex = int_2,
				IsPointDot = false,
				P1Scene = point_0,
				P2Scene = point_1,
				RadiusScene = double_0,
				BoundsScene = new Rect(new Point(num, num2), new Point(num3, num4)),
				TooltipText = (string_1 ?? string.Empty)
			});
		}
	}

	private static void RSYiCMs30HC(List<DetailRebarHitTarget> list_0, int int_0, string string_0, int int_1, int int_2, Point point_0, double double_0, string string_1)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (int_0 > 0)
		{
			double num = Math.Max(0.5, double_0);
			((BL5K7VRPMCCiqcolXd78)(object)list_0).itfRPNjDtIp.Add(new DetailRebarHitTarget
			{
				BarMark = int_0,
				ViewKind = string_0,
				CutIndex = int_1,
				SpanIndex = int_2,
				IsPointDot = true,
				P1Scene = point_0,
				P2Scene = point_0,
				RadiusScene = num,
				BoundsScene = new Rect(point_0.X - num, point_0.Y - num, 2.0 * num, 2.0 * num),
				TooltipText = (string_1 ?? string.Empty)
			});
		}
	}

	private static void DeXiC9gCoel(List<DetailRebarHitTarget> list_0, int int_0, string string_0, int int_1, int int_2, Point point_0, double double_0, object object_1)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (int_0 > 0)
		{
			double radiusScene = Math.Max(0.5, double_0);
			((BL5K7VRPMCCiqcolXd78)(object)list_0).itfRPNjDtIp.Add(new DetailRebarHitTarget
			{
				BarMark = int_0,
				ViewKind = string_0,
				CutIndex = int_1,
				SpanIndex = int_2,
				IsPointDot = false,
				P1Scene = point_0,
				P2Scene = point_0,
				RadiusScene = radiusScene,
				BoundsScene = Rect.Empty,
				TooltipText = (string)(object_1 ?? string.Empty)
			});
		}
	}

	private static void iCWiCxDy3Mk(object object_1, double double_0)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		double dTKRJRxPulB = double.MaxValue;
		double zbdRJDPKciv = double.MaxValue;
		double pi4RJJbd5qC = double.MinValue;
		double nMRRJbdP7B7 = double.MinValue;
		DrawingScene scene = ((BL5K7VRPMCCiqcolXd78)object_1).Scene;
		foreach (SceneLine line in scene.Lines)
		{
			if (line != null)
			{
				lkfiCECChAZ(line.X1, line.Y1);
				lkfiCECChAZ(line.X2, line.Y2);
			}
		}
		foreach (ScenePolyline poly in scene.Polys)
		{
			if (poly?.gl8sm2foyLO == null)
			{
				continue;
			}
			foreach (Point item in poly.gl8sm2foyLO)
			{
				Point current3 = item;
				lkfiCECChAZ(current3.X, current3.Y);
			}
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			if (circle != null)
			{
				lkfiCECChAZ(circle.CX - circle.R, circle.CY - circle.R);
				lkfiCECChAZ(circle.CX + circle.R, circle.CY + circle.R);
			}
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			if (leader?.gY6smd5Z7uL == null)
			{
				continue;
			}
			foreach (Point item2 in leader.gY6smd5Z7uL)
			{
				Point current6 = item2;
				lkfiCECChAZ(current6.X, current6.Y);
			}
		}
		foreach (SceneDimension dim in scene.Dims)
		{
			if (dim != null)
			{
				if (string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase))
				{
					lkfiCECChAZ(dim.N0AsmoeEyRh - 2.6 * double_0, Math.Min(dim.Y1, dim.Y2));
					lkfiCECChAZ(dim.N0AsmoeEyRh + 1.5 * double_0, Math.Max(dim.Y1, dim.Y2));
				}
				else
				{
					lkfiCECChAZ(Math.Min(dim.X1, dim.X2), dim.N0AsmoeEyRh - 1.5 * double_0);
					lkfiCECChAZ(Math.Max(dim.X1, dim.X2), dim.N0AsmoeEyRh + 2.6 * double_0);
				}
			}
		}
		foreach (SceneText text in scene.Texts)
		{
			if (text != null && !string.IsNullOrEmpty(text.Text))
			{
				double num = (double)text.Text.Length * text.Height * 0.62;
				double num2 = text.Height * 1.1;
				if (!(Math.Abs(text.omusmaMeFcL) <= 45.0))
				{
					double num3 = num;
					num = num2;
					num2 = num3;
				}
				double num4;
				if (string.Equals(text.Align, "LEFT", StringComparison.OrdinalIgnoreCase))
				{
					num4 = text.X;
				}
				else
				{
					num4 = ((!string.Equals(text.Align, "RIGHT", StringComparison.OrdinalIgnoreCase)) ? (text.X - 0.5 * num) : (text.X - num));
				}
				lkfiCECChAZ(num4, text.Y - 0.5 * num2);
				lkfiCECChAZ(num4 + num, text.Y + 0.5 * num2);
			}
		}
		if (!(dTKRJRxPulB <= pi4RJJbd5qC) || !(zbdRJDPKciv <= nMRRJbdP7B7))
		{
			dTKRJRxPulB = 0.0;
			zbdRJDPKciv = 0.0;
			pi4RJJbd5qC = 100.0;
			nMRRJbdP7B7 = 100.0;
		}
		((BL5K7VRPMCCiqcolXd78)object_1).QJaRPTV3Hav = dTKRJRxPulB;
		((BL5K7VRPMCCiqcolXd78)object_1).YO5RP3E4NEp = zbdRJDPKciv;
		((BL5K7VRPMCCiqcolXd78)object_1).qVQRPZifgwF = pi4RJJbd5qC;
		((BL5K7VRPMCCiqcolXd78)object_1).Cx6RPPNV1jN = nMRRJbdP7B7;
		void lkfiCECChAZ(double num5, double num6)
		{
			if (!(num5 >= dTKRJRxPulB))
			{
				dTKRJRxPulB = num5;
			}
			if (!(num5 <= pi4RJJbd5qC))
			{
				pi4RJJbd5qC = num5;
			}
			if (!(num6 >= zbdRJDPKciv))
			{
				zbdRJDPKciv = num6;
			}
			if (num6 > nMRRJbdP7B7)
			{
				nMRRJbdP7B7 = num6;
			}
		}
	}

	private static Rect HIjiCm1Ptqe(Rect rect_0, double double_0, double double_1)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!rect_0.IsEmpty)
		{
			return new Rect(rect_0.X + double_0, rect_0.Y + double_1, rect_0.Width, rect_0.Height);
		}
		return rect_0;
	}

	private static void rSliCjpZYi4(object object_1, MongBangDetailSheet mongBangDetailSheet_0, double double_0, double double_1)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = mongBangDetailSheet_0.Scene;
		foreach (SceneLine line in ((BL5K7VRPMCCiqcolXd78)object_1).Scene.Lines)
		{
			if (line != null)
			{
				line.X1 += double_0;
				line.Y1 += double_1;
				line.X2 += double_0;
				line.Y2 += double_1;
				scene.Lines.Add(line);
			}
		}
		Point val;
		foreach (ScenePolyline poly in ((BL5K7VRPMCCiqcolXd78)object_1).Scene.Polys)
		{
			if (poly?.gl8sm2foyLO != null)
			{
				for (int i = 0; i < poly.gl8sm2foyLO.Count; i++)
				{
					List<Point> gl8sm2foyLO = poly.gl8sm2foyLO;
					int index = i;
					val = poly.gl8sm2foyLO[i];
					double num = val.X + double_0;
					val = poly.gl8sm2foyLO[i];
					gl8sm2foyLO[index] = new Point(num, val.Y + double_1);
				}
				scene.Polys.Add(poly);
			}
		}
		foreach (SceneCircle circle in ((BL5K7VRPMCCiqcolXd78)object_1).Scene.Circles)
		{
			if (circle != null)
			{
				circle.CX += double_0;
				circle.CY += double_1;
				scene.Circles.Add(circle);
			}
		}
		foreach (SceneText text in ((BL5K7VRPMCCiqcolXd78)object_1).Scene.Texts)
		{
			if (text != null)
			{
				text.X += double_0;
				text.Y += double_1;
				scene.Texts.Add(text);
			}
		}
		foreach (SceneDimension dim in ((BL5K7VRPMCCiqcolXd78)object_1).Scene.Dims)
		{
			if (dim != null)
			{
				dim.X1 += double_0;
				dim.Y1 += double_1;
				dim.X2 += double_0;
				dim.Y2 += double_1;
				if (!string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase))
				{
					dim.N0AsmoeEyRh += ((!string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase)) ? double_1 : double_0);
				}
				scene.Dims.Add(dim);
			}
		}
		foreach (SceneLeader leader in ((BL5K7VRPMCCiqcolXd78)object_1).Scene.Leaders)
		{
			if (leader?.gY6smd5Z7uL != null)
			{
				for (int j = 0; j < leader.gY6smd5Z7uL.Count; j++)
				{
					List<Point> gY6smd5Z7uL = leader.gY6smd5Z7uL;
					int index2 = j;
					val = leader.gY6smd5Z7uL[j];
					double num2 = val.X + double_0;
					val = leader.gY6smd5Z7uL[j];
					gY6smd5Z7uL[index2] = new Point(num2, val.Y + double_1);
				}
				scene.Leaders.Add(leader);
			}
		}
		foreach (SectionCutHitTarget item in ((BL5K7VRPMCCiqcolXd78)object_1).wqlRP9D7NJG)
		{
			item.HitBoundsScene = HIjiCm1Ptqe(item.HitBoundsScene, double_0, double_1);
			mongBangDetailSheet_0.CutHandles.Add(item);
		}
		foreach (RebarMarkHitTarget item2 in ((BL5K7VRPMCCiqcolXd78)object_1).P40RPxcCLOq)
		{
			val = item2.AnchorScene;
			double num3 = val.X + double_0;
			val = item2.AnchorScene;
			item2.AnchorScene = new Point(num3, val.Y + double_1);
			item2.HitBoundsScene = HIjiCm1Ptqe(item2.HitBoundsScene, double_0, double_1);
			mongBangDetailSheet_0.TagHandles.Add(item2);
		}
		foreach (ViewBlockHitTarget item3 in ((BL5K7VRPMCCiqcolXd78)object_1).apvRPmtbGTQ)
		{
			item3.BoundsScene = HIjiCm1Ptqe(item3.BoundsScene, double_0, double_1);
			mongBangDetailSheet_0.BlockHandles.Add(item3);
		}
		foreach (SectionBarDotHitTarget item4 in ((BL5K7VRPMCCiqcolXd78)object_1).Gc5RPjZ9toY)
		{
			val = item4.CenterScene;
			double num4 = val.X + double_0;
			val = item4.CenterScene;
			item4.CenterScene = new Point(num4, val.Y + double_1);
			item4.HitBoundsScene = HIjiCm1Ptqe(item4.HitBoundsScene, double_0, double_1);
			mongBangDetailSheet_0.BarDotHandles.Add(item4);
		}
		foreach (DetailRebarHitTarget item5 in ((BL5K7VRPMCCiqcolXd78)object_1).itfRPNjDtIp)
		{
			val = item5.P1Scene;
			double num5 = val.X + double_0;
			val = item5.P1Scene;
			item5.P1Scene = new Point(num5, val.Y + double_1);
			val = item5.P2Scene;
			double num6 = val.X + double_0;
			val = item5.P2Scene;
			item5.P2Scene = new Point(num6, val.Y + double_1);
			item5.BoundsScene = HIjiCm1Ptqe(item5.BoundsScene, double_0, double_1);
			mongBangDetailSheet_0.RebarHits.Add(item5);
		}
		foreach (SpanLabelHitTarget item6 in ((BL5K7VRPMCCiqcolXd78)object_1).OsgRPcRp0Xr)
		{
			item6.BoundsScene = HIjiCm1Ptqe(item6.BoundsScene, double_0, double_1);
			mongBangDetailSheet_0.SpanBoxes.Add(item6);
		}
	}

	private static void p2viCNfIfaL(MongBangDetailSheet mongBangDetailSheet_0, IList<Tuple<double, double, double, double>> ilist_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		if (ilist_0 == null || ilist_0.Count <= 0)
		{
			double num = double_0 * double_6;
			double num2 = double_1 * double_6;
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(0.0, 0.0, num, 0.0));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(num, 0.0, num, num2));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(num, num2, 0.0, num2));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(0.0, num2, 0.0, 0.0));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2, double_3, double_2 + double_4, double_3));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2 + double_4, double_3, double_2 + double_4, double_3 + double_5));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2 + double_4, double_3 + double_5, double_2, double_3 + double_5));
			mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2, double_3 + double_5, double_2, double_3));
			return;
		}
		foreach (Tuple<double, double, double, double> item in ilist_0)
		{
			if (item != null)
			{
				mongBangDetailSheet_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(item.Item1 * double_6, item.Item2 * double_6, item.Item3 * double_6, item.Item4 * double_6));
			}
		}
	}

	private static int oLRiCcDvFfp(DrawingScene drawingScene_0, List<double> list_0, double double_0, double double_1, double double_2, ICollection<double> icollection_0 = null, double double_3 = 0.0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return 0;
		}
		List<double> list = (from x in list_0.Select((double x) => Math.Round(x, 1)).Distinct()
			orderby x
			select x).ToList();
		double num = 2.5 * double_2;
		double num2 = 5.0 * double_2;
		List<double> list2 = new List<double>();
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (num3 == 0 || list[num3] - list2[list2.Count - 1] > 0.8)
			{
				list2.Add(list[num3]);
			}
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int num4 = 0; num4 + 1 < list2.Count; num4++)
			{
				if (!(list2[num4 + 1] - list2[num4] < num))
				{
					continue;
				}
				double num5 = ((num4 <= 0) ? double.MaxValue : (list2[num4] - list2[num4 - 1]));
				double num6 = ((num4 + 2 >= list2.Count) ? double.MaxValue : (list2[num4 + 2] - list2[num4 + 1]));
				if (num5 < num2 || !(num6 >= num2))
				{
					int num7;
					if (!abuiC4pYpu1(list2[num4 + 1]) && num4 + 1 < list2.Count - 1)
					{
						num7 = num4 + 1;
					}
					else
					{
						num7 = ((!abuiC4pYpu1(list2[num4]) && num4 > 0) ? num4 : (-1));
					}
					if (num7 >= 0)
					{
						list2.RemoveAt(num7);
						flag = true;
						break;
					}
				}
			}
		}
		int num8 = 0;
		for (int num9 = 0; num9 + 1 < list2.Count; num9++)
		{
			double num10 = list2[num9 + 1] - list2[num9];
			if (num10 >= 1.0)
			{
				drawingScene_0.Dims.Add(new SceneDimension
				{
					X1 = list2[num9],
					Y1 = double_3,
					X2 = list2[num9 + 1],
					Y2 = double_3,
					N0AsmoeEyRh = double_0,
					Orientation = "H",
					Layer = "HT_dim",
					XYSsmklBOOc = double_1,
					Text = $"{Math.Round(num10 * double_1):0}"
				});
				num8++;
			}
		}
		return num8;
		bool abuiC4pYpu1(double num11)
		{
			if (icollection_0 != null)
			{
				return icollection_0.Any((double k) => Math.Abs(k - num11) < 1.5);
			}
			return false;
		}
	}

	private static ScenePolyline m7riCTdHEoq(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 + double_2;
		double num2 = double_1 + double_3;
		double value = Math.Tan(Math.PI / 8.0);
		double value2 = Math.Tan(Math.PI * 3.0 / 16.0);
		double num3 = Math.Sqrt(0.5);
		double num4 = Math.Max(1.55 * double_5, Math.Min(double_2, double_3) * 0.22);
		double num5 = num - double_4;
		double num6 = num2 - double_4;
		Point item = new Point(num5 + double_4 * num3, num6 - double_4 * num3);
		Point item2 = new Point(item.X - num4 * num3, item.Y - num4 * num3);
		Point item3 = new Point(num5, num2);
		Point item4 = new Point(num, num6);
		Point item5 = new Point(num5 - double_4 * num3, num6 + double_4 * num3);
		Point item6 = new Point(item5.X - num4 * num3, item5.Y - num4 * num3);
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = string_0,
			gl8sm2foyLO = new List<Point>
			{
				item2,
				item,
				item3,
				new Point(double_0 + double_4, num2),
				new Point(double_0, num2 - double_4),
				new Point(double_0, double_1 + double_4),
				new Point(double_0 + double_4, double_1),
				new Point(num - double_4, double_1),
				new Point(num, double_1 + double_4),
				item4,
				item5,
				item6
			}
		};
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(1, value2));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(3, value));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(5, value));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(7, value));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(9, value2));
		drawingScene_0.Polys.Add(scenePolyline);
		return scenePolyline;
	}

	private static double k5iiC3Z0II3(double double_0, double double_1, double double_2)
	{
		return Math.Max(0.5 * double_0 * double_1, 0.34 * double_2);
	}

	private static void RqoiCZiLwBQ(object object_1, object object_2, double double_0, out double double_1, out double double_2)
	{
		double_1 = ((((meYq2ARZIIdBI4qRGXZo)object_2).dY4RZyQaC21 <= 0) ? Math.Max(((Fr6LqBRPa6tVljW0fF85)object_1).bGDRReV3KXD + double_0, ((Fr6LqBRPa6tVljW0fF85)object_1).QjERPKAJI8A[((meYq2ARZIIdBI4qRGXZo)object_2).dY4RZyQaC21] - ((Fr6LqBRPa6tVljW0fF85)object_1).Rb) : (((Fr6LqBRPa6tVljW0fF85)object_1).QjERPKAJI8A[((meYq2ARZIIdBI4qRGXZo)object_2).dY4RZyQaC21] - ((Fr6LqBRPa6tVljW0fF85)object_1).Rb));
		double_2 = ((((meYq2ARZIIdBI4qRGXZo)object_2).jJpRZS1GU7g >= ((Fr6LqBRPa6tVljW0fF85)object_1).QjERPKAJI8A.Count - 1) ? Math.Min(((Fr6LqBRPa6tVljW0fF85)object_1).Bi2RRloP66Y - double_0, ((Fr6LqBRPa6tVljW0fF85)object_1).QjERPKAJI8A[((meYq2ARZIIdBI4qRGXZo)object_2).jJpRZS1GU7g] + ((Fr6LqBRPa6tVljW0fF85)object_1).Rb) : (((Fr6LqBRPa6tVljW0fF85)object_1).QjERPKAJI8A[((meYq2ARZIIdBI4qRGXZo)object_2).jJpRZS1GU7g] + ((Fr6LqBRPa6tVljW0fF85)object_1).Rb));
	}

	private static void G0miCPSpQme(IList<Point> ilist_0, double double_0, out List<Point> list_0, out List<KeyValuePair<int, double>> list_1)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		list_0 = new List<Point>();
		list_1 = new List<KeyValuePair<int, double>>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		if (ilist_0.Count < 3 || !(double_0 > 0.0001))
		{
			list_0.AddRange(ilist_0);
			return;
		}
		list_0.Add(ilist_0[0]);
		for (int i = 1; i <= ilist_0.Count - 2; i++)
		{
			Point val = ilist_0[i - 1];
			Point val2 = ilist_0[i];
			Point val3 = ilist_0[i + 1];
			Vector val4 = val2 - val;
			Vector val5 = val3 - val2;
			double length = val4.Length;
			double length2 = val5.Length;
			if (!(length >= 1E-06) || !(length2 >= 1E-06))
			{
				list_0.Add(val2);
				continue;
			}
			Vector val6 = val4 / length;
			Vector val7 = val5 / length2;
			double num = Math.Acos(S73iCr2GJJM(val6.X * val7.X + val6.Y * val7.Y, -1.0, 1.0));
			double num2 = val6.X * val7.Y - val6.Y * val7.X;
			if (num < 0.15 || !(num <= 3.0915926535897933))
			{
				list_0.Add(val2);
				continue;
			}
			double num3 = Math.Min(double_0 * Math.Tan(0.5 * num), 0.42 * Math.Min(length, length2));
			if (num3 <= 0.0001)
			{
				list_0.Add(val2);
				continue;
			}
			Point item = val2 - val6 * num3;
			Point item2 = val2 + val7 * num3;
			double value = ((num2 < 0.0) ? (-1.0) : 1.0) * Math.Tan(0.25 * num);
			list_0.Add(item);
			list_1.Add(new KeyValuePair<int, double>(list_0.Count - 1, value));
			list_0.Add(item2);
		}
		list_0.Add(ilist_0[ilist_0.Count - 1]);
	}

	private static ScenePolyline vbriCRfyt3i(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_0, out double double_6)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		double num = double_3 + 0.45 * double_4;
		double_6 = double_0 + num;
		double num2 = Math.Max(1.35 * double_5, 1.8 * num);
		double num3 = Math.Tan(Math.PI / 8.0);
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = string_0,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0 - num, double_2 - num2),
				new Point(double_0 - num, double_2),
				new Point(double_0, double_2 + num),
				new Point(double_0 + num, double_2),
				new Point(double_0 + num, double_1),
				new Point(double_0, double_1 - num),
				new Point(double_0 - num, double_1),
				new Point(double_0 - num, double_1 + num2)
			}
		};
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(1, 0.0 - num3));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(2, 0.0 - num3));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(4, 0.0 - num3));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(5, 0.0 - num3));
		drawingScene_0.Polys.Add(scenePolyline);
		return scenePolyline;
	}

	private static ScenePolyline T1PiCJWyWxh(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, double double_4, double double_5, string string_0)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		double num = double_3 + 0.45 * double_4;
		double num2 = Math.Max(1.35 * double_5, 1.8 * num);
		double num3 = Math.Tan(Math.PI / 8.0);
		double num4 = ((!bool_0) ? (double_2 + num) : (double_2 - num));
		double num5 = ((!bool_0) ? (double_2 - num) : (double_2 + num));
		double value = (bool_0 ? num3 : (0.0 - num3));
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = string_0,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0 + num2, num5),
				new Point(double_0, num5),
				new Point(double_0 - num, double_2),
				new Point(double_0, num4),
				new Point(double_1, num4),
				new Point(double_1 + num, double_2),
				new Point(double_1, num5),
				new Point(double_1 - num2, num5)
			}
		};
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(1, value));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(2, value));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(4, value));
		scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(5, value));
		drawingScene_0.Polys.Add(scenePolyline);
		return scenePolyline;
	}

	private static void T0piCDe2aDI(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, string string_0, double double_3)
	{
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_0,
			Y2 = double_2,
			Layer = "HT_grid",
			fswsmQdDQEI = "DASHED",
			Symbol = true
		});
		double num = 2.6 * double_3;
		double num2 = double_0 - num;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_2,
			X2 = num2,
			Y2 = double_2,
			Layer = "HT_Name",
			Symbol = true
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = num2,
			Y2 = double_1,
			Layer = "HT_Name",
			Symbol = true
		});
		A8NiCbYYQba(drawingScene_0, num2, double_2, -1.0, 0.0, 0.0, 1.0, double_3);
		A8NiCbYYQba(drawingScene_0, num2, double_1, -1.0, 0.0, 0.0, 1.0, double_3);
		double height = 2.2 * double_3;
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_0 + 1.3 * double_3,
			Y = double_2 + 0.3 * double_3,
			Text = string_0,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_0 + 1.3 * double_3,
			Y = double_1 - 0.3 * double_3,
			Text = string_0,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER"
		});
	}

	private static void A8NiCbYYQba(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0 = "HT_Name", string string_1 = "#7CC4FA", bool bool_0 = false)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.25 * double_6;
		double num2 = 0.45 * double_6;
		double num3 = double_0 - num * double_2;
		double num4 = double_1 - num * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = string_0,
			Fill = string_1,
			Symbol = true,
			uVismWraRWF = bool_0,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(num3 + num2 * double_4, num4 + num2 * double_5),
				new Point(num3 - num2 * double_4, num4 - num2 * double_5)
			}
		});
	}

	private static void AKqiCvHxZF8(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, string string_0, double double_3, bool bool_0)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.45 * double_3;
		double num2 = 0.85 * double_3;
		double num3 = 5.6 * double_3;
		double x = Math.Min(double_0, double_1 - 1.1 * double_3);
		double x2 = Math.Max(double_0, double_1 + 1.1 * double_3);
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_2,
			X2 = x2,
			Y2 = double_2,
			Layer = "HT_net manh",
			Symbol = true
		});
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_net manh",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_1, double_2),
				new Point(double_1 - num2, double_2 + num),
				new Point(double_1 + num2, double_2 + num)
			}
		});
		double x3 = (bool_0 ? (double_1 - num2) : (double_1 - num3));
		double x4 = (bool_0 ? (double_1 + num3) : (double_1 + num2));
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x3,
			Y1 = double_2 + num,
			X2 = x4,
			Y2 = double_2 + num,
			Layer = "HT_net manh",
			Symbol = true
		});
		double x5 = ((!bool_0) ? (double_1 - 0.52 * num3) : (double_1 + 0.52 * num3));
		drawingScene_0.Texts.Add(new SceneText
		{
			X = x5,
			Y = double_2 + num + 0.95 * double_3,
			Text = string_0,
			Height = 1.65 * double_3,
			Layer = "HT_text",
			Align = "CENTER"
		});
	}

	private static void s8yiCB0iUcf(DrawingScene drawingScene_0, double double_0, double double_1, double double_2)
	{
		drawingScene_0.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = double_1,
			R = double_2,
			Fill = "#F0625C",
			Layer = "HT_thep chu",
			Symbol = true
		});
	}

	private static void dnriCGBFj3M(DrawingScene drawingScene_0, double double_0, double double_1, int int_0, double double_2, double double_3 = 0.0)
	{
		double r = ((double_3 <= 0.0) ? (1.9 * double_2) : double_3);
		drawingScene_0.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = double_1,
			R = r,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_0,
			Y = double_1,
			Text = int_0.ToString(CultureInfo.InvariantCulture),
			Height = 2.0 * double_2 * 0.88,
			Layer = "HT_Name",
			Align = "CENTER"
		});
	}

	private static void TQviChmvI0p(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_0 + double_1);
		double num2 = 1.15 * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_net manh",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_2),
				new Point(num - num2, double_2),
				new Point(num - 0.4 * num2, double_2 + 1.25 * num2),
				new Point(num + 0.4 * num2, double_2 - 1.25 * num2),
				new Point(num + num2, double_2),
				new Point(double_1, double_2)
			}
		});
	}

	private static void NbEiCw7vrcr(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_1 + double_2);
		double num2 = 1.25 * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_net manh",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(double_0, num - num2),
				new Point(double_0 - 1.25 * num2, num - 0.4 * num2),
				new Point(double_0 + 1.25 * num2, num + 0.4 * num2),
				new Point(double_0, num + num2),
				new Point(double_0, double_2)
			}
		});
	}

	private static List<double> s3liCQP5jFA(double double_0, double double_1, int int_0)
	{
		int num = Math.Max(1, int_0);
		List<double> list = new List<double>(num);
		if (num != 1)
		{
			for (int i = 0; i < num; i++)
			{
				list.Add(double_0 + (double_1 - double_0) * (double)i / ((double)num - 1.0));
			}
			return list;
		}
		list.Add(0.5 * (double_0 + double_1));
		return list;
	}

	private static List<double> y27iC6ZQKiy(double double_0, double double_1, int int_0)
	{
		int num = Math.Max(1, int_0);
		return num switch
		{
			1 => new List<double> { 0.5 * (double_0 + double_1) }, 
			2 => new List<double> { double_0, double_1 }, 
			_ => s3liCQP5jFA(double_0, double_1, num), 
		};
	}

	private static double S73iCr2GJJM(double double_0, double double_1, double double_2)
	{
		if (double_0 >= double_1)
		{
			if (double_0 <= double_2)
			{
				return double_0;
			}
			return double_2;
		}
		return double_1;
	}

	private static double TfXiCXJQqqq(double double_0, double double_1)
	{
		double num = ((double_1 <= 1.0) ? 50.0 : double_1);
		return Math.Round(double_0 / num) * num;
	}

	private static double qtDiC0ESVWo(object object_1, double double_0)
	{
		return (double)((string)(object_1 ?? string.Empty)).Length * double_0 * 0.62;
	}

	private static double WfViC2T7Iv1(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_1 >= double_2)
		{
			if (double_3 >= double_0)
			{
				return 0.0 - Math.Min(double_1 - double_2, double_3 - double_0);
			}
			return double_0 - double_3;
		}
		return double_2 - double_1;
	}

	private static double vvPiCfut2Q9(string string_0, double double_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return double_0;
		}
		Match match = Regex.Match(string_0, "\\d+(\\.\\d+)?");
		if (!match.Success || !double.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
		{
			return double_0;
		}
		return result;
	}

	private static string v8ciCIuiIWK(double double_0)
	{
		return $"Ø{double_0:0}";
	}

	private static int VYYiCyVpbki(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return -1;
		}
		Match match = Regex.Match(string_0, "\\d+");
		if (!match.Success || !int.TryParse(match.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return -1;
		}
		return result;
	}

	private static string TdJiCSgDFvq(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "1";
		}
		int num = string_0.IndexOf('-');
		if (num > 0)
		{
			return string_0.Substring(0, num).Trim();
		}
		return string_0.Trim();
	}

	private static string lK5iCWqvLj1(string string_0, int int_0, string string_1, int int_1)
	{
		if (int_1 == 1 && !string.IsNullOrWhiteSpace(string_1))
		{
			string text = string_1.Replace("Trục", "").Replace("trục", "").Trim();
			if (!string.IsNullOrWhiteSpace(text) && text.Length <= 4)
			{
				return text;
			}
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text2 = string_0.Trim();
			int num = text2.IndexOf("Trục", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				string text3 = text2.Substring(num + 4).Trim(' ', ':', '-', '(', ')');
				if (!string.IsNullOrWhiteSpace(text3) && text3.Length <= 4)
				{
					return text3;
				}
			}
			if (text2.Length <= 4)
			{
				return text2;
			}
		}
		return int_0.ToString(CultureInfo.InvariantCulture);
	}

	private static int XqRiC8R7wG4(List<MongBangStirrupSpan> list_0, double double_0)
	{
		if (((hrfXgmRZ9whhKr94mua7)(object)list_0)?.Spans != null && ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans.Count != 0)
		{
			for (int i = 0; i < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans.Count; i++)
			{
				if (!(double_0 < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans[i].StartStation - 20.0) && double_0 <= ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans[i].EndStation + 20.0)
				{
					return i;
				}
			}
			int result = 0;
			double num = double.MaxValue;
			for (int j = 0; j < ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans.Count; j++)
			{
				double num2 = 0.5 * (((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans[j].StartStation + ((hrfXgmRZ9whhKr94mua7)(object)list_0).Spans[j].EndStation);
				double num3 = Math.Abs(double_0 - num2);
				if (num3 < num)
				{
					num = num3;
					result = j;
				}
			}
			return result;
		}
		return -1;
	}

	private static MongBangSupport Sc3iC5MGqIM(List<MongBangSupport> list_0, double double_0)
	{
		if (list_0 != null)
		{
			foreach (MongBangSupport item in list_0)
			{
				double num = ((item.Width <= 0.0) ? 300.0 : item.Width);
				if (!(Math.Abs(item.Station - double_0) > 0.5 * num + 25.0))
				{
					return item;
				}
			}
			return null;
		}
		return null;
	}

	private static bool qX1iCu6hIiO(string string_0, out double double_0)
	{
		double_0 = 0.0;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "[+-]?\\d+\\.\\d+");
			if (!match.Success || !double.TryParse(match.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			double_0 = result;
			return true;
		}
		return false;
	}

	private static string nBMiC1hOMME(double double_0)
	{
		if (Math.Abs(double_0) >= 0.0001)
		{
			return double_0.ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	private static double IwPiC7eRj8i(Point point_0, Point point_1)
	{
		double num = point_1.X - point_0.X;
		double num2 = point_1.Y - point_0.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	internal static bool aj8iQnwtzR9mcPOS2DRc()
	{
		return L8bVjgwttJ0himmwTiSj == null;
	}
}
