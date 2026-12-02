using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public static class CircularColumnDrawingBuilder
{
	private class K1atJNRe2geu7nSjwk64
	{
		[CompilerGenerated]
		private readonly DrawingScene onYRefCwgcl = new DrawingScene();

		[CompilerGenerated]
		private readonly List<CircularColumnBlockHitInfo> KBvReI7r6M4 = new List<CircularColumnBlockHitInfo>();

		[CompilerGenerated]
		private readonly List<CircularColumnBarTagHitInfo> J3TReyn7wPX = new List<CircularColumnBarTagHitInfo>();

		[CompilerGenerated]
		private readonly List<CircularColumnBarDotHitInfo> sjpReScPJdO = new List<CircularColumnBarDotHitInfo>();

		[CompilerGenerated]
		private readonly List<CircularColumnBarHitInfo> smJReWhYycM = new List<CircularColumnBarHitInfo>();

		[CompilerGenerated]
		private readonly Dictionary<int, Point> bUeRe8fmDL0 = new Dictionary<int, Point>();

		[CompilerGenerated]
		private readonly Dictionary<int, Point> GYnRe5IB9lM = new Dictionary<int, Point>();

		[CompilerGenerated]
		private readonly Dictionary<int, Point> J7rReuAhWnK = new Dictionary<int, Point>();

		[CompilerGenerated]
		private double n9YRe1mIQVg;

		[CompilerGenerated]
		private double qMKRe70lUMO;

		[CompilerGenerated]
		private double X5hReOqXHZs;

		[CompilerGenerated]
		private double UO3ReqnxvJk;

		private static object vkjGqx0d19JGehJL6CJr;

		public DrawingScene Scene
		{
			[CompilerGenerated]
			get
			{
				return onYRefCwgcl;
			}
		}

		public List<CircularColumnBlockHitInfo> BlockHandles
		{
			[CompilerGenerated]
			get
			{
				return KBvReI7r6M4;
			}
		}

		public List<CircularColumnBarTagHitInfo> TagHandles
		{
			[CompilerGenerated]
			get
			{
				return J3TReyn7wPX;
			}
		}

		public List<CircularColumnBarDotHitInfo> BarDotHandles
		{
			[CompilerGenerated]
			get
			{
				return sjpReScPJdO;
			}
		}

		public List<CircularColumnBarHitInfo> RebarHits
		{
			[CompilerGenerated]
			get
			{
				return smJReWhYycM;
			}
		}

		public Dictionary<int, Point> McdAnchors
		{
			[CompilerGenerated]
			get
			{
				return bUeRe8fmDL0;
			}
		}

		public Dictionary<int, Point> McnAnchors
		{
			[CompilerGenerated]
			get
			{
				return GYnRe5IB9lM;
			}
		}

		public Dictionary<int, Point> ScheduleAnchors
		{
			[CompilerGenerated]
			get
			{
				return J7rReuAhWnK;
			}
		}

		public double MinX
		{
			[CompilerGenerated]
			get
			{
				return n9YRe1mIQVg;
			}
			[CompilerGenerated]
			set
			{
				n9YRe1mIQVg = value;
			}
		}

		public double MinY
		{
			[CompilerGenerated]
			get
			{
				return qMKRe70lUMO;
			}
			[CompilerGenerated]
			set
			{
				qMKRe70lUMO = value;
			}
		}

		public double MaxX
		{
			[CompilerGenerated]
			get
			{
				return X5hReOqXHZs;
			}
			[CompilerGenerated]
			set
			{
				X5hReOqXHZs = value;
			}
		}

		public double MaxY
		{
			[CompilerGenerated]
			get
			{
				return UO3ReqnxvJk;
			}
			[CompilerGenerated]
			set
			{
				UO3ReqnxvJk = value;
			}
		}

		internal static bool sVuICv0d7cDxej2nQs4a()
		{
			return vkjGqx0d19JGehJL6CJr == null;
		}
	}

	private class sb2AuURegHBPg0yPio6H
	{
		public int Index;

		public string LevelName;

		public string lbIRea3u8v7;

		public double DiameterMm;

		public double HeightMm;

		public double TCQReK7JtcT;

		public double h6eReEEBOBr;

		public double qGPRe44Hs47;

		public double hlLReoMgmoV;

		public double SX7Rek4xW9Q;

		public double tlGReAcBlYC;

		public string s2dReFoo4aR;

		public double Ve1ReYxosHp;

		public int zOfRedxEb7f;

		public double CoverMm;

		public bool IsDowel;

		public bool HasTopAnchor;

		public string XBxRepBTMGV;

		public double KxqRettE8IL;

		public string ne7RezWyCth;

		public StirrupDistributionType QbpRlVqF0RH;

		public double SpacingSupportMm;

		public double AgnRlnBR9QL;

		public bool w3uRlsw1Gun;

		public List<(int, int)> kRvRlHCLFI7 = new List<(int, int)>();

		public HashSet<string> HKNRlUCbEpS = new HashSet<string>(StringComparer.Ordinal);

		private static object hpHUuY0dqZod16gKuhrX;

		internal static bool xxTj6S0dg7TeonvYFKeb()
		{
			return hpHUuY0dqZod16gKuhrX == null;
		}
	}

	private class orPbNORlL1OobDymtMVY
	{
		public int MQRRlC6dsJD;

		public int pALRliJaKM0;

		public int gjRRleFm52M;

		public bool otBRllj4qrP;

		public bool rwQRlMfkb41;

		public double FHrRl96Mef7;

		public double X12RlxJ8jVC;

		private static object tyZIsQ0dKcdSk0KYaqRp;

		internal static bool MUn9m50dEMAdnhYZHHrC()
		{
			return tyZIsQ0dKcdSk0KYaqRp == null;
		}
	}

	private class wi9W6pRlmbIcYxIIOeyL
	{
		public string Key;

		public int qbLRlj5dE3y;

		public int WXmRlNMND2a;

		public bool HDmRlcTgEFD;

		public int BarMark;

		public double DiameterMm;

		public double SpacingMm;

		private static object uhE0OS0do1posxls62R6;

		internal static bool ygBdxi0dkufpNYu3Q16E()
		{
			return uhE0OS0do1posxls62R6 == null;
		}
	}

	private class zWfH01RlTNyaqNhgHUQX
	{
		public int StoryIndex;

		public int QJLRl3Jjw7t;

		public int d11RlZF3BM6;

		public int DJxRlPNjig4;

		public int FPjRlRCIXSY;

		public int sFaRlJdTdmD;

		public int CEURlDNStiJ;

		public int CEERlbBq4od;

		public int Db9RlvOxgW9;

		public List<wi9W6pRlmbIcYxIIOeyL> zegRlBhy0CW = new List<wi9W6pRlmbIcYxIIOeyL>();

		private static object WNbRS60dFmXlQGdgsBXX;

		internal static bool Q7AKfU0dYKHfipeV0378()
		{
			return WNbRS60dFmXlQGdgsBXX == null;
		}
	}

	private class jhV4CORlGuX8x9rOfr14
	{
		public int StoryIndex;

		public double ktcRlhrydl8;

		public double blCRlwvSKEP;

		public double MODRlQCVVCy;

		public bool tvwRl6pigUL;

		public int CCCRlrdTWMB;

		public int o2HRlXloL1K;

		public double aavRl0IwUnF;

		public double VClRl2OrRGa;

		public double TT2RlfJhSXG;

		public double uwdRlIp3IDR;

		public bool JIhRlyGHTMK;

		public double QgPRlSXegEq;

		public double RakRlWQraga;

		public double RiYRl8cW614;

		public double CN1Rl5S2rIV;

		public double AUjRluHlHDa;

		public double xFvRl1gj5lq;

		public double J7KRl7iwPlj;

		public double uImRlOoX5io;

		public double LRLRlqYI9Zy;

		public double wcjRlg8MYaK;

		public double y8ZRlag4aqq;

		public double nP3RlKNLbJi;

		public bool gnZRlEyT8N2;

		public double CxkRl4WdLjk;

		public double vAXRloNPptR;

		public bool YPbRlkkhr5L;

		public bool oKRRlANEdJ3;

		public int vPyRlFcvPuT;

		public int mU7RlYRBnUx;

		public double FbvRldyN7uf;

		public double LYuRlp0ag6b;

		public double OcZRltIToHD;

		public double vpSRlzS8e2u;

		public bool jDmRMVxPrsB;

		public double hh3RMne6A7B;

		public double nhtRMsJFXGf;

		public double jFaRMH3PJMT;

		public int I3ARMU06dPp;

		public double FyRRMLDk2tG;

		public double UVFRMCofBac;

		public double lVdRMiSQxvj;

		internal static object mR57qe0dpgw1E27x4Rsm;

		internal static bool muQ05F0dtqRopLYWTkNy()
		{
			return mR57qe0dpgw1E27x4Rsm == null;
		}
	}

	private class c6duTqRMeLblQ3CgLahg
	{
		public int BarMark;

		public double DiaMm;

		public double SpacingMm;

		public int ecVRMlTh139;

		public List<(int, int, bool)> BAgRMMtT86G = new List<(int, int, bool)>();

		internal static object dPZaoq0pVbyOh9jTV2kE;

		internal static bool z3fZIf0pnQomvCfSfJkn()
		{
			return dPZaoq0pVbyOh9jTV2kE == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public double[] gf1RMrqELp3;

		public DrawingScene spORMXfshym;

		public double unZRM025KB9;

		public double e7IRM244o54;

		public double qNNRMfPmZx0;

		public bool aLERMI2MGwS;

		public Func<CircularColumnBbsItem, double> uTlRMyjrker;

		private static _003C_003Ec__DisplayClass52_0 cHrLjK0pRebVLoc7ok80;

		internal void Hl9RMw35kHA(int colIdx, string l1, string l2)
		{
			double x = 0.5 * (gf1RMrqELp3[colIdx] + gf1RMrqELp3[colIdx + 1]);
			spORMXfshym.Texts.Add(new SceneText
			{
				X = x,
				Y = unZRM025KB9 + 0.65 * e7IRM244o54,
				Text = l1,
				Height = qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			spORMXfshym.Texts.Add(new SceneText
			{
				X = x,
				Y = unZRM025KB9 + 0.31 * e7IRM244o54,
				Text = l2,
				Height = qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}

		internal void LVCRMQQnN7J(int colIdx, string l1, string l2, string l3)
		{
			double x = 0.5 * (gf1RMrqELp3[colIdx] + gf1RMrqELp3[colIdx + 1]);
			spORMXfshym.Texts.Add(new SceneText
			{
				X = x,
				Y = unZRM025KB9 + 0.75 * e7IRM244o54,
				Text = l1,
				Height = qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			spORMXfshym.Texts.Add(new SceneText
			{
				X = x,
				Y = unZRM025KB9 + 0.49 * e7IRM244o54,
				Text = l2,
				Height = qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			spORMXfshym.Texts.Add(new SceneText
			{
				X = x,
				Y = unZRM025KB9 + 0.23 * e7IRM244o54,
				Text = l3,
				Height = qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}

		internal double bALRM6rqio3(CircularColumnBbsItem x)
		{
			int num = (aLERMI2MGwS ? 1 : Math.Max(1, x.ColumnCount));
			return Math.Round(x.BarLengthMm * (double)x.QuantityPerColumn * (double)num / 1000.0, 2);
		}

		internal static bool AT4O6f0pJhgRBl6kW2dH()
		{
			return cHrLjK0pRebVLoc7ok80 == null;
		}
	}

	private static object Plr7b7wAWWI8sp9ICoHP;

	private static double gjGCI9VeFCG(object object_1)
	{
		if (object_1 == null)
		{
			return 100.0;
		}
		return Math.Max(20.0, 0.5 * ((sb2AuURegHBPg0yPio6H)object_1).DiameterMm - ((sb2AuURegHBPg0yPio6H)object_1).CoverMm - ((sb2AuURegHBPg0yPio6H)object_1).KxqRettE8IL - 0.5 * ((sb2AuURegHBPg0yPio6H)object_1).Ve1ReYxosHp);
	}

	private static List<jhV4CORlGuX8x9rOfr14> Kh8CIx5k0AM(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, int int_0)
	{
		List<jhV4CORlGuX8x9rOfr14> list = new List<jhV4CORlGuX8x9rOfr14>(list_0.Count);
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		bool isDowel;
		double num = ((!(isDowel = list_0[0].IsDowel)) ? 0.0 : Math.Max(150.0, circularColumnGroupModel_0.FoundationHeight));
		double num2 = ((isDowel && !(circularColumnGroupModel_0.DowelHorizontalBend <= 1.0)) ? Math.Max(90.0, circularColumnGroupModel_0.DowelHorizontalBend) : 0.0);
		double num3 = ((!isDowel) ? list_0[0].hlLReoMgmoV : (list_0[0].hlLReoMgmoV - Math.Max(100.0, num - list_0[0].CoverMm)));
		double num4 = ((circularColumnGroupModel_0.SectionOffsetThreshold <= 1.0) ? 51.0 : circularColumnGroupModel_0.SectionOffsetThreshold);
		double num5 = ((circularColumnGroupModel_0.LapLengthMultiplier <= 0.0) ? 40.0 : circularColumnGroupModel_0.LapLengthMultiplier);
		for (int i = 0; i < list_0.Count; i++)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = list_0[i];
			bool flag;
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H3 = ((!(flag = i + 1 < list_0.Count)) ? null : list_0[i + 1]);
			double num6 = gjGCI9VeFCG(sb2AuURegHBPg0yPio6H2);
			double num7 = ((!flag) ? num6 : gjGCI9VeFCG(sb2AuURegHBPg0yPio6H3));
			double num8 = ((!flag) ? 0.0 : Math.Abs(num6 - num7));
			bool flag2 = flag && num8 >= num4;
			bool flag3 = i > 0 && list[i - 1].YPbRlkkhr5L;
			int num9 = ((flag && !flag2) ? Math.Min(sb2AuURegHBPg0yPio6H2.zOfRedxEb7f, sb2AuURegHBPg0yPio6H3.zOfRedxEb7f) : sb2AuURegHBPg0yPio6H2.zOfRedxEb7f);
			int num10 = ((flag && !flag2) ? Math.Max(0, sb2AuURegHBPg0yPio6H2.zOfRedxEb7f - num9) : 0);
			int num11 = (num9 + 1) / 2;
			int num12 = Math.Max(0, num9 - num11);
			bool flag4 = circularColumnGroupModel_0.EnableSoleSplicing && num12 > 0;
			if (flag2 && i == 0 && !circularColumnGroupModel_0.SeparateFoundationDowels)
			{
				flag4 = false;
			}
			int cCCRlrdTWMB = ((!flag4) ? num9 : num11);
			int o2HRlXloL1K = (flag4 ? num12 : 0);
			double num13 = XFECyNZTxXL(num5 * sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp, int_0);
			double num14;
			if (flag4)
			{
				if (flag3)
				{
					num14 = 100.0;
				}
				else
				{
					num14 = ((!circularColumnGroupModel_0.UseSpliceGapAuto) ? Math.Max(0.0, circularColumnGroupModel_0.SpliceGap) : XFECyNZTxXL(10.0 * sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp, int_0));
				}
			}
			else
			{
				num14 = 0.0;
			}
			double num15 = ((!flag) ? sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp : sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp);
			double num16 = XFECyNZTxXL(num5 * num15, int_0);
			double num17;
			if (circularColumnGroupModel_0.EnableSoleSplicing && ((!flag) ? sb2AuURegHBPg0yPio6H2.zOfRedxEb7f : sb2AuURegHBPg0yPio6H3.zOfRedxEb7f) >= 2)
			{
				if (flag2)
				{
					num17 = 100.0;
				}
				else
				{
					num17 = ((!circularColumnGroupModel_0.UseSpliceGapAuto) ? Math.Max(0.0, circularColumnGroupModel_0.SpliceGap) : XFECyNZTxXL(10.0 * num15, int_0));
				}
			}
			else
			{
				num17 = 0.0;
			}
			double num18 = XFECyNZTxXL(Math.Min(Math.Max(120.0, circularColumnGroupModel_0.CutRebarBendMultiplier * sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp), Math.Max(120.0, sb2AuURegHBPg0yPio6H2.DiameterMm - 2.0 * sb2AuURegHBPg0yPio6H2.CoverMm - 30.0)), int_0);
			jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr15 = new jhV4CORlGuX8x9rOfr14
			{
				StoryIndex = i,
				ktcRlhrydl8 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q,
				blCRlwvSKEP = num6,
				MODRlQCVVCy = num7,
				tvwRl6pigUL = flag4,
				CCCRlrdTWMB = cCCRlrdTWMB,
				o2HRlXloL1K = o2HRlXloL1K,
				aavRl0IwUnF = num13,
				VClRl2OrRGa = num16,
				TT2RlfJhSXG = num14,
				uwdRlIp3IDR = num17,
				QgPRlSXegEq = num3,
				CN1Rl5S2rIV = num2,
				YPbRlkkhr5L = flag2,
				oKRRlANEdJ3 = flag3
			};
			if (((i == 0) & isDowel) && circularColumnGroupModel_0.SeparateFoundationDowels)
			{
				bool flag5 = circularColumnGroupModel_0.EnableSoleSplicing && sb2AuURegHBPg0yPio6H2.zOfRedxEb7f >= 2;
				jhV4CORlGuX8x9rOfr15.JIhRlyGHTMK = true;
				jhV4CORlGuX8x9rOfr15.RakRlWQraga = sb2AuURegHBPg0yPio6H2.hlLReoMgmoV + num13;
				jhV4CORlGuX8x9rOfr15.RiYRl8cW614 = ((!flag5) ? jhV4CORlGuX8x9rOfr15.RakRlWQraga : (sb2AuURegHBPg0yPio6H2.hlLReoMgmoV + 2.0 * num13 + ((!circularColumnGroupModel_0.UseSpliceGapAuto) ? Math.Max(0.0, circularColumnGroupModel_0.SpliceGap) : XFECyNZTxXL(10.0 * sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp, int_0))));
			}
			bool gnZRlEyT8N = circularColumnGroupModel_0.EnableSpliceCrank | flag3;
			if (!((i == 0) & isDowel) || circularColumnGroupModel_0.SeparateFoundationDowels)
			{
				if (i != 0 || isDowel)
				{
					jhV4CORlGuX8x9rOfr15.AUjRluHlHDa = sb2AuURegHBPg0yPio6H2.hlLReoMgmoV;
					jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj = ((!flag4) ? sb2AuURegHBPg0yPio6H2.hlLReoMgmoV : (sb2AuURegHBPg0yPio6H2.hlLReoMgmoV + num13 + num14));
					jhV4CORlGuX8x9rOfr15.LRLRlqYI9Zy = 0.0;
					jhV4CORlGuX8x9rOfr15.wcjRlg8MYaK = 0.0;
					jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 = gnZRlEyT8N;
				}
				else
				{
					jhV4CORlGuX8x9rOfr15.AUjRluHlHDa = sb2AuURegHBPg0yPio6H2.hlLReoMgmoV;
					jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj = sb2AuURegHBPg0yPio6H2.hlLReoMgmoV;
					jhV4CORlGuX8x9rOfr15.LRLRlqYI9Zy = 0.0;
					jhV4CORlGuX8x9rOfr15.wcjRlg8MYaK = 0.0;
					jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 = false;
				}
			}
			else
			{
				jhV4CORlGuX8x9rOfr15.AUjRluHlHDa = num3;
				jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj = num3;
				jhV4CORlGuX8x9rOfr15.LRLRlqYI9Zy = num2;
				jhV4CORlGuX8x9rOfr15.wcjRlg8MYaK = num2;
				jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 = false;
			}
			if (!flag2)
			{
				if (!flag)
				{
					if (!sb2AuURegHBPg0yPio6H2.HasTopAnchor)
					{
						jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + num13;
						jhV4CORlGuX8x9rOfr15.uImRlOoX5io = ((!flag4) ? jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq : (sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 2.0 * num13 + num14));
						jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq = 0.0;
						jhV4CORlGuX8x9rOfr15.nP3RlKNLbJi = 0.0;
					}
					else
					{
						jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - Math.Max(20.0, sb2AuURegHBPg0yPio6H2.CoverMm);
						jhV4CORlGuX8x9rOfr15.uImRlOoX5io = jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq;
						jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq = Math.Max(0.0, circularColumnGroupModel_0.TopAnchorLength);
						jhV4CORlGuX8x9rOfr15.nP3RlKNLbJi = jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq;
					}
				}
				else
				{
					jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + num16;
					jhV4CORlGuX8x9rOfr15.uImRlOoX5io = ((!flag4) ? jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq : (sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 2.0 * num16 + num17));
					jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq = 0.0;
					jhV4CORlGuX8x9rOfr15.nP3RlKNLbJi = 0.0;
					if (!(num8 <= 1.0))
					{
						double num19 = Math.Max(4.0, circularColumnGroupModel_0.SpliceCrankSlope);
						double num20 = num8 * num19;
						double num21 = Math.Max(jhV4CORlGuX8x9rOfr15.AUjRluHlHDa, jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj) + 80.0;
						if (!(sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - num20 >= num21))
						{
							num20 = Math.Max(20.0, sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - num21);
						}
						jhV4CORlGuX8x9rOfr15.jDmRMVxPrsB = true;
						jhV4CORlGuX8x9rOfr15.hh3RMne6A7B = num8;
						jhV4CORlGuX8x9rOfr15.nhtRMsJFXGf = num20;
						jhV4CORlGuX8x9rOfr15.jFaRMH3PJMT = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - num20;
					}
					if (num10 > 0)
					{
						jhV4CORlGuX8x9rOfr15.I3ARMU06dPp = num10;
						jhV4CORlGuX8x9rOfr15.FyRRMLDk2tG = jhV4CORlGuX8x9rOfr15.AUjRluHlHDa;
						jhV4CORlGuX8x9rOfr15.UVFRMCofBac = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - Math.Max(20.0, sb2AuURegHBPg0yPio6H2.CoverMm);
						jhV4CORlGuX8x9rOfr15.lVdRMiSQxvj = num18;
					}
				}
			}
			else
			{
				jhV4CORlGuX8x9rOfr15.uImRlOoX5io = (jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - Math.Max(20.0, sb2AuURegHBPg0yPio6H2.CoverMm));
				jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq = num18;
				jhV4CORlGuX8x9rOfr15.nP3RlKNLbJi = num18;
				int num22 = (sb2AuURegHBPg0yPio6H3.zOfRedxEb7f + 1) / 2;
				int num23 = Math.Max(0, sb2AuURegHBPg0yPio6H3.zOfRedxEb7f - num22);
				bool flag6 = circularColumnGroupModel_0.EnableSoleSplicing && num23 > 0;
				jhV4CORlGuX8x9rOfr15.vPyRlFcvPuT = ((!flag6) ? sb2AuURegHBPg0yPio6H3.zOfRedxEb7f : num22);
				jhV4CORlGuX8x9rOfr15.mU7RlYRBnUx = (flag6 ? num23 : 0);
				jhV4CORlGuX8x9rOfr15.vpSRlzS8e2u = ((!flag6) ? 0.0 : 100.0);
				jhV4CORlGuX8x9rOfr15.FbvRldyN7uf = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - num16;
				jhV4CORlGuX8x9rOfr15.LYuRlp0ag6b = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + num16;
				jhV4CORlGuX8x9rOfr15.OcZRltIToHD = ((!flag6) ? jhV4CORlGuX8x9rOfr15.LYuRlp0ag6b : (sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 2.0 * num16 + 100.0));
			}
			if (jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj > jhV4CORlGuX8x9rOfr15.uImRlOoX5io - 300.0)
			{
				jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj = Math.Max(sb2AuURegHBPg0yPio6H2.hlLReoMgmoV, jhV4CORlGuX8x9rOfr15.uImRlOoX5io - Math.Max(300.0, num13));
			}
			if (jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2)
			{
				jhV4CORlGuX8x9rOfr15.CxkRl4WdLjk = Math.Max(10.0, circularColumnGroupModel_0.SpliceCrankOffsetMultiplier * sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp);
				jhV4CORlGuX8x9rOfr15.vAXRloNPptR = jhV4CORlGuX8x9rOfr15.CxkRl4WdLjk * Math.Max(4.0, circularColumnGroupModel_0.SpliceCrankSlope);
				double num24 = ((!jhV4CORlGuX8x9rOfr15.jDmRMVxPrsB) ? Math.Min(jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq, jhV4CORlGuX8x9rOfr15.uImRlOoX5io) : jhV4CORlGuX8x9rOfr15.jFaRMH3PJMT);
				if (((!jhV4CORlGuX8x9rOfr15.tvwRl6pigUL) ? jhV4CORlGuX8x9rOfr15.AUjRluHlHDa : jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj) + jhV4CORlGuX8x9rOfr15.aavRl0IwUnF + jhV4CORlGuX8x9rOfr15.vAXRloNPptR > num24 - 60.0)
				{
					jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 = false;
					jhV4CORlGuX8x9rOfr15.CxkRl4WdLjk = 0.0;
					jhV4CORlGuX8x9rOfr15.vAXRloNPptR = 0.0;
				}
			}
			list.Add(jhV4CORlGuX8x9rOfr15);
		}
		return list;
	}

	public static CircularColumnDrawingPage aWLCImeZCDd(CircularColumnGroupModel circularColumnGroupModel_0, CircularColumnDrawingOptions circularColumnDrawingOptions_0 = null)
	{
		if (circularColumnGroupModel_0 == null)
		{
			circularColumnGroupModel_0 = new CircularColumnGroupModel();
		}
		if (circularColumnDrawingOptions_0 == null)
		{
			circularColumnDrawingOptions_0 = new CircularColumnDrawingOptions();
		}
		List<sb2AuURegHBPg0yPio6H> list = FPjCIj8jTaL(circularColumnGroupModel_0);
		double num = ((circularColumnDrawingOptions_0.OuterWidthMm <= 100.0) ? 420.0 : circularColumnDrawingOptions_0.OuterWidthMm);
		double num2 = ((circularColumnDrawingOptions_0.OuterHeightMm <= 100.0) ? 297.0 : circularColumnDrawingOptions_0.OuterHeightMm);
		double num3 = 20.0;
		double num4 = 10.0;
		double num5 = (circularColumnDrawingOptions_0.ShowTitleBlock ? 16.0 : 10.0);
		double num6 = 10.0;
		double num7 = Math.Max(140.0, num - num3 - num5);
		double num8 = Math.Max(100.0, num2 - num4 - num6);
		double double_ = ((circularColumnDrawingOptions_0.McdScale <= 1.0) ? circularColumnGroupModel_0.McdScale : circularColumnDrawingOptions_0.McdScale);
		double num9 = fEFCINwptIX(circularColumnGroupModel_0, list, double_, num7, num8, circularColumnDrawingOptions_0, out var list_);
		double num10 = num9;
		double num11;
		if (circularColumnDrawingOptions_0.McnScale <= 1.0)
		{
			num11 = ((!(circularColumnGroupModel_0.McnScale > 1.0)) ? 20.0 : circularColumnGroupModel_0.McnScale);
		}
		else
		{
			num11 = circularColumnDrawingOptions_0.McnScale;
		}
		int int_ = (circularColumnDrawingOptions_0.DrawRepresentativeOnly ? 1 : Math.Max(1, circularColumnGroupModel_0.GroupCount));
		int num12 = Math.Max(1, (circularColumnDrawingOptions_0.RoundingStepMm <= 0) ? circularColumnGroupModel_0.RoundingStepMm : circularColumnDrawingOptions_0.RoundingStepMm);
		bool flag = false;
		List<CircularColumnBbsItem> list2;
		List<zWfH01RlTNyaqNhgHUQX> list_2;
		if (circularColumnDrawingOptions_0.Scanned3DBbsItemsOverride == null || circularColumnDrawingOptions_0.Scanned3DBbsItemsOverride.Count <= 0)
		{
			list2 = rsuCIOOimTP(circularColumnGroupModel_0, list, int_, num12, out list_2);
		}
		else
		{
			list2 = qJPCI4c1Rfp(circularColumnDrawingOptions_0.Scanned3DBbsItemsOverride, int_);
			flag = true;
			list_2 = S3iCIKaCNKE(list, list2);
		}
		List<CircularColumnBoqRow> list3 = iXdCIEyN1Ch(circularColumnGroupModel_0, list, int_, out var double_2, out var double_3);
		double num13 = list2.Sum((CircularColumnBbsItem x) => x.TotalWeightKg);
		double num14 = ((double_2 <= 1E-06) ? 0.0 : (num13 / double_2));
		CircularColumnDrawingPage circularColumnDrawingPage2 = new CircularColumnDrawingPage
		{
			SourceModel = circularColumnGroupModel_0,
			BbsItems = list2,
			BoqRows = list3,
			FrameScale = num10,
			McdScale = num9,
			McnScale = num11,
			OuterWidthMm = num,
			OuterHeightMm = num2,
			McdSegmentCount = list_.Count,
			TotalConcreteM3 = double_2,
			TotalFormworkM2 = double_3,
			TotalRebarKg = num13,
			SteelRatioKgM3 = num14,
			IsUsing3DScanSchedule = flag
		};
		double num15 = num3 * num10;
		double num16 = num4 * num10;
		double num17 = num7 * num10;
		double num18 = num8 * num10;
		if (circularColumnDrawingOptions_0.ShowTitleBlock)
		{
			hm9CyLLI8v1(circularColumnDrawingPage2, circularColumnDrawingOptions_0.TitleBlockPreviewLinesMm, num, num2, num15, num16, num17, num18, num10);
			QhMCyCm1IdI(circularColumnDrawingPage2.Scene, circularColumnGroupModel_0, num9, num11, double_2, num13, num14, num15, num16, num17, num18, num10);
		}
		bool flag2;
		double num19 = ((flag2 = circularColumnDrawingOptions_0.ShowSchedule || circularColumnDrawingOptions_0.ShowConcreteBoq) ? Math.Min(178.0 * num10, Math.Max(146.0 * num10, num17 * 0.42)) : 0.0);
		double num20 = (flag2 ? Math.Max(110.0 * num10, num17 - num19 - 6.0 * num10) : num17);
		double num21 = num16 + num18 - 10.5 * num10;
		double num22 = num16 + 5.0 * num10;
		double num23 = num15 + 4.0 * num10;
		if (!circularColumnDrawingOptions_0.ShowMcd || list.Count <= 0)
		{
			if (circularColumnDrawingOptions_0.ShowExplodedBars && list.Count > 0)
			{
				K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk = zV1CI3b7OUh(circularColumnGroupModel_0, list, list_, list2, list_2, bool_0: true, num10, num12, bool_1: true, circularColumnDrawingOptions_0.MergeIdenticalStoryMcns);
				VZSCyM1N6bW(k1atJNRe2geu7nSjwk, num10);
				double num24 = ((!circularColumnDrawingOptions_0.ShowTitleBlock) ? (0.0 - k1atJNRe2geu7nSjwk.MinX) : (num15 + 4.0 * num10 - k1atJNRe2geu7nSjwk.MinX)) + circularColumnGroupModel_0.ExplodedOffsetXScene;
				double double_4 = num21 - k1atJNRe2geu7nSjwk.MaxY + circularColumnGroupModel_0.ExplodedOffsetYScene;
				wBbCymSDE03(k1atJNRe2geu7nSjwk, circularColumnDrawingPage2, num24, double_4);
				num23 = Math.Max(num23, k1atJNRe2geu7nSjwk.MaxX + num24);
			}
		}
		else
		{
			K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk2 = zV1CI3b7OUh(circularColumnGroupModel_0, list, list_, list2, list_2, circularColumnDrawingOptions_0.ShowExplodedBars, num10, num12, bool_1: false, circularColumnDrawingOptions_0.MergeIdenticalStoryMcns);
			VZSCyM1N6bW(k1atJNRe2geu7nSjwk2, num10);
			double num25 = (circularColumnDrawingOptions_0.ShowTitleBlock ? (num15 + 4.0 * num10 - k1atJNRe2geu7nSjwk2.MinX) : (0.0 - k1atJNRe2geu7nSjwk2.MinX)) + circularColumnGroupModel_0.McdOffsetXScene;
			double double_5 = num21 - k1atJNRe2geu7nSjwk2.MaxY + circularColumnGroupModel_0.McdOffsetYScene;
			wBbCymSDE03(k1atJNRe2geu7nSjwk2, circularColumnDrawingPage2, num25, double_5);
			num23 = Math.Max(num23, k1atJNRe2geu7nSjwk2.MaxX + num25);
		}
		double num26 = ((!circularColumnDrawingOptions_0.ShowTitleBlock) ? (num23 + 10.0 * num10) : Math.Max(num23 + 6.0 * num10, num15 + num20 + 5.0 * num10));
		if (circularColumnDrawingOptions_0.ShowMcn && list.Count > 0)
		{
			double num27 = (flag2 ? (num26 - 5.0 * num10) : (num15 + num17 - 4.0 * num10));
			double num28 = ((!circularColumnDrawingOptions_0.ShowMcd && !circularColumnDrawingOptions_0.ShowExplodedBars) ? (num15 + 6.0 * num10) : (num23 + 6.0 * num10));
			double double_6 = Math.Max(38.0 * num10, num27 - num28);
			double double_7 = Math.Max(70.0 * num10, num21 - num22);
			K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk3 = UL5CI61w3xg(circularColumnGroupModel_0, list, list2, list_2, num10, num11, double_6, double_7, circularColumnDrawingOptions_0.MergeIdenticalStoryMcns);
			VZSCyM1N6bW(k1atJNRe2geu7nSjwk3, num10);
			double num29 = num28 - k1atJNRe2geu7nSjwk3.MinX + circularColumnGroupModel_0.McnOffsetXScene;
			double double_8 = num21 - k1atJNRe2geu7nSjwk3.MaxY + circularColumnGroupModel_0.McnOffsetYScene;
			wBbCymSDE03(k1atJNRe2geu7nSjwk3, circularColumnDrawingPage2, num29, double_8);
			num23 = Math.Max(num23, k1atJNRe2geu7nSjwk3.MaxX + num29);
		}
		double num30 = num21;
		double num31 = ((!circularColumnDrawingOptions_0.ShowTitleBlock) ? (num23 + 10.0 * num10) : Math.Max(num23 + 5.0 * num10, num15 + num20 + 5.0 * num10));
		double num32 = ((!circularColumnDrawingOptions_0.ShowTitleBlock) ? (168.0 * num10) : Math.Max(118.0 * num10, num15 + num17 - 2.0 * num10 - num31));
		if (circularColumnDrawingOptions_0.ShowTitleBlock)
		{
			num31 = Math.Min(num31, num15 + num17 - 2.0 * num10 - num32);
		}
		double num33 = Math.Max(80.0 * num10, num21 - num22);
		int num34 = list2.Select((CircularColumnBbsItem x) => x.StoryIndex).Distinct().Count();
		int num35 = (from x in list2
			where x.DiameterMm > 0.1
			select (int)Math.Round(x.DiameterMm)).Distinct().Count();
		double num36 = ((circularColumnDrawingOptions_0.ShowSchedule && list2.Count > 0) ? ((14.8 + (double)list2.Count * 8.4 + (double)num34 * 9.6 + ((num35 <= 0) ? 0.0 : (10.0 + (double)num35 * 4.8)) + 5.2) * num10) : 0.0);
		double num37 = ((!circularColumnDrawingOptions_0.ShowConcreteBoq || list3.Count <= 0) ? 0.0 : ((11.4 + (double)list3.Count * 5.2) * num10));
		double num38 = ((!(num36 <= 0.0) && !(num37 <= 0.0)) ? (5.0 * num10) : 0.0);
		double num39 = num36 + num37 + num38;
		double num40 = ((num39 <= num33) ? 1.0 : Math.Max(0.44, num33 / num39));
		if (circularColumnDrawingOptions_0.ShowSchedule && list2.Count > 0)
		{
			K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk4 = WLnCI8cFAUT(circularColumnGroupModel_0, list, list2, double_2, circularColumnDrawingOptions_0.DrawRepresentativeOnly, flag, num10, num32, num40);
			VZSCyM1N6bW(k1atJNRe2geu7nSjwk4, num10);
			double double_9 = num31 - k1atJNRe2geu7nSjwk4.MinX + circularColumnGroupModel_0.ScheduleOffsetXScene;
			double num41 = num30 - k1atJNRe2geu7nSjwk4.MaxY + circularColumnGroupModel_0.ScheduleOffsetYScene;
			wBbCymSDE03(k1atJNRe2geu7nSjwk4, circularColumnDrawingPage2, double_9, num41);
			num30 = k1atJNRe2geu7nSjwk4.MinY + num41 - 5.0 * num10 * num40;
		}
		if (circularColumnDrawingOptions_0.ShowConcreteBoq && list3.Count > 0)
		{
			K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk5 = gdKCI7uKHsj(circularColumnGroupModel_0, list3, double_2, double_3, num10, num32, num40);
			VZSCyM1N6bW(k1atJNRe2geu7nSjwk5, num10);
			double double_10 = num31 - k1atJNRe2geu7nSjwk5.MinX + circularColumnGroupModel_0.BoqOffsetXScene;
			double double_11 = num30 - k1atJNRe2geu7nSjwk5.MaxY + circularColumnGroupModel_0.BoqOffsetYScene;
			wBbCymSDE03(k1atJNRe2geu7nSjwk5, circularColumnDrawingPage2, double_10, double_11);
		}
		return circularColumnDrawingPage2;
	}

	private static List<sb2AuURegHBPg0yPio6H> FPjCIj8jTaL(CircularColumnGroupModel circularColumnGroupModel_0)
	{
		List<sb2AuURegHBPg0yPio6H> list = new List<sb2AuURegHBPg0yPio6H>();
		if (circularColumnGroupModel_0.Stories == null || circularColumnGroupModel_0.Stories.Count == 0)
		{
			return list;
		}
		double num = 0.0;
		for (int i = 0; i < circularColumnGroupModel_0.Stories.Count; i++)
		{
			CircularColumnStory circularColumnStory2 = circularColumnGroupModel_0.Stories[i];
			CircularColumnMainRebarItem circularColumnMainRebarItem = ((i >= circularColumnGroupModel_0.MainRebarList.Count) ? circularColumnGroupModel_0.MainRebarList.LastOrDefault() : circularColumnGroupModel_0.MainRebarList[i]);
			CircularColumnStirrupItem circularColumnStirrupItem2 = ((i >= circularColumnGroupModel_0.StirrupList.Count) ? circularColumnGroupModel_0.StirrupList.LastOrDefault() : circularColumnGroupModel_0.StirrupList[i]);
			CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = ((i >= circularColumnGroupModel_0.StructuralStirrupList.Count) ? null : circularColumnGroupModel_0.StructuralStirrupList[i]);
			double num2 = ((circularColumnStory2.Height <= 100.0) ? 3600.0 : circularColumnStory2.Height);
			double diameterMm = ((circularColumnStory2.Diameter <= 100.0) ? 400.0 : circularColumnStory2.Diameter);
			double num3 = Math.Max(0.0, (circularColumnMainRebarItem != null && !(circularColumnMainRebarItem.BeamDepth <= 0.0)) ? circularColumnMainRebarItem.BeamDepth : circularColumnStory2.BeamDepthTop);
			double qGPRe44Hs = Math.Max(200.0, num2 - num3);
			double hlLReoMgmoV = ((Math.Abs(circularColumnStory2.TopElevationMm - circularColumnStory2.BaseElevationMm) <= 100.0) ? num : circularColumnStory2.BaseElevationMm);
			double num4 = ((Math.Abs(circularColumnStory2.TopElevationMm - circularColumnStory2.BaseElevationMm) <= 100.0) ? (num + num2) : circularColumnStory2.TopElevationMm);
			num = num4;
			string text = ((circularColumnMainRebarItem != null && !string.IsNullOrWhiteSpace(circularColumnMainRebarItem.Diameter)) ? circularColumnMainRebarItem.Diameter : "D20");
			string text2 = ((circularColumnStirrupItem2 != null && !string.IsNullOrWhiteSpace(circularColumnStirrupItem2.Diameter)) ? circularColumnStirrupItem2.Diameter : "D8");
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = new sb2AuURegHBPg0yPio6H
			{
				Index = i,
				LevelName = ((!string.IsNullOrWhiteSpace(circularColumnStory2.LevelName)) ? circularColumnStory2.LevelName : $"Tầng {i + 1}"),
				lbIRea3u8v7 = ((!string.IsNullOrWhiteSpace(circularColumnStory2.TopLevelName)) ? circularColumnStory2.TopLevelName : ((i + 1 < circularColumnGroupModel_0.Stories.Count && !string.IsNullOrWhiteSpace(circularColumnGroupModel_0.Stories[i + 1].LevelName)) ? circularColumnGroupModel_0.Stories[i + 1].LevelName : $"Đỉnh T{i + 1}")),
				DiameterMm = diameterMm,
				HeightMm = num2,
				TCQReK7JtcT = Math.Max(0.0, circularColumnStory2.BeamDepthBottom),
				h6eReEEBOBr = num3,
				qGPRe44Hs47 = qGPRe44Hs,
				hlLReoMgmoV = hlLReoMgmoV,
				SX7Rek4xW9Q = num4,
				tlGReAcBlYC = num4 - num3,
				s2dReFoo4aR = text,
				Ve1ReYxosHp = xEHCyjinPHS(text, 20.0),
				zOfRedxEb7f = ((circularColumnMainRebarItem != null && circularColumnMainRebarItem.TotalQuantity >= 4) ? circularColumnMainRebarItem.TotalQuantity : 6),
				CoverMm = ((circularColumnMainRebarItem != null && !(circularColumnMainRebarItem.Cover <= 0.0)) ? circularColumnMainRebarItem.Cover : ((circularColumnGroupModel_0.Cover <= 0.0) ? 25.0 : circularColumnGroupModel_0.Cover)),
				IsDowel = (circularColumnMainRebarItem?.IsDowel ?? false),
				HasTopAnchor = (circularColumnMainRebarItem?.HasTopAnchor ?? false),
				XBxRepBTMGV = text2,
				KxqRettE8IL = xEHCyjinPHS(text2, 8.0),
				ne7RezWyCth = ((circularColumnStirrupItem2 == null) ? "Stirrup - 135 deg" : circularColumnStirrupItem2.Hook),
				QbpRlVqF0RH = (circularColumnStirrupItem2?.DistributionType ?? StirrupDistributionType.ThreeZone),
				SpacingSupportMm = ((circularColumnStirrupItem2 != null && !(circularColumnStirrupItem2.SpacingSupport <= 10.0)) ? circularColumnStirrupItem2.SpacingSupport : 100.0),
				AgnRlnBR9QL = ((circularColumnStirrupItem2 != null && !(circularColumnStirrupItem2.SpacingCenter <= 10.0)) ? circularColumnStirrupItem2.SpacingCenter : 200.0),
				w3uRlsw1Gun = circularColumnGroupModel_0.UseSpiralStirrups
			};
			if (npQclOnw7dBsywanZL98 != null && npQclOnw7dBsywanZL98.DefinedPairs != null)
			{
				sb2AuURegHBPg0yPio6H2.kRvRlHCLFI7.AddRange(npQclOnw7dBsywanZL98.DefinedPairs);
				if (npQclOnw7dBsywanZL98.ClosedPairKeys != null)
				{
					foreach (string closedPairKey in npQclOnw7dBsywanZL98.ClosedPairKeys)
					{
						sb2AuURegHBPg0yPio6H2.HKNRlUCbEpS.Add(closedPairKey);
					}
				}
			}
			list.Add(sb2AuURegHBPg0yPio6H2);
		}
		return list;
	}

	private static double fEFCINwptIX(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, double double_0, double double_1, double double_2, CircularColumnDrawingOptions circularColumnDrawingOptions_0, out List<orPbNORlL1OobDymtMVY> list_1)
	{
		list_1 = new List<orPbNORlL1OobDymtMVY>();
		if (list_0.Count != 0)
		{
			double double_3 = Math.Max(80.0, double_2 - 16.0);
			bool isDowel;
			double num = ((!(isDowel = list_0[0].IsDowel)) ? 140.0 : Math.Max(150.0, circularColumnGroupModel_0.FoundationHeight));
			double num2 = Math.Max(300.0, circularColumnGroupModel_0.LapLengthMultiplier * list_0[list_0.Count - 1].Ve1ReYxosHp * 0.4);
			if (double_0 <= 1.0)
			{
				if (circularColumnDrawingOptions_0.ShowTitleBlock)
				{
					double[] array = new double[4] { 15.0, 20.0, 25.0, 30.0 };
					foreach (double num3 in array)
					{
						List<orPbNORlL1OobDymtMVY> list = RbnCIcW3OXj(circularColumnGroupModel_0, list_0, num3, double_3);
						if (list.Count == 1)
						{
							list_1 = list;
							return num3;
						}
					}
					double num4 = list_0.Max((sb2AuURegHBPg0yPio6H s) => s.DiameterMm);
					double num5 = Math.Max(15.0, (circularColumnDrawingOptions_0.McnScale <= 1.0) ? 20.0 : circularColumnDrawingOptions_0.McnScale);
					double num6 = ((!circularColumnDrawingOptions_0.ShowSchedule && !circularColumnDrawingOptions_0.ShowConcreteBoq) ? 0.0 : Math.Min(148.0, Math.Max(120.0, double_1 * 0.35)));
					double num7 = ((!circularColumnDrawingOptions_0.ShowMcn) ? 0.0 : Math.Max(40.0, num4 / num5 + 18.0));
					double num8 = Math.Max(90.0, double_1 - num6 - num7 - 8.0);
					array = new double[7] { 20.0, 25.0, 30.0, 35.0, 40.0, 45.0, 50.0 };
					foreach (double num9 in array)
					{
						List<orPbNORlL1OobDymtMVY> list2 = RbnCIcW3OXj(circularColumnGroupModel_0, list_0, num9, double_3);
						double num10 = num4 / num9 + 42.0 + 5.5 + ((!circularColumnDrawingOptions_0.ShowExplodedBars) ? 0.0 : 26.0);
						double num11 = (double)list2.Count * num10 + (double)Math.Max(0, list2.Count - 1) * 8.0;
						if (list2.Count >= 1 && list2.Count <= 3 && num11 <= num8)
						{
							list_1 = list2;
							return num9;
						}
					}
					list_1 = RbnCIcW3OXj(circularColumnGroupModel_0, list_0, 50.0, double_3);
					return 50.0;
				}
				list_1.Add(new orPbNORlL1OobDymtMVY
				{
					MQRRlC6dsJD = 0,
					pALRliJaKM0 = 0,
					gjRRleFm52M = list_0.Count - 1,
					otBRllj4qrP = isDowel,
					rwQRlMfkb41 = true,
					FHrRl96Mef7 = list_0[0].hlLReoMgmoV - num,
					X12RlxJ8jVC = list_0[list_0.Count - 1].SX7Rek4xW9Q + ((!circularColumnGroupModel_0.c51CITv4pwf(list_0)) ? num2 : 0.0)
				});
				if (list_0.Count <= 3)
				{
					return 25.0;
				}
				return 30.0;
			}
			list_1 = RbnCIcW3OXj(circularColumnGroupModel_0, list_0, double_0, double_3);
			return double_0;
		}
		list_1.Add(new orPbNORlL1OobDymtMVY
		{
			MQRRlC6dsJD = 0,
			pALRliJaKM0 = 0,
			gjRRleFm52M = -1
		});
		if (!(double_0 <= 1.0))
		{
			return double_0;
		}
		return 25.0;
	}

	private static List<orPbNORlL1OobDymtMVY> RbnCIcW3OXj(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, double double_0, double double_1)
	{
		List<orPbNORlL1OobDymtMVY> list = new List<orPbNORlL1OobDymtMVY>();
		if (list_0.Count != 0)
		{
			double num = Math.Max(40.0, double_1 - 23.5) * double_0;
			bool isDowel;
			double num2 = ((!(isDowel = list_0[0].IsDowel)) ? 140.0 : Math.Max(150.0, circularColumnGroupModel_0.FoundationHeight));
			double val = 350.0;
			int num3 = 0;
			int num4 = 0;
			while (num3 < list_0.Count)
			{
				double num5 = ((num3 > 0 && !(list_0[num3 - 1].h6eReEEBOBr <= 40.0)) ? list_0[num3 - 1].h6eReEEBOBr : 0.0) + 220.0;
				double num6 = list_0[num3].hlLReoMgmoV - ((num3 != 0) ? num5 : num2);
				int i;
				for (i = num3; i + 1 < list_0.Count; i++)
				{
					int num7 = i + 1;
					double num8;
					if (num7 != list_0.Count - 1)
					{
						num8 = Math.Max(260.0, YYSCyT3F8vW(num7) + 120.0);
					}
					else
					{
						num8 = ((!list_0[num7].HasTopAnchor) ? Math.Max(val, YYSCyT3F8vW(num7)) : 80.0);
					}
					if (!(list_0[num7].SX7Rek4xW9Q + num8 - num6 <= num))
					{
						break;
					}
				}
				bool flag = i == list_0.Count - 1;
				double x12RlxJ8jVC = list_0[i].SX7Rek4xW9Q + ((!flag) ? Math.Max(260.0, YYSCyT3F8vW(i) + 120.0) : ((!list_0[i].HasTopAnchor) ? Math.Max(val, YYSCyT3F8vW(i)) : 80.0));
				list.Add(new orPbNORlL1OobDymtMVY
				{
					MQRRlC6dsJD = num4++,
					pALRliJaKM0 = num3,
					gjRRleFm52M = i,
					otBRllj4qrP = ((num3 == 0) & isDowel),
					rwQRlMfkb41 = flag,
					FHrRl96Mef7 = num6,
					X12RlxJ8jVC = x12RlxJ8jVC
				});
				num3 = i + 1;
			}
			return list;
		}
		return list;
		double YYSCyT3F8vW(int int_0)
		{
			if (int_0 != list_0.Count - 1 || !list_0[int_0].HasTopAnchor)
			{
				double num9 = ((int_0 + 1 >= list_0.Count) ? list_0[int_0].Ve1ReYxosHp : list_0[int_0 + 1].Ve1ReYxosHp);
				double num10 = Math.Ceiling(circularColumnGroupModel_0.LapLengthMultiplier * num9 / 10.0) * 10.0;
				if (circularColumnGroupModel_0.EnableSoleSplicing)
				{
					double num11 = ((circularColumnGroupModel_0.SectionOffsetThreshold <= 1.0) ? 51.0 : circularColumnGroupModel_0.SectionOffsetThreshold);
					double num12;
					if (int_0 + 1 < list_0.Count && Math.Abs(gjGCI9VeFCG(list_0[int_0]) - gjGCI9VeFCG(list_0[int_0 + 1])) >= num11)
					{
						num12 = 100.0;
					}
					else
					{
						num12 = ((!circularColumnGroupModel_0.UseSpliceGapAuto) ? Math.Max(0.0, circularColumnGroupModel_0.SpliceGap) : (Math.Ceiling(10.0 * num9 / 10.0) * 10.0));
					}
					return 2.0 * num10 + num12;
				}
				return num10;
			}
			return 80.0;
		}
	}

	private static bool c51CITv4pwf(this object object_1, List<sb2AuURegHBPg0yPio6H> list_0)
	{
		if (list_0 == null || list_0.Count <= 0)
		{
			return false;
		}
		return list_0[list_0.Count - 1].HasTopAnchor;
	}

	private static K1atJNRe2geu7nSjwk64 zV1CI3b7OUh(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, List<orPbNORlL1OobDymtMVY> list_1, List<CircularColumnBbsItem> list_2, List<zWfH01RlTNyaqNhgHUQX> list_3, bool bool_0, double double_0, int int_0, bool bool_1 = false, bool bool_2 = false)
	{
		K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk = new K1atJNRe2geu7nSjwk64();
		double num = 0.0;
		double num2 = 8.0 * double_0;
		for (int i = 0; i < list_1.Count; i++)
		{
			orPbNORlL1OobDymtMVY orPbNORlL1OobDymtMVY2 = list_1[i];
			K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk2 = new K1atJNRe2geu7nSjwk64();
			double num3 = 300.0;
			for (int j = orPbNORlL1OobDymtMVY2.pALRliJaKM0; j <= orPbNORlL1OobDymtMVY2.gjRRleFm52M && j < list_0.Count; j++)
			{
				if (!(list_0[j].DiameterMm <= num3))
				{
					num3 = list_0[j].DiameterMm;
				}
			}
			double num4 = num + 42.0 * double_0 + 0.5 * num3;
			double num5 = num4 + 0.5 * num3;
			if (!bool_1)
			{
				pmfCIJVaPZB(k1atJNRe2geu7nSjwk2, circularColumnGroupModel_0, list_0, orPbNORlL1OobDymtMVY2, list_2, list_3, num4, double_0, bool_2);
				num5 += 5.5 * double_0;
			}
			double num6 = num5;
			if (bool_0)
			{
				double double_1 = ((!bool_1) ? (num5 + 5.5 * double_0) : num);
				double val = zmBCIGpY3Oj(k1atJNRe2geu7nSjwk2, circularColumnGroupModel_0, list_0, orPbNORlL1OobDymtMVY2, list_2, list_3, double_1, double_0, int_0);
				num6 = Math.Max(num6, val);
			}
			double num7 = orPbNORlL1OobDymtMVY2.FHrRl96Mef7 - 11.2 * double_0;
			string text = bT2CIZBGyZL(circularColumnGroupModel_0, list_0, orPbNORlL1OobDymtMVY2);
			k1atJNRe2geu7nSjwk2.Scene.Texts.Add(new SceneText
			{
				X = num4,
				Y = num7,
				Text = text,
				Height = 2.8 * double_0,
				Layer = "HT_Name",
				Align = "CENTER",
				Underline = true
			});
			k1atJNRe2geu7nSjwk2.Scene.Texts.Add(new SceneText
			{
				X = num4,
				Y = num7 - 3.8 * double_0,
				Text = $"TL 1:{double_0:0}",
				Height = 2.0 * double_0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			VpBCyxVVBPA(k1atJNRe2geu7nSjwk2, k1atJNRe2geu7nSjwk, 0.0, 0.0 - orPbNORlL1OobDymtMVY2.FHrRl96Mef7);
			num = num6 + num2;
		}
		k1atJNRe2geu7nSjwk.BlockHandles.Add(new CircularColumnBlockHitInfo
		{
			BlockKey = ((!bool_1) ? "MCD" : "EXPLODED"),
			Label = ((!bool_1) ? "Mặt cắt đứng cột" : "Thép tách thanh")
		});
		return k1atJNRe2geu7nSjwk;
	}

	private static string bT2CIZBGyZL(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, object object_1)
	{
		string text = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1");
		if (((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 < 0 || ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M >= list_0.Count)
		{
			return "MẶT ĐỨNG CỐT THÉP CỘT " + text;
		}
		string levelName = list_0[((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0].LevelName;
		string lbIRea3u8v = list_0[((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M].lbIRea3u8v7;
		return $"CỘT {text} ({levelName} - {lbIRea3u8v})";
	}

	private static int[] lcLCIPnUZAo(List<sb2AuURegHBPg0yPio6H> list_0, bool bool_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new int[0];
		}
		int[] array = new int[list_0.Count];
		if (bool_0)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			int num = 1;
			for (int i = 0; i < list_0.Count; i++)
			{
				string key = Dm1CIrNMPow(list_0[i]);
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = num++);
				}
				array[i] = value;
			}
			return array;
		}
		for (int j = 0; j < list_0.Count; j++)
		{
			array[j] = j + 1;
		}
		return array;
	}

	private static double XHxCIReIo42(double double_0, double double_1)
	{
		return 0.5 * double_0 + Math.Max(180.0, 5.2 * double_1);
	}

	private static void pmfCIJVaPZB(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, object object_1, List<CircularColumnBbsItem> list_1, List<zWfH01RlTNyaqNhgHUQX> list_2, double double_0, double double_1, bool bool_0)
	{
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_1095: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1105: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = k1atJNRe2geu7nSjwk64_0.Scene;
		int int_ = Math.Max(1, circularColumnGroupModel_0.RoundingStepMm);
		List<jhV4CORlGuX8x9rOfr14> list_3 = Kh8CIx5k0AM(circularColumnGroupModel_0, list_0, int_);
		int[] array = lcLCIPnUZAo(list_0, bool_0);
		double diameterMm = list_0[((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0].DiameterMm;
		sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = list_0[((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M];
		bool flag = ((orPbNORlL1OobDymtMVY)object_1).rwQRlMfkb41 && Math.Abs(sb2AuURegHBPg0yPio6H2.DiameterMm - diameterMm) > 1.0;
		double num = Math.Max(((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC + 6.4 * double_1, (!flag) ? (((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC + 6.4 * double_1) : (sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 10.6 * double_1));
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = ((orPbNORlL1OobDymtMVY)object_1).FHrRl96Mef7 - 3.6 * double_1,
			X2 = double_0,
			Y2 = num - 2.6 * double_1,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		double r = 2.6 * double_1;
		scene.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = num,
			R = r,
			Layer = "HT_grid",
			Fill = "#1A1D24",
			Symbol = true
		});
		scene.Texts.Add(new SceneText
		{
			X = double_0,
			Y = num,
			Text = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1"),
			Height = 2.5 * double_1,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		double num2 = 0.5 * diameterMm;
		double num3 = Math.Max(140.0, 4.4 * double_1);
		double num4 = XHxCIReIo42(diameterMm, double_1);
		double val = ((!((orPbNORlL1OobDymtMVY)object_1).otBRllj4qrP) ? (double_0 - 0.5 * diameterMm - 6.0 * double_1) : (double_0 - num4));
		if (((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 > 0)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H3 = list_0[((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 - 1];
			num2 = Math.Max(num2, 0.5 * sb2AuURegHBPg0yPio6H3.DiameterMm);
			val = Math.Min(val, double_0 - num2 - 6.0 * double_1);
			if (sb2AuURegHBPg0yPio6H3.h6eReEEBOBr > 40.0)
			{
				val = Math.Min(val, double_0 - num2 - num3 - 1.5 * double_1);
			}
		}
		for (int i = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0; i <= ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M; i++)
		{
			double num5 = double_0 - 0.5 * list_0[i].DiameterMm;
			num2 = Math.Max(num2, 0.5 * list_0[i].DiameterMm);
			val = Math.Min(val, num5 - 6.0 * double_1);
			if (!(list_0[i].h6eReEEBOBr <= 40.0))
			{
				val = Math.Min(val, num5 - num3 - 1.5 * double_1);
			}
		}
		val = Math.Min(val, double_0 - num2 - 6.0 * double_1);
		double num6 = val - 4.5 * double_1;
		double num7 = num6 - 6.0 * double_1;
		double num8 = num7 - 6.0 * double_1;
		double double_2 = num8 - 3.6 * double_1;
		if (!((orPbNORlL1OobDymtMVY)object_1).otBRllj4qrP)
		{
			if (((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 <= 0)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = double_0 - 0.5 * diameterMm,
					Y1 = list_0[0].hlLReoMgmoV,
					X2 = double_0 + 0.5 * diameterMm,
					Y2 = list_0[0].hlLReoMgmoV,
					N0AsmoeEyRh = list_0[0].hlLReoMgmoV - 4.0 * double_1,
					Orientation = "H",
					Layer = "HT_dim",
					Text = $"D{diameterMm:0}"
				});
			}
			else
			{
				sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H4 = list_0[((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 - 1];
				sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H5 = list_0[((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0];
				double diameterMm2 = sb2AuURegHBPg0yPio6H4.DiameterMm;
				double num9 = double_0 - 0.5 * diameterMm2;
				double num10 = double_0 + 0.5 * diameterMm2;
				double num11 = double_0 - 0.5 * sb2AuURegHBPg0yPio6H5.DiameterMm;
				double num12 = double_0 + 0.5 * sb2AuURegHBPg0yPio6H5.DiameterMm;
				double hlLReoMgmoV = sb2AuURegHBPg0yPio6H5.hlLReoMgmoV;
				double num13 = ((sb2AuURegHBPg0yPio6H4.h6eReEEBOBr <= 40.0) ? 0.0 : sb2AuURegHBPg0yPio6H4.h6eReEEBOBr);
				double num14 = hlLReoMgmoV - num13;
				scene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = "HT_net thay",
					Fill = "#242A30",
					gl8sm2foyLO = new List<Point>
					{
						new Point(num9, ((orPbNORlL1OobDymtMVY)object_1).FHrRl96Mef7),
						new Point(num10, ((orPbNORlL1OobDymtMVY)object_1).FHrRl96Mef7),
						new Point(num10, hlLReoMgmoV),
						new Point(num9, hlLReoMgmoV)
					}
				});
				if (!(num13 <= 40.0))
				{
					double num15 = Math.Min(num11, num9) - num3;
					double num16 = Math.Max(num12, num10) + num3;
					scene.Polys.Add(new ScenePolyline
					{
						kjdsmf7ri0R = false,
						Layer = "HT_net thay",
						gl8sm2foyLO = new List<Point>
						{
							new Point(num15, hlLReoMgmoV),
							new Point(num11, hlLReoMgmoV),
							new Point(num9, hlLReoMgmoV),
							new Point(num9, num14),
							new Point(num15, num14)
						}
					});
					scene.Polys.Add(new ScenePolyline
					{
						kjdsmf7ri0R = false,
						Layer = "HT_net thay",
						gl8sm2foyLO = new List<Point>
						{
							new Point(num16, hlLReoMgmoV),
							new Point(num12, hlLReoMgmoV),
							new Point(num10, hlLReoMgmoV),
							new Point(num10, num14),
							new Point(num16, num14)
						}
					});
					scene.Lines.Add(new SceneLine
					{
						X1 = num9,
						Y1 = num14,
						X2 = num10,
						Y2 = num14,
						Layer = "HT_net khuat",
						fswsmQdDQEI = "HIDDEN"
					});
					scene.Lines.Add(new SceneLine
					{
						X1 = num9,
						Y1 = hlLReoMgmoV,
						X2 = num10,
						Y2 = hlLReoMgmoV,
						Layer = "HT_net khuat",
						fswsmQdDQEI = "HIDDEN"
					});
					bhSCyld5iYa(scene, num15, num14 - 35.0, hlLReoMgmoV + 35.0, double_1, "HT_grid");
					bhSCyld5iYa(scene, num16, num14 - 35.0, hlLReoMgmoV + 35.0, double_1, "HT_grid");
					scene.Dims.Add(new SceneDimension
					{
						X1 = num15,
						Y1 = num14,
						X2 = num15,
						Y2 = hlLReoMgmoV,
						N0AsmoeEyRh = num7,
						Orientation = "V",
						Layer = "HT_dim",
						Text = $"{num13:0}"
					});
				}
				JCOCyeK8sbS(scene, num9 - 110.0, num10 + 110.0, ((orPbNORlL1OobDymtMVY)object_1).FHrRl96Mef7, double_1, "HT_grid");
			}
		}
		else
		{
			double num17 = Math.Max(150.0, circularColumnGroupModel_0.FoundationHeight);
			double hlLReoMgmoV2 = list_0[0].hlLReoMgmoV;
			double num18 = hlLReoMgmoV2 - num17;
			List<Point> gl8sm2foyLO = new List<Point>
			{
				new Point(double_0 - num4, num18),
				new Point(double_0 + num4, num18),
				new Point(double_0 + num4, hlLReoMgmoV2),
				new Point(double_0 - num4, hlLReoMgmoV2)
			};
			scene.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = gl8sm2foyLO,
				kjdsmf7ri0R = true,
				Layer = "HT_net thay",
				Fill = "#242A30"
			});
			scene.Dims.Add(new SceneDimension
			{
				X1 = double_0 - num4,
				Y1 = num18,
				X2 = double_0 - num4,
				Y2 = hlLReoMgmoV2,
				N0AsmoeEyRh = num7,
				Orientation = "V",
				Layer = "HT_dim",
				Text = $"{num17:0}"
			});
			scene.Dims.Add(new SceneDimension
			{
				X1 = double_0 - 0.5 * diameterMm,
				Y1 = num18,
				X2 = double_0 + 0.5 * diameterMm,
				Y2 = num18,
				N0AsmoeEyRh = num18 - 4.0 * double_1,
				Orientation = "H",
				Layer = "HT_dim",
				Text = $"D{diameterMm:0}"
			});
		}
		if (!((orPbNORlL1OobDymtMVY)object_1).rwQRlMfkb41)
		{
			double num19 = ((((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M + 1 >= list_0.Count) ? sb2AuURegHBPg0yPio6H2.DiameterMm : list_0[((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M + 1].DiameterMm);
			double num20 = double_0 - 0.5 * num19;
			double num21 = double_0 + 0.5 * num19;
			if (!(((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC <= sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 10.0))
			{
				scene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = "HT_net thay",
					Fill = "#242A30",
					gl8sm2foyLO = new List<Point>
					{
						new Point(num20, sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q),
						new Point(num21, sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q),
						new Point(num21, ((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC),
						new Point(num20, ((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC)
					}
				});
			}
			JCOCyeK8sbS(scene, num20 - 110.0, num21 + 110.0, ((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC, double_1, "HT_grid");
		}
		if (((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 > 0)
		{
			KNLCIvYvajq(scene, list_0, list_3, ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 - 1, object_1, double_0, double_1);
		}
		for (int j = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0; j <= ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M; j++)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H6 = list_0[j];
			double num22 = double_0 - 0.5 * sb2AuURegHBPg0yPio6H6.DiameterMm;
			double num23 = double_0 + 0.5 * sb2AuURegHBPg0yPio6H6.DiameterMm;
			bool flag2;
			double num24 = ((!(flag2 = sb2AuURegHBPg0yPio6H6.h6eReEEBOBr > 40.0)) ? num22 : (num22 - num3));
			scene.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_net thay",
				Fill = "#242A30",
				gl8sm2foyLO = new List<Point>
				{
					new Point(num22, sb2AuURegHBPg0yPio6H6.hlLReoMgmoV),
					new Point(num23, sb2AuURegHBPg0yPio6H6.hlLReoMgmoV),
					new Point(num23, sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q),
					new Point(num22, sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q)
				}
			});
			if (flag2)
			{
				double tlGReAcBlYC = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC;
				double sX7Rek4xW9Q = sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q;
				double num25 = num3;
				scene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_net thay",
					gl8sm2foyLO = new List<Point>
					{
						new Point(num22 - num25, sX7Rek4xW9Q),
						new Point(num22, sX7Rek4xW9Q),
						new Point(num22, tlGReAcBlYC),
						new Point(num22 - num25, tlGReAcBlYC)
					}
				});
				scene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_net thay",
					gl8sm2foyLO = new List<Point>
					{
						new Point(num23 + num25, sX7Rek4xW9Q),
						new Point(num23, sX7Rek4xW9Q),
						new Point(num23, tlGReAcBlYC),
						new Point(num23 + num25, tlGReAcBlYC)
					}
				});
				scene.Lines.Add(new SceneLine
				{
					X1 = num22,
					Y1 = tlGReAcBlYC,
					X2 = num23,
					Y2 = tlGReAcBlYC,
					Layer = "HT_net khuat",
					fswsmQdDQEI = "HIDDEN"
				});
				scene.Lines.Add(new SceneLine
				{
					X1 = num22,
					Y1 = sX7Rek4xW9Q,
					X2 = num23,
					Y2 = sX7Rek4xW9Q,
					Layer = "HT_net khuat",
					fswsmQdDQEI = "HIDDEN"
				});
				bhSCyld5iYa(scene, num22 - num25, tlGReAcBlYC - 35.0, sX7Rek4xW9Q + 35.0, double_1, "HT_grid");
				bhSCyld5iYa(scene, num23 + num25, tlGReAcBlYC - 35.0, sX7Rek4xW9Q + 35.0, double_1, "HT_grid");
			}
			double double_3;
			if (j > 0 && !(list_0[j - 1].h6eReEEBOBr <= 40.0))
			{
				double_3 = double_0 - 0.5 * Math.Max(sb2AuURegHBPg0yPio6H6.DiameterMm, list_0[j - 1].DiameterMm) - num3;
			}
			else
			{
				double_3 = ((((orPbNORlL1OobDymtMVY)object_1).otBRllj4qrP && j == 0) ? (double_0 - num4) : num22);
			}
			jDaCyi5UViW(scene, double_3, sb2AuURegHBPg0yPio6H6.hlLReoMgmoV, double_2, sb2AuURegHBPg0yPio6H6.LevelName, sb2AuURegHBPg0yPio6H6.hlLReoMgmoV, double_1);
			if (j == ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M)
			{
				jDaCyi5UViW(scene, num24, sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q, double_2, sb2AuURegHBPg0yPio6H6.lbIRea3u8v7, sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q, double_1);
			}
			double num26 = Math.Max(20.0, circularColumnGroupModel_0.StirrupOffset);
			double qGPRe44Hs = sb2AuURegHBPg0yPio6H6.qGPRe44Hs47;
			double double_4 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV + num26;
			double double_5 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC - num26;
			double num27 = IghCyshghRP(circularColumnGroupModel_0, sb2AuURegHBPg0yPio6H6);
			string text = (sb2AuURegHBPg0yPio6H6.XBxRepBTMGV ?? "D8").Replace("D", "Ø").Replace("d", "Ø");
			if (!text.StartsWith("Ø", StringComparison.Ordinal))
			{
				text = "Ø" + text;
			}
			string text2 = ((!sb2AuURegHBPg0yPio6H6.w3uRlsw1Gun) ? $"{text}a{sb2AuURegHBPg0yPio6H6.SpacingSupportMm:0}" : $"{text}a{sb2AuURegHBPg0yPio6H6.SpacingSupportMm:0}(xoắn)");
			string text3 = $"{text}a{sb2AuURegHBPg0yPio6H6.AgnRlnBR9QL:0}";
			if (sb2AuURegHBPg0yPio6H6.w3uRlsw1Gun || sb2AuURegHBPg0yPio6H6.QbpRlVqF0RH == StirrupDistributionType.Uniform)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = num22,
					Y1 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV,
					X2 = num22,
					Y2 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC,
					N0AsmoeEyRh = num6,
					Orientation = "V",
					Layer = "HT_dim",
					Text = text2
				});
			}
			else if (sb2AuURegHBPg0yPio6H6.QbpRlVqF0RH != StirrupDistributionType.TwoZone)
			{
				double num28 = Math.Min(sb2AuURegHBPg0yPio6H6.hlLReoMgmoV + num27, sb2AuURegHBPg0yPio6H6.hlLReoMgmoV + 0.4 * qGPRe44Hs);
				double num29 = Math.Max(sb2AuURegHBPg0yPio6H6.tlGReAcBlYC - num27, sb2AuURegHBPg0yPio6H6.tlGReAcBlYC - 0.4 * qGPRe44Hs);
				scene.Dims.Add(new SceneDimension
				{
					X1 = num22,
					Y1 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV,
					X2 = num22,
					Y2 = num28,
					N0AsmoeEyRh = num6,
					Orientation = "V",
					Layer = "HT_dim",
					Text = text2
				});
				if (!(num29 - num28 <= 120.0))
				{
					scene.Dims.Add(new SceneDimension
					{
						X1 = num22,
						Y1 = num28,
						X2 = num22,
						Y2 = num29,
						N0AsmoeEyRh = num6,
						Orientation = "V",
						Layer = "HT_dim",
						Text = text3
					});
				}
				scene.Dims.Add(new SceneDimension
				{
					X1 = num22,
					Y1 = num29,
					X2 = num22,
					Y2 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC,
					N0AsmoeEyRh = num6,
					Orientation = "V",
					Layer = "HT_dim",
					Text = text2
				});
			}
			else
			{
				double num30 = Math.Min(sb2AuURegHBPg0yPio6H6.tlGReAcBlYC, sb2AuURegHBPg0yPio6H6.hlLReoMgmoV + num27);
				if (!(num30 - sb2AuURegHBPg0yPio6H6.hlLReoMgmoV <= 100.0))
				{
					scene.Dims.Add(new SceneDimension
					{
						X1 = num22,
						Y1 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV,
						X2 = num22,
						Y2 = num30,
						N0AsmoeEyRh = num6,
						Orientation = "V",
						Layer = "HT_dim",
						Text = text2
					});
				}
				if (sb2AuURegHBPg0yPio6H6.tlGReAcBlYC - num30 > 100.0)
				{
					scene.Dims.Add(new SceneDimension
					{
						X1 = num22,
						Y1 = num30,
						X2 = num22,
						Y2 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC,
						N0AsmoeEyRh = num6,
						Orientation = "V",
						Layer = "HT_dim",
						Text = text3
					});
				}
			}
			if (circularColumnGroupModel_0.EnableBeamJointStirrups & flag2)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = num24,
					Y1 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC,
					X2 = num24,
					Y2 = sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q,
					N0AsmoeEyRh = num6,
					Orientation = "V",
					Layer = "HT_dim",
					Text = text2
				});
			}
			scene.Dims.Add(new SceneDimension
			{
				X1 = num22,
				Y1 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV,
				X2 = num22,
				Y2 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC,
				N0AsmoeEyRh = num7,
				Orientation = "V",
				Layer = "HT_dim",
				Text = $"{qGPRe44Hs:0}"
			});
			if (flag2)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = num24,
					Y1 = sb2AuURegHBPg0yPio6H6.tlGReAcBlYC,
					X2 = num24,
					Y2 = sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q,
					N0AsmoeEyRh = num7,
					Orientation = "V",
					Layer = "HT_dim",
					Text = $"{sb2AuURegHBPg0yPio6H6.h6eReEEBOBr:0}"
				});
			}
			scene.Dims.Add(new SceneDimension
			{
				X1 = num24,
				Y1 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV,
				X2 = num24,
				Y2 = sb2AuURegHBPg0yPio6H6.SX7Rek4xW9Q,
				N0AsmoeEyRh = num8,
				Orientation = "V",
				Layer = "HT_dim",
				Text = $"{sb2AuURegHBPg0yPio6H6.HeightMm:0}"
			});
			xYfCIbXweW4(scene, circularColumnGroupModel_0, list_0, list_3, j, object_1, double_0, double_1);
			int int_2 = ((list_2 != null && j < list_2.Count && list_2[j].Db9RlvOxgW9 > 0) ? list_2[j].Db9RlvOxgW9 : HWbCynPVmZW(list_1, j));
			dlVCIBwuKmX(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, (string)(object)sb2AuURegHBPg0yPio6H6, double_0, double_4, double_5, num6, int_2, double_1);
			double double_6 = sb2AuURegHBPg0yPio6H6.hlLReoMgmoV + 0.55 * qGPRe44Hs;
			p7PCIDEalQB(scene, num22, num23, double_6, array[j], double_1);
		}
		if (flag)
		{
			double num31 = 0.5 * sb2AuURegHBPg0yPio6H2.DiameterMm;
			scene.Dims.Add(new SceneDimension
			{
				X1 = double_0 - num31,
				Y1 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q,
				X2 = double_0 + num31,
				Y2 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q,
				N0AsmoeEyRh = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 3.2 * double_1,
				Orientation = "H",
				Layer = "HT_dim",
				Text = $"D{sb2AuURegHBPg0yPio6H2.DiameterMm:0}"
			});
		}
	}

	private static void p7PCIDEalQB(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, int int_0, double double_3)
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		string text = int_0.ToString(CultureInfo.InvariantCulture);
		for (int i = 0; i < 2; i++)
		{
			double num = ((i != 0) ? 1.0 : (-1.0));
			double num2 = ((i == 0) ? double_0 : double_1) + num * 0.9 * double_3;
			double num3 = num2 + num * 5.0 * double_3;
			double num4 = num3 - num * 0.95 * double_3;
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = num2,
				Y1 = double_2,
				X2 = num3,
				Y2 = double_2,
				Layer = "HT_Name",
				Symbol = true
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = num2,
				Y1 = double_2 + 0.16 * double_3,
				X2 = num3,
				Y2 = double_2 + 0.16 * double_3,
				Layer = "HT_Name",
				Symbol = true
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = num4,
				Y1 = double_2 - 3.2 * double_3,
				X2 = num4,
				Y2 = double_2,
				Layer = "HT_net manh",
				Symbol = true
			});
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_Name",
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(num4, double_2),
					new Point(num4 - 0.52 * double_3, double_2 - 1.45 * double_3),
					new Point(num4 + 0.52 * double_3, double_2 - 1.45 * double_3)
				}
			});
			double x = 0.5 * (num2 + (num4 - num * 0.55 * double_3));
			drawingScene_0.Texts.Add(new SceneText
			{
				X = x,
				Y = double_2 - 1.85 * double_3,
				Text = text,
				Height = 2.0 * double_3,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
	}

	private static void xYfCIbXweW4(DrawingScene drawingScene_0, CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, List<jhV4CORlGuX8x9rOfr14> list_1, int int_0, object object_1, double double_0, double double_1)
	{
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = list_0[int_0];
		jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr15 = list_1[int_0];
		double blCRlwvSKEP = jhV4CORlGuX8x9rOfr15.blCRlwvSKEP;
		int num = Math.Max(4, sb2AuURegHBPg0yPio6H2.zOfRedxEb7f);
		bool isDowel = sb2AuURegHBPg0yPio6H2.IsDowel;
		double num2 = Math.Max(150.0, circularColumnGroupModel_0.FoundationHeight);
		double num3 = ((!((int_0 == 0) & isDowel)) ? sb2AuURegHBPg0yPio6H2.hlLReoMgmoV : (sb2AuURegHBPg0yPio6H2.hlLReoMgmoV - Math.Max(100.0, num2 - sb2AuURegHBPg0yPio6H2.CoverMm)));
		double num4;
		if (jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L)
		{
			num4 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - Math.Max(20.0, sb2AuURegHBPg0yPio6H2.CoverMm);
		}
		else if (jhV4CORlGuX8x9rOfr15.jDmRMVxPrsB)
		{
			num4 = jhV4CORlGuX8x9rOfr15.jFaRMH3PJMT;
		}
		else
		{
			num4 = ((int_0 == list_0.Count - 1 && sb2AuURegHBPg0yPio6H2.HasTopAnchor) ? (sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q - Math.Max(20.0, sb2AuURegHBPg0yPio6H2.CoverMm)) : sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q);
		}
		double num5 = XHxCIReIo42(sb2AuURegHBPg0yPio6H2.DiameterMm, double_1) - 45.0;
		double num6 = ((circularColumnGroupModel_0.DowelHorizontalBend <= 1.0) ? 0.0 : Math.Max(90.0, Math.Min(circularColumnGroupModel_0.DowelHorizontalBend, Math.Max(90.0, num5 - blCRlwvSKEP))));
		double num7 = ((!circularColumnGroupModel_0.ReverseFoundationDowelBend) ? (-1.0) : 1.0);
		for (int i = 0; i < num; i++)
		{
			double num8 = Math.PI * 2.0 * (double)i / (double)num;
			double num9 = Math.Cos(num8);
			if (!(Math.Sin(num8) >= -0.05))
			{
				continue;
			}
			double num10 = double_0 + blCRlwvSKEP * num9;
			double y = num3;
			if ((jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 || jhV4CORlGuX8x9rOfr15.oKRRlANEdJ3) && !(Math.Abs(num9) <= 0.7) && jhV4CORlGuX8x9rOfr15.CxkRl4WdLjk > 1.0 && jhV4CORlGuX8x9rOfr15.vAXRloNPptR > 1.0)
			{
				double num11 = ((jhV4CORlGuX8x9rOfr15.tvwRl6pigUL && i % 2 == 1) ? jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj : jhV4CORlGuX8x9rOfr15.AUjRluHlHDa);
				double num12 = num11 + jhV4CORlGuX8x9rOfr15.aavRl0IwUnF;
				double num13 = Math.Min(jhV4CORlGuX8x9rOfr15.CxkRl4WdLjk, 0.35 * blCRlwvSKEP);
				double num14 = Math.Max(4.0, circularColumnGroupModel_0.SpliceCrankSlope);
				double num15 = num13 * num14;
				double num16 = num12 + num15;
				if (num16 < num4 - 20.0)
				{
					if (int_0 != 0 || !jhV4CORlGuX8x9rOfr15.JIhRlyGHTMK)
					{
						if (int_0 > ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 && !jhV4CORlGuX8x9rOfr15.oKRRlANEdJ3)
						{
							drawingScene_0.Lines.Add(new SceneLine
							{
								X1 = num10,
								Y1 = sb2AuURegHBPg0yPio6H2.hlLReoMgmoV,
								X2 = num10,
								Y2 = num12,
								Layer = "HT_thep chu"
							});
						}
					}
					else
					{
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = num10,
							Y1 = num3,
							X2 = num10,
							Y2 = num12,
							Layer = "HT_thep chu"
						});
					}
					double num17 = ((num9 < 0.0) ? 1.0 : (-1.0));
					double num18 = num10 + num17 * num13;
					drawingScene_0.Polys.Add(new ScenePolyline
					{
						kjdsmf7ri0R = false,
						Layer = "HT_thep chu",
						gl8sm2foyLO = new List<Point>
						{
							new Point(num18, num11),
							new Point(num18, num12),
							new Point(num10, num16)
						}
					});
					y = num16;
				}
			}
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = num10,
				Y1 = y,
				X2 = num10,
				Y2 = num4,
				Layer = "HT_thep chu"
			});
			if (((int_0 == 0) & isDowel) && num6 > 1.0 && Math.Abs(num9) > 0.35)
			{
				double num19 = ((num9 < 0.0) ? (-1.0) : 1.0) * num7;
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = num10,
					Y1 = num3,
					X2 = num10 + num19 * num6,
					Y2 = num3,
					Layer = "HT_thep chu"
				});
			}
			if (!jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L)
			{
				if (!jhV4CORlGuX8x9rOfr15.jDmRMVxPrsB)
				{
					if (int_0 != list_0.Count - 1 || !sb2AuURegHBPg0yPio6H2.HasTopAnchor || !(Math.Abs(num9) > 0.35))
					{
						if (int_0 == ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && !((orPbNORlL1OobDymtMVY)object_1).rwQRlMfkb41 && ((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC > sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 20.0)
						{
							double val = ((jhV4CORlGuX8x9rOfr15.tvwRl6pigUL && i % 2 == 1) ? jhV4CORlGuX8x9rOfr15.uImRlOoX5io : jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq);
							double num20 = Math.Min(((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC - 20.0, val);
							if (num20 > sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 10.0)
							{
								drawingScene_0.Lines.Add(new SceneLine
								{
									X1 = num10,
									Y1 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q,
									X2 = num10,
									Y2 = num20,
									Layer = "HT_thep chu"
								});
							}
						}
					}
					else
					{
						double num21 = ((num9 < 0.0) ? 1.0 : (-1.0));
						double num22 = Math.Min(circularColumnGroupModel_0.TopAnchorLength, blCRlwvSKEP * 0.85);
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = num10,
							Y1 = num4,
							X2 = num10 + num21 * num22,
							Y2 = num4,
							Layer = "HT_thep chu"
						});
					}
				}
				else
				{
					double num23 = double_0 + jhV4CORlGuX8x9rOfr15.MODRlQCVVCy * num9;
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num10,
						Y1 = num4,
						X2 = num23,
						Y2 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q,
						Layer = "HT_thep chu"
					});
					if (int_0 == ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && !((orPbNORlL1OobDymtMVY)object_1).rwQRlMfkb41 && ((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC > sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q + 20.0)
					{
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = num23,
							Y1 = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q,
							X2 = num23,
							Y2 = Math.Min(((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC - 20.0, jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq),
							Layer = "HT_thep chu"
						});
					}
				}
			}
			else if (Math.Abs(num9) > 0.35 && jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq > 1.0)
			{
				double num24 = ((num9 < 0.0) ? 1.0 : (-1.0));
				double num25 = Math.Min(jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq, blCRlwvSKEP * 0.85);
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = num10,
					Y1 = num4,
					X2 = num10 + num24 * num25,
					Y2 = num4,
					Layer = "HT_thep chu"
				});
			}
		}
		if (!jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L || int_0 + 1 >= list_0.Count)
		{
			return;
		}
		sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H3 = list_0[int_0 + 1];
		int num26 = Math.Max(4, sb2AuURegHBPg0yPio6H3.zOfRedxEb7f);
		double mODRlQCVVCy = jhV4CORlGuX8x9rOfr15.MODRlQCVVCy;
		for (int j = 0; j < num26; j++)
		{
			double num27 = Math.PI * 2.0 * (double)j / (double)num26;
			double num28 = Math.Cos(num27);
			if (Math.Sin(num27) >= -0.05)
			{
				double num29 = double_0 + mODRlQCVVCy * num28;
				double val2 = ((jhV4CORlGuX8x9rOfr15.mU7RlYRBnUx > 0 && j % 2 == 1) ? jhV4CORlGuX8x9rOfr15.OcZRltIToHD : jhV4CORlGuX8x9rOfr15.LYuRlp0ag6b);
				double y2 = ((int_0 >= ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M) ? Math.Min(((orPbNORlL1OobDymtMVY)object_1).X12RlxJ8jVC - 20.0, val2) : Math.Min(sb2AuURegHBPg0yPio6H3.SX7Rek4xW9Q - 40.0, val2));
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = num29,
					Y1 = jhV4CORlGuX8x9rOfr15.FbvRldyN7uf,
					X2 = num29,
					Y2 = y2,
					Layer = "HT_thep chu"
				});
			}
		}
	}

	private static void KNLCIvYvajq(DrawingScene drawingScene_0, List<sb2AuURegHBPg0yPio6H> list_0, List<jhV4CORlGuX8x9rOfr14> list_1, int int_0, object object_1, double double_0, double double_1)
	{
		if (int_0 < 0 || int_0 >= list_0.Count || int_0 >= list_1.Count)
		{
			return;
		}
		sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = list_0[int_0];
		jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr15 = list_1[int_0];
		int pALRliJaKM = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0;
		if (pALRliJaKM < 0 || pALRliJaKM >= list_0.Count)
		{
			return;
		}
		sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H3 = list_0[pALRliJaKM];
		double blCRlwvSKEP = jhV4CORlGuX8x9rOfr15.blCRlwvSKEP;
		double num = ((orPbNORlL1OobDymtMVY)object_1).FHrRl96Mef7 + 15.0;
		double sX7Rek4xW9Q = sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q;
		int num2 = Math.Max(4, sb2AuURegHBPg0yPio6H2.zOfRedxEb7f);
		for (int i = 0; i < num2; i++)
		{
			double num3 = Math.PI * 2.0 * (double)i / (double)num2;
			double num4 = Math.Cos(num3);
			if (!(Math.Sin(num3) >= -0.05))
			{
				continue;
			}
			double num5 = double_0 + blCRlwvSKEP * num4;
			if (!jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L)
			{
				if (!jhV4CORlGuX8x9rOfr15.jDmRMVxPrsB)
				{
					double val = ((jhV4CORlGuX8x9rOfr15.tvwRl6pigUL && i % 2 == 1) ? jhV4CORlGuX8x9rOfr15.uImRlOoX5io : jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq);
					double num6 = Math.Min(sb2AuURegHBPg0yPio6H3.SX7Rek4xW9Q - 40.0, val);
					if (num6 > num + 10.0)
					{
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = num5,
							Y1 = num,
							X2 = num5,
							Y2 = num6,
							Layer = "HT_thep chu"
						});
					}
					continue;
				}
				double num7 = Math.Max(num + 15.0, jhV4CORlGuX8x9rOfr15.jFaRMH3PJMT);
				double num8 = double_0 + jhV4CORlGuX8x9rOfr15.MODRlQCVVCy * num4;
				double val2 = ((jhV4CORlGuX8x9rOfr15.tvwRl6pigUL && i % 2 == 1) ? jhV4CORlGuX8x9rOfr15.uImRlOoX5io : jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq);
				double num9 = Math.Min(sb2AuURegHBPg0yPio6H3.SX7Rek4xW9Q - 40.0, val2);
				if (!(num7 <= num + 5.0))
				{
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num5,
						Y1 = num,
						X2 = num5,
						Y2 = num7,
						Layer = "HT_thep chu"
					});
				}
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = num5,
					Y1 = num7,
					X2 = num8,
					Y2 = sX7Rek4xW9Q,
					Layer = "HT_thep chu"
				});
				if (num9 > sX7Rek4xW9Q + 10.0)
				{
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num8,
						Y1 = sX7Rek4xW9Q,
						X2 = num8,
						Y2 = num9,
						Layer = "HT_thep chu"
					});
				}
				continue;
			}
			double num10 = sX7Rek4xW9Q - Math.Max(20.0, sb2AuURegHBPg0yPio6H2.CoverMm);
			if (num10 > num + 10.0)
			{
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = num5,
					Y1 = num,
					X2 = num5,
					Y2 = num10,
					Layer = "HT_thep chu"
				});
				if (Math.Abs(num4) > 0.35 && jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq > 1.0)
				{
					double num11 = ((num4 < 0.0) ? 1.0 : (-1.0));
					double num12 = Math.Min(jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq, blCRlwvSKEP * 0.85);
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num5,
						Y1 = num10,
						X2 = num5 + num11 * num12,
						Y2 = num10,
						Layer = "HT_thep chu"
					});
				}
			}
		}
		if (!jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L)
		{
			return;
		}
		int num13 = Math.Max(4, sb2AuURegHBPg0yPio6H3.zOfRedxEb7f);
		double mODRlQCVVCy = jhV4CORlGuX8x9rOfr15.MODRlQCVVCy;
		for (int j = 0; j < num13; j++)
		{
			double num14 = Math.PI * 2.0 * (double)j / (double)num13;
			double num15 = Math.Cos(num14);
			if (Math.Sin(num14) >= -0.05)
			{
				double num16 = double_0 + mODRlQCVVCy * num15;
				double num17 = Math.Max(num, jhV4CORlGuX8x9rOfr15.FbvRldyN7uf);
				double val3 = ((jhV4CORlGuX8x9rOfr15.mU7RlYRBnUx > 0 && j % 2 == 1) ? jhV4CORlGuX8x9rOfr15.OcZRltIToHD : jhV4CORlGuX8x9rOfr15.LYuRlp0ag6b);
				double num18 = Math.Min(sb2AuURegHBPg0yPio6H3.SX7Rek4xW9Q - 40.0, val3);
				if (num18 > num17 + 10.0)
				{
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num16,
						Y1 = num17,
						X2 = num16,
						Y2 = num18,
						Layer = "HT_thep chu"
					});
				}
			}
		}
	}

	private static void dlVCIBwuKmX(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, CircularColumnGroupModel circularColumnGroupModel_0, string string_0, double double_0, double double_1, double double_2, double double_3, int int_0, double double_4)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = k1atJNRe2geu7nSjwk64_0.Scene;
		double num = Math.Max(25.0, 0.5 * ((sb2AuURegHBPg0yPio6H)(object)string_0).DiameterMm - ((sb2AuURegHBPg0yPio6H)(object)string_0).CoverMm + 0.5 * ((sb2AuURegHBPg0yPio6H)(object)string_0).KxqRettE8IL);
		double num2 = double_0 - num;
		double num3 = double_0 + num;
		double num4 = Math.Max(40.0, 1.15 * double_4);
		if (((sb2AuURegHBPg0yPio6H)(object)string_0).w3uRlsw1Gun)
		{
			double num5 = Math.Max(Math.Max(30.0, ((sb2AuURegHBPg0yPio6H)(object)string_0).SpacingSupportMm), num4);
			int num6 = Math.Max(0, circularColumnGroupModel_0.SpiralBaseFinishingTurns);
			int num7 = Math.Max(0, circularColumnGroupModel_0.SpiralTopFinishingTurns);
			List<Point> list = new List<Point>();
			double num8 = double_1;
			for (int i = 0; i < num6; i++)
			{
				list.Add(new Point(num2, num8));
				list.Add(new Point(num3, num8));
				num8 += Math.Min(35.0, 0.35 * num5);
			}
			bool flag = false;
			while (num8 + num5 * 0.5 < double_2 - (double)num7 * 25.0)
			{
				list.Add(new Point(flag ? num3 : num2, num8));
				num8 += num5 * 0.5;
				flag = !flag;
				list.Add(new Point(flag ? num3 : num2, num8));
			}
			for (int j = 0; j < num7; j++)
			{
				list.Add(new Point(num2, num8));
				list.Add(new Point(num3, num8));
				num8 += Math.Min(35.0, 0.35 * num5);
			}
			if (list.Count >= 2)
			{
				scene.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					gl8sm2foyLO = list,
					Layer = "HT_thep dai"
				});
			}
		}
		else
		{
			List<double> list2 = lMKCyHx58rg(circularColumnGroupModel_0, string_0, double_1, double_2);
			double num9 = double.NegativeInfinity;
			for (int k = 0; k < list2.Count; k++)
			{
				double num10 = list2[k];
				if (k == 0 || k == list2.Count - 1 || num10 - num9 >= num4)
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = num2,
						Y1 = num10,
						X2 = num3,
						Y2 = num10,
						Layer = "HT_thep dai"
					});
					num9 = num10;
				}
			}
			double num11 = Math.Max(20.0, circularColumnGroupModel_0.StirrupOffset);
			if (circularColumnGroupModel_0.EnableBeamJointStirrups && ((sb2AuURegHBPg0yPio6H)(object)string_0).h6eReEEBOBr > 2.0 * num11 + 20.0)
			{
				double double_5 = ((sb2AuURegHBPg0yPio6H)(object)string_0).tlGReAcBlYC + num11;
				double double_6 = ((sb2AuURegHBPg0yPio6H)(object)string_0).SX7Rek4xW9Q - num11;
				List<double> list3 = new List<double>();
				l3oCyUYYpUQ(list3, double_5, double_6, Math.Max(num4, ((sb2AuURegHBPg0yPio6H)(object)string_0).SpacingSupportMm));
				foreach (double item in list3)
				{
					scene.Lines.Add(new SceneLine
					{
						X1 = num2,
						Y1 = item,
						X2 = num3,
						Y2 = item,
						Layer = "HT_thep dai"
					});
				}
			}
		}
		string text;
		if (((sb2AuURegHBPg0yPio6H)(object)string_0).w3uRlsw1Gun)
		{
			text = $"{((sb2AuURegHBPg0yPio6H)(object)string_0).XBxRepBTMGV}a{((sb2AuURegHBPg0yPio6H)(object)string_0).SpacingSupportMm:0}(xoắn)";
		}
		else
		{
			text = ((((sb2AuURegHBPg0yPio6H)(object)string_0).QbpRlVqF0RH == StirrupDistributionType.Uniform) ? $"{((sb2AuURegHBPg0yPio6H)(object)string_0).XBxRepBTMGV}a{((sb2AuURegHBPg0yPio6H)(object)string_0).SpacingSupportMm:0}" : $"{((sb2AuURegHBPg0yPio6H)(object)string_0).XBxRepBTMGV}a{((sb2AuURegHBPg0yPio6H)(object)string_0).SpacingSupportMm:0}/{((sb2AuURegHBPg0yPio6H)(object)string_0).AgnRlnBR9QL:0}");
		}
		if (int_0 > 0)
		{
			double num12 = 0.5 * (((sb2AuURegHBPg0yPio6H)(object)string_0).hlLReoMgmoV + ((sb2AuURegHBPg0yPio6H)(object)string_0).tlGReAcBlYC);
			k1atJNRe2geu7nSjwk64_0.McdAnchors[int_0] = new Point(double_3, num12);
			k1atJNRe2geu7nSjwk64_0.RebarHits.Add(new CircularColumnBarHitInfo
			{
				BarMark = int_0,
				Description = text + " (" + ((sb2AuURegHBPg0yPio6H)(object)string_0).LevelName + ")",
				BoundsScene = new Rect(double_3 - 3.2 * double_4, ((sb2AuURegHBPg0yPio6H)(object)string_0).hlLReoMgmoV, num3 - double_3 + 3.6 * double_4, Math.Max(4.0 * double_4, ((sb2AuURegHBPg0yPio6H)(object)string_0).qGPRe44Hs47))
			});
		}
	}

	private static double zmBCIGpY3Oj(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, object object_1, List<CircularColumnBbsItem> list_1, List<zWfH01RlTNyaqNhgHUQX> list_2, double double_0, double double_1, int int_0)
	{
		DrawingScene c2ORMRoXOw5 = k1atJNRe2geu7nSjwk64_0.Scene;
		List<jhV4CORlGuX8x9rOfr14> list = Kh8CIx5k0AM(circularColumnGroupModel_0, list_0, int_0);
		bool flag = list.Any((jhV4CORlGuX8x9rOfr14 p) => p.tvwRl6pigUL || p.mU7RlYRBnUx > 0);
		bool flag2 = false;
		for (int num = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0; num <= ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && num < list.Count; num++)
		{
			if (list[num].I3ARMU06dPp > 0)
			{
				flag2 = true;
				break;
			}
		}
		double z6HRMZqp79A = 0.65 * double_1;
		double tlvRMTqy153 = ((!circularColumnGroupModel_0.ReverseFoundationDowelBend) ? 1.0 : (-1.0));
		double YKrRM34iJ4d = Math.Max(2.4 * double_1, 180.0);
		double[] wieRMxKVVAX = new double[list.Count];
		for (int num2 = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0; num2 < ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && num2 + 1 < list.Count; num2++)
		{
			double num3 = list[num2].MODRlQCVVCy - list[num2].blCRlwvSKEP;
			if (!list[num2].jDmRMVxPrsB && (!list[num2].YPbRlkkhr5L || !(Math.Abs(num3) > 1.0)))
			{
				wieRMxKVVAX[num2 + 1] = wieRMxKVVAX[num2];
				continue;
			}
			double num4;
			if (list[num2].jDmRMVxPrsB)
			{
				num4 = ((num3 >= 0.0) ? list[num2].hh3RMne6A7B : (0.0 - list[num2].hh3RMne6A7B));
			}
			else
			{
				num4 = num3;
			}
			wieRMxKVVAX[num2 + 1] = wieRMxKVVAX[num2] + num4;
		}
		double num5 = 0.0;
		double num6 = 0.0;
		for (int num7 = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0; num7 <= ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && num7 < list.Count; num7++)
		{
			if (!(wieRMxKVVAX[num7] >= num5))
			{
				num5 = wieRMxKVVAX[num7];
			}
			if (!(wieRMxKVVAX[num7] <= num6))
			{
				num6 = wieRMxKVVAX[num7];
			}
		}
		double num8 = Math.Max(0.0, 0.0 - num5);
		double BLkRMcy9AjN = double_0 + 3.8 * double_1 + num8;
		double oHNRMPjkmpI = ((!flag) ? BLkRMcy9AjN : (BLkRMcy9AjN + 10.6 * double_1));
		double num9 = oHNRMPjkmpI + 8.0 * double_1;
		double nN9RMJ8SM14 = double_0;
		double result = ((!flag2) ? oHNRMPjkmpI : num9) + Math.Max(0.0, num6) + 8.4 * double_1;
		for (int num10 = ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0; num10 <= ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && num10 < list.Count; num10++)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = list_0[num10];
			jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr15 = list[num10];
			zWfH01RlTNyaqNhgHUQX zWfH01RlTNyaqNhgHUQX2 = ((list_2 != null && num10 < list_2.Count) ? list_2[num10] : null);
			double num11 = wieRMxKVVAX[num10];
			double double_2 = ((!jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2) ? 0.0 : jhV4CORlGuX8x9rOfr15.CxkRl4WdLjk);
			double double_3 = ((!jhV4CORlGuX8x9rOfr15.jDmRMVxPrsB) ? 0.0 : (((jhV4CORlGuX8x9rOfr15.MODRlQCVVCy >= jhV4CORlGuX8x9rOfr15.blCRlwvSKEP) ? 1.0 : (-1.0)) * jhV4CORlGuX8x9rOfr15.hh3RMne6A7B));
			if (num10 == 0 && jhV4CORlGuX8x9rOfr15.JIhRlyGHTMK && ((orPbNORlL1OobDymtMVY)object_1).otBRllj4qrP)
			{
				bool flag3;
				int num12 = ((!(flag3 = jhV4CORlGuX8x9rOfr15.RiYRl8cW614 > jhV4CORlGuX8x9rOfr15.RakRlWQraga + 10.0)) ? sb2AuURegHBPg0yPio6H2.zOfRedxEb7f : ((sb2AuURegHBPg0yPio6H2.zOfRedxEb7f + 1) / 2));
				int num13 = (flag3 ? Math.Max(0, sb2AuURegHBPg0yPio6H2.zOfRedxEb7f - num12) : 0);
				int int_1 = ((zWfH01RlTNyaqNhgHUQX2 != null && zWfH01RlTNyaqNhgHUQX2.QJLRl3Jjw7t > 0) ? zWfH01RlTNyaqNhgHUQX2.QJLRl3Jjw7t : fnrCyV6merl(list_1, 0, bool_0: true, "D1"));
				kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, BLkRMcy9AjN + num11, jhV4CORlGuX8x9rOfr15.QgPRlSXegEq, jhV4CORlGuX8x9rOfr15.RakRlWQraga, jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV, 0.0, bool_0: false, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_1, $"{num12}{sb2AuURegHBPg0yPio6H2.s2dReFoo4aR}", XFECyNZTxXL(jhV4CORlGuX8x9rOfr15.RakRlWQraga - jhV4CORlGuX8x9rOfr15.QgPRlSXegEq + jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV, int_0), double_1, 0.36);
				if (flag3 && num13 > 0)
				{
					int int_2 = ((zWfH01RlTNyaqNhgHUQX2 != null && zWfH01RlTNyaqNhgHUQX2.d11RlZF3BM6 > 0) ? zWfH01RlTNyaqNhgHUQX2.d11RlZF3BM6 : fnrCyV6merl(list_1, 0, bool_0: true, "D2"));
					kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, oHNRMPjkmpI + num11, jhV4CORlGuX8x9rOfr15.QgPRlSXegEq, jhV4CORlGuX8x9rOfr15.RiYRl8cW614, jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV, 0.0, bool_0: false, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_2, $"{num13}{sb2AuURegHBPg0yPio6H2.s2dReFoo4aR}", XFECyNZTxXL(jhV4CORlGuX8x9rOfr15.RiYRl8cW614 - jhV4CORlGuX8x9rOfr15.QgPRlSXegEq + jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV, int_0), double_1, 0.44);
				}
				F6OCIw2OL5L(c2ORMRoXOw5, BLkRMcy9AjN + num11, nN9RMJ8SM14, sb2AuURegHBPg0yPio6H2.hlLReoMgmoV, jhV4CORlGuX8x9rOfr15.aavRl0IwUnF, jhV4CORlGuX8x9rOfr15.TT2RlfJhSXG, flag3);
			}
			if (num10 == ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 && num10 > 0 && list[num10 - 1].YPbRlkkhr5L)
			{
				smuCy39w0Pd(list[num10 - 1], num10, ((orPbNORlL1OobDymtMVY)object_1).FHrRl96Mef7);
			}
			int int_3 = ((zWfH01RlTNyaqNhgHUQX2 != null && zWfH01RlTNyaqNhgHUQX2.sFaRlJdTdmD > 0) ? zWfH01RlTNyaqNhgHUQX2.sFaRlJdTdmD : fnrCyV6merl(list_1, num10, bool_0: false, "A"));
			Dn0CIoQRhgC(jhV4CORlGuX8x9rOfr15, bool_0: false, sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp, int_0, out var double_4);
			double num14 = ((!jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 && num10 % 2 == 1) ? (-0.65 * double_1) : 0.0);
			kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, BLkRMcy9AjN + num11 + num14, jhV4CORlGuX8x9rOfr15.AUjRluHlHDa, jhV4CORlGuX8x9rOfr15.xFvRl1gj5lq, jhV4CORlGuX8x9rOfr15.LRLRlqYI9Zy, jhV4CORlGuX8x9rOfr15.y8ZRlag4aqq, jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2, jhV4CORlGuX8x9rOfr15.aavRl0IwUnF, double_2, jhV4CORlGuX8x9rOfr15.vAXRloNPptR, double_3, jhV4CORlGuX8x9rOfr15.ktcRlhrydl8, jhV4CORlGuX8x9rOfr15.nhtRMsJFXGf, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_3, $"{jhV4CORlGuX8x9rOfr15.CCCRlrdTWMB}{sb2AuURegHBPg0yPio6H2.s2dReFoo4aR}", double_4, double_1, 0.44);
			if (jhV4CORlGuX8x9rOfr15.tvwRl6pigUL && jhV4CORlGuX8x9rOfr15.o2HRlXloL1K > 0)
			{
				int int_4 = ((zWfH01RlTNyaqNhgHUQX2 != null && zWfH01RlTNyaqNhgHUQX2.CEURlDNStiJ > 0) ? zWfH01RlTNyaqNhgHUQX2.CEURlDNStiJ : fnrCyV6merl(list_1, num10, bool_0: false, "B"));
				Dn0CIoQRhgC(jhV4CORlGuX8x9rOfr15, bool_0: true, sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp, int_0, out var double_5);
				double num15 = ((!jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2 && num10 % 2 == 1) ? (-0.65 * double_1) : 0.0);
				kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, oHNRMPjkmpI + num11 + num15, jhV4CORlGuX8x9rOfr15.J7KRl7iwPlj, jhV4CORlGuX8x9rOfr15.uImRlOoX5io, jhV4CORlGuX8x9rOfr15.wcjRlg8MYaK, jhV4CORlGuX8x9rOfr15.nP3RlKNLbJi, jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2, jhV4CORlGuX8x9rOfr15.aavRl0IwUnF, double_2, jhV4CORlGuX8x9rOfr15.vAXRloNPptR, double_3, jhV4CORlGuX8x9rOfr15.ktcRlhrydl8, jhV4CORlGuX8x9rOfr15.nhtRMsJFXGf, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_4, $"{jhV4CORlGuX8x9rOfr15.o2HRlXloL1K}{sb2AuURegHBPg0yPio6H2.s2dReFoo4aR}", double_5, double_1, 0.58);
			}
			if (!jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L && jhV4CORlGuX8x9rOfr15.I3ARMU06dPp > 0)
			{
				int int_5 = ((zWfH01RlTNyaqNhgHUQX2 != null && zWfH01RlTNyaqNhgHUQX2.CEERlbBq4od > 0) ? zWfH01RlTNyaqNhgHUQX2.CEERlbBq4od : fnrCyV6merl(list_1, num10, bool_0: false, "C"));
				l2DCIkME9YM(jhV4CORlGuX8x9rOfr15, sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp, int_0, out var double_6);
				kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, num9 + num11, jhV4CORlGuX8x9rOfr15.FyRRMLDk2tG, jhV4CORlGuX8x9rOfr15.UVFRMCofBac, jhV4CORlGuX8x9rOfr15.LRLRlqYI9Zy, jhV4CORlGuX8x9rOfr15.lVdRMiSQxvj, jhV4CORlGuX8x9rOfr15.gnZRlEyT8N2, jhV4CORlGuX8x9rOfr15.aavRl0IwUnF, double_2, jhV4CORlGuX8x9rOfr15.vAXRloNPptR, 0.0, jhV4CORlGuX8x9rOfr15.ktcRlhrydl8, 0.0, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_5, $"{jhV4CORlGuX8x9rOfr15.I3ARMU06dPp}{sb2AuURegHBPg0yPio6H2.s2dReFoo4aR}", double_6, double_1, 0.48);
			}
			if (jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L && num10 < ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && num10 + 1 < list_0.Count)
			{
				smuCy39w0Pd(jhV4CORlGuX8x9rOfr15, num10 + 1, jhV4CORlGuX8x9rOfr15.FbvRldyN7uf);
			}
			if (num10 == ((orPbNORlL1OobDymtMVY)object_1).pALRliJaKM0 && num10 > 0 && !list[num10 - 1].YPbRlkkhr5L)
			{
				F6OCIw2OL5L(c2ORMRoXOw5, BLkRMcy9AjN + num11, nN9RMJ8SM14, sb2AuURegHBPg0yPio6H2.hlLReoMgmoV, jhV4CORlGuX8x9rOfr15.aavRl0IwUnF, jhV4CORlGuX8x9rOfr15.TT2RlfJhSXG, jhV4CORlGuX8x9rOfr15.tvwRl6pigUL);
			}
			if (num10 < ((orPbNORlL1OobDymtMVY)object_1).gjRRleFm52M && num10 < list_0.Count - 1 && !jhV4CORlGuX8x9rOfr15.YPbRlkkhr5L)
			{
				double num16 = ((num10 + 1 >= wieRMxKVVAX.Length) ? num11 : wieRMxKVVAX[num10 + 1]);
				F6OCIw2OL5L(c2ORMRoXOw5, BLkRMcy9AjN + num16, nN9RMJ8SM14, sb2AuURegHBPg0yPio6H2.SX7Rek4xW9Q, jhV4CORlGuX8x9rOfr15.VClRl2OrRGa, jhV4CORlGuX8x9rOfr15.uwdRlIp3IDR, jhV4CORlGuX8x9rOfr15.tvwRl6pigUL);
			}
		}
		return result;
		void smuCy39w0Pd(object obj, int num17, double val)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H3 = list_0[num17];
			zWfH01RlTNyaqNhgHUQX zWfH01RlTNyaqNhgHUQX3 = ((list_2 != null && num17 < list_2.Count) ? list_2[num17] : null);
			double num18 = ((num17 >= wieRMxKVVAX.Length) ? 0.0 : wieRMxKVVAX[num17]);
			double num19 = Math.Max(val, ((jhV4CORlGuX8x9rOfr14)obj).FbvRldyN7uf);
			double double_7 = XFECyNZTxXL(((jhV4CORlGuX8x9rOfr14)obj).LYuRlp0ag6b - ((jhV4CORlGuX8x9rOfr14)obj).FbvRldyN7uf, int_0);
			int int_6 = ((zWfH01RlTNyaqNhgHUQX3 == null || zWfH01RlTNyaqNhgHUQX3.DJxRlPNjig4 <= 0) ? fnrCyV6merl(list_1, num17, bool_0: true, "DT1") : zWfH01RlTNyaqNhgHUQX3.DJxRlPNjig4);
			kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, BLkRMcy9AjN + num18, num19, ((jhV4CORlGuX8x9rOfr14)obj).LYuRlp0ag6b, 0.0, 0.0, bool_0: false, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_6, $"{((jhV4CORlGuX8x9rOfr14)obj).vPyRlFcvPuT}{sb2AuURegHBPg0yPio6H3.s2dReFoo4aR}", double_7, double_1, 0.55);
			if (((jhV4CORlGuX8x9rOfr14)obj).mU7RlYRBnUx > 0)
			{
				double double_8 = XFECyNZTxXL(((jhV4CORlGuX8x9rOfr14)obj).OcZRltIToHD - ((jhV4CORlGuX8x9rOfr14)obj).FbvRldyN7uf, int_0);
				int int_7 = ((zWfH01RlTNyaqNhgHUQX3 == null || zWfH01RlTNyaqNhgHUQX3.FPjRlRCIXSY <= 0) ? fnrCyV6merl(list_1, num17, bool_0: true, "DT2") : zWfH01RlTNyaqNhgHUQX3.FPjRlRCIXSY);
				kjiCIhieJFN(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, oHNRMPjkmpI + num18, num19, ((jhV4CORlGuX8x9rOfr14)obj).OcZRltIToHD, 0.0, 0.0, bool_0: false, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, tlvRMTqy153, YKrRM34iJ4d, z6HRMZqp79A, int_7, $"{((jhV4CORlGuX8x9rOfr14)obj).mU7RlYRBnUx}{sb2AuURegHBPg0yPio6H3.s2dReFoo4aR}", double_8, double_1, 0.25);
			}
			if (((jhV4CORlGuX8x9rOfr14)obj).ktcRlhrydl8 - num19 > 60.0)
			{
				c2ORMRoXOw5.Dims.Add(new SceneDimension
				{
					X1 = BLkRMcy9AjN + num18,
					Y1 = num19,
					X2 = BLkRMcy9AjN + num18,
					Y2 = ((jhV4CORlGuX8x9rOfr14)obj).ktcRlhrydl8,
					N0AsmoeEyRh = nN9RMJ8SM14,
					Orientation = "V",
					Layer = "HT_dim",
					Text = $"{((jhV4CORlGuX8x9rOfr14)obj).VClRl2OrRGa:0}"
				});
			}
			F6OCIw2OL5L(c2ORMRoXOw5, BLkRMcy9AjN + num18, nN9RMJ8SM14, ((jhV4CORlGuX8x9rOfr14)obj).ktcRlhrydl8, ((jhV4CORlGuX8x9rOfr14)obj).VClRl2OrRGa, ((jhV4CORlGuX8x9rOfr14)obj).vpSRlzS8e2u, ((jhV4CORlGuX8x9rOfr14)obj).mU7RlYRBnUx > 0);
		}
	}

	private static void kjiCIhieJFN(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, CircularColumnGroupModel circularColumnGroupModel_0, double double_0, double double_1, double double_2, double double_3, double double_4, bool bool_0, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, int int_0, string string_0, double double_15, double double_16, double double_17)
	{
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = k1atJNRe2geu7nSjwk64_0.Scene;
		double num = double_0 + double_11;
		List<Point> list = new List<Point>();
		double num2 = ((!bool_0) ? 0.0 : Math.Max(1.0, double_7));
		if (double_3 <= 1.0)
		{
			if (bool_0)
			{
				double num3 = num - double_6;
				double num4 = Math.Min(double_2 - 80.0, double_1 + Math.Max(100.0, double_5));
				double num5 = Math.Min(double_2 - 20.0, num4 + num2);
				list.Add(new Point(num3, double_1));
				list.Add(new Point(num3, num4));
				list.Add(new Point(num, num5));
			}
			else
			{
				list.Add(new Point(num, double_1));
			}
		}
		else
		{
			double num6 = num + double_12 * double_13;
			list.Add(new Point(num6, double_1));
			list.Add(new Point(num, double_1));
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (num + num6),
				Y = double_1 - 1.95 * double_16,
				Text = $"{double_3:0}",
				Height = 2.0 * double_16,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
		double num7 = ((!bool_0) ? double_1 : Math.Min(double_2 - 120.0, double_1 + double_5 + num2));
		bool num8 = !(Math.Abs(double_8) <= 0.5) && double_4 <= 1.0 && double_9 > num7 + 60.0 && double_2 > double_9 - 1.0;
		double num9 = double_9;
		double num10 = num;
		if (num8)
		{
			double num11 = Math.Max(1.0, double_10);
			num9 = Math.Max(num7 + 20.0, double_9 - num11);
			num10 = num + double_8;
			list.Add(new Point(num, num9));
			list.Add(new Point(num10, double_9));
			if (!(double_2 <= double_9 + 1.0))
			{
				list.Add(new Point(num10, double_2));
			}
		}
		else
		{
			list.Add(new Point(num, double_2));
		}
		if (!(double_4 <= 1.0))
		{
			double num12 = Math.Min(2.0 * double_16, Math.Max(1.6 * double_16, double_4 * 0.4));
			double num13 = num - num12;
			list.Add(new Point(num13, double_2));
			scene.Texts.Add(new SceneText
			{
				X = 0.5 * (num + num13),
				Y = double_2 + 1.95 * double_16,
				Text = $"{double_4:0}",
				Height = 2.0 * double_16,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
		scene.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			gl8sm2foyLO = list,
			Layer = "HT_thep chu"
		});
		double double_18 = num7 + double_17 * Math.Max(100.0, double_2 - num7);
		double num14 = Math.Min(double_2 - 4.0 * double_16, num7 + 2.5 * double_16);
		double double_19 = Math.Max(num14, double_2 - 11.0 * double_16);
		double num15 = D4VCycLNd6Z(double_18, num14, double_19);
		double double_20 = num;
		if (num8)
		{
			if (num15 >= double_9)
			{
				double_20 = num10;
			}
			else if (num15 > num9 && double_9 > num9 + 1.0)
			{
				double num16 = (num15 - num9) / (double_9 - num9);
				double_20 = num + num16 * (num10 - num);
			}
		}
		xkZCIQboiEO(k1atJNRe2geu7nSjwk64_0, circularColumnGroupModel_0, double_20, num15, double_1, double_2, int_0, string_0, double_15, double_16);
	}

	private static void F6OCIw2OL5L(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, bool bool_0)
	{
		double num = double_2 + double_3;
		drawingScene_0.Dims.Add(new SceneDimension
		{
			X1 = double_0,
			Y1 = double_2,
			X2 = double_0,
			Y2 = num,
			N0AsmoeEyRh = double_1,
			Orientation = "V",
			Layer = "HT_dim",
			Text = $"{double_3:0}"
		});
		if (bool_0)
		{
			double num2 = num + Math.Max(0.0, double_4);
			if (!(double_4 <= 1.0))
			{
				drawingScene_0.Dims.Add(new SceneDimension
				{
					X1 = double_0,
					Y1 = num,
					X2 = double_0,
					Y2 = num2,
					N0AsmoeEyRh = double_1,
					Orientation = "V",
					Layer = "HT_dim",
					Text = $"{double_4:0}"
				});
			}
			double y = num2 + double_3;
			drawingScene_0.Dims.Add(new SceneDimension
			{
				X1 = double_0,
				Y1 = num2,
				X2 = double_0,
				Y2 = y,
				N0AsmoeEyRh = double_1,
				Orientation = "V",
				Layer = "HT_dim",
				Text = $"{double_3:0}"
			});
		}
	}

	private static void xkZCIQboiEO(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, CircularColumnGroupModel circularColumnGroupModel_0, double double_0, double double_1, double double_2, double double_3, int int_0, string string_0, double double_4, double double_5)
	{
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		if (circularColumnGroupModel_0.CustomTagOffsetsScene == null || !circularColumnGroupModel_0.CustomTagOffsetsScene.TryGetValue(int_0, out var value))
		{
			value = new Point(0.0, 0.0);
		}
		double num = 1.85 * double_5;
		double num2 = double_0 + 2.5 * double_5 + value.X;
		double num3 = double_1 + value.Y;
		k1atJNRe2geu7nSjwk64_0.Scene.Leaders.Add(new SceneLeader
		{
			gY6smd5Z7uL = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(num2 - num, num3)
			},
			Layer = "HT_net manh"
		});
		k1atJNRe2geu7nSjwk64_0.Scene.Circles.Add(new SceneCircle
		{
			CX = num2,
			CY = num3,
			R = num,
			Layer = "HT_net manh",
			Fill = "#1A1D24",
			Symbol = true
		});
		k1atJNRe2geu7nSjwk64_0.Scene.Texts.Add(new SceneText
		{
			X = num2,
			Y = num3,
			Text = int_0.ToString(),
			Height = 2.0 * double_5,
			Layer = "HT_text",
			Align = "CENTER"
		});
		k1atJNRe2geu7nSjwk64_0.Scene.Texts.Add(new SceneText
		{
			X = num2,
			Y = num3 + num + 0.9 * double_5,
			Text = $"{string_0} L={double_4:0}",
			Height = 2.0 * double_5,
			Layer = "HT_text",
			Align = "LEFT",
			omusmaMeFcL = 90.0
		});
		k1atJNRe2geu7nSjwk64_0.TagHandles.Add(new CircularColumnBarTagHitInfo
		{
			BarMark = int_0,
			HostMark = (circularColumnGroupModel_0.HostMark ?? "C1"),
			AnchorScene = new Point(double_0, double_1),
			HitBoxScene = new Rect(num2 - 1.8 * double_5, num3 - 1.8 * double_5, 3.6 * double_5, 15.0 * double_5)
		});
		k1atJNRe2geu7nSjwk64_0.McdAnchors[int_0] = new Point(double_0, double_1);
		CircularColumnBarHitInfo circularColumnBarHitInfo = k1atJNRe2geu7nSjwk64_0.RebarHits.FirstOrDefault((CircularColumnBarHitInfo h) => h.BarMark == int_0);
		if (circularColumnBarHitInfo == null)
		{
			circularColumnBarHitInfo = new CircularColumnBarHitInfo
			{
				BarMark = int_0,
				Description = $"{string_0} L={double_4:0}",
				BoundsScene = new Rect(double_0 - 1.6 * double_5, double_2, 5.2 * double_5, Math.Max(4.0 * double_5, double_3 - double_2))
			};
			k1atJNRe2geu7nSjwk64_0.RebarHits.Add(circularColumnBarHitInfo);
		}
		circularColumnBarHitInfo.CirclesScene.Add(Tuple.Create(num2, num3, num));
	}

	private static K1atJNRe2geu7nSjwk64 UL5CI61w3xg(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, List<CircularColumnBbsItem> list_1, List<zWfH01RlTNyaqNhgHUQX> list_2, double double_0, double double_1, double double_2, double double_3, bool bool_0)
	{
		K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk = new K1atJNRe2geu7nSjwk64();
		double num = double_0 / Math.Max(1.0, double_1);
		int int_ = Math.Max(1, circularColumnGroupModel_0.RoundingStepMm);
		List<jhV4CORlGuX8x9rOfr14> list = Kh8CIx5k0AM(circularColumnGroupModel_0, list_0, int_);
		int[] array = lcLCIPnUZAo(list_0, bool_0);
		List<(sb2AuURegHBPg0yPio6H, string)> list2 = new List<(sb2AuURegHBPg0yPio6H, string)>();
		if (bool_0)
		{
			List<List<sb2AuURegHBPg0yPio6H>> list3 = new List<List<sb2AuURegHBPg0yPio6H>>();
			foreach (sb2AuURegHBPg0yPio6H item2 in list_0)
			{
				string bm9RMBknyUt = Dm1CIrNMPow(item2);
				List<sb2AuURegHBPg0yPio6H> list4 = list3.FirstOrDefault((List<sb2AuURegHBPg0yPio6H> g) => Dm1CIrNMPow(g[0]) == bm9RMBknyUt);
				if (list4 == null)
				{
					list3.Add(new List<sb2AuURegHBPg0yPio6H> { item2 });
				}
				else
				{
					list4.Add(item2);
				}
			}
			for (int num2 = list3.Count - 1; num2 >= 0; num2--)
			{
				List<sb2AuURegHBPg0yPio6H> list5 = list3[num2];
				int value = array[list5[0].Index];
				string item = ((list5.Count != 1) ? $"MC {value}-{value}: {list5[0].LevelName}..{list5[list5.Count - 1].LevelName}".ToUpperInvariant() : $"MC {value}-{value}: {list5[0].LevelName.ToUpperInvariant()}");
				list2.Add((list5[0], item));
			}
		}
		else
		{
			for (int num3 = list_0.Count - 1; num3 >= 0; num3--)
			{
				int value2 = array[num3];
				list2.Add((list_0[num3], $"MC {value2}-{value2}: {list_0[num3].LevelName.ToUpperInvariant()}"));
			}
		}
		if (list2.Count != 0)
		{
			double num4 = list2.Max(((sb2AuURegHBPg0yPio6H Rep, string Title) c) => c.Rep.DiameterMm);
			double num5 = 5.4 * double_0;
			double num6 = 4.5 * double_0;
			double num7 = num4 * num;
			double num8 = Math.Max(52.0 * double_0, num7 + 28.0 * double_0);
			double num9 = Math.Max(23.5 * double_0, num7 + 17.5 * double_0);
			double num10 = num5 + num9 + 2.0 * num6;
			if (!(double_2 <= 40.0 * double_0) && num8 > double_2)
			{
				double num11 = Math.Max(8.0 * double_0, double_2 - 28.0 * double_0);
				double num12 = Math.Max(0.62, Math.Min(1.0, num11 / Math.Max(1.0, num7)));
				num *= num12;
				num7 = num4 * num;
				num8 = Math.Max(48.0 * double_0, num7 + 27.0 * double_0);
				num9 = Math.Max(22.0 * double_0, num7 + 16.5 * double_0);
				num10 = num5 + num9 + 2.0 * num6;
			}
			int num13 = ((double_2 < num8 * 2.04 || list2.Count <= 3) ? 1 : 2);
			int num14 = (list2.Count + num13 - 1) / num13;
			if (!((double)num14 * num10 + (double)Math.Max(0, num14 - 1) * 1.4 * double_0 <= double_3) && double_3 > 30.0 * double_0)
			{
				double num15 = (double)num14 * (num5 + 16.5 * double_0 + 2.0 * num6) + (double)Math.Max(0, num14 - 1) * 1.4 * double_0;
				double num16 = Math.Max(8.0 * double_0 * (double)num14, double_3 - num15) / (double)num14;
				double num17 = Math.Max(0.6, Math.Min(1.0, num16 / Math.Max(1.0, num7)));
				num *= num17;
				num7 = num4 * num;
				num8 = Math.Max(48.0 * double_0, num7 + 27.0 * double_0);
				num9 = Math.Max(21.5 * double_0, num7 + 16.2 * double_0);
				num10 = num5 + num9 + 2.0 * num6;
			}
			double num18 = 2.6 * double_0;
			double num19 = 1.4 * double_0;
			for (int num20 = 0; num20 < list2.Count; num20++)
			{
				int num21 = num20 / num14;
				int num22 = num20 % num14;
				double double_4 = (double)num21 * (num8 + num18);
				double double_5 = (double)(-num22) * (num10 + num19);
				int index = list2[num20].Item1.Index;
				jhV4CORlGuX8x9rOfr14 object_ = ((index >= 0 && index < list.Count) ? list[index] : null);
				zWfH01RlTNyaqNhgHUQX list_3 = ((list_2 != null && index >= 0 && index < list_2.Count) ? list_2[index] : null);
				AoNCIXwdkRW(k1atJNRe2geu7nSjwk, circularColumnGroupModel_0, list2[num20].Item1, list2[num20].Item2, double_4, double_5, num8, num10, num5, num9, num6, double_0, double_1, num, num7, list_1, object_, (List<wi9W6pRlmbIcYxIIOeyL>)(object)list_3);
			}
			k1atJNRe2geu7nSjwk.BlockHandles.Add(new CircularColumnBlockHitInfo
			{
				BlockKey = "MCN",
				Label = "Mặt cắt ngang cột"
			});
			return k1atJNRe2geu7nSjwk;
		}
		return k1atJNRe2geu7nSjwk;
	}

	private static string Dm1CIrNMPow(sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H_0)
	{
		string value = ((sb2AuURegHBPg0yPio6H_0.kRvRlHCLFI7 != null && sb2AuURegHBPg0yPio6H_0.kRvRlHCLFI7.Count > 0) ? string.Join(";", sb2AuURegHBPg0yPio6H_0.kRvRlHCLFI7.Select(((int, int) p) => $"{p.Item1}-{p.Item2}{((!sb2AuURegHBPg0yPio6H_0.HKNRlUCbEpS.Contains($"{Math.Min(p.Item1, p.Item2)}-{Math.Max(p.Item1, p.Item2)}")) ? "" : "K")}")) : "");
		return $"{sb2AuURegHBPg0yPio6H_0.DiameterMm:0}|{sb2AuURegHBPg0yPio6H_0.s2dReFoo4aR}|{sb2AuURegHBPg0yPio6H_0.zOfRedxEb7f}|{sb2AuURegHBPg0yPio6H_0.XBxRepBTMGV}|{sb2AuURegHBPg0yPio6H_0.w3uRlsw1Gun}|{value}";
	}

	private static void AoNCIXwdkRW(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, object object_1, object object_2, string string_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, List<CircularColumnBbsItem> list_0, object object_3, List<wi9W6pRlmbIcYxIIOeyL> list_1)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_1133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1285: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1514: Unknown result type (might be due to invalid IL or missing references)
		//IL_1549: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1616: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = k1atJNRe2geu7nSjwk64_0.Scene;
		double num = double_0 + double_2;
		double num2 = double_1 - double_4;
		double num3 = num2 - double_5;
		double num4 = num3 - double_6;
		double num5 = double_1 - double_3;
		scene.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_net manh",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, num5),
				new Point(num, num5),
				new Point(num, double_1),
				new Point(double_0, double_1)
			}
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = num2,
			X2 = num,
			Y2 = num2,
			Layer = "HT_net manh",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = num3,
			X2 = num,
			Y2 = num3,
			Layer = "HT_net manh",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = num4,
			X2 = num,
			Y2 = num4,
			Layer = "HT_net manh",
			Symbol = true
		});
		double height = ((string_0.Length <= 24) ? (2.5 * double_7) : (2.0 * double_7));
		scene.Texts.Add(new SceneText
		{
			X = double_0 + 0.5 * double_2,
			Y = 0.5 * (double_1 + num2),
			Text = $"{string_0} (TL 1:{double_8:0})",
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		double num6 = 0.5 * ((sb2AuURegHBPg0yPio6H)object_2).DiameterMm * double_9;
		double num7 = double_0 + 6.2 * double_7 + 0.5 * double_10;
		double num8 = num2 - 5.2 * double_7 - num6;
		double num9 = ((sb2AuURegHBPg0yPio6H)object_2).CoverMm * double_9;
		double num10 = ((sb2AuURegHBPg0yPio6H)object_2).KxqRettE8IL * double_9;
		double num11 = ((sb2AuURegHBPg0yPio6H)object_2).Ve1ReYxosHp * double_9;
		double num12 = Math.Max(4.0, num6 - num9 + 0.5 * num10);
		double num13 = Math.Max(3.5, num6 - num9 - num10 - 0.5 * num11);
		double num14 = Math.Max(0.5 * num11, 0.38 * double_7);
		scene.Circles.Add(new SceneCircle
		{
			CX = num7,
			CY = num8,
			R = num6,
			Layer = "HT_net thay",
			Fill = "#242A30"
		});
		double num15 = Math.Max(0.85 * double_7, 0.06 * num6);
		scene.Lines.Add(new SceneLine
		{
			X1 = num7 - num6 - num15,
			Y1 = num8,
			X2 = num7 + num6 + num15,
			Y2 = num8,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = num7,
			Y1 = num8 - num6 - num15,
			X2 = num7,
			Y2 = num8 + num6 + num15,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		int num16 = Math.Max(4, ((sb2AuURegHBPg0yPio6H)object_2).zOfRedxEb7f);
		List<Point> list = new List<Point>(num16);
		List<double> list2 = new List<double>(num16);
		for (int i = 0; i < num16; i++)
		{
			double num17 = Math.PI / 2.0 - Math.PI * 2.0 * (double)i / (double)num16;
			double num18 = num7 + num13 * Math.Cos(num17);
			double num19 = num8 + num13 * Math.Sin(num17);
			list.Add(new Point(num18, num19));
			list2.Add(num17);
		}
		scene.Circles.Add(new SceneCircle
		{
			CX = num7,
			CY = num8,
			R = num12,
			Layer = "HT_thep dai",
			Fill = ""
		});
		if (!((sb2AuURegHBPg0yPio6H)object_2).w3uRlsw1Gun && list.Count > 0)
		{
			int index = ((list.Count >= 6) ? 1 : 0);
			bool bool_ = (((sb2AuURegHBPg0yPio6H)object_2).ne7RezWyCth ?? "").IndexOf("90", StringComparison.OrdinalIgnoreCase) >= 0;
			double double_11 = Math.Min(0.24 * num12, Math.Max(num14 + 0.45 * num10, 0.52 * double_7));
			double double_12 = Math.Max(1.8 * double_7, Math.Min(3.4 * double_7, num12 * 0.28));
			C6DCI1BWSHI(scene, num7, num8, num12, list[index], double_11, double_12, bool_, "HT_thep dai", bool_1: true);
		}
		int num20 = ((list_1 != null && ((zWfH01RlTNyaqNhgHUQX)(object)list_1).sFaRlJdTdmD > 0) ? ((zWfH01RlTNyaqNhgHUQX)(object)list_1).sFaRlJdTdmD : fnrCyV6merl(list_0, ((sb2AuURegHBPg0yPio6H)object_2).Index, bool_0: false, "A"));
		int num21 = ((list_1 != null && ((zWfH01RlTNyaqNhgHUQX)(object)list_1).CEURlDNStiJ > 0) ? ((zWfH01RlTNyaqNhgHUQX)(object)list_1).CEURlDNStiJ : fnrCyV6merl(list_0, ((sb2AuURegHBPg0yPio6H)object_2).Index, bool_0: false, "B"));
		int int_ = ((list_1 != null && ((zWfH01RlTNyaqNhgHUQX)(object)list_1).CEERlbBq4od > 0) ? ((zWfH01RlTNyaqNhgHUQX)(object)list_1).CEERlbBq4od : fnrCyV6merl(list_0, ((sb2AuURegHBPg0yPio6H)object_2).Index, bool_0: false, "C"));
		int num22 = ((list_1 != null && ((zWfH01RlTNyaqNhgHUQX)(object)list_1).Db9RlvOxgW9 > 0) ? ((zWfH01RlTNyaqNhgHUQX)(object)list_1).Db9RlvOxgW9 : HWbCynPVmZW(list_0, ((sb2AuURegHBPg0yPio6H)object_2).Index));
		double num23 = num6 + 1.6 * double_7;
		double num24 = num6 + 2.95 * double_7;
		double num25 = Math.PI * 2.0 * num24 / (double)num16;
		double height2 = Math.Max(1.4 * double_7, Math.Min(2.0 * double_7, 0.55 * num25));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list3 = new List<int>();
		for (int j = 0; j < num16; j++)
		{
			Point centerScene = list[j];
			scene.Circles.Add(new SceneCircle
			{
				CX = centerScene.X,
				CY = centerScene.Y,
				R = num14,
				Layer = "HT_thep chu",
				Fill = "#F0625C"
			});
			k1atJNRe2geu7nSjwk64_0.BarDotHandles.Add(new CircularColumnBarDotHitInfo
			{
				StoryIndex = ((sb2AuURegHBPg0yPio6H)object_2).Index,
				BarIndex = j,
				TotalBarsInStory = num16,
				CenterScene = centerScene,
				RadiusScene = Math.Max(num14 * 1.4, 1.35 * double_7),
				DiameterText = ((sb2AuURegHBPg0yPio6H)object_2).s2dReFoo4aR
			});
			int num26 = fnvCI2jS6Qh(j, num16, object_3, num20, num21, int_);
			if (num26 > 0)
			{
				if (!dictionary.ContainsKey(num26))
				{
					dictionary[num26] = 0;
					list3.Add(num26);
				}
				dictionary[num26]++;
				double num27 = list2[j];
				double num28 = ((Math.Abs(Math.Sin(2.0 * num27)) >= 0.14) ? num27 : (num27 + 0.16));
				double num29 = num7 + num23 * Math.Cos(num28);
				double num30 = num8 + num23 * Math.Sin(num28);
				double x = num7 + num24 * Math.Cos(num28);
				double y = num8 + num24 * Math.Sin(num28);
				double num31 = num29 - centerScene.X;
				double num32 = num30 - centerScene.Y;
				double num33 = Math.Max(0.001, Math.Sqrt(num31 * num31 + num32 * num32));
				double x2 = centerScene.X + num14 * 0.9 * (num31 / num33);
				double y2 = centerScene.Y + num14 * 0.9 * (num32 / num33);
				scene.Lines.Add(new SceneLine
				{
					X1 = x2,
					Y1 = y2,
					X2 = num29,
					Y2 = num30,
					Layer = "HT_thep dai",
					Symbol = true
				});
				scene.Texts.Add(new SceneText
				{
					X = x,
					Y = y,
					Text = num26.ToString(CultureInfo.InvariantCulture),
					Height = height2,
					Layer = "HT_thep dai",
					Align = "CENTER"
				});
			}
		}
		if (((sb2AuURegHBPg0yPio6H)object_2).kRvRlHCLFI7 != null && ((sb2AuURegHBPg0yPio6H)object_2).kRvRlHCLFI7.Count > 0)
		{
			foreach (var (num34, num35) in ((sb2AuURegHBPg0yPio6H)object_2).kRvRlHCLFI7)
			{
				if (num34 >= 0 && num34 < num16 && num35 >= 0 && num35 < num16 && num34 != num35)
				{
					string item = $"{Math.Min(num34, num35)}-{Math.Max(num34, num35)}";
					bool bool_2 = ((sb2AuURegHBPg0yPio6H)object_2).HKNRlUCbEpS != null && ((sb2AuURegHBPg0yPio6H)object_2).HKNRlUCbEpS.Contains(item);
					V1oCIWdaCut(scene, list[num34], list[num35], num14, num10, double_7, bool_2, num7, num8);
				}
			}
		}
		List<c6duTqRMeLblQ3CgLahg> list4 = oDRCII6NVP2(object_2, list_1);
		double double_13 = num7 + num6 + 4.4 * double_7;
		double double_14 = num7 + num6 + 2.5 * double_7;
		int num36 = 1 + Math.Min(2, list4.Count);
		double num37 = num2 - 3.0 * double_7;
		double num38 = num3 + 3.0 * double_7;
		double[] array;
		if (num36 != 1)
		{
			if (num36 != 2)
			{
				double num39 = num37;
				double num40 = num38;
				double num41 = 0.5 * (num39 + num40);
				array = new double[3] { num39, num41, num40 };
			}
			else
			{
				double num42 = Math.Max(num38 + 6.4 * double_7, Math.Min(num37, num8 + Math.Max(0.88 * num6, 4.4 * double_7)));
				double num43 = Math.Max(num38, Math.Min(num42 - 6.6 * double_7, num8 - Math.Max(0.35 * num6, 2.0 * double_7)));
				array = new double[2] { num42, num43 };
			}
		}
		else
		{
			double num44 = Math.Max(num38, Math.Min(num37, num8 + Math.Max(0.88 * num6, 4.2 * double_7)));
			array = new double[1] { num44 };
		}
		double num45 = EDNCIfGH6Qh(list2);
		Point val = new Point(num7 + num12 * Math.Cos(num45), num8 + num12 * Math.Sin(num45));
		string text = WcECI0o1O6b(((sb2AuURegHBPg0yPio6H)object_2).XBxRepBTMGV);
		string string_1;
		if (((sb2AuURegHBPg0yPio6H)object_2).w3uRlsw1Gun)
		{
			string_1 = $"a{((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm:0}(xoắn)";
		}
		else
		{
			string_1 = ((Math.Abs(((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm - ((sb2AuURegHBPg0yPio6H)object_2).AgnRlnBR9QL) >= 1.0) ? $"a{((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm:0}/{((sb2AuURegHBPg0yPio6H)object_2).AgnRlnBR9QL:0}" : $"a{((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm:0}");
		}
		Ga6CIS7Hd4N(scene, val, double_14, double_13, num, array[0], double_7, "D1: " + text, string_1, num22, out var _);
		for (int k = 0; k < list4.Count && k < 2; k++)
		{
			c6duTqRMeLblQ3CgLahg c6duTqRMeLblQ3CgLahg2 = list4[k];
			Point val2 = RyLCIyEj1rJ(c6duTqRMeLblQ3CgLahg2, list, num14, num10, double_7, num7, num8);
			string value = $"Ø{c6duTqRMeLblQ3CgLahg2.DiaMm:0}";
			string text2 = ((c6duTqRMeLblQ3CgLahg2.ecVRMlTh139 <= 1) ? $"a{c6duTqRMeLblQ3CgLahg2.SpacingMm:0}" : $"{c6duTqRMeLblQ3CgLahg2.ecVRMlTh139}x a{c6duTqRMeLblQ3CgLahg2.SpacingMm:0}");
			Ga6CIS7Hd4N(scene, val2, double_14, double_13, num, array[k + 1], double_7, $"D{k + 2}: {value}", text2, c6duTqRMeLblQ3CgLahg2.BarMark, out var rect_2);
			if (c6duTqRMeLblQ3CgLahg2.BarMark > 0)
			{
				k1atJNRe2geu7nSjwk64_0.McnAnchors[c6duTqRMeLblQ3CgLahg2.BarMark] = val2;
				k1atJNRe2geu7nSjwk64_0.RebarHits.Add(new CircularColumnBarHitInfo
				{
					BarMark = c6duTqRMeLblQ3CgLahg2.BarMark,
					Description = $"D{k + 2}: {value} {text2} ({string_0})",
					BoundsScene = rect_2
				});
			}
		}
		scene.Dims.Add(new SceneDimension
		{
			X1 = num7 - num6,
			Y1 = num8,
			X2 = num7 + num6,
			Y2 = num8,
			N0AsmoeEyRh = num8 - num6 - 6.6 * double_7,
			Orientation = "H",
			Layer = "HT_dim",
			Text = $"D{((sb2AuURegHBPg0yPio6H)object_2).DiameterMm:0}"
		});
		string value2 = WcECI0o1O6b(((sb2AuURegHBPg0yPio6H)object_2).s2dReFoo4aR);
		string text3;
		if (list3.Count <= 0)
		{
			text3 = ((num20 <= 0) ? $"{num16}{value2}" : $"SỐ {num20}: {num16}{value2} (TỔNG: {num16}{value2})");
		}
		else
		{
			List<string> list5 = new List<string>(list3.Count);
			foreach (int item2 in list3)
			{
				list5.Add($"SỐ {item2}: {dictionary[item2]}{value2}");
			}
			text3 = $"{string.Join("; ", list5)} (TỔNG: {num16}{value2})";
		}
		string text4;
		if (((sb2AuURegHBPg0yPio6H)object_2).w3uRlsw1Gun)
		{
			text4 = $"{text}a{((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm:0} (XOẮN)";
		}
		else
		{
			text4 = ((((sb2AuURegHBPg0yPio6H)object_2).QbpRlVqF0RH != StirrupDistributionType.Uniform && Math.Abs(((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm - ((sb2AuURegHBPg0yPio6H)object_2).AgnRlnBR9QL) >= 1.0) ? $"ĐẦU CỘT: {text}a{((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm:0}; GIỮA CỘT: {text}a{((sb2AuURegHBPg0yPio6H)object_2).AgnRlnBR9QL:0}" : $"{text}a{((sb2AuURegHBPg0yPio6H)object_2).SpacingSupportMm:0}");
		}
		string text5 = "THÉP DỌC: " + text3;
		string text6 = "THÉP ĐAI: " + text4;
		double num46 = Math.Max(20.0 * double_7, double_2 - 2.4 * double_7);
		double height3 = Math.Min(2.0 * double_7, num46 / Math.Max(18.0, (double)text5.Length * 0.54));
		double height4 = Math.Min(2.0 * double_7, num46 / Math.Max(18.0, (double)text6.Length * 0.54));
		scene.Texts.Add(new SceneText
		{
			X = double_0 + 1.2 * double_7,
			Y = 0.5 * (num3 + num4),
			Text = text5,
			Height = height3,
			Layer = "HT_text",
			Align = "LEFT"
		});
		scene.Texts.Add(new SceneText
		{
			X = double_0 + 1.2 * double_7,
			Y = 0.5 * (num4 + num5),
			Text = text6,
			Height = height4,
			Layer = "HT_thep dai",
			Align = "LEFT"
		});
		if (num20 > 0 && list.Count > 0)
		{
			k1atJNRe2geu7nSjwk64_0.McnAnchors[num20] = list[0];
			k1atJNRe2geu7nSjwk64_0.RebarHits.Add(new CircularColumnBarHitInfo
			{
				BarMark = num20,
				Description = text5 + " (" + string_0 + ")",
				BoundsScene = new Rect(double_0 + 0.5 * double_7, num4, double_2 - 1.0 * double_7, double_6)
			});
		}
		if (num21 > 0 && num21 != num20 && list.Count > 1)
		{
			k1atJNRe2geu7nSjwk64_0.McnAnchors[num21] = list[1];
			k1atJNRe2geu7nSjwk64_0.RebarHits.Add(new CircularColumnBarHitInfo
			{
				BarMark = num21,
				Description = text5 + " (" + string_0 + ")",
				BoundsScene = new Rect(double_0 + 0.5 * double_7, num4, double_2 - 1.0 * double_7, double_6)
			});
		}
		if (num22 > 0)
		{
			k1atJNRe2geu7nSjwk64_0.McnAnchors[num22] = val;
			k1atJNRe2geu7nSjwk64_0.RebarHits.Add(new CircularColumnBarHitInfo
			{
				BarMark = num22,
				Description = text6 + " (" + string_0 + ")",
				BoundsScene = new Rect(double_0 + 0.5 * double_7, num5, double_2 - 1.0 * double_7, double_6)
			});
		}
	}

	private static string WcECI0o1O6b(string string_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "D8");
		text = text.Replace("D", "Ø").Replace("d", "Ø");
		if (!text.StartsWith("Ø", StringComparison.Ordinal))
		{
			return "Ø" + text;
		}
		return text;
	}

	private static int fnvCI2jS6Qh(int int_0, int int_1, object object_1, int int_2, int int_3, int int_4)
	{
		if (object_1 == null || int_1 <= 0)
		{
			return int_2;
		}
		if (((jhV4CORlGuX8x9rOfr14)object_1).YPbRlkkhr5L || ((jhV4CORlGuX8x9rOfr14)object_1).I3ARMU06dPp <= 0 || int_4 <= 0)
		{
			if (!((jhV4CORlGuX8x9rOfr14)object_1).tvwRl6pigUL || int_3 <= 0 || int_0 % 2 != 1)
			{
				return int_2;
			}
			return int_3;
		}
		int num = int_0 * ((jhV4CORlGuX8x9rOfr14)object_1).I3ARMU06dPp / int_1;
		if ((int_0 + 1) * ((jhV4CORlGuX8x9rOfr14)object_1).I3ARMU06dPp / int_1 > num)
		{
			return int_4;
		}
		int num2 = int_0 - num;
		if (!((jhV4CORlGuX8x9rOfr14)object_1).tvwRl6pigUL || int_3 <= 0 || num2 % 2 != 1)
		{
			return int_2;
		}
		return int_3;
	}

	private static double EDNCIfGH6Qh(List<double> list_0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return 1.05;
		}
		int count = list_0.Count;
		double num = 1.02;
		double result = 1.02;
		double num2 = 999.0;
		for (int i = 0; i < count; i++)
		{
			double num3 = list_0[i];
			_ = list_0[(i + 1) % count];
			double num4 = num3 - Math.PI / (double)count;
			double num5 = Math.Cos(num4);
			double num6 = Math.Sin(num4);
			if (num5 > 0.15 && !(num6 <= 0.15))
			{
				double num7 = Math.Abs(Math.Atan2(num6, num5) - num);
				if (num7 < num2)
				{
					num2 = num7;
					result = Math.Atan2(num6, num5);
				}
			}
		}
		return result;
	}

	private static List<c6duTqRMeLblQ3CgLahg> oDRCII6NVP2(object object_1, List<wi9W6pRlmbIcYxIIOeyL> list_0)
	{
		List<c6duTqRMeLblQ3CgLahg> list = new List<c6duTqRMeLblQ3CgLahg>();
		if (((sb2AuURegHBPg0yPio6H)object_1)?.kRvRlHCLFI7 == null || ((sb2AuURegHBPg0yPio6H)object_1).kRvRlHCLFI7.Count == 0 || ((zWfH01RlTNyaqNhgHUQX)(object)list_0)?.zegRlBhy0CW == null)
		{
			return list;
		}
		Dictionary<int, c6duTqRMeLblQ3CgLahg> dictionary = new Dictionary<int, c6duTqRMeLblQ3CgLahg>();
		foreach (wi9W6pRlmbIcYxIIOeyL item in ((zWfH01RlTNyaqNhgHUQX)(object)list_0).zegRlBhy0CW)
		{
			if (item != null && item.BarMark > 0)
			{
				if (!dictionary.TryGetValue(item.BarMark, out var value))
				{
					value = new c6duTqRMeLblQ3CgLahg
					{
						BarMark = item.BarMark,
						DiaMm = item.DiameterMm,
						SpacingMm = item.SpacingMm
					};
					dictionary[item.BarMark] = value;
					list.Add(value);
				}
				value.ecVRMlTh139++;
				value.BAgRMMtT86G.Add((item.qbLRlj5dE3y, item.WXmRlNMND2a, item.HDmRlcTgEFD));
			}
		}
		return list;
	}

	private static Point RyLCIyEj1rJ(object object_1, List<Point> list_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		Point result = new Point(double_3, double_4);
		double num = -1000000000.0;
		double num2 = Math.Max(double_0 + 0.55 * double_1, 0.72 * double_2);
		foreach (var item in ((c6duTqRMeLblQ3CgLahg)object_1).BAgRMMtT86G)
		{
			if (item.Item1 < 0 || item.Item1 >= list_0.Count || item.Item2 < 0 || item.Item2 >= list_0.Count)
			{
				continue;
			}
			Point val = list_0[item.Item1];
			Point val2 = list_0[item.Item2];
			double num3 = val2.X - val.X;
			double num4 = val2.Y - val.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (!(num5 < 0.001))
			{
				double num6 = num3 / num5;
				double num7 = num4 / num5;
				double num8 = 0.0 - num7;
				double num9 = num6;
				double num10 = 0.5 * (val.X + val2.X);
				double num11 = 0.5 * (val.Y + val2.Y);
				if (!((double_3 - num10) * num8 + (double_4 - num11) * num9 <= 0.0))
				{
					Point val3 = val;
					val = val2;
					val2 = val3;
					num6 = 0.0 - num6;
					num7 = 0.0 - num7;
					num8 = 0.0 - num7;
					num9 = num6;
				}
				Point val4 = new Point(val.X + num2 * num8, val.Y + num2 * num9);
				Point val5 = new Point(val2.X + num2 * num8, val2.Y + num2 * num9);
				Point val6 = ((val5.X < val4.X) ? new Point(val5.X + 0.62 * (val4.X - val5.X), val5.Y + 0.62 * (val4.Y - val5.Y)) : new Point(val4.X + 0.62 * (val5.X - val4.X), val4.Y + 0.62 * (val5.Y - val4.Y)));
				double num12 = val6.X - 0.15 * Math.Abs(val6.Y - (double_4 - 0.5 * double_0));
				if (num12 > num)
				{
					num = num12;
					result = val6;
				}
			}
		}
		return result;
	}

	private static void Ga6CIS7Hd4N(DrawingScene drawingScene_0, Point point_0, double double_0, double double_1, double double_2, double double_3, double double_4, string string_0, string string_1, int int_0, out Rect rect_0)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		double num = 2.0 * double_4;
		int num2 = Math.Max((string_0 ?? "").Length, (string_1 ?? "").Length);
		double num3 = Math.Max(9.6 * double_4, (double)num2 * 1.15 * double_4 + 1.4 * double_4);
		double num4 = double_2 - 0.8 * double_4;
		double num5 = Math.Min(double_1 + num3, num4 - 2.0 * num);
		double num6 = Math.Max(6.8 * double_4, num5 - double_1);
		double num7 = num5 + num;
		double num8 = Math.Min(double_1 - 0.5 * double_4, Math.Max(point_0.X + 0.6 * double_4, double_0));
		double x = double_1 + 0.5 * num6;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_text",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				point_0,
				new Point(num8, double_3),
				new Point(num5, double_3)
			}
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = x,
			Y = double_3 + 1.45 * double_4,
			Text = string_0,
			Height = 2.0 * double_4,
			Layer = "HT_text",
			Align = "CENTER"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = x,
			Y = double_3 - 1.45 * double_4,
			Text = string_1,
			Height = 2.0 * double_4,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			drawingScene_0.Circles.Add(new SceneCircle
			{
				CX = num7,
				CY = double_3,
				R = num,
				Layer = "HT_Name",
				Fill = "#1A1D24",
				Symbol = true
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = num7,
				Y = double_3,
				Text = int_0.ToString(CultureInfo.InvariantCulture),
				Height = 2.0 * double_4,
				Layer = "HT_text",
				Align = "CENTER"
			});
		}
		rect_0 = new Rect(double_1 - 0.4 * double_4, double_3 - 2.6 * double_4, num7 + num - double_1 + 0.8 * double_4, 5.2 * double_4);
	}

	private static void V1oCIWdaCut(DrawingScene drawingScene_0, Point point_0, Point point_1, double double_0, double double_1, double double_2, bool bool_0, double double_3, double double_4)
	{
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		double num = point_1.X - point_0.X;
		double num2 = point_1.Y - point_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 0.001))
		{
			return;
		}
		double num4 = num / num3;
		double num5 = num2 / num3;
		double num6 = 0.0 - num5;
		double num7 = num4;
		double num8 = 0.5 * (point_0.X + point_1.X);
		double num9 = 0.5 * (point_0.Y + point_1.Y);
		if (!((double_3 - num8) * num6 + (double_4 - num9) * num7 <= 0.0))
		{
			Point val = point_0;
			point_0 = point_1;
			point_1 = val;
			num4 = 0.0 - num4;
			num5 = 0.0 - num5;
			num6 = 0.0 - num5;
			num7 = num4;
		}
		double num10 = Math.Max(double_0 + 0.55 * double_1, 0.72 * double_2);
		double num11 = Math.Max(1.65 * double_2, 1.65 * num10);
		double num12 = Math.Sqrt(0.5);
		if (!bool_0)
		{
			List<Point> list = new List<Point>(18);
			list.Add(new Point(point_0.X + ((0.0 - num10) * num12 + num11 * num12) * num4 + ((0.0 - num10) * num12 - num11 * num12) * num6, point_0.Y + ((0.0 - num10) * num12 + num11 * num12) * num5 + ((0.0 - num10) * num12 - num11 * num12) * num7));
			for (int i = 0; i <= 6; i++)
			{
				double num13 = 3.9269908169872414 - Math.PI * 3.0 / 4.0 * (double)i / 6.0;
				double num14 = Math.Cos(num13);
				double num15 = Math.Sin(num13);
				list.Add(new Point(point_0.X + num10 * (num14 * num4 + num15 * num6), point_0.Y + num10 * (num14 * num5 + num15 * num7)));
			}
			for (int j = 0; j <= 6; j++)
			{
				double num16 = Math.PI / 2.0 - Math.PI * 3.0 / 4.0 * (double)j / 6.0;
				double num17 = Math.Cos(num16);
				double num18 = Math.Sin(num16);
				list.Add(new Point(point_1.X + num10 * (num17 * num4 + num18 * num6), point_1.Y + num10 * (num17 * num5 + num18 * num7)));
			}
			list.Add(new Point(point_1.X + (num10 * num12 - num11 * num12) * num4 + ((0.0 - num10) * num12 - num11 * num12) * num6, point_1.Y + (num10 * num12 - num11 * num12) * num5 + ((0.0 - num10) * num12 - num11 * num12) * num7));
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = "HT_thep dai",
				gl8sm2foyLO = list
			});
			return;
		}
		List<Point> list2 = new List<Point>(16);
		for (int k = 0; k <= 6; k++)
		{
			double num19 = Math.PI / 2.0 + Math.PI * (double)k / 6.0;
			double num20 = Math.Cos(num19);
			double num21 = Math.Sin(num19);
			list2.Add(new Point(point_0.X + num10 * (num20 * num4 + num21 * num6), point_0.Y + num10 * (num20 * num5 + num21 * num7)));
		}
		for (int l = 0; l <= 6; l++)
		{
			double num22 = -Math.PI / 2.0 + Math.PI * (double)l / 6.0;
			double num23 = Math.Cos(num22);
			double num24 = Math.Sin(num22);
			list2.Add(new Point(point_1.X + num10 * (num23 * num4 + num24 * num6), point_1.Y + num10 * (num23 * num5 + num24 * num7)));
		}
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_thep dai",
			gl8sm2foyLO = list2
		});
		double num25 = Math.Min(num11, 1.35 * num10);
		Point val2 = new Point(point_1.X + num10 * num6, point_1.Y + num10 * num7);
		Point val3 = new Point(val2.X + num25 * ((0.0 - num12) * num4 - num12 * num6), val2.Y + num25 * ((0.0 - num12) * num5 - num12 * num7));
		Point val4 = new Point(point_1.X + num10 * num4, point_1.Y + num10 * num5);
		Point val5 = new Point(val4.X + num25 * ((0.0 - num12) * num4 - num12 * num6), val4.Y + num25 * ((0.0 - num12) * num5 - num12 * num7));
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = val2.X,
			Y1 = val2.Y,
			X2 = val3.X,
			Y2 = val3.Y,
			Layer = "HT_thep dai",
			Symbol = true
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = val4.X,
			Y1 = val4.Y,
			X2 = val5.X,
			Y2 = val5.Y,
			Layer = "HT_thep dai",
			Symbol = true
		});
	}

	private static K1atJNRe2geu7nSjwk64 WLnCI8cFAUT(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, List<CircularColumnBbsItem> list_1, double double_0, bool bool_0, bool bool_1, double double_1, double double_2, double double_3 = 1.0)
	{
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2594: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_105a: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass52_0 CS_0024_003C_003E8__locals259 = new _003C_003Ec__DisplayClass52_0();
		CS_0024_003C_003E8__locals259.aLERMI2MGwS = bool_0;
		K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk = new K1atJNRe2geu7nSjwk64();
		CS_0024_003C_003E8__locals259.spORMXfshym = k1atJNRe2geu7nSjwk.Scene;
		double[] array = new double[10] { 0.081, 0.057, 0.288, 0.057, 0.115, 0.057, 0.0575, 0.0575, 0.115, 0.115 };
		CS_0024_003C_003E8__locals259.gf1RMrqELp3 = new double[array.Length + 1];
		CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] = 0.0;
		for (int i = 0; i < array.Length; i++)
		{
			CS_0024_003C_003E8__locals259.gf1RMrqELp3[i + 1] = CS_0024_003C_003E8__locals259.gf1RMrqELp3[i] + array[i] * double_2;
		}
		double num = Math.Max(0.76, Math.Sqrt(double_3));
		double num2 = 0.0;
		double num3 = 5.8 * double_1 * double_3;
		CS_0024_003C_003E8__locals259.e7IRM244o54 = 9.0 * double_1 * double_3;
		double num4 = 8.4 * double_1 * double_3;
		double num5 = 4.8 * double_1 * double_3;
		double num6 = 5.0 * double_1 * double_3;
		double num7 = 5.2 * double_1 * double_3;
		double num8 = Math.Min(2.0 * double_1 * num, double_2 * 0.0135);
		CS_0024_003C_003E8__locals259.qNNRMfPmZx0 = num8 * 0.88;
		string text = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1");
		string text2 = ((!bool_1) ? "BẢNG THỐNG KÊ CỐT THÉP" : "BẢNG THỐNG KÊ CỐT THÉP (QUÉT 3D)");
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * double_2,
			Y = num2 - 2.4 * double_1 * double_3,
			Text = text2,
			Height = Math.Min(2.8 * double_1 * num, 2.8 * double_1),
			Layer = "HT_Name",
			Align = "CENTER"
		});
		double num9 = num2 - num3;
		CS_0024_003C_003E8__locals259.unZRM025KB9 = num9 - CS_0024_003C_003E8__locals259.e7IRM244o54;
		double num10 = CS_0024_003C_003E8__locals259.unZRM025KB9 + 0.5 * CS_0024_003C_003E8__locals259.e7IRM244o54;
		CS_0024_003C_003E8__locals259.spORMXfshym.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_net khung",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[0], CS_0024_003C_003E8__locals259.unZRM025KB9),
				new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[10], CS_0024_003C_003E8__locals259.unZRM025KB9),
				new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[10], num9),
				new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[0], num9)
			}
		});
		int[] array2 = new int[8] { 1, 2, 3, 4, 5, 6, 8, 9 };
		foreach (int num11 in array2)
		{
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num11],
				Y1 = num9,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num11],
				Y2 = CS_0024_003C_003E8__locals259.unZRM025KB9,
				Layer = "HT_net manh",
				Symbol = true
			});
		}
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[6],
			Y1 = num10,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[8],
			Y2 = num10,
			Layer = "HT_net manh",
			Symbol = true
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[7],
			Y1 = num10,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[7],
			Y2 = CS_0024_003C_003E8__locals259.unZRM025KB9,
			Layer = "HT_net manh",
			Symbol = true
		});
		CS_0024_003C_003E8__locals259.Hl9RMw35kHA(0, "TÊN", "CẤU KIỆN");
		CS_0024_003C_003E8__locals259.Hl9RMw35kHA(1, "SỐ", "HIỆU");
		CS_0024_003C_003E8__locals259.Hl9RMw35kHA(2, "HÌNH DẠNG &", "KÍCH THƯỚC (mm)");
		CS_0024_003C_003E8__locals259.Hl9RMw35kHA(3, "Ø", "(mm)");
		CS_0024_003C_003E8__locals259.LVCRMQQnN7J(4, "CHIỀU DÀI", "1 THANH", "(mm)");
		CS_0024_003C_003E8__locals259.Hl9RMw35kHA(5, "SỐ", "C.KIỆN");
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[6] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
			Y = CS_0024_003C_003E8__locals259.unZRM025KB9 + 0.75 * CS_0024_003C_003E8__locals259.e7IRM244o54,
			Text = "SỐ THANH",
			Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
			Layer = "HT_text",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[6] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[7]),
			Y = CS_0024_003C_003E8__locals259.unZRM025KB9 + 0.36 * CS_0024_003C_003E8__locals259.e7IRM244o54,
			Text = "MỘT",
			Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0 * 0.94,
			Layer = "HT_text",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[6] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[7]),
			Y = CS_0024_003C_003E8__locals259.unZRM025KB9 + 0.14 * CS_0024_003C_003E8__locals259.e7IRM244o54,
			Text = "CK",
			Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0 * 0.94,
			Layer = "HT_text",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[7] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
			Y = CS_0024_003C_003E8__locals259.unZRM025KB9 + 0.36 * CS_0024_003C_003E8__locals259.e7IRM244o54,
			Text = "TOÀN",
			Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0 * 0.94,
			Layer = "HT_text",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[7] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
			Y = CS_0024_003C_003E8__locals259.unZRM025KB9 + 0.14 * CS_0024_003C_003E8__locals259.e7IRM244o54,
			Text = "BỘ",
			Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0 * 0.94,
			Layer = "HT_text",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.LVCRMQQnN7J(8, "TỔNG", "CHIỀU DÀI", "(m)");
		CS_0024_003C_003E8__locals259.LVCRMQQnN7J(9, "TỔNG", "TRỌNG LƯỢNG", "(kg)");
		double num12 = CS_0024_003C_003E8__locals259.unZRM025KB9;
		foreach (IGrouping<int, CircularColumnBbsItem> item in (from x in list_1
			where x != null
			group x by x.StoryIndex into g
			orderby g.Key
			select g).ToList())
		{
			List<CircularColumnBbsItem> list = item.OrderBy((CircularColumnBbsItem x) => x.BarMark).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			string text3 = ((list_0 != null && item.Key >= 0 && item.Key < list_0.Count) ? list_0[item.Key].LevelName : list[0].StoryRangeText);
			if (string.IsNullOrWhiteSpace(text3))
			{
				text3 = $"TẦNG {item.Key + 1}";
			}
			string text4 = text3.Trim().ToUpperInvariant();
			double num13 = num12 - num5;
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y2 = num13,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num13,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num13,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num13,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
				Y = 0.5 * (num12 + num13),
				Text = text4,
				Height = num8 * 1.04,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			num12 = num13;
			double num14 = num12;
			double num15 = 0.0;
			double num16 = 0.0;
			for (int num17 = 0; num17 < list.Count; num17++)
			{
				CircularColumnBbsItem circularColumnBbsItem = list[num17];
				double num18 = num12 - num4;
				double num19 = 0.5 * (num12 + num18);
				bool flag = num17 == list.Count - 1;
				CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
				{
					X1 = ((!flag) ? CS_0024_003C_003E8__locals259.gf1RMrqELp3[1] : CS_0024_003C_003E8__locals259.gf1RMrqELp3[0]),
					Y1 = num18,
					X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
					Y2 = num18,
					Layer = ((!flag) ? "HT_net manh" : "HT_net khung"),
					Symbol = true
				});
				for (int num20 = 0; num20 <= 10; num20++)
				{
					string layer = ((num20 != 0 && num20 != 10) ? "HT_net manh" : "HT_net khung");
					CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
					{
						X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num20],
						Y1 = num12,
						X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num20],
						Y2 = num18,
						Layer = layer,
						Symbol = true
					});
				}
				int num21 = (CS_0024_003C_003E8__locals259.aLERMI2MGwS ? 1 : Math.Max(1, circularColumnBbsItem.ColumnCount));
				int num22 = circularColumnBbsItem.QuantityPerColumn * num21;
				double num23 = Math.Round(circularColumnBbsItem.BarLengthMm * (double)num22 / 1000.0, 2);
				double num24 = Math.Round(0.006165 * circularColumnBbsItem.DiameterMm * circularColumnBbsItem.DiameterMm, 3);
				double num25 = Math.Round(num23 * num24, 2);
				num15 += num23;
				num16 += num25;
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[1] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[2]),
					Y = num19,
					Text = circularColumnBbsItem.BarMark.ToString(),
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				ctECI5wR4f8(CS_0024_003C_003E8__locals259.spORMXfshym, circularColumnBbsItem.ShapeSpec, CS_0024_003C_003E8__locals259.gf1RMrqELp3[2], CS_0024_003C_003E8__locals259.gf1RMrqELp3[3], num18, num12, double_1, num8 * 0.94);
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[3] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[4]),
					Y = num19,
					Text = $"{circularColumnBbsItem.DiameterMm:0}",
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[4] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[5]),
					Y = num19,
					Text = $"{circularColumnBbsItem.BarLengthMm:0}",
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[5] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[6]),
					Y = num19,
					Text = $"{num21}",
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[6] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[7]),
					Y = num19,
					Text = $"{circularColumnBbsItem.QuantityPerColumn}",
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[7] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
					Y = num19,
					Text = $"{num22}",
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[8] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[9]),
					Y = num19,
					Text = num23.ToString("0.00", CultureInfo.InvariantCulture),
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[9] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
					Y = num19,
					Text = num25.ToString("0.00", CultureInfo.InvariantCulture),
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				if (!k1atJNRe2geu7nSjwk.ScheduleAnchors.ContainsKey(circularColumnBbsItem.BarMark))
				{
					k1atJNRe2geu7nSjwk.ScheduleAnchors[circularColumnBbsItem.BarMark] = new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[1], num19);
				}
				k1atJNRe2geu7nSjwk.RebarHits.Add(new CircularColumnBarHitInfo
				{
					BarMark = circularColumnBbsItem.BarMark,
					Description = circularColumnBbsItem.Description,
					BoundsScene = new Rect(new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[1], num18), new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[10], num12))
				});
				num12 = num18;
			}
			int value = (CS_0024_003C_003E8__locals259.aLERMI2MGwS ? 1 : Math.Max(1, list[0].ColumnCount));
			string text5 = $"(SL: {value})";
			double num26 = Math.Max(num4, num14 - num12);
			double y = 0.5 * (num14 + num12);
			double val = (num26 - 1.0 * double_1 * double_3) / Math.Max(1.0, 0.68 * (double)Math.Max(text.Length, text5.Length));
			double num27 = D4VCycLNd6Z(Math.Min(num8, val), num8 * 0.68, num8);
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + 0.36 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[1] - CS_0024_003C_003E8__locals259.gf1RMrqELp3[0]),
				Y = y,
				Text = text,
				Height = num27,
				Layer = "HT_text",
				Align = "CENTER",
				omusmaMeFcL = 90.0
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + 0.68 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[1] - CS_0024_003C_003E8__locals259.gf1RMrqELp3[0]),
				Y = y,
				Text = text5,
				Height = num27 * 0.92,
				Layer = "HT_text",
				Align = "CENTER",
				omusmaMeFcL = 90.0
			});
			double num28 = num12 - num5;
			double y2 = 0.5 * (num12 + num28);
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y2 = num28,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[8],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[8],
				Y2 = num28,
				Layer = "HT_net manh",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[9],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[9],
				Y2 = num28,
				Layer = "HT_net manh",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num28,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num28,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num28,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
				Y = y2,
				Text = "TỔNG THÉP CỘT " + text4,
				Height = num8,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[8] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[9]),
				Y = y2,
				Text = Math.Round(num15, 2).ToString("0.00", CultureInfo.InvariantCulture),
				Height = num8,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[9] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
				Y = y2,
				Text = Math.Round(num16, 2).ToString("0.00", CultureInfo.InvariantCulture),
				Height = num8,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			num12 = num28;
		}
		List<IGrouping<int, CircularColumnBbsItem>> list2 = (from x in list_1
			where x != null && x.DiameterMm > 0.1
			group x by (int)Math.Round(x.DiameterMm) into g
			orderby g.Key
			select g).ToList();
		double num29 = 0.0;
		double num30 = 0.0;
		if (list2.Count > 0)
		{
			double num31 = num12 - num6;
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y2 = num31,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num31,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num31,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num31,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
				Y = 0.5 * (num12 + num31),
				Text = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP THEO ĐƯỜNG KÍNH",
				Height = num8 * 1.02,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			num12 = num31;
			double num32 = num12 - num6;
			double y3 = 0.5 * (num12 + num32);
			int[] array3 = new int[5] { 3, 5, 7, 8, 9 };
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y2 = num32,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y1 = num12,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num32,
				Layer = "HT_net khung",
				Symbol = true
			});
			array2 = array3;
			foreach (int num33 in array2)
			{
				CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
				{
					X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num33],
					Y1 = num12,
					X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num33],
					Y2 = num32,
					Layer = "HT_net manh",
					Symbol = true
				});
			}
			CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
			{
				X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
				Y1 = num32,
				X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
				Y2 = num32,
				Layer = "HT_net khung",
				Symbol = true
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[3]),
				Y = y3,
				Text = "PHÂN LOẠI THÉP",
				Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[3] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[5]),
				Y = y3,
				Text = "ĐƯỜNG KÍNH (mm)",
				Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[5] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[7]),
				Y = y3,
				Text = "TỔNG SỐ THANH",
				Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[7] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
				Y = y3,
				Text = "KG/M",
				Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[8] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[9]),
				Y = y3,
				Text = "TỔNG DÀI (m)",
				Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
			{
				X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[9] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
				Y = y3,
				Text = "KHỐI LƯỢNG (kg)",
				Height = CS_0024_003C_003E8__locals259.qNNRMfPmZx0,
				Layer = "HT_text",
				Align = "CENTER"
			});
			num12 = num32;
			for (int num34 = 0; num34 < list2.Count; num34++)
			{
				IGrouping<int, CircularColumnBbsItem> grouping = list2[num34];
				int key = grouping.Key;
				double num35 = Math.Round(grouping.Sum((CircularColumnBbsItem x) =>
				{
					int num41 = (CS_0024_003C_003E8__locals259.aLERMI2MGwS ? 1 : Math.Max(1, x.ColumnCount));
					return Math.Round(x.BarLengthMm * (double)x.QuantityPerColumn * (double)num41 / 1000.0, 2);
				}), 2);
				int value2 = ((!(num35 <= 0.0)) ? Math.Max(1, (int)Math.Round(num35 / 11.7, MidpointRounding.AwayFromZero)) : 0);
				double num36 = Math.Round(0.006165 * (double)key * (double)key, 3);
				double num37 = Math.Round(num35 * num36, 2);
				num29 += num35;
				num30 += num37;
				double num38 = num12 - num5;
				double y4 = 0.5 * (num12 + num38);
				bool flag2 = num34 == list2.Count - 1;
				CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
				{
					X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
					Y1 = num12,
					X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
					Y2 = num38,
					Layer = "HT_net khung",
					Symbol = true
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
				{
					X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
					Y1 = num12,
					X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
					Y2 = num38,
					Layer = "HT_net khung",
					Symbol = true
				});
				array2 = array3;
				foreach (int num39 in array2)
				{
					CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
					{
						X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num39],
						Y1 = num12,
						X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[num39],
						Y2 = num38,
						Layer = "HT_net manh",
						Symbol = true
					});
				}
				CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
				{
					X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
					Y1 = num38,
					X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
					Y2 = num38,
					Layer = ((!flag2) ? "HT_net manh" : "HT_net khung"),
					Symbol = true
				});
				string text6 = ((key > 10) ? "Thép Ø > 10mm" : "Thép Ø <= 10mm");
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[3]),
					Y = y4,
					Text = text6,
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[3] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[5]),
					Y = y4,
					Text = $"Ø{key}",
					Height = num8,
					Layer = "HT_Name",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[5] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[7]),
					Y = y4,
					Text = $"{value2}",
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[7] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
					Y = y4,
					Text = num36.ToString("0.000", CultureInfo.InvariantCulture),
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[8] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[9]),
					Y = y4,
					Text = num35.ToString("0.00", CultureInfo.InvariantCulture),
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
				{
					X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[9] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
					Y = y4,
					Text = num37.ToString("0.00", CultureInfo.InvariantCulture),
					Height = num8,
					Layer = "HT_text",
					Align = "CENTER"
				});
				num12 = num38;
			}
		}
		double num40 = num12 - num7;
		double y5 = 0.5 * (num12 + num40);
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
			Y1 = num12,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
			Y2 = num40,
			Layer = "HT_net khung",
			Symbol = true
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[8],
			Y1 = num12,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[8],
			Y2 = num40,
			Layer = "HT_net manh",
			Symbol = true
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[9],
			Y1 = num12,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[9],
			Y2 = num40,
			Layer = "HT_net manh",
			Symbol = true
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
			Y1 = num12,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
			Y2 = num40,
			Layer = "HT_net khung",
			Symbol = true
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Lines.Add(new SceneLine
		{
			X1 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[0],
			Y1 = num40,
			X2 = CS_0024_003C_003E8__locals259.gf1RMrqELp3[10],
			Y2 = num40,
			Layer = "HT_net khung",
			Symbol = true
		});
		string text7 = ((!CS_0024_003C_003E8__locals259.aLERMI2MGwS) ? "TỔNG CỘNG KHỐI LƯỢNG THÉP CỘT" : "TỔNG CỘNG KHỐI LƯỢNG THÉP CỘT [1 Cột ĐD]");
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[0] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[8]),
			Y = y5,
			Text = text7,
			Height = num8,
			Layer = "HT_Link",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[8] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[9]),
			Y = y5,
			Text = Math.Round(num29, 2).ToString("0.00", CultureInfo.InvariantCulture),
			Height = num8,
			Layer = "HT_Link",
			Align = "CENTER"
		});
		CS_0024_003C_003E8__locals259.spORMXfshym.Texts.Add(new SceneText
		{
			X = 0.5 * (CS_0024_003C_003E8__locals259.gf1RMrqELp3[9] + CS_0024_003C_003E8__locals259.gf1RMrqELp3[10]),
			Y = y5,
			Text = Math.Round(num30, 2).ToString("0.00", CultureInfo.InvariantCulture),
			Height = num8,
			Layer = "HT_Link",
			Align = "CENTER"
		});
		k1atJNRe2geu7nSjwk.BlockHandles.Add(new CircularColumnBlockHitInfo
		{
			BlockKey = "BOM",
			Label = "Bảng thống kê cốt thép",
			BoundsScene = new Rect(new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[0], num40), new Point(CS_0024_003C_003E8__locals259.gf1RMrqELp3[10], num2))
		});
		return k1atJNRe2geu7nSjwk;
	}

	private static void ctECI5wR4f8(DrawingScene drawingScene_0, UniversalBarShape universalBarShape_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1427: Unknown result type (might be due to invalid IL or missing references)
		//IL_1436: Unknown result type (might be due to invalid IL or missing references)
		//IL_1312: Unknown result type (might be due to invalid IL or missing references)
		//IL_1497: Unknown result type (might be due to invalid IL or missing references)
		//IL_152d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1538: Unknown result type (might be due to invalid IL or missing references)
		//IL_1543: Unknown result type (might be due to invalid IL or missing references)
		//IL_154e: Unknown result type (might be due to invalid IL or missing references)
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1587: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1597: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1362: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_181a: Unknown result type (might be due to invalid IL or missing references)
		//IL_181f: Unknown result type (might be due to invalid IL or missing references)
		//IL_182f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1834: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1628: Unknown result type (might be due to invalid IL or missing references)
		//IL_162a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_104b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0feb: Unknown result type (might be due to invalid IL or missing references)
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_116f: Unknown result type (might be due to invalid IL or missing references)
		//IL_117e: Unknown result type (might be due to invalid IL or missing references)
		//IL_118d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1696: Unknown result type (might be due to invalid IL or missing references)
		//IL_169b: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_123e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_1267: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		if (universalBarShape_0 == null)
		{
			return;
		}
		double num = double_1 - double_0;
		double num2 = double_3 - double_2;
		double x = 0.5 * (double_0 + double_1);
		double num3 = 0.5 * (double_2 + double_3);
		int num55;
		double num56;
		if (universalBarShape_0.Kind != UniversalBarShapeKind.Straight01)
		{
			if (universalBarShape_0.Kind != UniversalBarShapeKind.CrankedSplice)
			{
				if (universalBarShape_0.Kind != UniversalBarShapeKind.CrankedTopHook)
				{
					if (universalBarShape_0.Kind != UniversalBarShapeKind.CircularRingT3)
					{
						if (universalBarShape_0.Kind != UniversalBarShapeKind.HelicalSpiralSP)
						{
							if (universalBarShape_0.Kind != UniversalBarShapeKind.CrosstieC16)
							{
								Point val;
								if (universalBarShape_0.Kind != UniversalBarShapeKind.SingleHook02)
								{
									if (universalBarShape_0.Kind != UniversalBarShapeKind.DoubleHook05)
									{
										if (universalBarShape_0.Kind != UniversalBarShapeKind.PolylineSegments || universalBarShape_0.IsClosedLoop || universalBarShape_0.SegmentLengthsMm == null || universalBarShape_0.SegmentLengthsMm.Count != 5)
										{
											if (universalBarShape_0.SegmentPointsMm == null || universalBarShape_0.SegmentPointsMm.Count < 2)
											{
												if (!string.IsNullOrWhiteSpace(universalBarShape_0.DimSummaryText))
												{
													drawingScene_0.Texts.Add(new SceneText
													{
														X = x,
														Y = num3,
														Text = universalBarShape_0.DimSummaryText,
														Height = double_5,
														Layer = "HT_text",
														Align = "CENTER"
													});
												}
												return;
											}
											List<Point> segmentPointsMm = universalBarShape_0.SegmentPointsMm;
											int num4 = segmentPointsMm.Count - 1;
											List<Point> list = new List<Point>(num4);
											List<double> list2 = new List<double>(num4);
											for (int i = 0; i < num4; i++)
											{
												val = segmentPointsMm[i + 1];
												double x2 = val.X;
												val = segmentPointsMm[i];
												double num5 = x2 - val.X;
												val = segmentPointsMm[i + 1];
												double y = val.Y;
												val = segmentPointsMm[i];
												double num6 = y - val.Y;
												double num7 = Math.Max(1.0, Math.Sqrt(num5 * num5 + num6 * num6));
												list.Add(new Point(num5 / num7, num6 / num7));
												double item = ((universalBarShape_0.SegmentLengthsMm != null && i < universalBarShape_0.SegmentLengthsMm.Count && !(universalBarShape_0.SegmentLengthsMm[i] <= 0.0)) ? universalBarShape_0.SegmentLengthsMm[i] : num7);
												list2.Add(item);
											}
											double num8 = Math.Max(1.0, list2.Max());
											List<Point> list3 = new List<Point>(num4 + 1)
											{
												new Point(0.0, 0.0)
											};
											for (int j = 0; j < num4; j++)
											{
												double num9 = Math.Max(0.32, Math.Min(1.0, Math.Pow(list2[j] / num8, 0.5)));
												Point val2 = list3[list3.Count - 1];
												double x3 = val2.X;
												val = list[j];
												double num10 = x3 + val.X * num9;
												double y2 = val2.Y;
												val = list[j];
												list3.Add(new Point(num10, y2 + val.Y * num9));
											}
											if (universalBarShape_0.IsClosedLoop && list3.Count >= 4)
											{
												val = list3[list3.Count - 1];
												double x4 = val.X;
												val = list3[0];
												double num11 = x4 - val.X;
												val = list3[list3.Count - 1];
												double y3 = val.Y;
												val = list3[0];
												double num12 = y3 - val.Y;
												for (int k = 1; k < list3.Count; k++)
												{
													double num13 = (double)k / (double)num4;
													int index = k;
													val = list3[k];
													double num14 = val.X - num11 * num13;
													val = list3[k];
													list3[index] = new Point(num14, val.Y - num12 * num13);
												}
												list3[list3.Count - 1] = list3[0];
											}
											double num15 = list3.Min((Point p) => p.X);
											double num16 = list3.Max((Point p) => p.X);
											double num17 = list3.Min((Point p) => p.Y);
											double num18 = list3.Max((Point p) => p.Y);
											double num19 = Math.Max(0.05, num16 - num15);
											double num20 = num18 - num17;
											double num21 = 0.16 * num;
											double num22 = 0.28 * num2;
											double num23 = Math.Max(8.0, num - 2.0 * num21);
											double num24 = Math.Max(3.0, num2 - 2.0 * num22);
											double num25 = num23 / num19;
											double num26 = ((num20 <= 0.08) ? num25 : Math.Min(num24 / num20, 1.35 * num25));
											List<Point> list4 = new List<Point>(list3.Count);
											for (int num27 = 0; num27 < list3.Count; num27++)
											{
												double num28 = double_0 + num21;
												val = list3[num27];
												double num29 = num28 + (val.X - num15) * num25;
												double num31;
												if (!(num20 <= 0.08))
												{
													double num30 = double_2 + num22;
													val = list3[num27];
													num31 = num30 + (val.Y - num17) * num26;
												}
												else
												{
													num31 = num3 + 0.14 * num2;
												}
												double num32 = num31;
												list4.Add(new Point(num29, num32));
											}
											drawingScene_0.Polys.Add(new ScenePolyline
											{
												kjdsmf7ri0R = universalBarShape_0.IsClosedLoop,
												gl8sm2foyLO = list4,
												Layer = "HT_thep chu",
												Symbol = true
											});
											double num33 = list4.Average((Point p) => p.X);
											double num34 = list4.Average((Point p) => p.Y);
											int num35 = Math.Min(num4, 5);
											for (int num36 = 0; num36 < num35; num36++)
											{
												Point point_ = list4[num36];
												Point point_2 = list4[num36 + 1];
												double num37 = 0.5 * (point_.X + point_2.X);
												double num38 = 0.5 * (point_.Y + point_2.Y);
												string string_ = ((universalBarShape_0.SegmentLabels != null && num36 < universalBarShape_0.SegmentLabels.Count && !string.IsNullOrEmpty(universalBarShape_0.SegmentLabels[num36])) ? universalBarShape_0.SegmentLabels[num36] : $"{Math.Round(list2[num36]):0}");
												double num39 = point_2.X - point_.X;
												double num40 = point_2.Y - point_.Y;
												double num41 = Math.Max(1.0, Math.Sqrt(num39 * num39 + num40 * num40));
												double num42 = num39 / num41;
												double num43 = num40 / num41;
												if (!(num42 >= -1E-06) || (Math.Abs(num42) <= 1E-06 && num43 < 0.0))
												{
													num42 = 0.0 - num42;
													num43 = 0.0 - num43;
												}
												double num44 = 0.0 - num43;
												double num45 = num42;
												double double_6 = -1.0;
												if (universalBarShape_0.IsClosedLoop)
												{
													double_6 = ((!((num37 - num33) * num44 + (num38 - num34) * num45 < 0.0)) ? 1.0 : (-1.0));
												}
												GHeCIuUJmBQ(drawingScene_0, point_, point_2, string_, double_5, double_6, double_0, double_1, double_2, double_3);
											}
										}
										else
										{
											double num46 = double_0 + 0.08 * num;
											double num47 = double_1 - 0.08 * num;
											double num48 = num47 - num46;
											double num49 = num3 - 0.06 * num2;
											double num50 = num49 + 0.2 * num2;
											Point val3 = new Point(num46, num50);
											Point val4 = new Point(num46 + 0.19 * num48, num50);
											Point val5 = new Point(num46 + 0.29 * num48, num49);
											Point val6 = new Point(num46 + 0.71 * num48, num49);
											Point val7 = new Point(num46 + 0.81 * num48, num50);
											Point val8 = new Point(num47, num50);
											drawingScene_0.Polys.Add(new ScenePolyline
											{
												kjdsmf7ri0R = false,
												Layer = "HT_thep chu",
												Symbol = true,
												gl8sm2foyLO = new List<Point> { val3, val4, val5, val6, val7, val8 }
											});
											string string_2 = ((universalBarShape_0.SegmentLabels != null && universalBarShape_0.SegmentLabels.Count > 0) ? universalBarShape_0.SegmentLabels[0] : $"{universalBarShape_0.SegmentLengthsMm[0]:0}");
											string string_3 = ((universalBarShape_0.SegmentLabels != null && universalBarShape_0.SegmentLabels.Count > 1) ? universalBarShape_0.SegmentLabels[1] : $"{universalBarShape_0.SegmentLengthsMm[1]:0}");
											string string_4 = ((universalBarShape_0.SegmentLabels == null || universalBarShape_0.SegmentLabels.Count <= 2) ? $"{universalBarShape_0.SegmentLengthsMm[2]:0}" : universalBarShape_0.SegmentLabels[2]);
											string string_5 = ((universalBarShape_0.SegmentLabels != null && universalBarShape_0.SegmentLabels.Count > 3) ? universalBarShape_0.SegmentLabels[3] : $"{universalBarShape_0.SegmentLengthsMm[3]:0}");
											string string_6 = ((universalBarShape_0.SegmentLabels != null && universalBarShape_0.SegmentLabels.Count > 4) ? universalBarShape_0.SegmentLabels[4] : $"{universalBarShape_0.SegmentLengthsMm[4]:0}");
											GHeCIuUJmBQ(drawingScene_0, val3, val4, string_2, double_5, -1.0, double_0, double_1, double_2, double_3);
											GHeCIuUJmBQ(drawingScene_0, val4, val5, string_3, double_5, 1.0, double_0, double_1, double_2, double_3);
											GHeCIuUJmBQ(drawingScene_0, val5, val6, string_4, double_5, -1.0, double_0, double_1, double_2, double_3);
											GHeCIuUJmBQ(drawingScene_0, val6, val7, string_5, double_5, 1.0, double_0, double_1, double_2, double_3);
											GHeCIuUJmBQ(drawingScene_0, val7, val8, string_6, double_5, -1.0, double_0, double_1, double_2, double_3);
										}
									}
									else
									{
										double num51 = double_0 + 0.22 * num;
										double num52 = double_1 - 0.22 * num;
										double num53 = num3 - 0.14 * num2;
										double num54 = num3 + 0.26 * num2;
										Point val9 = new Point(num51, num54);
										Point val10 = new Point(num51, num53);
										Point val11 = new Point(num52, num53);
										Point val12 = new Point(num52, num54);
										drawingScene_0.Polys.Add(new ScenePolyline
										{
											kjdsmf7ri0R = false,
											Layer = "HT_thep chu",
											Symbol = true,
											gl8sm2foyLO = new List<Point> { val9, val10, val11, val12 }
										});
										GHeCIuUJmBQ(drawingScene_0, val9, val10, (!string.IsNullOrEmpty(universalBarShape_0.L1Text)) ? universalBarShape_0.L1Text : $"{universalBarShape_0.L1Mm:0}", double_5, 1.0, double_0, double_1, double_2, double_3);
										GHeCIuUJmBQ(drawingScene_0, val10, val11, string.IsNullOrEmpty(universalBarShape_0.L2Text) ? $"{universalBarShape_0.L2Mm:0}" : universalBarShape_0.L2Text, double_5, -1.0, double_0, double_1, double_2, double_3);
										GHeCIuUJmBQ(drawingScene_0, val11, val12, (!string.IsNullOrEmpty(universalBarShape_0.L3Text)) ? universalBarShape_0.L3Text : $"{universalBarShape_0.L3Mm:0}", double_5, -1.0, double_0, double_1, double_2, double_3);
									}
									return;
								}
								if (universalBarShape_0.SegmentPointsMm == null || universalBarShape_0.SegmentPointsMm.Count < 3)
								{
									num55 = 0;
								}
								else
								{
									val = universalBarShape_0.SegmentPointsMm[2];
									double y4 = val.Y;
									val = universalBarShape_0.SegmentPointsMm[1];
									num55 = ((y4 < val.Y - 1.0) ? 1 : 0);
									if (num55 != 0)
									{
										num56 = double_0 + 0.11 * num;
										goto IL_1119;
									}
								}
								num56 = double_0 + 0.2 * num;
								goto IL_1119;
							}
							double num57 = double_0 + 0.18 * num;
							double num58 = double_1 - 0.18 * num;
							double num59 = Math.Min(0.18 * num2, 0.055 * num);
							double num60 = 0.08 * num;
							double num61 = num3 - 0.14 * num2;
							double num62 = num61 + 2.0 * num59;
							double num63 = num61 + num59;
							List<Point> list5 = new List<Point>(24)
							{
								new Point(num57 + num60, num62)
							};
							for (int num64 = 0; num64 <= 8; num64++)
							{
								double num65 = Math.PI / 2.0 + Math.PI * (double)num64 / 8.0;
								list5.Add(new Point(num57 + num59 * Math.Cos(num65), num63 + num59 * Math.Sin(num65)));
							}
							for (int num66 = 0; num66 <= 8; num66++)
							{
								double num67 = -Math.PI / 2.0 + Math.PI * (double)num66 / 8.0;
								list5.Add(new Point(num58 + num59 * Math.Cos(num67), num63 + num59 * Math.Sin(num67)));
							}
							list5.Add(new Point(num58 - num60, num62));
							drawingScene_0.Polys.Add(new ScenePolyline
							{
								kjdsmf7ri0R = false,
								Layer = "HT_thep chu",
								Symbol = true,
								gl8sm2foyLO = list5
							});
							string text = $"{universalBarShape_0.HookMm:0}";
							string text2 = $"{universalBarShape_0.L2Mm:0}";
							drawingScene_0.Texts.Add(new SceneText
							{
								X = x,
								Y = num61 + 0.85 * num59,
								Text = text2,
								Height = double_5,
								Layer = "HT_text",
								Align = "CENTER"
							});
							drawingScene_0.Texts.Add(new SceneText
							{
								X = Math.Max(double_0 + 0.075 * num, num57 - num59 - 0.6 * double_5),
								Y = num63,
								Text = text,
								Height = double_5,
								Layer = "HT_text",
								Align = "CENTER",
								omusmaMeFcL = 90.0
							});
							drawingScene_0.Texts.Add(new SceneText
							{
								X = Math.Min(double_1 - 0.075 * num, num58 + num59 + 0.6 * double_5),
								Y = num63,
								Text = text,
								Height = double_5,
								Layer = "HT_text",
								Align = "CENTER",
								omusmaMeFcL = 90.0
							});
							return;
						}
						double num68 = double_0 + 0.11 * num;
						double num69 = double_1 - 0.11 * num;
						double num70 = double_2 + 0.62 * num2;
						double num71 = Math.Max(0.8 * double_4, 0.22 * num2);
						double num72 = 0.07 * (num69 - num68);
						double num73 = num68 + num72;
						double num74 = num69 - num72;
						double num75 = Math.Max(5.0 * double_4, num74 - num73);
						int num76 = 5;
						double num77 = num75 / 5.75;
						double num78 = 0.44 * num77;
						List<Point> list6 = new List<Point>(64)
						{
							new Point(num68, num70),
							new Point(num73, num70)
						};
						for (int num79 = 0; num79 <= num76 * 12; num79++)
						{
							double num80 = (double)num79 / 12.0;
							double num81 = num73 + num78 + num77 * num80 - num78 * Math.Cos(Math.PI * 2.0 * num80);
							double num82 = num70 + num71 * Math.Sin(Math.PI * 2.0 * num80);
							list6.Add(new Point(num81, num82));
						}
						list6.Add(new Point(num69, num70));
						drawingScene_0.Polys.Add(new ScenePolyline
						{
							kjdsmf7ri0R = false,
							gl8sm2foyLO = list6,
							Layer = "HT_thep chu",
							Symbol = true
						});
						drawingScene_0.Texts.Add(new SceneText
						{
							X = x,
							Y = num70 - num71 - 0.75 * double_5,
							Text = $"D={universalBarShape_0.DiameterMm:0} a{universalBarShape_0.PitchMm:0} ({universalBarShape_0.Turns:0.#}v)",
							Height = double_5,
							Layer = "HT_text",
							Align = "CENTER"
						});
						return;
					}
					double num83 = double_0 + 0.3 * num;
					double num84 = num3;
					double num85 = Math.Min(0.35 * num2, 0.14 * num);
					drawingScene_0.Circles.Add(new SceneCircle
					{
						CX = num83,
						CY = num84,
						R = num85,
						Layer = "HT_thep chu",
						Fill = "",
						Symbol = true
					});
					double num86 = Math.Max(0.28 * double_4, 0.15 * num85);
					double double_7 = Math.Max(0.8 * double_4, num85 * 0.48);
					double num87 = Math.PI / 4.0;
					Point point_3 = new Point(num83 + (num85 - num86) * Math.Cos(num87), num84 + (num85 - num86) * Math.Sin(num87));
					C6DCI1BWSHI(drawingScene_0, num83, num84, num85, point_3, num86, double_7, bool_0: false, "HT_thep chu", bool_1: true);
					double x5 = double_0 + 0.5 * num;
					if (!(universalBarShape_0.HookMm <= 0.0))
					{
						drawingScene_0.Texts.Add(new SceneText
						{
							X = x5,
							Y = num3 + 0.17 * num2,
							Text = $"D={universalBarShape_0.DiameterMm:0}",
							Height = double_5,
							Layer = "HT_text",
							Align = "LEFT"
						});
						drawingScene_0.Texts.Add(new SceneText
						{
							X = x5,
							Y = num3 - 0.17 * num2,
							Text = $"Móc 2x{universalBarShape_0.HookMm:0}",
							Height = double_5,
							Layer = "HT_text",
							Align = "LEFT"
						});
					}
					else
					{
						drawingScene_0.Texts.Add(new SceneText
						{
							X = x5,
							Y = num3,
							Text = $"D={universalBarShape_0.DiameterMm:0}",
							Height = double_5,
							Layer = "HT_text",
							Align = "LEFT"
						});
					}
					return;
				}
				double num88 = double_0 + 0.09 * num;
				double num89 = double_1 - 0.17 * num;
				double num90 = num89 - num88;
				double num91 = num88 + 0.23 * num90;
				double num92 = num88 + 0.37 * num90;
				double num93 = num3 + 0.06 * num2;
				double num94 = num93 + 0.16 * num2;
				double num95 = num3 - 0.28 * num2;
				Point val13 = new Point(num88, num94);
				Point val14 = new Point(num91, num94);
				Point val15 = new Point(num92, num93);
				Point val16 = new Point(num89, num93);
				Point val17 = new Point(num89, num95);
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point> { val13, val14, val15, val16, val17 }
				});
				string string_7 = (string.IsNullOrEmpty(universalBarShape_0.L1Text) ? $"{universalBarShape_0.L1Mm:0}" : universalBarShape_0.L1Text);
				string text3;
				if (string.IsNullOrEmpty(universalBarShape_0.L2Text))
				{
					text3 = ((!(universalBarShape_0.L2Mm > 0.0)) ? "" : $"{universalBarShape_0.L2Mm:0}");
				}
				else
				{
					text3 = universalBarShape_0.L2Text;
				}
				string string_8 = (string.IsNullOrEmpty(universalBarShape_0.L3Text) ? $"{universalBarShape_0.L3Mm:0}" : universalBarShape_0.L3Text);
				string string_9 = ((!string.IsNullOrEmpty(universalBarShape_0.L4Text)) ? universalBarShape_0.L4Text : $"{universalBarShape_0.L4Mm:0}");
				GHeCIuUJmBQ(drawingScene_0, val13, val14, string_7, double_5, -1.0, double_0, double_1, double_2, double_3);
				if (!string.IsNullOrEmpty(text3))
				{
					GHeCIuUJmBQ(drawingScene_0, val14, val15, text3, double_5, 1.0, double_0, double_1, double_2, double_3);
				}
				GHeCIuUJmBQ(drawingScene_0, val15, val16, string_8, double_5, -1.0, double_0, double_1, double_2, double_3);
				GHeCIuUJmBQ(drawingScene_0, val16, val17, string_9, double_5, -1.0, double_0, double_1, double_2, double_3);
				return;
			}
			double num96 = double_0 + 0.1 * num;
			double num97 = double_1 - 0.1 * num;
			double num98 = num97 - num96;
			bool flag = universalBarShape_0.L1Mm > universalBarShape_0.L3Mm * 1.3;
			double num99 = num96 + ((!flag) ? 0.24 : 0.56) * num98;
			double num100 = num96 + ((!flag) ? 0.38 : 0.7) * num98;
			double num101 = num3 - 0.04 * num2;
			double num102 = num101 + 0.18 * num2;
			double num103 = (flag ? num101 : num102);
			double num104 = (flag ? num102 : num101);
			Point val18 = new Point(num96, num103);
			Point val19 = new Point(num99, num103);
			Point val20 = new Point(num100, num104);
			Point val21 = new Point(num97, num104);
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = "HT_thep chu",
				Symbol = true,
				gl8sm2foyLO = new List<Point> { val18, val19, val20, val21 }
			});
			string string_10 = ((!string.IsNullOrEmpty(universalBarShape_0.L1Text)) ? universalBarShape_0.L1Text : $"{universalBarShape_0.L1Mm:0}");
			string text4;
			if (string.IsNullOrEmpty(universalBarShape_0.L2Text))
			{
				text4 = ((!(universalBarShape_0.L2Mm > 0.0)) ? "" : $"{universalBarShape_0.L2Mm:0}");
			}
			else
			{
				text4 = universalBarShape_0.L2Text;
			}
			string string_11 = (string.IsNullOrEmpty(universalBarShape_0.L3Text) ? $"{universalBarShape_0.L3Mm:0}" : universalBarShape_0.L3Text);
			GHeCIuUJmBQ(drawingScene_0, val18, val19, string_10, double_5, -1.0, double_0, double_1, double_2, double_3);
			if (!string.IsNullOrEmpty(text4))
			{
				GHeCIuUJmBQ(drawingScene_0, val19, val20, text4, double_5, 1.0, double_0, double_1, double_2, double_3);
			}
			GHeCIuUJmBQ(drawingScene_0, val20, val21, string_11, double_5, -1.0, double_0, double_1, double_2, double_3);
			return;
		}
		double num105 = double_0 + 0.12 * num;
		double num106 = double_1 - 0.12 * num;
		double num107 = num3 + 0.08 * num2;
		Point point_4 = new Point(num105, num107);
		Point point_5 = new Point(num106, num107);
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = point_4.X,
			Y1 = point_4.Y,
			X2 = point_5.X,
			Y2 = point_5.Y,
			Layer = "HT_thep chu",
			Symbol = true
		});
		string string_12 = ((!string.IsNullOrEmpty(universalBarShape_0.L1Text)) ? universalBarShape_0.L1Text : $"{universalBarShape_0.L1Mm:0}");
		GHeCIuUJmBQ(drawingScene_0, point_4, point_5, string_12, double_5, -1.0, double_0, double_1, double_2, double_3);
		return;
		IL_1119:
		double num108 = num56;
		double num109 = ((num55 != 0) ? (double_1 - 0.2 * num) : (double_1 - 0.11 * num));
		double num110 = ((num55 != 0) ? (num3 - 0.24 * num2) : (num3 - 0.14 * num2));
		double num111 = ((num55 != 0) ? (num3 + 0.16 * num2) : (num3 + 0.26 * num2));
		List<Point> list7 = ((num55 == 0) ? new List<Point>
		{
			new Point(num108, num111),
			new Point(num108, num110),
			new Point(num109, num110)
		} : new List<Point>
		{
			new Point(num108, num111),
			new Point(num109, num111),
			new Point(num109, num110)
		});
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			gl8sm2foyLO = list7,
			Layer = "HT_thep chu",
			Symbol = true
		});
		string string_13 = ((!string.IsNullOrEmpty(universalBarShape_0.L1Text)) ? universalBarShape_0.L1Text : $"{universalBarShape_0.L1Mm:0}");
		string string_14 = ((!string.IsNullOrEmpty(universalBarShape_0.L2Text)) ? universalBarShape_0.L2Text : $"{universalBarShape_0.L2Mm:0}");
		if (num55 != 0)
		{
			GHeCIuUJmBQ(drawingScene_0, list7[0], list7[1], string_14, double_5, -1.0, double_0, double_1, double_2, double_3);
			GHeCIuUJmBQ(drawingScene_0, list7[1], list7[2], string_13, double_5, -1.0, double_0, double_1, double_2, double_3);
		}
		else
		{
			GHeCIuUJmBQ(drawingScene_0, list7[0], list7[1], string_13, double_5, 1.0, double_0, double_1, double_2, double_3);
			GHeCIuUJmBQ(drawingScene_0, list7[1], list7[2], string_14, double_5, -1.0, double_0, double_1, double_2, double_3);
		}
	}

	private static void GHeCIuUJmBQ(DrawingScene drawingScene_0, Point point_0, Point point_1, string string_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		double num = point_1.X - point_0.X;
		double num2 = point_1.Y - point_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			if (!(num4 >= -1E-06) || (Math.Abs(num4) <= 1E-06 && num5 < 0.0))
			{
				num4 = 0.0 - num4;
				num5 = 0.0 - num5;
			}
			double num6 = Math.Atan2(num5, num4) * 180.0 / Math.PI;
			double num7 = (0.0 - num5) * double_1;
			double num8 = num4 * double_1;
			double num9 = 0.72 * double_0;
			double num10 = double_3 - double_2;
			double num11 = double_5 - double_4;
			double x = D4VCycLNd6Z(0.5 * (point_0.X + point_1.X) + num7 * num9, double_2 + 0.07 * num10, double_3 - 0.07 * num10);
			double y = D4VCycLNd6Z(0.5 * (point_0.Y + point_1.Y) + num8 * num9, double_4 + 0.1 * num11, double_5 - 0.1 * num11);
			drawingScene_0.Texts.Add(new SceneText
			{
				X = x,
				Y = y,
				Text = string_0,
				Height = double_0,
				Layer = "HT_text",
				Align = "CENTER",
				omusmaMeFcL = ((Math.Abs(num6) >= 0.5) ? num6 : 0.0)
			});
		}
	}

	private static void C6DCI1BWSHI(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, Point point_0, double double_3, double double_4, bool bool_0, string string_0, bool bool_1)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		double num = point_0.X - double_0;
		double num2 = point_0.Y - double_1;
		double num3 = Math.Max(0.001, Math.Sqrt(num * num + num2 * num2));
		Point val = new Point(num / num3, num2 / num3);
		Point val2 = new Point(0.0 - val.Y, val.X);
		Point val3 = new Point(double_0 + (double_2 - double_3) * val.X, double_1 + (double_2 - double_3) * val.Y);
		double num4 = ((!bool_0) ? 135.0 : 90.0) * Math.PI / 180.0;
		double num5 = Math.Cos(num4);
		double num6 = Math.Sin(num4);
		for (int i = 0; i < 2; i++)
		{
			double num7 = ((i != 0) ? (-1.0) : 1.0);
			List<Point> list = new List<Point>(6);
			for (int j = 0; j <= 4; j++)
			{
				double num8 = num7 * (num4 * (double)j / 4.0);
				double num9 = Math.Cos(num8);
				double num10 = Math.Sin(num8);
				list.Add(new Point(val3.X + double_3 * (num9 * val.X + num10 * val2.X), val3.Y + double_3 * (num9 * val.Y + num10 * val2.Y)));
			}
			Point val4 = new Point((0.0 - num6) * val.X + num7 * num5 * val2.X, (0.0 - num6) * val.Y + num7 * num5 * val2.Y);
			Point val5 = list[list.Count - 1];
			list.Add(new Point(val5.X + double_4 * val4.X, val5.Y + double_4 * val4.Y));
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = false,
				gl8sm2foyLO = list,
				Layer = string_0,
				Symbol = bool_1
			});
		}
	}

	private static K1atJNRe2geu7nSjwk64 gdKCI7uKHsj(CircularColumnGroupModel circularColumnGroupModel_0, List<CircularColumnBoqRow> list_0, double double_0, double double_1, double double_2, double double_3, double double_4 = 1.0)
	{
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk = new K1atJNRe2geu7nSjwk64();
		DrawingScene scene = k1atJNRe2geu7nSjwk.Scene;
		double[] array = new double[6] { 0.24, 0.14, 0.16, 0.12, 0.17, 0.17 };
		double[] array2 = new double[array.Length + 1];
		array2[0] = 0.0;
		for (int i = 0; i < array.Length; i++)
		{
			array2[i + 1] = array2[i] + array[i] * double_3;
		}
		double num = Math.Max(0.8, Math.Sqrt(double_4));
		double num2 = 0.0;
		double num3 = 5.4 * double_2 * double_4;
		double num4 = 6.0 * double_2 * double_4;
		double num5 = 5.2 * double_2 * double_4;
		double height = Math.Min(2.0 * double_2 * num, double_3 * 0.0155);
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * double_3,
			Y = num2 - 2.3 * double_2 * double_4,
			Text = "BẢNG KHỐI LƯỢNG BÊ TÔNG & VÁN KHUÔN (" + (circularColumnGroupModel_0.ConcreteGrade ?? "B25") + ")",
			Height = Math.Min(2.8 * double_2 * num, 2.8 * double_2),
			Layer = "HT_Name",
			Align = "CENTER"
		});
		double num6 = num2 - num3;
		double num7 = num6 - num4;
		scene.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_net khung",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(array2[0], num7),
				new Point(array2[6], num7),
				new Point(array2[6], num6),
				new Point(array2[0], num6)
			}
		});
		string[] array3 = new string[6] { "TẦNG / CẤU KIỆN", "Đ.KÍNH", "H THÔNG THỦY", "SL CỘT", "BÊ TÔNG", "VÁN KHUÔN" };
		string[] array4 = new string[6] { "", "(mm)", "(mm)", "(cấu kiện)", "(m³)", "(m²)" };
		for (int j = 0; j < 6; j++)
		{
			if (j > 0)
			{
				scene.Lines.Add(new SceneLine
				{
					X1 = array2[j],
					Y1 = num6,
					X2 = array2[j],
					Y2 = num7,
					Layer = "HT_net manh",
					Symbol = true
				});
			}
			double x = 0.5 * (array2[j] + array2[j + 1]);
			if (!string.IsNullOrEmpty(array4[j]))
			{
				scene.Texts.Add(new SceneText
				{
					X = x,
					Y = num7 + 0.67 * num4,
					Text = array3[j],
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = x,
					Y = num7 + 0.28 * num4,
					Text = array4[j],
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
			}
			else
			{
				scene.Texts.Add(new SceneText
				{
					X = x,
					Y = 0.5 * (num6 + num7),
					Text = array3[j],
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
			}
		}
		double num8 = num7;
		foreach (CircularColumnBoqRow item in list_0)
		{
			double num9 = num8 - num5;
			double y = 0.5 * (num8 + num9);
			bool isTotalRow = item.IsTotalRow;
			scene.Lines.Add(new SceneLine
			{
				X1 = array2[0],
				Y1 = num9,
				X2 = array2[6],
				Y2 = num9,
				Layer = ((!isTotalRow) ? "HT_net manh" : "HT_net khung"),
				Symbol = true
			});
			for (int k = 0; k <= 6; k++)
			{
				if (!isTotalRow || k <= 0 || k >= 4)
				{
					string layer = ((k != 0 && k != 6) ? "HT_net manh" : "HT_net khung");
					scene.Lines.Add(new SceneLine
					{
						X1 = array2[k],
						Y1 = num8,
						X2 = array2[k],
						Y2 = num9,
						Layer = layer,
						Symbol = true
					});
				}
			}
			if (!isTotalRow)
			{
				scene.Texts.Add(new SceneText
				{
					X = array2[0] + 1.8 * double_2,
					Y = y,
					Text = item.StoryName,
					Height = height,
					Layer = "HT_text",
					Align = "LEFT"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[1] + array2[2]),
					Y = y,
					Text = ((item.DiameterMm <= 0.0) ? "-" : $"D{item.DiameterMm:0}"),
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[2] + array2[3]),
					Y = y,
					Text = $"{item.ClearHeightMm:0}",
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[3] + array2[4]),
					Y = y,
					Text = $"{item.ColumnCount}",
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[4] + array2[5]),
					Y = y,
					Text = item.ConcreteVolumeM3.ToString("0.00", CultureInfo.InvariantCulture),
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[5] + array2[6]),
					Y = y,
					Text = item.FormworkAreaM2.ToString("0.00", CultureInfo.InvariantCulture),
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
			}
			else
			{
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[0] + array2[4]),
					Y = y,
					Text = "TỔNG KHỐI LƯỢNG BÊ TÔNG & VÁN KHUÔN",
					Height = height,
					Layer = "HT_Link",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[4] + array2[5]),
					Y = y,
					Text = item.ConcreteVolumeM3.ToString("0.00", CultureInfo.InvariantCulture),
					Height = height,
					Layer = "HT_Link",
					Align = "CENTER"
				});
				scene.Texts.Add(new SceneText
				{
					X = 0.5 * (array2[5] + array2[6]),
					Y = y,
					Text = item.FormworkAreaM2.ToString("0.00", CultureInfo.InvariantCulture),
					Height = height,
					Layer = "HT_Link",
					Align = "CENTER"
				});
			}
			num8 = num9;
		}
		k1atJNRe2geu7nSjwk.BlockHandles.Add(new CircularColumnBlockHitInfo
		{
			BlockKey = "BOQ",
			Label = "Bảng bê tông & ván khuôn",
			BoundsScene = new Rect(new Point(array2[0], num8), new Point(array2[6], num2))
		});
		return k1atJNRe2geu7nSjwk;
	}

	private static List<CircularColumnBbsItem> rsuCIOOimTP(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, int int_0, int int_1, out List<zWfH01RlTNyaqNhgHUQX> list_1)
	{
		//IL_1696: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_130b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1328: Unknown result type (might be due to invalid IL or missing references)
		//IL_1345: Unknown result type (might be due to invalid IL or missing references)
		//IL_1362: Unknown result type (might be due to invalid IL or missing references)
		//IL_1378: Unknown result type (might be due to invalid IL or missing references)
		//IL_1398: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c7: Unknown result type (might be due to invalid IL or missing references)
		List<CircularColumnBbsItem> jMoRM56X3uP = new List<CircularColumnBbsItem>();
		list_1 = new List<zWfH01RlTNyaqNhgHUQX>(list_0.Count);
		for (int i = 0; i < list_0.Count; i++)
		{
			list_1.Add(new zWfH01RlTNyaqNhgHUQX
			{
				StoryIndex = i
			});
		}
		string hostMark = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1");
		string steelGrade = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.MainSteelGrade)) ? circularColumnGroupModel_0.MainSteelGrade : "CB400-V");
		string steelGrade2 = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.StirrupSteelGrade)) ? circularColumnGroupModel_0.StirrupSteelGrade : "CB300-T");
		int s1mRMWpBv4g = 1;
		Dictionary<string, int> ALQRMS0Q5sg = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, CircularColumnBbsItem> xRhRM8AB30b = new Dictionary<string, CircularColumnBbsItem>(StringComparer.Ordinal);
		List<jhV4CORlGuX8x9rOfr14> list = Kh8CIx5k0AM(circularColumnGroupModel_0, list_0, int_1);
		if (list_0.Count > 0 && list.Count > 0 && list[0].JIhRlyGHTMK)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H2 = list_0[0];
			jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr15 = list[0];
			bool flag;
			int num = ((!(flag = jhV4CORlGuX8x9rOfr15.RiYRl8cW614 > jhV4CORlGuX8x9rOfr15.RakRlWQraga + 10.0)) ? sb2AuURegHBPg0yPio6H2.zOfRedxEb7f : ((sb2AuURegHBPg0yPio6H2.zOfRedxEb7f + 1) / 2));
			int num2 = (flag ? Math.Max(0, sb2AuURegHBPg0yPio6H2.zOfRedxEb7f - num) : 0);
			double num3 = XFECyNZTxXL(jhV4CORlGuX8x9rOfr15.RakRlWQraga - jhV4CORlGuX8x9rOfr15.QgPRlSXegEq, int_1);
			double barLengthMm = XFECyNZTxXL(jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV + num3, int_1);
			list_1[0].QJLRl3Jjw7t = IUkCyZwqnU7("FD", new CircularColumnBbsItem
			{
				HostMark = hostMark,
				StoryRangeText = sb2AuURegHBPg0yPio6H2.LevelName,
				StoryIndex = 0,
				Category = "Mũ/Chờ",
				Description = ((!flag) ? ("Thép chờ chân cột " + sb2AuURegHBPg0yPio6H2.LevelName + " [D]") : ("Thép chờ chân cột " + sb2AuURegHBPg0yPio6H2.LevelName + " (Nhóm 1)")),
				DiameterMm = sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp,
				SteelGrade = steelGrade,
				BarLengthMm = barLengthMm,
				QuantityPerColumn = num,
				ColumnCount = int_0,
				ShapeSpec = lZZCIdhVWUY(jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV, num3, sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp)
			}, sb2AuURegHBPg0yPio6H2.LevelName);
			if (flag && num2 > 0)
			{
				double num4 = XFECyNZTxXL(jhV4CORlGuX8x9rOfr15.RiYRl8cW614 - jhV4CORlGuX8x9rOfr15.QgPRlSXegEq, int_1);
				double barLengthMm2 = XFECyNZTxXL(jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV + num4, int_1);
				list_1[0].d11RlZF3BM6 = IUkCyZwqnU7("FD", new CircularColumnBbsItem
				{
					HostMark = hostMark,
					StoryRangeText = sb2AuURegHBPg0yPio6H2.LevelName,
					StoryIndex = 0,
					Category = "Mũ/Chờ",
					Description = $"Thép chờ chân cột {sb2AuURegHBPg0yPio6H2.LevelName} (Nhóm 2 - Nối so le KC={jhV4CORlGuX8x9rOfr15.TT2RlfJhSXG:0})",
					DiameterMm = sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp,
					SteelGrade = steelGrade,
					BarLengthMm = barLengthMm2,
					QuantityPerColumn = num2,
					ColumnCount = int_0,
					ShapeSpec = lZZCIdhVWUY(jhV4CORlGuX8x9rOfr15.CN1Rl5S2rIV, num4, sb2AuURegHBPg0yPio6H2.Ve1ReYxosHp)
				}, sb2AuURegHBPg0yPio6H2.LevelName);
			}
		}
		for (int j = 0; j < list_0.Count && j < list.Count; j++)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H3 = list_0[j];
			jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr16 = list[j];
			if (j > 0 && list[j - 1].YPbRlkkhr5L)
			{
				jhV4CORlGuX8x9rOfr14 jhV4CORlGuX8x9rOfr17 = list[j - 1];
				double num5 = XFECyNZTxXL(jhV4CORlGuX8x9rOfr17.LYuRlp0ag6b - jhV4CORlGuX8x9rOfr17.FbvRldyN7uf, int_1);
				list_1[j].DJxRlPNjig4 = IUkCyZwqnU7("LONG", new CircularColumnBbsItem
				{
					HostMark = hostMark,
					StoryRangeText = sb2AuURegHBPg0yPio6H3.LevelName,
					StoryIndex = j,
					Category = "Mũ/Chờ",
					Description = ((jhV4CORlGuX8x9rOfr17.mU7RlYRBnUx <= 0) ? ("Thép chờ chuyển tiết diện " + sb2AuURegHBPg0yPio6H3.LevelName) : ("Thép chờ chuyển tiết diện " + sb2AuURegHBPg0yPio6H3.LevelName + " (Nhóm 1)")),
					DiameterMm = sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp,
					SteelGrade = steelGrade,
					BarLengthMm = num5,
					QuantityPerColumn = jhV4CORlGuX8x9rOfr17.vPyRlFcvPuT,
					ColumnCount = int_0,
					ShapeSpec = aSjCIY0yB4F(num5, sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp)
				}, sb2AuURegHBPg0yPio6H3.LevelName);
				if (jhV4CORlGuX8x9rOfr17.mU7RlYRBnUx > 0)
				{
					double num6 = XFECyNZTxXL(jhV4CORlGuX8x9rOfr17.OcZRltIToHD - jhV4CORlGuX8x9rOfr17.FbvRldyN7uf, int_1);
					list_1[j].FPjRlRCIXSY = IUkCyZwqnU7("LONG", new CircularColumnBbsItem
					{
						HostMark = hostMark,
						StoryRangeText = sb2AuURegHBPg0yPio6H3.LevelName,
						StoryIndex = j,
						Category = "Mũ/Chờ",
						Description = $"Thép chờ chuyển tiết diện {sb2AuURegHBPg0yPio6H3.LevelName} (Nhóm 2 - Nối so le KC={jhV4CORlGuX8x9rOfr17.vpSRlzS8e2u:0})",
						DiameterMm = sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp,
						SteelGrade = steelGrade,
						BarLengthMm = num6,
						QuantityPerColumn = jhV4CORlGuX8x9rOfr17.mU7RlYRBnUx,
						ColumnCount = int_0,
						ShapeSpec = aSjCIY0yB4F(num6, sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp)
					}, sb2AuURegHBPg0yPio6H3.LevelName);
				}
			}
			UniversalBarShape shapeSpec = Dn0CIoQRhgC(jhV4CORlGuX8x9rOfr16, bool_0: false, sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp, int_1, out var double_);
			list_1[j].sFaRlJdTdmD = IUkCyZwqnU7("LONG", new CircularColumnBbsItem
			{
				HostMark = hostMark,
				StoryRangeText = sb2AuURegHBPg0yPio6H3.LevelName,
				StoryIndex = j,
				Category = "Thép dọc",
				Description = ((!jhV4CORlGuX8x9rOfr16.tvwRl6pigUL) ? ("Thép dọc " + sb2AuURegHBPg0yPio6H3.LevelName) : ("Thép dọc " + sb2AuURegHBPg0yPio6H3.LevelName + " (Nhóm 1)")),
				DiameterMm = sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp,
				SteelGrade = steelGrade,
				BarLengthMm = double_,
				QuantityPerColumn = jhV4CORlGuX8x9rOfr16.CCCRlrdTWMB,
				ColumnCount = int_0,
				ShapeSpec = shapeSpec
			}, sb2AuURegHBPg0yPio6H3.LevelName);
			if (jhV4CORlGuX8x9rOfr16.tvwRl6pigUL && jhV4CORlGuX8x9rOfr16.o2HRlXloL1K > 0)
			{
				UniversalBarShape shapeSpec2 = Dn0CIoQRhgC(jhV4CORlGuX8x9rOfr16, bool_0: true, sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp, int_1, out var double_2);
				list_1[j].CEURlDNStiJ = IUkCyZwqnU7("LONG", new CircularColumnBbsItem
				{
					HostMark = hostMark,
					StoryRangeText = sb2AuURegHBPg0yPio6H3.LevelName,
					StoryIndex = j,
					Category = "Thép dọc",
					Description = $"Thép dọc {sb2AuURegHBPg0yPio6H3.LevelName} (Nhóm 2 - Nối so le KC={jhV4CORlGuX8x9rOfr16.TT2RlfJhSXG:0})",
					DiameterMm = sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp,
					SteelGrade = steelGrade,
					BarLengthMm = double_2,
					QuantityPerColumn = jhV4CORlGuX8x9rOfr16.o2HRlXloL1K,
					ColumnCount = int_0,
					ShapeSpec = shapeSpec2
				}, sb2AuURegHBPg0yPio6H3.LevelName);
			}
			if (!jhV4CORlGuX8x9rOfr16.YPbRlkkhr5L && jhV4CORlGuX8x9rOfr16.I3ARMU06dPp > 0)
			{
				UniversalBarShape shapeSpec3 = l2DCIkME9YM(jhV4CORlGuX8x9rOfr16, sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp, int_1, out var double_3);
				list_1[j].CEERlbBq4od = IUkCyZwqnU7("LONG", new CircularColumnBbsItem
				{
					HostMark = hostMark,
					StoryRangeText = sb2AuURegHBPg0yPio6H3.LevelName,
					StoryIndex = j,
					Category = "Thép dọc",
					Description = "Thép cắt/uốn dừng tại " + sb2AuURegHBPg0yPio6H3.lbIRea3u8v7,
					DiameterMm = sb2AuURegHBPg0yPio6H3.Ve1ReYxosHp,
					SteelGrade = steelGrade,
					BarLengthMm = double_3,
					QuantityPerColumn = jhV4CORlGuX8x9rOfr16.I3ARMU06dPp,
					ColumnCount = int_0,
					ShapeSpec = shapeSpec3
				}, sb2AuURegHBPg0yPio6H3.LevelName);
			}
		}
		for (int k = 0; k < list_0.Count; k++)
		{
			sb2AuURegHBPg0yPio6H sb2AuURegHBPg0yPio6H4 = list_0[k];
			double num7 = Math.Max(60.0, sb2AuURegHBPg0yPio6H4.DiameterMm - 2.0 * sb2AuURegHBPg0yPio6H4.CoverMm + sb2AuURegHBPg0yPio6H4.KxqRettE8IL);
			double num8 = XFECyNZTxXL(Math.Max(75.0, 10.0 * sb2AuURegHBPg0yPio6H4.KxqRettE8IL), 5);
			double num9 = sb2AuURegHBPg0yPio6H4.hlLReoMgmoV + Math.Max(20.0, circularColumnGroupModel_0.StirrupOffset);
			double num10 = sb2AuURegHBPg0yPio6H4.tlGReAcBlYC - Math.Max(20.0, circularColumnGroupModel_0.StirrupOffset);
			if (!sb2AuURegHBPg0yPio6H4.w3uRlsw1Gun)
			{
				int num11 = lMKCyHx58rg(circularColumnGroupModel_0, sb2AuURegHBPg0yPio6H4, num9, num10).Count;
				if (circularColumnGroupModel_0.EnableBeamJointStirrups && sb2AuURegHBPg0yPio6H4.h6eReEEBOBr > 120.0)
				{
					double num12 = Math.Max(50.0, sb2AuURegHBPg0yPio6H4.SpacingSupportMm);
					num11 += (int)Math.Floor(Math.Max(0.0, sb2AuURegHBPg0yPio6H4.h6eReEEBOBr - 100.0) / num12) + 1;
				}
				double barLengthMm3 = XFECyNZTxXL(Math.PI * num7 + 2.0 * num8, int_1);
				list_1[k].Db9RlvOxgW9 = IUkCyZwqnU7("STIR", new CircularColumnBbsItem
				{
					HostMark = hostMark,
					StoryRangeText = sb2AuURegHBPg0yPio6H4.LevelName,
					StoryIndex = k,
					Category = "Cốt đai",
					Description = $"Đai tròn D{sb2AuURegHBPg0yPio6H4.DiameterMm:0} a{sb2AuURegHBPg0yPio6H4.SpacingSupportMm:0}/{sb2AuURegHBPg0yPio6H4.AgnRlnBR9QL:0}",
					DiameterMm = sb2AuURegHBPg0yPio6H4.KxqRettE8IL,
					SteelGrade = steelGrade2,
					BarLengthMm = barLengthMm3,
					QuantityPerColumn = Math.Max(1, num11),
					ColumnCount = int_0,
					ShapeSpec = new UniversalBarShape
					{
						Kind = UniversalBarShapeKind.CircularRingT3,
						ShapeCode = "T3",
						DiameterMm = num7,
						HookMm = num8,
						L1Mm = num7,
						L2Mm = num8,
						L1Text = $"{num7:0}",
						L2Text = $"{num8:0}",
						GocText = $"Móc 2x{num8:0}",
						DimSummaryText = $"D={num7:0} (2x{num8:0})"
					}
				}, sb2AuURegHBPg0yPio6H4.LevelName);
			}
			else
			{
				double num13 = Math.Max(30.0, sb2AuURegHBPg0yPio6H4.SpacingSupportMm);
				double num14 = Math.Max(200.0, num10 - num9);
				double num15 = num14 / num13;
				double num16 = Math.Max(0, circularColumnGroupModel_0.SpiralBaseFinishingTurns) + Math.Max(0, circularColumnGroupModel_0.SpiralTopFinishingTurns);
				double num17 = Math.Sqrt(Math.Pow(Math.PI * num7, 2.0) + num13 * num13);
				double barLengthMm4 = XFECyNZTxXL(num15 * num17 + num16 * Math.PI * num7 + 2.0 * num8, int_1);
				list_1[k].Db9RlvOxgW9 = IUkCyZwqnU7("STIR", new CircularColumnBbsItem
				{
					HostMark = hostMark,
					StoryRangeText = sb2AuURegHBPg0yPio6H4.LevelName,
					StoryIndex = k,
					Category = "Cốt đai",
					Description = $"Đai xoắn ốc {sb2AuURegHBPg0yPio6H4.LevelName} a{num13:0}",
					DiameterMm = sb2AuURegHBPg0yPio6H4.KxqRettE8IL,
					SteelGrade = steelGrade2,
					BarLengthMm = barLengthMm4,
					QuantityPerColumn = 1,
					ColumnCount = int_0,
					ShapeSpec = new UniversalBarShape
					{
						Kind = UniversalBarShapeKind.HelicalSpiralSP,
						ShapeCode = "SP",
						DiameterMm = num7,
						PitchMm = num13,
						HeightMm = num14,
						Turns = Math.Round(num15 + num16, 1),
						FinishingTurns = (int)num16,
						HookMm = num8,
						L1Mm = num7,
						L2Mm = num13,
						L3Mm = num14,
						L1Text = $"{num7:0}",
						L2Text = $"{num13:0}",
						L3Text = $"{num14:0}",
						GocText = $"{num15 + num16:0.#} vòng",
						DimSummaryText = $"D={num7:0}, a={num13:0}, H={num14:0}"
					}
				}, sb2AuURegHBPg0yPio6H4.LevelName);
			}
			if (sb2AuURegHBPg0yPio6H4.kRvRlHCLFI7 == null || sb2AuURegHBPg0yPio6H4.kRvRlHCLFI7.Count <= 0)
			{
				continue;
			}
			CircularColumnLinkStirrupItem npQclOnw7dBsywanZL98 = ((k >= circularColumnGroupModel_0.StructuralStirrupList.Count) ? null : circularColumnGroupModel_0.StructuralStirrupList[k]);
			double num18 = ((npQclOnw7dBsywanZL98 == null) ? sb2AuURegHBPg0yPio6H4.KxqRettE8IL : xEHCyjinPHS(npQclOnw7dBsywanZL98.Diameter, sb2AuURegHBPg0yPio6H4.KxqRettE8IL));
			double num19 = ((npQclOnw7dBsywanZL98 != null && !(npQclOnw7dBsywanZL98.Spacing <= 10.0)) ? npQclOnw7dBsywanZL98.Spacing : sb2AuURegHBPg0yPio6H4.SpacingSupportMm);
			int quantityPerColumn = Math.Max(1, (int)Math.Floor(sb2AuURegHBPg0yPio6H4.qGPRe44Hs47 / num19) + 1);
			double num20 = XFECyNZTxXL(Math.Max(75.0, 10.0 * num18), 5);
			double num21 = Math.Max(20.0, 0.5 * sb2AuURegHBPg0yPio6H4.DiameterMm - sb2AuURegHBPg0yPio6H4.CoverMm - sb2AuURegHBPg0yPio6H4.KxqRettE8IL - 0.5 * sb2AuURegHBPg0yPio6H4.Ve1ReYxosHp);
			int num22 = Math.Max(4, sb2AuURegHBPg0yPio6H4.zOfRedxEb7f);
			foreach (var item in sb2AuURegHBPg0yPio6H4.kRvRlHCLFI7)
			{
				double num23 = Math.PI / 2.0 - Math.PI * 2.0 * (double)item.Item1 / (double)num22;
				double num24 = Math.PI / 2.0 - Math.PI * 2.0 * (double)item.Item2 / (double)num22;
				double num25 = Math.Sqrt(Math.Pow(num21 * (Math.Cos(num24) - Math.Cos(num23)), 2.0) + Math.Pow(num21 * (Math.Sin(num24) - Math.Sin(num23)), 2.0));
				double num26 = XFECyNZTxXL(Math.Max(60.0, num25 + sb2AuURegHBPg0yPio6H4.Ve1ReYxosHp + 2.0 * num18), 5);
				string text = $"{Math.Min(item.Item1, item.Item2)}-{Math.Max(item.Item1, item.Item2)}";
				bool hDmRlcTgEFD;
				int barMark;
				if (!(hDmRlcTgEFD = sb2AuURegHBPg0yPio6H4.HKNRlUCbEpS != null && sb2AuURegHBPg0yPio6H4.HKNRlUCbEpS.Contains(text)))
				{
					double barLengthMm5 = XFECyNZTxXL(num26 + 2.0 * num20, int_1);
					barMark = IUkCyZwqnU7("XTIE", new CircularColumnBbsItem
					{
						HostMark = hostMark,
						StoryRangeText = sb2AuURegHBPg0yPio6H4.LevelName,
						StoryIndex = k,
						Category = "Đai cấu tạo",
						Description = $"Đai C Ø{num18:0} (L={num26:0})",
						DiameterMm = num18,
						SteelGrade = steelGrade2,
						BarLengthMm = barLengthMm5,
						QuantityPerColumn = quantityPerColumn,
						ColumnCount = int_0,
						ShapeSpec = new UniversalBarShape
						{
							Kind = UniversalBarShapeKind.CrosstieC16,
							ShapeCode = "16",
							L1Mm = num20,
							L2Mm = num26,
							L3Mm = num20,
							HookMm = num20,
							L1Text = $"{num20:0}",
							L2Text = $"{num26:0}",
							L3Text = $"{num20:0}",
							SegmentPointsMm = new List<Point>
							{
								new Point(num20, 40.0),
								new Point(0.0, 40.0),
								new Point(-20.0, 20.0),
								new Point(0.0, 0.0),
								new Point(num26, 0.0),
								new Point(num26 + 20.0, 20.0),
								new Point(num26, 40.0),
								new Point(num26 - num20, 40.0)
							},
							SegmentLengthsMm = new List<double> { num20, num26, num20 },
							DimSummaryText = $"A={num20:0}, B={num26:0}, C={num20:0}"
						}
					}, sb2AuURegHBPg0yPio6H4.LevelName);
				}
				else
				{
					double num27 = XFECyNZTxXL(sb2AuURegHBPg0yPio6H4.Ve1ReYxosHp + 2.0 * num18 + 10.0, 5);
					double barLengthMm6 = XFECyNZTxXL(2.0 * (num26 + num27) + 2.0 * num20, int_1);
					barMark = IUkCyZwqnU7("XTIE", new CircularColumnBbsItem
					{
						HostMark = hostMark,
						StoryRangeText = sb2AuURegHBPg0yPio6H4.LevelName,
						StoryIndex = k,
						Category = "Đai cấu tạo",
						Description = $"Đai kín Ø{num18:0} ({num26:0}x{num27:0})",
						DiameterMm = num18,
						SteelGrade = steelGrade2,
						BarLengthMm = barLengthMm6,
						QuantityPerColumn = quantityPerColumn,
						ColumnCount = int_0,
						ShapeSpec = new UniversalBarShape
						{
							Kind = UniversalBarShapeKind.ClosedPolygonTie,
							ShapeCode = "KXD",
							IsClosedLoop = true,
							L1Mm = num26,
							L2Mm = num27,
							HookMm = num20,
							GocText = $"2x{num20:0}",
							SegmentPointsMm = new List<Point>
							{
								new Point(0.0, 0.0),
								new Point(num26, 0.0),
								new Point(num26, num27),
								new Point(0.0, num27),
								new Point(0.0, 0.0)
							},
							SegmentLengthsMm = new List<double> { num26, num27, num26, num27 },
							SegmentLabels = new List<string>
							{
								$"{num26:0}",
								$"{num27:0}",
								$"{num26:0}",
								$"{num27:0}"
							},
							DimSummaryText = $"{num26:0}x{num27:0} (2x{num20:0})"
						}
					}, sb2AuURegHBPg0yPio6H4.LevelName);
				}
				list_1[k].zegRlBhy0CW.Add(new wi9W6pRlmbIcYxIIOeyL
				{
					Key = text,
					qbLRlj5dE3y = item.Item1,
					WXmRlNMND2a = item.Item2,
					HDmRlcTgEFD = hDmRlcTgEFD,
					BarMark = barMark,
					DiameterMm = num18,
					SpacingMm = num19
				});
			}
		}
		return (from x in jMoRM56X3uP
			orderby x.StoryIndex, x.BarMark
			select x).ToList();
		int IUkCyZwqnU7(string string_0, CircularColumnBbsItem circularColumnBbsItem_0, string string_1)
		{
			string key = yNfCIq2Ftf9(string_0, circularColumnBbsItem_0);
			if (!ALQRMS0Q5sg.TryGetValue(key, out var value))
			{
				value = s1mRMWpBv4g++;
				ALQRMS0Q5sg[key] = value;
			}
			circularColumnBbsItem_0.BarMark = value;
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				circularColumnBbsItem_0.StoryRangeText = string_1.Trim();
			}
			string key2 = $"{circularColumnBbsItem_0.StoryIndex}|{value}";
			if (xRhRM8AB30b.TryGetValue(key2, out var value2))
			{
				value2.QuantityPerColumn += circularColumnBbsItem_0.QuantityPerColumn;
			}
			else
			{
				xRhRM8AB30b[key2] = circularColumnBbsItem_0;
				jMoRM56X3uP.Add(circularColumnBbsItem_0);
			}
			return value;
		}
	}

	private static string yNfCIq2Ftf9(string string_0, CircularColumnBbsItem circularColumnBbsItem_0)
	{
		UniversalBarShape shapeSpec = circularColumnBbsItem_0.ShapeSpec;
		string value = ((shapeSpec != null) ? (shapeSpec.ShapeCode ?? "") : "");
		int value2 = (int)Math.Round(circularColumnBbsItem_0.DiameterMm);
		int value3 = (int)Math.Round(circularColumnBbsItem_0.BarLengthMm);
		if (shapeSpec != null)
		{
			int value4 = (int)Math.Round(shapeSpec.L1Mm);
			int value5 = (int)Math.Round(shapeSpec.L2Mm);
			int value6 = (int)Math.Round(shapeSpec.L3Mm);
			int value7 = (int)Math.Round(shapeSpec.L4Mm);
			int value8 = (int)Math.Round(shapeSpec.L5Mm);
			int value9 = (int)Math.Round(shapeSpec.HookMm);
			int value10 = (int)Math.Round(shapeSpec.DiameterMm);
			int value11 = (int)Math.Round(shapeSpec.PitchMm);
			return $"{string_0}|{circularColumnBbsItem_0.SteelGrade}|{value2}|{value}|{value10}|{value4}|{value5}|{value6}|{value7}|{value8}|{value9}|{value11}|{value3}";
		}
		return $"{string_0}|{circularColumnBbsItem_0.SteelGrade}|{value2}|{value}|{value3}";
	}

	private static string KaQCIgTMXbo(List<string> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "";
		}
		if (list_0.Count != 1)
		{
			if (list_0.Count != 2)
			{
				return ctRCIag9sBM(list_0[0]) + ".." + ctRCIag9sBM(list_0[list_0.Count - 1]);
			}
			string text = list_0[0] + ", " + list_0[1];
			if (text.Length > 13)
			{
				return ctRCIag9sBM(list_0[0]) + ", " + ctRCIag9sBM(list_0[1]);
			}
			return text;
		}
		return list_0[0];
	}

	private static string ctRCIag9sBM(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "";
		}
		return string_0.Trim().Replace("TẦNG ", "T").Replace("Tầng ", "T")
			.Replace("tầng ", "T")
			.Replace("(SSL)", "")
			.Trim();
	}

	private static List<zWfH01RlTNyaqNhgHUQX> S3iCIKaCNKE(List<sb2AuURegHBPg0yPio6H> list_0, List<CircularColumnBbsItem> list_1)
	{
		List<zWfH01RlTNyaqNhgHUQX> list = new List<zWfH01RlTNyaqNhgHUQX>(list_0.Count);
		for (int i = 0; i < list_0.Count; i++)
		{
			list.Add(new zWfH01RlTNyaqNhgHUQX
			{
				StoryIndex = i,
				QJLRl3Jjw7t = fnrCyV6merl(list_1, i, bool_0: true, "D1"),
				d11RlZF3BM6 = fnrCyV6merl(list_1, i, bool_0: true, "D2"),
				DJxRlPNjig4 = fnrCyV6merl(list_1, i, bool_0: true, "DT1"),
				FPjRlRCIXSY = fnrCyV6merl(list_1, i, bool_0: true, "DT2"),
				sFaRlJdTdmD = fnrCyV6merl(list_1, i, bool_0: false, "A"),
				CEURlDNStiJ = fnrCyV6merl(list_1, i, bool_0: false, "B"),
				CEERlbBq4od = fnrCyV6merl(list_1, i, bool_0: false, "C"),
				Db9RlvOxgW9 = HWbCynPVmZW(list_1, i)
			});
		}
		return list;
	}

	private static List<CircularColumnBoqRow> iXdCIEyN1Ch(CircularColumnGroupModel circularColumnGroupModel_0, List<sb2AuURegHBPg0yPio6H> list_0, int int_0, out double double_0, out double double_1)
	{
		List<CircularColumnBoqRow> list = new List<CircularColumnBoqRow>();
		double_0 = 0.0;
		double_1 = 0.0;
		string elementMark = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1");
		string concreteGrade = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.ConcreteGrade)) ? circularColumnGroupModel_0.ConcreteGrade : "B25");
		foreach (sb2AuURegHBPg0yPio6H item in list_0)
		{
			double num = item.DiameterMm / 1000.0;
			double num2 = Math.Max(0.0, item.qGPRe44Hs47 / 1000.0);
			double num3 = Math.PI / 4.0 * num * num;
			double num4 = Math.PI * num;
			double num5 = num3 * num2 * (double)int_0;
			double num6 = num4 * num2 * (double)int_0;
			double_0 += num5;
			double_1 += num6;
			list.Add(new CircularColumnBoqRow
			{
				ElementMark = elementMark,
				StoryName = item.LevelName,
				DiameterMm = item.DiameterMm,
				ClearHeightMm = item.qGPRe44Hs47,
				ColumnCount = int_0,
				ConcreteVolumeM3 = num5,
				FormworkAreaM2 = num6,
				ConcreteGrade = concreteGrade
			});
		}
		list.Add(new CircularColumnBoqRow
		{
			ElementMark = elementMark,
			StoryName = "TỔNG CỘNG",
			ColumnCount = int_0,
			ConcreteVolumeM3 = double_0,
			FormworkAreaM2 = double_1,
			ConcreteGrade = concreteGrade,
			IsTotalRow = true
		});
		return list;
	}

	private static List<CircularColumnBbsItem> qJPCI4c1Rfp(List<CircularColumnBbsItem> list_0, int int_0)
	{
		List<CircularColumnBbsItem> list = new List<CircularColumnBbsItem>(list_0.Count);
		foreach (CircularColumnBbsItem item in list_0)
		{
			if (item != null)
			{
				list.Add(new CircularColumnBbsItem
				{
					BarMark = item.BarMark,
					HostMark = item.HostMark,
					StoryRangeText = item.StoryRangeText,
					StoryIndex = item.StoryIndex,
					Category = item.Category,
					Description = item.Description,
					DiameterMm = item.DiameterMm,
					SteelGrade = item.SteelGrade,
					BarLengthMm = item.BarLengthMm,
					QuantityPerColumn = item.QuantityPerColumn,
					ColumnCount = int_0,
					IsFrom3DScan = item.IsFrom3DScan,
					ShapeSpec = item.ShapeSpec
				});
			}
		}
		return list;
	}

	private static UniversalBarShape Dn0CIoQRhgC(object object_1, bool bool_0, double double_0, int int_0, out double double_1)
	{
		double double_2 = ((!bool_0) ? ((jhV4CORlGuX8x9rOfr14)object_1).AUjRluHlHDa : ((jhV4CORlGuX8x9rOfr14)object_1).J7KRl7iwPlj);
		double double_3 = (bool_0 ? ((jhV4CORlGuX8x9rOfr14)object_1).uImRlOoX5io : ((jhV4CORlGuX8x9rOfr14)object_1).xFvRl1gj5lq);
		double double_4 = ((!bool_0) ? ((jhV4CORlGuX8x9rOfr14)object_1).LRLRlqYI9Zy : ((jhV4CORlGuX8x9rOfr14)object_1).wcjRlg8MYaK);
		double double_5 = ((!bool_0) ? ((jhV4CORlGuX8x9rOfr14)object_1).y8ZRlag4aqq : ((jhV4CORlGuX8x9rOfr14)object_1).nP3RlKNLbJi);
		return eFICIA1wByM(double_2, double_3, double_4, double_5, ((jhV4CORlGuX8x9rOfr14)object_1).gnZRlEyT8N2, ((jhV4CORlGuX8x9rOfr14)object_1).aavRl0IwUnF, ((jhV4CORlGuX8x9rOfr14)object_1).vAXRloNPptR, ((jhV4CORlGuX8x9rOfr14)object_1).CxkRl4WdLjk, ((jhV4CORlGuX8x9rOfr14)object_1).jDmRMVxPrsB, ((jhV4CORlGuX8x9rOfr14)object_1).ktcRlhrydl8, ((jhV4CORlGuX8x9rOfr14)object_1).nhtRMsJFXGf, ((jhV4CORlGuX8x9rOfr14)object_1).hh3RMne6A7B, ((jhV4CORlGuX8x9rOfr14)object_1).jFaRMH3PJMT, double_0, int_0, out double_1);
	}

	private static UniversalBarShape l2DCIkME9YM(object object_1, double double_0, int int_0, out double double_1)
	{
		return eFICIA1wByM(((jhV4CORlGuX8x9rOfr14)object_1).FyRRMLDk2tG, ((jhV4CORlGuX8x9rOfr14)object_1).UVFRMCofBac, ((jhV4CORlGuX8x9rOfr14)object_1).LRLRlqYI9Zy, ((jhV4CORlGuX8x9rOfr14)object_1).lVdRMiSQxvj, ((jhV4CORlGuX8x9rOfr14)object_1).gnZRlEyT8N2, ((jhV4CORlGuX8x9rOfr14)object_1).aavRl0IwUnF, ((jhV4CORlGuX8x9rOfr14)object_1).vAXRloNPptR, ((jhV4CORlGuX8x9rOfr14)object_1).CxkRl4WdLjk, bool_1: false, ((jhV4CORlGuX8x9rOfr14)object_1).ktcRlhrydl8, 0.0, 0.0, ((jhV4CORlGuX8x9rOfr14)object_1).ktcRlhrydl8, double_0, int_0, out double_1);
	}

	private static UniversalBarShape eFICIA1wByM(double double_0, double double_1, double double_2, double double_3, bool bool_0, double double_4, double double_5, double double_6, bool bool_1, double double_7, double double_8, double double_9, double double_10, double double_11, int int_0, out double double_12)
	{
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(200.0, double_1 - double_0);
		if (bool_1 && !(double_3 > 1.0) && double_10 > double_0 + 80.0 && double_1 > double_7)
		{
			double num2 = XFECyNZTxXL(Math.Sqrt(double_8 * double_8 + double_9 * double_9), 5);
			double num3 = XFECyNZTxXL(Math.Max(100.0, double_1 - double_7), int_0);
			double num4 = Math.Max(15.0, 0.16 * num2);
			if (bool_0 || !(double_2 <= 1.0))
			{
				if (double_2 <= 1.0)
				{
					double num5 = XFECyNZTxXL(double_4, int_0);
					double num6 = XFECyNZTxXL(Math.Sqrt(double_5 * double_5 + double_6 * double_6), 5);
					double num7 = Math.Max(15.0, 0.16 * num6);
					double num8 = Math.Max(100.0, double_10 - double_0 - double_4 - double_5);
					double_12 = XFECyNZTxXL(num5 + num6 + num8 + num2 + num3, int_0);
					double num9 = Math.Max(100.0, double_12 - num5 - num6 - num2 - num3);
					List<Point> list_ = new List<Point>
					{
						new Point(0.0, num7),
						new Point(num5, num7),
						new Point(num5 + num6, 0.0),
						new Point(num5 + num6 + num9, 0.0),
						new Point(num5 + num6 + num9 + num2, num4),
						new Point(num5 + num6 + num9 + num2 + num3, num4)
					};
					return H43CIFp8Mf9(new double[5] { num5, num6, num9, num2, num3 }, list_, double_11);
				}
				double num10 = Math.Max(100.0, double_10 - double_0);
				double_12 = XFECyNZTxXL(double_2 + num10 + num2 + num3, int_0);
				double num11 = Math.Max(100.0, double_12 - double_2 - num2 - num3);
				List<Point> list_2 = new List<Point>
				{
					new Point(0.0, double_2),
					new Point(0.0, 0.0),
					new Point(num11, 0.0),
					new Point(num11 + num2, num4),
					new Point(num11 + num2 + num3, num4)
				};
				return H43CIFp8Mf9(new double[4] { double_2, num11, num2, num3 }, list_2, double_11);
			}
			double num12 = Math.Max(100.0, double_10 - double_0);
			double_12 = XFECyNZTxXL(num12 + num2 + num3, int_0);
			return F5NCItlW3JX(Math.Max(100.0, double_12 - num2 - num3), num2, num3, double_11);
		}
		if (!(double_2 > 1.0) || double_3 <= 1.0)
		{
			if (double_2 <= 1.0)
			{
				if (!bool_0)
				{
					if (double_3 <= 1.0)
					{
						double_12 = XFECyNZTxXL(num, int_0);
						return aSjCIY0yB4F(double_12, double_11);
					}
					double num13 = XFECyNZTxXL(num, int_0);
					double_12 = XFECyNZTxXL(num13 + double_3, int_0);
					return lZZCIdhVWUY(double_3, num13, double_11, bool_0: true);
				}
				double num14 = XFECyNZTxXL(double_4, int_0);
				double num15 = XFECyNZTxXL(Math.Sqrt(double_5 * double_5 + double_6 * double_6), 5);
				double num16 = Math.Max(100.0, num - double_4 - double_5);
				if (double_3 > 1.0)
				{
					double_12 = XFECyNZTxXL(num14 + num15 + num16 + double_3, int_0);
					double double_13 = Math.Max(100.0, double_12 - num14 - num15 - double_3);
					return mVgCIz3CVtN(num14, num15, double_13, double_3, double_11);
				}
				double_12 = XFECyNZTxXL(num14 + num15 + num16, int_0);
				double double_14 = Math.Max(100.0, double_12 - num14 - num15);
				return F5NCItlW3JX(num14, num15, double_14, double_11);
			}
			double num17 = XFECyNZTxXL(num, int_0);
			double_12 = XFECyNZTxXL(double_2 + num17, int_0);
			return lZZCIdhVWUY(double_2, num17, double_11);
		}
		double num18 = XFECyNZTxXL(num, int_0);
		double_12 = XFECyNZTxXL(double_2 + num18 + double_3, int_0);
		return KBSCIpO2HTT(double_2, num18, double_3, double_11);
	}

	private static UniversalBarShape H43CIFp8Mf9(object object_1, List<Point> list_0, double double_0)
	{
		UniversalBarShape universalBarShape = new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.PolylineSegments,
			ShapeCode = "KXD",
			DiameterMm = double_0,
			SegmentPointsMm = (list_0 ?? new List<Point>()),
			SegmentLengthsMm = new List<double>(),
			SegmentLabels = new List<string>()
		};
		List<string> list = new List<string>();
		char c = 'A';
		for (int i = 0; i < ((Array)object_1).Length; i++)
		{
			double num = ((double[])object_1)[i];
			universalBarShape.SegmentLengthsMm.Add(num);
			universalBarShape.SegmentLabels.Add($"{num:0}");
			list.Add($"{(char)(ushort)(c + i)}={num:0}");
			switch (i)
			{
			case 0:
				universalBarShape.L1Mm = num;
				universalBarShape.L1Text = $"{num:0}";
				break;
			case 1:
				universalBarShape.L2Mm = num;
				universalBarShape.L2Text = $"{num:0}";
				break;
			case 2:
				universalBarShape.L3Mm = num;
				universalBarShape.L3Text = $"{num:0}";
				break;
			case 3:
				universalBarShape.L4Mm = num;
				universalBarShape.L4Text = $"{num:0}";
				break;
			case 4:
				universalBarShape.L5Mm = num;
				universalBarShape.L5Text = $"{num:0}";
				break;
			}
		}
		universalBarShape.DimSummaryText = string.Join(", ", list);
		return universalBarShape;
	}

	private static UniversalBarShape aSjCIY0yB4F(double double_0, double double_1 = 20.0)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		return new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.Straight01,
			ShapeCode = "01",
			DiameterMm = double_1,
			L1Mm = double_0,
			L1Text = $"{double_0:0}",
			SegmentPointsMm = new List<Point>
			{
				new Point(0.0, 0.0),
				new Point(double_0, 0.0)
			},
			SegmentLengthsMm = new List<double> { double_0 },
			SegmentLabels = new List<string> { $"{double_0:0}" },
			DimSummaryText = $"B={double_0:0}"
		};
	}

	private static UniversalBarShape lZZCIdhVWUY(double double_0, double double_1, double double_2 = 20.0, bool bool_0 = false)
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		List<Point> segmentPointsMm = (bool_0 ? new List<Point>
		{
			new Point(0.0, 0.0),
			new Point(double_1, 0.0),
			new Point(double_1, 0.0 - double_0)
		} : new List<Point>
		{
			new Point(0.0, double_0),
			new Point(0.0, 0.0),
			new Point(double_1, 0.0)
		});
		return new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.SingleHook02,
			ShapeCode = "02",
			DiameterMm = double_2,
			L1Mm = double_0,
			L2Mm = double_1,
			L1Text = $"{double_0:0}",
			L2Text = $"{double_1:0}",
			SegmentPointsMm = segmentPointsMm,
			SegmentLengthsMm = (bool_0 ? new List<double> { double_1, double_0 } : new List<double> { double_0, double_1 }),
			SegmentLabels = ((!bool_0) ? new List<string>
			{
				$"{double_0:0}",
				$"{double_1:0}"
			} : new List<string>
			{
				$"{double_1:0}",
				$"{double_0:0}"
			}),
			DimSummaryText = $"B={double_0:0}, C={double_1:0}"
		};
	}

	private static UniversalBarShape KBSCIpO2HTT(double double_0, double double_1, double double_2, double double_3 = 20.0)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		return new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.DoubleHook05,
			ShapeCode = "05",
			DiameterMm = double_3,
			L1Mm = double_0,
			L2Mm = double_1,
			L3Mm = double_2,
			L1Text = $"{double_0:0}",
			L2Text = $"{double_1:0}",
			L3Text = $"{double_2:0}",
			SegmentPointsMm = new List<Point>
			{
				new Point(0.0, double_0),
				new Point(0.0, 0.0),
				new Point(double_1, 0.0),
				new Point(double_1, double_2)
			},
			SegmentLengthsMm = new List<double> { double_0, double_1, double_2 },
			SegmentLabels = new List<string>
			{
				$"{double_0:0}",
				$"{double_1:0}",
				$"{double_2:0}"
			},
			DimSummaryText = $"B={double_0:0}, C={double_1:0}, D={double_2:0}"
		};
	}

	private static UniversalBarShape F5NCItlW3JX(double double_0, double double_1, double double_2, double double_3 = 20.0)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(15.0, double_1 * 0.16);
		return new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.CrankedSplice,
			ShapeCode = "CS",
			DiameterMm = double_3,
			L1Mm = double_0,
			L2Mm = double_1,
			L3Mm = double_2,
			L1Text = $"{double_0:0}",
			L2Text = $"{double_1:0}",
			L3Text = $"{double_2:0}",
			SegmentPointsMm = new List<Point>
			{
				new Point(0.0, num),
				new Point(double_0, num),
				new Point(double_0 + double_1, 0.0),
				new Point(double_0 + double_1 + double_2, 0.0)
			},
			SegmentLengthsMm = new List<double> { double_0, double_1, double_2 },
			SegmentLabels = new List<string>
			{
				$"{double_0:0}",
				$"{double_1:0}",
				$"{double_2:0}"
			},
			DimSummaryText = $"A={double_0:0}, B={double_1:0}, C={double_2:0}"
		};
	}

	private static UniversalBarShape mVgCIz3CVtN(double double_0, double double_1, double double_2, double double_3, double double_4 = 20.0)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(15.0, double_1 * 0.16);
		return new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.CrankedTopHook,
			ShapeCode = "CL",
			DiameterMm = double_4,
			L1Mm = double_0,
			L2Mm = double_1,
			L3Mm = double_2,
			L4Mm = double_3,
			L1Text = $"{double_0:0}",
			L2Text = $"{double_1:0}",
			L3Text = $"{double_2:0}",
			L4Text = $"{double_3:0}",
			SegmentPointsMm = new List<Point>
			{
				new Point(0.0, num),
				new Point(double_0, num),
				new Point(double_0 + double_1, 0.0),
				new Point(double_0 + double_1 + double_2, 0.0),
				new Point(double_0 + double_1 + double_2, 0.0 - double_3)
			},
			SegmentLengthsMm = new List<double> { double_0, double_1, double_2, double_3 },
			SegmentLabels = new List<string>
			{
				$"{double_0:0}",
				$"{double_1:0}",
				$"{double_2:0}",
				$"{double_3:0}"
			},
			DimSummaryText = $"A={double_0:0}, B={double_1:0}, C={double_2:0}, D={double_3:0}"
		};
	}

	private static int fnrCyV6merl(List<CircularColumnBbsItem> list_0, int int_0, bool bool_0, string string_0)
	{
		if (list_0 != null)
		{
			if (bool_0)
			{
				CircularColumnBbsItem circularColumnBbsItem = list_0.FirstOrDefault((CircularColumnBbsItem x) => x.StoryIndex == int_0 && x.Category == "Mũ/Chờ" && (x.StoryRangeText ?? "").IndexOf("[" + string_0 + "]", StringComparison.OrdinalIgnoreCase) >= 0);
				if (circularColumnBbsItem != null)
				{
					return circularColumnBbsItem.BarMark;
				}
				CircularColumnBbsItem circularColumnBbsItem2 = list_0.FirstOrDefault((CircularColumnBbsItem x) => x.StoryIndex == int_0 && x.Category == "Mũ/Chờ");
				if (circularColumnBbsItem2 != null)
				{
					return circularColumnBbsItem2.BarMark;
				}
			}
			return list_0.FirstOrDefault((CircularColumnBbsItem x) => x.StoryIndex == int_0 && x.Category == "Thép dọc" && (x.StoryRangeText ?? "").IndexOf("[" + string_0 + "]", StringComparison.OrdinalIgnoreCase) >= 0)?.BarMark ?? list_0.FirstOrDefault((CircularColumnBbsItem x) => x.StoryIndex == int_0 && x.Category == "Thép dọc")?.BarMark ?? 0;
		}
		return 0;
	}

	private static int HWbCynPVmZW(List<CircularColumnBbsItem> list_0, int int_0)
	{
		if (list_0 != null)
		{
			return list_0.FirstOrDefault((CircularColumnBbsItem x) => x.StoryIndex == int_0 && !string.IsNullOrEmpty(x.Category) && x.Category.IndexOf("Cốt đai", StringComparison.OrdinalIgnoreCase) >= 0)?.BarMark ?? 0;
		}
		return 0;
	}

	private static double IghCyshghRP(CircularColumnGroupModel circularColumnGroupModel_0, object object_1)
	{
		double num = Math.Max(1.0, circularColumnGroupModel_0.SupportZoneDivisor);
		int num2 = Math.Max(10, circularColumnGroupModel_0.StirrupZoneRounding);
		return Math.Ceiling(Math.Max(((sb2AuURegHBPg0yPio6H)object_1).qGPRe44Hs47 / num, Math.Max(((sb2AuURegHBPg0yPio6H)object_1).DiameterMm, 450.0)) / (double)num2) * (double)num2;
	}

	private static List<double> lMKCyHx58rg(CircularColumnGroupModel circularColumnGroupModel_0, object object_1, double double_0, double double_1)
	{
		List<double> list = new List<double>();
		if (double_1 > double_0 + 10.0)
		{
			double double_2 = Math.Max(30.0, ((sb2AuURegHBPg0yPio6H)object_1).SpacingSupportMm);
			double double_3 = Math.Max(30.0, ((sb2AuURegHBPg0yPio6H)object_1).AgnRlnBR9QL);
			double num = IghCyshghRP(circularColumnGroupModel_0, object_1);
			if (((sb2AuURegHBPg0yPio6H)object_1).QbpRlVqF0RH != StirrupDistributionType.Uniform)
			{
				if (((sb2AuURegHBPg0yPio6H)object_1).QbpRlVqF0RH != StirrupDistributionType.TwoZone)
				{
					double num2 = double_1 - double_0;
					double num3 = Math.Min(((sb2AuURegHBPg0yPio6H)object_1).hlLReoMgmoV + num, double_0 + 0.4 * num2);
					double num4 = Math.Max(((sb2AuURegHBPg0yPio6H)object_1).tlGReAcBlYC - num, double_1 - 0.4 * num2);
					l3oCyUYYpUQ(list, double_0, num3, double_2);
					l3oCyUYYpUQ(list, num3, num4, double_3);
					l3oCyUYYpUQ(list, num4, double_1, double_2);
					return list;
				}
				double num5 = Math.Min(double_1, ((sb2AuURegHBPg0yPio6H)object_1).hlLReoMgmoV + num);
				l3oCyUYYpUQ(list, double_0, num5, double_2);
				l3oCyUYYpUQ(list, num5, double_1, double_3);
				return list;
			}
			l3oCyUYYpUQ(list, double_0, double_1, double_2);
			return list;
		}
		return list;
	}

	private static void l3oCyUYYpUQ(List<double> list_0, double double_0, double double_1, double double_2)
	{
		if (double_1 > double_0 + 1.0)
		{
			int num = Math.Max(1, (int)Math.Ceiling((double_1 - double_0) / Math.Max(25.0, double_2)));
			double num2 = (double_1 - double_0) / (double)num;
			for (int i = 0; i <= num; i++)
			{
				double num3 = double_0 + (double)i * num2;
				if (list_0.Count == 0 || num3 - list_0[list_0.Count - 1] > 2.0)
				{
					list_0.Add(num3);
				}
			}
		}
		else if (list_0.Count == 0 || Math.Abs(list_0[list_0.Count - 1] - double_0) > 2.0)
		{
			list_0.Add(double_0);
		}
	}

	private static void hm9CyLLI8v1(CircularColumnDrawingPage circularColumnDrawingPage_0, IList<Tuple<double, double, double, double>> ilist_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		if (ilist_0 == null || ilist_0.Count <= 0)
		{
			double num = double_0 * double_6;
			double num2 = double_1 * double_6;
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(0.0, 0.0, num, 0.0));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(num, 0.0, num, num2));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(num, num2, 0.0, num2));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(0.0, num2, 0.0, 0.0));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2, double_3, double_2 + double_4, double_3));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2 + double_4, double_3, double_2 + double_4, double_3 + double_5));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2 + double_4, double_3 + double_5, double_2, double_3 + double_5));
			circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(double_2, double_3 + double_5, double_2, double_3));
			return;
		}
		foreach (Tuple<double, double, double, double> item in ilist_0)
		{
			if (item != null)
			{
				circularColumnDrawingPage_0.TitleBlockPreviewLinesScene.Add(Tuple.Create(item.Item1 * double_6, item.Item2 * double_6, item.Item3 * double_6, item.Item4 * double_6));
			}
		}
	}

	private static void QhMCyCm1IdI(DrawingScene drawingScene_0, CircularColumnGroupModel circularColumnGroupModel_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		double num = double_6 + double_8 - 3.8 * double_9;
		string value = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1");
		string value2 = ((circularColumnGroupModel_0.GroupCount <= 1) ? "" : $" (x{circularColumnGroupModel_0.GroupCount} cấu kiện giống nhau)");
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_5 + 4.0 * double_9,
			Y = num,
			Text = $"CHI TIẾT CỐT THÉP CỘT TRÒN {value}{value2} | MCD 1:{double_0:0} / MCN 1:{double_1:0}",
			Height = 2.8 * double_9,
			Layer = "HT_Name",
			Align = "LEFT",
			Underline = true
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_5 + 2.0 * double_9,
			Y1 = num - 2.6 * double_9,
			X2 = double_5 + double_7 - 2.0 * double_9,
			Y2 = num - 2.6 * double_9,
			Layer = "HT_net manh",
			Symbol = true
		});
	}

	private static void jDaCyi5UViW(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, string string_0, double double_3, double double_4)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0 - 2.0 * double_4,
			Y1 = double_1,
			X2 = double_0,
			Y2 = double_1,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		double x = double_2 - 14.5 * double_4;
		double x2 = double_2 + 0.8 * double_4;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_1,
			X2 = x2,
			Y2 = double_1,
			Layer = "HT_grid",
			Symbol = true
		});
		double num = double_2 - 1.0 * double_4;
		double num2 = 1.35 * double_4;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_dim",
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(num, double_1),
				new Point(num - 1.0 * double_4, double_1 + num2),
				new Point(num + 1.0 * double_4, double_1 + num2)
			}
		});
		double num3 = double_3 / 1000.0;
		string text;
		if (num3 <= 0.0005)
		{
			text = ((!(num3 >= -0.0005)) ? "" : "±");
		}
		else
		{
			text = "+";
		}
		string text2 = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "TẦNG");
		string text3 = text + num3.ToString("0.000", CultureInfo.InvariantCulture);
		drawingScene_0.Texts.Add(new SceneText
		{
			X = num - 1.4 * double_4,
			Y = double_1 + 2.45 * double_4,
			Text = text2,
			Height = 2.0 * double_4,
			Layer = "HT_text",
			Align = "RIGHT"
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = num - 1.4 * double_4,
			Y = double_1 - 2.05 * double_4,
			Text = text3,
			Height = 2.0 * double_4,
			Layer = "HT_dim",
			Align = "RIGHT"
		});
	}

	private static void JCOCyeK8sbS(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_0 + double_1);
		double num2 = 1.4 * double_3;
		double num3 = 1.1 * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = string_0,
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_2),
				new Point(num - num3, double_2),
				new Point(num - 0.3 * num3, double_2 + num2),
				new Point(num + 0.3 * num3, double_2 - num2),
				new Point(num + num3, double_2),
				new Point(double_1, double_2)
			}
		});
	}

	private static void bhSCyld5iYa(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_1 + double_2);
		double num2 = 1.2 * double_3;
		double num3 = 1.0 * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = string_0,
			Symbol = true,
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(double_0, num - num3),
				new Point(double_0 + num2, num - 0.3 * num3),
				new Point(double_0 - num2, num + 0.3 * num3),
				new Point(double_0, num + num3),
				new Point(double_0, double_2)
			}
		});
	}

	private static void VZSCyM1N6bW(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, double double_0)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (k1atJNRe2geu7nSjwk64_0.Scene.MYQsjHH8y7v(out var double_1, out var double_2, out var double_3, out var double_4))
		{
			k1atJNRe2geu7nSjwk64_0.MinX = double_1;
			k1atJNRe2geu7nSjwk64_0.MinY = double_2;
			k1atJNRe2geu7nSjwk64_0.MaxX = double_3;
			k1atJNRe2geu7nSjwk64_0.MaxY = double_4;
		}
		else
		{
			k1atJNRe2geu7nSjwk64_0.MinX = 0.0;
			k1atJNRe2geu7nSjwk64_0.MinY = 0.0;
			k1atJNRe2geu7nSjwk64_0.MaxX = 10.0 * double_0;
			k1atJNRe2geu7nSjwk64_0.MaxY = 10.0 * double_0;
		}
		foreach (CircularColumnBlockHitInfo blockHandle in k1atJNRe2geu7nSjwk64_0.BlockHandles)
		{
			Rect boundsScene = blockHandle.BoundsScene;
			if (!boundsScene.IsEmpty)
			{
				boundsScene = blockHandle.BoundsScene;
				if (!(boundsScene.Width < 1.0))
				{
					continue;
				}
			}
			blockHandle.BoundsScene = new Rect(new Point(k1atJNRe2geu7nSjwk64_0.MinX, k1atJNRe2geu7nSjwk64_0.MinY), new Point(k1atJNRe2geu7nSjwk64_0.MaxX, k1atJNRe2geu7nSjwk64_0.MaxY));
		}
	}

	private static void wykCy9N48op(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, DrawingScene drawingScene_0, List<CircularColumnBlockHitInfo> list_0, List<CircularColumnBarTagHitInfo> list_1, List<CircularColumnBarDotHitInfo> list_2, List<CircularColumnBarHitInfo> list_3, double double_0, double double_1)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		foreach (SceneLine line in k1atJNRe2geu7nSjwk64_0.Scene.Lines)
		{
			line.X1 += double_0;
			line.Y1 += double_1;
			line.X2 += double_0;
			line.Y2 += double_1;
			drawingScene_0.Lines.Add(line);
		}
		Point val;
		foreach (ScenePolyline poly in k1atJNRe2geu7nSjwk64_0.Scene.Polys)
		{
			if (poly.gl8sm2foyLO != null)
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
			}
			drawingScene_0.Polys.Add(poly);
		}
		foreach (SceneCircle circle in k1atJNRe2geu7nSjwk64_0.Scene.Circles)
		{
			circle.CX += double_0;
			circle.CY += double_1;
			drawingScene_0.Circles.Add(circle);
		}
		foreach (SceneText text in k1atJNRe2geu7nSjwk64_0.Scene.Texts)
		{
			text.X += double_0;
			text.Y += double_1;
			drawingScene_0.Texts.Add(text);
		}
		foreach (SceneDimension dim in k1atJNRe2geu7nSjwk64_0.Scene.Dims)
		{
			dim.X1 += double_0;
			dim.Y1 += double_1;
			dim.X2 += double_0;
			dim.Y2 += double_1;
			dim.N0AsmoeEyRh += ((!string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase)) ? double_1 : double_0);
			drawingScene_0.Dims.Add(dim);
		}
		foreach (SceneLeader leader in k1atJNRe2geu7nSjwk64_0.Scene.Leaders)
		{
			if (leader.gY6smd5Z7uL != null)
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
			}
			drawingScene_0.Leaders.Add(leader);
		}
		Rect val2;
		foreach (CircularColumnBlockHitInfo blockHandle in k1atJNRe2geu7nSjwk64_0.BlockHandles)
		{
			val2 = blockHandle.BoundsScene;
			if (!val2.IsEmpty)
			{
				val2 = blockHandle.BoundsScene;
				double num3 = val2.X + double_0;
				val2 = blockHandle.BoundsScene;
				double num4 = val2.Y + double_1;
				val2 = blockHandle.BoundsScene;
				double width = val2.Width;
				val2 = blockHandle.BoundsScene;
				blockHandle.BoundsScene = new Rect(num3, num4, width, val2.Height);
			}
			list_0.Add(blockHandle);
		}
		foreach (CircularColumnBarTagHitInfo tagHandle in k1atJNRe2geu7nSjwk64_0.TagHandles)
		{
			val = tagHandle.AnchorScene;
			double num5 = val.X + double_0;
			val = tagHandle.AnchorScene;
			tagHandle.AnchorScene = new Point(num5, val.Y + double_1);
			val2 = tagHandle.HitBoxScene;
			if (!val2.IsEmpty)
			{
				val2 = tagHandle.HitBoxScene;
				double num6 = val2.X + double_0;
				val2 = tagHandle.HitBoxScene;
				double num7 = val2.Y + double_1;
				val2 = tagHandle.HitBoxScene;
				double width2 = val2.Width;
				val2 = tagHandle.HitBoxScene;
				tagHandle.HitBoxScene = new Rect(num6, num7, width2, val2.Height);
			}
			list_1.Add(tagHandle);
		}
		foreach (CircularColumnBarDotHitInfo barDotHandle in k1atJNRe2geu7nSjwk64_0.BarDotHandles)
		{
			val = barDotHandle.CenterScene;
			double num8 = val.X + double_0;
			val = barDotHandle.CenterScene;
			barDotHandle.CenterScene = new Point(num8, val.Y + double_1);
			list_2.Add(barDotHandle);
		}
		foreach (CircularColumnBarHitInfo rebarHit in k1atJNRe2geu7nSjwk64_0.RebarHits)
		{
			val2 = rebarHit.BoundsScene;
			if (!val2.IsEmpty)
			{
				val2 = rebarHit.BoundsScene;
				double num9 = val2.X + double_0;
				val2 = rebarHit.BoundsScene;
				double num10 = val2.Y + double_1;
				val2 = rebarHit.BoundsScene;
				double width3 = val2.Width;
				val2 = rebarHit.BoundsScene;
				rebarHit.BoundsScene = new Rect(num9, num10, width3, val2.Height);
			}
			for (int k = 0; k < rebarHit.CirclesScene.Count; k++)
			{
				Tuple<double, double, double> tuple = rebarHit.CirclesScene[k];
				rebarHit.CirclesScene[k] = Tuple.Create(tuple.Item1 + double_0, tuple.Item2 + double_1, tuple.Item3);
			}
			list_3.Add(rebarHit);
		}
	}

	private static void VpBCyxVVBPA(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_1, double double_0, double double_1)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		wykCy9N48op(k1atJNRe2geu7nSjwk64_0, k1atJNRe2geu7nSjwk64_1.Scene, k1atJNRe2geu7nSjwk64_1.BlockHandles, k1atJNRe2geu7nSjwk64_1.TagHandles, k1atJNRe2geu7nSjwk64_1.BarDotHandles, k1atJNRe2geu7nSjwk64_1.RebarHits, double_0, double_1);
		Point value;
		foreach (KeyValuePair<int, Point> mcdAnchor in k1atJNRe2geu7nSjwk64_0.McdAnchors)
		{
			Dictionary<int, Point> mcdAnchors = k1atJNRe2geu7nSjwk64_1.McdAnchors;
			int key = mcdAnchor.Key;
			value = mcdAnchor.Value;
			double num = value.X + double_0;
			value = mcdAnchor.Value;
			mcdAnchors[key] = new Point(num, value.Y + double_1);
		}
		foreach (KeyValuePair<int, Point> mcnAnchor in k1atJNRe2geu7nSjwk64_0.McnAnchors)
		{
			Dictionary<int, Point> mcnAnchors = k1atJNRe2geu7nSjwk64_1.McnAnchors;
			int key2 = mcnAnchor.Key;
			value = mcnAnchor.Value;
			double num2 = value.X + double_0;
			value = mcnAnchor.Value;
			mcnAnchors[key2] = new Point(num2, value.Y + double_1);
		}
		foreach (KeyValuePair<int, Point> scheduleAnchor in k1atJNRe2geu7nSjwk64_0.ScheduleAnchors)
		{
			Dictionary<int, Point> scheduleAnchors = k1atJNRe2geu7nSjwk64_1.ScheduleAnchors;
			int key3 = scheduleAnchor.Key;
			value = scheduleAnchor.Value;
			double num3 = value.X + double_0;
			value = scheduleAnchor.Value;
			scheduleAnchors[key3] = new Point(num3, value.Y + double_1);
		}
	}

	private static void wBbCymSDE03(K1atJNRe2geu7nSjwk64 k1atJNRe2geu7nSjwk64_0, CircularColumnDrawingPage circularColumnDrawingPage_0, double double_0, double double_1)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		wykCy9N48op(k1atJNRe2geu7nSjwk64_0, circularColumnDrawingPage_0.Scene, circularColumnDrawingPage_0.BlockHandles, circularColumnDrawingPage_0.TagHandles, circularColumnDrawingPage_0.BarDotHandles, circularColumnDrawingPage_0.RebarHits, double_0, double_1);
		if (circularColumnDrawingPage_0.BbsItems == null || (k1atJNRe2geu7nSjwk64_0.McdAnchors.Count <= 0 && k1atJNRe2geu7nSjwk64_0.McnAnchors.Count <= 0 && k1atJNRe2geu7nSjwk64_0.ScheduleAnchors.Count <= 0))
		{
			return;
		}
		foreach (CircularColumnBbsItem bbsItem in circularColumnDrawingPage_0.BbsItems)
		{
			if (bbsItem != null && bbsItem.BarMark > 0)
			{
				if (k1atJNRe2geu7nSjwk64_0.McdAnchors.TryGetValue(bbsItem.BarMark, out var value))
				{
					bbsItem.AnchorScene = new Point(value.X + double_0, value.Y + double_1);
					bbsItem.HasMcdAnchor = true;
				}
				if (k1atJNRe2geu7nSjwk64_0.McnAnchors.TryGetValue(bbsItem.BarMark, out var value2))
				{
					bbsItem.McnAnchorScene = new Point(value2.X + double_0, value2.Y + double_1);
					bbsItem.HasMcnAnchor = true;
				}
				if (k1atJNRe2geu7nSjwk64_0.ScheduleAnchors.TryGetValue(bbsItem.BarMark, out var value3))
				{
					bbsItem.ScheduleAnchorScene = new Point(value3.X + double_0, value3.Y + double_1);
					bbsItem.HasScheduleAnchor = true;
				}
			}
		}
	}

	private static double xEHCyjinPHS(string string_0, double double_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (double.TryParse(new string(string_0.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && !(result <= 0.0))
			{
				return result;
			}
			return double_0;
		}
		return double_0;
	}

	private static double XFECyNZTxXL(double double_0, int int_0)
	{
		if (int_0 > 1)
		{
			return Math.Ceiling(double_0 / (double)int_0) * (double)int_0;
		}
		return Math.Ceiling(double_0);
	}

	private static double D4VCycLNd6Z(double double_0, double double_1, double double_2)
	{
		if (!(double_0 >= double_1))
		{
			return double_1;
		}
		if (double_0 <= double_2)
		{
			return double_0;
		}
		return double_2;
	}

	internal static bool PT2iyQwA88HIdkM3iGyI()
	{
		return Plr7b7wAWWI8sp9ICoHP == null;
	}
}
