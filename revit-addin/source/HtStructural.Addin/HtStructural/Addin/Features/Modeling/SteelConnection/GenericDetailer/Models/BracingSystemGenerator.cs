using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class BracingSystemGenerator
{
	private enum Sec
	{
		Roof,
		Wall,
		Strut,
		Eave
	}

	private sealed class Item
	{
		public string Key = string.Empty;

		public string Role = "Bracing";

		public string Mark = string.Empty;

		public string g4uJtjvZa5M = string.Empty;

		public string Side = string.Empty;

		public string qUrJtNe4iju = "FullXBrace";

		public HtPoint3 A;

		public HtPoint3 B;

		public Sec OQkJtcoD8cT;

		public HtPart? G0oJtT1Gmlb;

		public HtPart? m2LJt3CktTb;

		public string View = "roof";

		private static object O1elAKfwmUfIWUocuXvC;

		internal static bool xTl7xHfwj4ExbwsLLkFp()
		{
			return O1elAKfwmUfIWUocuXvC == null;
		}
	}

	private sealed class Layout
	{
		public List<RoofFrameSlope> xY5JtZ9mLlU = new List<RoofFrameSlope>();

		public List<RoofFrameSlope> a6wJtP73nsK = new List<RoofFrameSlope>();

		public List<Item> Items = new List<Item>();

		public HashSet<int> gwhJtRicExy = new HashSet<int>();

		public List<string> Warn = new List<string>();

		public List<double> GZGJtJOY1gp = new List<double>();

		public double lCyJtDfLbYZ;

		private static object ucw2xGfwcouFeuOCDZkF;

		internal static bool MgEEfPfwT68HSo7HiJm3()
		{
			return ucw2xGfwcouFeuOCDZkF == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_2
	{
		public (double, double, Func<double, double>, HtPart)? Yn6JtpVVjH9;

		public RoofFrameSlope Qv5JttxDuSP;

		public (double, double, Func<double, double>, HtPart)? sctJtzEusXo;

		public RoofFrameSlope l0fJzVAjZIJ;

		public double qbaJzn6QFR5;

		public double euTJzsDXnnY;

		public int n;

		internal static _003C_003Ec__DisplayClass20_2 kbIqigfwOA3aKymZdnai;

		internal HtPoint3 lqPJtFPK59w(double z, double dy)
		{
			return new HtPoint3(Yn6JtpVVjH9.Value.Item3(z), Qv5JttxDuSP.Y + dy, z);
		}

		internal HtPoint3 I2xJtY94Nxi(double z, double dy)
		{
			return new HtPoint3(sctJtzEusXo.Value.Item3(z), l0fJzVAjZIJ.Y - dy, z);
		}

		internal double SyFJtdTdM9W(int j)
		{
			return qbaJzn6QFR5 + (euTJzsDXnnY - qbaJzn6QFR5) * (double)j / (double)n;
		}

		internal static bool jBgT0Cfwq8AwRv5W1bSJ()
		{
			return kbIqigfwOA3aKymZdnai == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_4
	{
		public WallFaceStation XVoJzxffUTv;

		public WallFaceStation bmqJzmnfiEn;

		public double kevJzjrX2l0;

		public double uLKJzN1LEBd;

		public Func<double, double> Km4JzcYRoCJ;

		public double pdKJzTgwr4B;

		public Func<double, double> U68Jz3toxtI;

		public double RM2JzZB3JL0;

		private static _003C_003Ec__DisplayClass20_4 eaaWjffw4jBfavPh3Ag4;

		internal double lVZJzL6OJKr(double z)
		{
			return XVoJzxffUTv.U + 150.0;
		}

		internal double PakJzCfl737(double z)
		{
			return bmqJzmnfiEn.U - 150.0;
		}

		internal bool obEJziHLAPP(WallOpening o)
		{
			if (o.U1 <= kevJzjrX2l0)
			{
				return false;
			}
			return o.U0 < uLKJzN1LEBd;
		}

		internal HtPoint3 PMoJze7Fkvf(double z)
		{
			return new HtPoint3(Km4JzcYRoCJ(z) + 40.0, pdKJzTgwr4B, z);
		}

		internal HtPoint3 vLCJzlINopm(double z)
		{
			return new HtPoint3(U68Jz3toxtI(z) - 40.0, RM2JzZB3JL0, z);
		}

		internal HtPoint3 Jn4JzMCqlR9(double z)
		{
			return new HtPoint3(Km4JzcYRoCJ(z) + 12.0, pdKJzTgwr4B, z);
		}

		internal HtPoint3 QUuJz9jhPC1(double z)
		{
			return new HtPoint3(U68Jz3toxtI(z) - 12.0, RM2JzZB3JL0, z);
		}

		internal static bool IX8GhjfwoHLfVKFLNv6H()
		{
			return eaaWjffw4jBfavPh3Ag4 == null;
		}
	}

	[CompilerGenerated]
	private static string dFsM2Hu2yxf;

	private static object DHtpqOQu7bQsXwtauW3h;

	public static string LastReport
	{
		[CompilerGenerated]
		get
		{
			return dFsM2Hu2yxf;
		}
		[CompilerGenerated]
		private set
		{
			dFsM2Hu2yxf = value;
		}
	}

	private static HtISection MakM0oc4iwr()
	{
		return PartEditOperations.BroMh78v835("GM-L75x75x6", "Q355", 75.0, 75.0, 75.0, 6.0, 6.0);
	}

	private static HtISection by2M0kAUdsd()
	{
		return PartEditOperations.BroMh78v835("GC-L90x90x8", "Q355", 90.0, 90.0, 90.0, 8.0, 8.0);
	}

	private static HtISection YfNM0AKsVyl()
	{
		return PartEditOperations.BroMh78v835("TC-H150x100x5x7", "Q355", 150.0, 150.0, 100.0, 5.0, 7.0);
	}

	private static HtISection iYNM0Fl3SK6()
	{
		return PartEditOperations.BroMh78v835("TC-H200x100x5.5x8", "Q355", 200.0, 200.0, 100.0, 5.5, 8.0);
	}

	private static HtPoint3 iREM0YHa4eV(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, double double_0)
	{
		return new HtPoint3(htPoint3_0.X + (htPoint3_1.X - htPoint3_0.X) * double_0, htPoint3_0.Y + (htPoint3_1.Y - htPoint3_0.Y) * double_0, htPoint3_0.Z + (htPoint3_1.Z - htPoint3_0.Z) * double_0);
	}

	private static double QitM0dfWlyg(List<HtPart> list_0, double double_0, out HtPart? host)
	{
		host = null;
		foreach (HtPart wLmM6u8wfy in ((RoofFrameSlope)(object)list_0).WLmM6u8wfyS)
		{
			double num = Math.Min(wLmM6u8wfy.Start.X, wLmM6u8wfy.End.X);
			double num2 = Math.Max(wLmM6u8wfy.Start.X, wLmM6u8wfy.End.X);
			if (!(double_0 < num - 1.0) && double_0 <= num2 + 1.0 && wLmM6u8wfy.Section != null)
			{
				double val = ((Math.Abs(wLmM6u8wfy.End.X - wLmM6u8wfy.Start.X) >= 1.0) ? ((double_0 - wLmM6u8wfy.Start.X) / (wLmM6u8wfy.End.X - wLmM6u8wfy.Start.X)) : 0.0);
				host = wLmM6u8wfy;
				return wLmM6u8wfy.Section.DepthStart + (wLmM6u8wfy.Section.DepthEnd - wLmM6u8wfy.Section.DepthStart) * Math.Max(0.0, Math.Min(1.0, val));
			}
		}
		return 500.0;
	}

	private static double MpMM0p8SOGD(HtSteelModel htSteelModel_0, double double_0, double double_1, double double_2, double double_3)
	{
		foreach (HtRoofSystem item in htSteelModel_0.RoofSystems.Where((HtRoofSystem s) => s.Kind == "Monitor"))
		{
			double num = double_2;
			double num2 = double_3;
			if (RoofPurlinGenerator.CiOMrjDn0Q2(htSteelModel_0, item.GridFrom, out var double_4))
			{
				num = double_4;
			}
			if (RoofPurlinGenerator.CiOMrjDn0Q2(htSteelModel_0, item.GridTo, out var double_5))
			{
				num2 = double_5;
			}
			if (!(num2 >= num))
			{
				double num3 = num;
				num = num2;
				num2 = num3;
			}
			if (Math.Min(double_0, double_1) >= num - 10.0 && !(Math.Max(double_0, double_1) > num2 + 10.0))
			{
				return Math.Max(300.0, item.ThroatWidthMm * 0.5);
			}
		}
		return 0.0;
	}

	private static List<double> Nodes(HtSteelModel model, HtRoofSystem sys, RoofFrameSlope f, double bay, double throatHalf, List<string> warn)
	{
		double Fr4JtGn9lNm = f.B06M6flcOBQ(f.jwDM65sfMDn) + 100.0;
		double LTEJth56duO = ((throatHalf <= 0.0) ? (f.B06M6flcOBQ(f.xSfM6S0F7B1) - 250.0) : (f.B06M6flcOBQ(f.xSfM6S0F7B1 - (double)f.l28M6IQamCv * throatHalf) - 150.0));
		if (LTEJth56duO - Fr4JtGn9lNm >= 600.0)
		{
			int n = ((sys.RoofBracePanels <= 0) ? Math.Max(1, (int)Math.Round((LTEJth56duO - Fr4JtGn9lNm) / Math.Max(1500.0, bay - 280.0))) : sys.RoofBracePanels);
			List<double> list = (from k in Enumerable.Range(0, n + 1)
				select Fr4JtGn9lNm + (LTEJth56duO - Fr4JtGn9lNm) * (double)k / (double)n).ToList();
			List<double> HwTJtQtHC7v = new List<double>();
			foreach (HtPart wLmM6u8wfy in f.WLmM6u8wfyS)
			{
				double[] array = new double[2]
				{
					wLmM6u8wfy.Start.X,
					wLmM6u8wfy.End.X
				};
				foreach (double num2 in array)
				{
					if (!(Math.Abs(num2 - f.xBxM68V4NZP) <= 700.0) && Math.Abs(num2 - f.xSfM6S0F7B1) > 300.0)
					{
						HwTJtQtHC7v.Add(f.B06M6flcOBQ(num2));
					}
				}
			}
			HtRoofSystem htRoofSystem = model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "RoofPurlin" && s.Side == ((f.l28M6IQamCv <= 0) ? "R" : "L"));
			if (htRoofSystem != null)
			{
				List<double> list2 = (from r in RoofPurlinGenerator.XeQMr3sns8P(htRoofSystem, f, throatHalf, out var _, out var _)
					where !(r < Fr4JtGn9lNm - 200.0) && r <= LTEJth56duO + 200.0 && HwTJtQtHC7v.All((double sp) => Math.Abs(r - sp) >= 250.0)
					select r).ToList();
				if (list2.Count >= 2)
				{
					List<double> list3 = new List<double>();
					foreach (double t in list)
					{
						double cDgJt29hY5A = list2.OrderBy((double r) => Math.Abs(r - t)).First();
						if (!list3.Any((double x) => Math.Abs(x - cDgJt29hY5A) < 1.0))
						{
							list3.Add(cDgJt29hY5A);
						}
					}
					if (list3.Count >= 2)
					{
						list = list3.OrderBy((double x) => x).ToList();
					}
				}
			}
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				foreach (double item2 in HwTJtQtHC7v)
				{
					if (!(Math.Abs(list[num3] - item2) >= 250.0))
					{
						list[num3] = ((list[num3] >= item2) ? (item2 + 250.0) : (item2 - 250.0));
						string item = "có nút giằng mái dời khỏi mối nối kèo (lệch hàng xà gồ)";
						if (!warn.Contains(item))
						{
							warn.Add(item);
						}
					}
				}
			}
			return (from x in list.Distinct()
				orderby x
				select x).ToList();
		}
		return new List<double>();
	}

	private static (double zBot, double zTop, Func<double, double> webX, HtPart col)? ColumnLine(HtSteelModel model, RoofFrameSlope f)
	{
		HtPart htPart = (from c in model.Parts
			where c.Kind == HtPartKind.Column && string.Equals(c.Role, "Column", StringComparison.OrdinalIgnoreCase) && Math.Abs(c.Start.Y - f.Y) < 300.0
			orderby Math.Abs(c.Start.X - f.xBxM68V4NZP)
			select c).FirstOrDefault();
		if (htPart == null || !(Math.Abs(htPart.Start.X - f.xBxM68V4NZP) <= 1500.0))
		{
			return null;
		}
		List<V3> source;
		try
		{
			source = HtPartSolidBuilder.RUOMwCVryiR(htPart, bool_0: false).Faces.SelectMany((SolidFace fc) => fc.Vertices).ToList();
		}
		catch
		{
			return null;
		}
		double mbSJt5obQv9 = source.Min((V3 v) => v.Z);
		double K32JtuE1gyT = source.Max((V3 v) => v.Z);
		List<V3> source2 = source.Where((V3 v) => v.Z < mbSJt5obQv9 + 150.0).ToList();
		List<V3> source3 = source.Where((V3 v) => v.Z > K32JtuE1gyT - 150.0).ToList();
		double RduJt11lm6U = (source2.Min((V3 v) => v.X) + source2.Max((V3 v) => v.X)) * 0.5;
		double DXvJt7G1muL = (source3.Min((V3 v) => v.X) + source3.Max((V3 v) => v.X)) * 0.5;
		double num = source3.Max((V3 v) => v.X) - source3.Min((V3 v) => v.X);
		double item = Math.Max(0.0, mbSJt5obQv9) + 320.0;
		double item2 = K32JtuE1gyT - num - 180.0;
		Func<double, double> item3 = (double z) => RduJt11lm6U + (DXvJt7G1muL - RduJt11lm6U) * Math.Max(0.0, Math.Min(1.0, (z - mbSJt5obQv9) / Math.Max(1.0, K32JtuE1gyT - mbSJt5obQv9)));
		return (item, item2, item3, htPart);
	}

	private static Func<double, double> FXNM0tsMCfr(List<V3> list_0, bool bool_0)
	{
		double x45JtavSDQB = list_0.Min((V3 v) => v.Z);
		double xheJtKHEMKE = list_0.Max((V3 v) => v.Z);
		List<V3> source = list_0.Where((V3 v) => v.Z < x45JtavSDQB + 150.0).ToList();
		List<V3> source2 = list_0.Where((V3 v) => v.Z > xheJtKHEMKE - 150.0).ToList();
		double LH1JtElE6ff = ((!bool_0) ? source.Min((V3 v) => v.X) : source.Max((V3 v) => v.X));
		double VrMJt4gkOUJ = ((!bool_0) ? source2.Min((V3 v) => v.X) : source2.Max((V3 v) => v.X));
		return (double z) => LH1JtElE6ff + (VrMJt4gkOUJ - LH1JtElE6ff) * Math.Max(0.0, Math.Min(1.0, (z - x45JtavSDQB) / Math.Max(1.0, xheJtKHEMKE - x45JtavSDQB)));
	}

	private static Layout? N2RM0zfMW2L(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, out string string_1)
	{
		string_1 = string.Empty;
		Layout layout = new Layout
		{
			xY5JtZ9mLlU = RoofPurlinGenerator.ai5MrxqZAUY(htSteelModel_0, "L"),
			a6wJtP73nsK = RoofPurlinGenerator.ai5MrxqZAUY(htSteelModel_0, "R")
		};
		if (layout.xY5JtZ9mLlU.Count >= 2)
		{
			double y = layout.xY5JtZ9mLlU.First().Y;
			double y2 = layout.xY5JtZ9mLlU.Last().Y;
			double num = y;
			double num2 = y2;
			if (RoofPurlinGenerator.CiOMrjDn0Q2(htSteelModel_0, htRoofSystem_0.GridFrom, out var double_))
			{
				num = double_;
			}
			if (RoofPurlinGenerator.CiOMrjDn0Q2(htSteelModel_0, htRoofSystem_0.GridTo, out var double_2))
			{
				num2 = double_2;
			}
			if (!(num2 >= num))
			{
				double num3 = num;
				num = num2;
				num2 = num3;
			}
			for (int i = 0; i + 1 < layout.xY5JtZ9mLlU.Count; i++)
			{
				if (htRoofSystem_0.BraceBays.Contains(layout.xY5JtZ9mLlU[i].Name))
				{
					layout.gwhJtRicExy.Add(i);
				}
			}
			foreach (string b in htRoofSystem_0.BraceBays)
			{
				if (!layout.xY5JtZ9mLlU.Take(layout.xY5JtZ9mLlU.Count - 1).Any((RoofFrameSlope f) => f.Name == b))
				{
					layout.Warn.Add("không có khoảng bắt đầu ở trục " + b);
				}
			}
			if (layout.gwhJtRicExy.Count == 0)
			{
				layout.Warn.Add("chưa chọn khoảng giằng nào (click khoảng trên mặt bằng)");
			}
			if (htRoofSystem_0.RoofBraceSection == null)
			{
				MakM0oc4iwr();
			}
			Dictionary<string, List<double>> dictionary = new Dictionary<string, List<double>>();
			string[] array = new string[2] { "L", "R" };
			foreach (string text in array)
			{
				List<RoofFrameSlope> list = ((text == "L") ? layout.xY5JtZ9mLlU : layout.a6wJtP73nsK);
				if (list.Count < 2)
				{
					continue;
				}
				string text2 = text;
				int num5 = ((layout.gwhJtRicExy.Count > 0) ? layout.gwhJtRicExy.Min() : 0);
				if (num5 + 1 >= list.Count)
				{
					num5 = 0;
				}
				double bay = list[num5 + 1].Y - list[num5].Y;
				List<double> list2 = (dictionary[text] = Nodes(htSteelModel_0, htRoofSystem_0, list[num5], bay, MpMM0p8SOGD(htSteelModel_0, list[num5].Y, list[num5 + 1].Y, y, y2), layout.Warn));
				if (htRoofSystem_0.RoofBraceType != "None")
				{
					foreach (int item in layout.gwhJtRicExy.OrderBy((int x) => x))
					{
						if (item + 1 >= list.Count)
						{
							continue;
						}
						RoofFrameSlope roofFrameSlope = list[item];
						RoofFrameSlope roofFrameSlope2 = list[item + 1];
						double bay2 = roofFrameSlope2.Y - roofFrameSlope.Y;
						double throatHalf = MpMM0p8SOGD(htSteelModel_0, roofFrameSlope.Y, roofFrameSlope2.Y, y, y2);
						List<double> list4 = Nodes(htSteelModel_0, htRoofSystem_0, roofFrameSlope, bay2, throatHalf, layout.Warn);
						if (list4.Count >= 2)
						{
							double double_3 = roofFrameSlope.Y + 140.0;
							double double_4 = roofFrameSlope2.Y - 140.0;
							for (int num6 = 0; num6 + 1 < list4.Count; num6++)
							{
								string text3 = string.Format(CultureInfo.InvariantCulture, "RB{0}{1:00}:{2:00}", text2, item + 1, num6 + 1);
								if (!(htRoofSystem_0.RoofBraceType == "Single"))
								{
									layout.Items.Add(new Item
									{
										Key = text3 + ":D1",
										Mark = "GM-X",
										OQkJtcoD8cT = Sec.Roof,
										Side = text2,
										g4uJtjvZa5M = text3,
										A = xuAM2sOWRsL(roofFrameSlope, list4[num6], double_3),
										B = xuAM2sOWRsL(roofFrameSlope2, list4[num6 + 1], double_4)
									});
									layout.Items.Add(new Item
									{
										Key = text3 + ":D2",
										Mark = "GM-X",
										OQkJtcoD8cT = Sec.Roof,
										Side = text2,
										g4uJtjvZa5M = text3,
										A = xuAM2sOWRsL(roofFrameSlope, list4[num6 + 1], double_3),
										B = xuAM2sOWRsL(roofFrameSlope2, list4[num6], double_4)
									});
								}
								else
								{
									bool flag = num6 % 2 == 0;
									layout.Items.Add(new Item
									{
										Key = text3 + ":D",
										Mark = "GM",
										OQkJtcoD8cT = Sec.Roof,
										Side = text2,
										A = (flag ? xuAM2sOWRsL(roofFrameSlope, list4[num6], double_3) : xuAM2sOWRsL(roofFrameSlope2, list4[num6], double_4)),
										B = ((!flag) ? xuAM2sOWRsL(roofFrameSlope, list4[num6 + 1], double_3) : xuAM2sOWRsL(roofFrameSlope2, list4[num6 + 1], double_4))
									});
								}
							}
						}
						else
						{
							layout.Warn.Add("khoảng " + roofFrameSlope.Name + "-" + roofFrameSlope2.Name + " mái " + ((!(text == "L")) ? "phải" : "trái") + " quá ngắn để giằng");
						}
					}
				}
				if (!(htRoofSystem_0.StrutMode == "Nodes") || list2.Count < 2)
				{
					continue;
				}
				for (int num7 = 0; num7 + 1 < list.Count; num7++)
				{
					RoofFrameSlope roofFrameSlope3 = list[num7];
					RoofFrameSlope roofFrameSlope4 = list[num7 + 1];
					if (!(roofFrameSlope3.Y >= num - 10.0) || roofFrameSlope4.Y > num2 + 10.0)
					{
						continue;
					}
					double num8 = MpMM0p8SOGD(htSteelModel_0, roofFrameSlope3.Y, roofFrameSlope4.Y, y, y2);
					for (int num9 = 1; num9 < list2.Count; num9++)
					{
						double num10 = list2[num9];
						if (num8 <= 0.0 || !(num10 > roofFrameSlope3.B06M6flcOBQ(roofFrameSlope3.xSfM6S0F7B1 - (double)roofFrameSlope3.l28M6IQamCv * num8) - 100.0))
						{
							HtPoint3 htPoint = roofFrameSlope3.AH7M62Hh0iZ(num10);
							HtPoint3 htPoint2 = roofFrameSlope4.AH7M62Hh0iZ(num10);
							double num11 = QitM0dfWlyg((List<HtPart>)(object)roofFrameSlope3, htPoint.X, out HtPart host);
							double num12 = QitM0dfWlyg((List<HtPart>)(object)roofFrameSlope4, htPoint2.X, out HtPart host2);
							double num13 = Math.Cos(roofFrameSlope3.U3OM6yklkIa);
							layout.Items.Add(new Item
							{
								Key = string.Format(CultureInfo.InvariantCulture, "TC{0}{1:00}:{2:00}", text2, num7 + 1, num9),
								Role = "TieStrut",
								Mark = "TC-MAI",
								OQkJtcoD8cT = Sec.Strut,
								Side = text2,
								A = new HtPoint3(htPoint.X, roofFrameSlope3.Y + 16.0, htPoint.Z - num11 * 0.5 / num13),
								B = new HtPoint3(htPoint2.X, roofFrameSlope4.Y - 16.0, htPoint2.Z - num12 * 0.5 / num13),
								G0oJtT1Gmlb = host,
								m2LJt3CktTb = host2
							});
						}
					}
				}
			}
			if (dictionary.TryGetValue("L", out var value))
			{
				foreach (double item2 in value)
				{
					layout.GZGJtJOY1gp.Add(layout.xY5JtZ9mLlU[0].AH7M62Hh0iZ(item2).X);
				}
			}
			if (dictionary.TryGetValue("R", out var value2) && layout.a6wJtP73nsK.Count > 0)
			{
				foreach (double item3 in value2)
				{
					layout.GZGJtJOY1gp.Add(layout.a6wJtP73nsK[0].AH7M62Hh0iZ(item3).X);
				}
			}
			array = new string[2] { "A", "B" };
			foreach (string text4 in array)
			{
				List<RoofFrameSlope> list5 = ((!(text4 == "A")) ? layout.a6wJtP73nsK : layout.xY5JtZ9mLlU);
				if (list5.Count < 2)
				{
					continue;
				}
				bool flag2 = htRoofSystem_0.WallBraceType != "None" && htRoofSystem_0.WallBraceSides.Contains(text4);
				List<(double, double, Func<double, double>, HtPart)?> list6 = list5.Select((RoofFrameSlope f) => ColumnLine(htSteelModel_0, f)).ToList();
				for (int num14 = 0; num14 + 1 < list5.Count; num14++)
				{
					_003C_003Ec__DisplayClass20_2 CS_0024_003C_003E8__locals90 = new _003C_003Ec__DisplayClass20_2();
					CS_0024_003C_003E8__locals90.Yn6JtpVVjH9 = list6[num14];
					CS_0024_003C_003E8__locals90.sctJtzEusXo = list6[num14 + 1];
					if (!CS_0024_003C_003E8__locals90.Yn6JtpVVjH9.HasValue || !CS_0024_003C_003E8__locals90.sctJtzEusXo.HasValue)
					{
						continue;
					}
					CS_0024_003C_003E8__locals90.Qv5JttxDuSP = list5[num14];
					CS_0024_003C_003E8__locals90.l0fJzVAjZIJ = list5[num14 + 1];
					CS_0024_003C_003E8__locals90.qbaJzn6QFR5 = Math.Max(CS_0024_003C_003E8__locals90.Yn6JtpVVjH9.Value.Item1, CS_0024_003C_003E8__locals90.sctJtzEusXo.Value.Item1);
					CS_0024_003C_003E8__locals90.euTJzsDXnnY = Math.Min(CS_0024_003C_003E8__locals90.Yn6JtpVVjH9.Value.Item2, CS_0024_003C_003E8__locals90.sctJtzEusXo.Value.Item2);
					layout.lCyJtDfLbYZ = Math.Max(layout.lCyJtDfLbYZ, CS_0024_003C_003E8__locals90.euTJzsDXnnY);
					string view = "wall" + text4;
					bool flag3 = !(CS_0024_003C_003E8__locals90.Qv5JttxDuSP.Y < num - 10.0) && CS_0024_003C_003E8__locals90.l0fJzVAjZIJ.Y <= num2 + 10.0;
					bool flag4;
					if (flag4 = (htRoofSystem_0.StrutMode != "None") & flag3)
					{
						layout.Items.Add(new Item
						{
							Key = string.Format(CultureInfo.InvariantCulture, "TV{0}{1:00}", text4, num14 + 1),
							Role = "TieStrut",
							Mark = "TC-VAI",
							OQkJtcoD8cT = Sec.Eave,
							Side = text4,
							View = view,
							A = CS_0024_003C_003E8__locals90.lqPJtFPK59w(CS_0024_003C_003E8__locals90.euTJzsDXnnY, 16.0),
							B = CS_0024_003C_003E8__locals90.I2xJtY94Nxi(CS_0024_003C_003E8__locals90.euTJzsDXnnY, 16.0),
							G0oJtT1Gmlb = CS_0024_003C_003E8__locals90.Yn6JtpVVjH9.Value.Item4,
							m2LJt3CktTb = CS_0024_003C_003E8__locals90.sctJtzEusXo.Value.Item4
						});
					}
					if (!flag2 || !layout.gwhJtRicExy.Contains(num14))
					{
						continue;
					}
					double num15 = CS_0024_003C_003E8__locals90.l0fJzVAjZIJ.Y - CS_0024_003C_003E8__locals90.Qv5JttxDuSP.Y;
					CS_0024_003C_003E8__locals90.n = ((htRoofSystem_0.WallBraceTiers <= 0) ? Math.Max(1, Math.Min(4, (int)Math.Round((CS_0024_003C_003E8__locals90.euTJzsDXnnY - CS_0024_003C_003E8__locals90.qbaJzn6QFR5) / Math.Max(1500.0, num15)))) : htRoofSystem_0.WallBraceTiers);
					List<double> list7 = (from j in Enumerable.Range(0, CS_0024_003C_003E8__locals90.n + 1)
						select CS_0024_003C_003E8__locals90.qbaJzn6QFR5 + (CS_0024_003C_003E8__locals90.euTJzsDXnnY - CS_0024_003C_003E8__locals90.qbaJzn6QFR5) * (double)j / (double)CS_0024_003C_003E8__locals90.n).ToList();
					string text5 = string.Format(CultureInfo.InvariantCulture, "WB{0}{1:00}", text4, num14 + 1);
					for (int num16 = 0; num16 < CS_0024_003C_003E8__locals90.n; num16++)
					{
						string text6 = text5 + ":" + (num16 + 1).ToString(CultureInfo.InvariantCulture);
						double z = list7[num16];
						double num17 = list7[num16 + 1];
						string wallBraceType = htRoofSystem_0.WallBraceType;
						if (wallBraceType == "Single")
						{
							layout.Items.Add(new Item
							{
								Key = text6 + ":D",
								Mark = "GC",
								OQkJtcoD8cT = Sec.Wall,
								Side = text4,
								View = view,
								A = CS_0024_003C_003E8__locals90.lqPJtFPK59w(z, 140.0),
								B = CS_0024_003C_003E8__locals90.I2xJtY94Nxi(num17, 140.0)
							});
						}
						else if (!(wallBraceType == "Chevron"))
						{
							layout.Items.Add(new Item
							{
								Key = text6 + ":D1",
								Mark = "GC-X",
								OQkJtcoD8cT = Sec.Wall,
								Side = text4,
								View = view,
								g4uJtjvZa5M = text6,
								A = CS_0024_003C_003E8__locals90.lqPJtFPK59w(z, 140.0),
								B = CS_0024_003C_003E8__locals90.I2xJtY94Nxi(num17, 140.0)
							});
							layout.Items.Add(new Item
							{
								Key = text6 + ":D2",
								Mark = "GC-X",
								OQkJtcoD8cT = Sec.Wall,
								Side = text4,
								View = view,
								g4uJtjvZa5M = text6,
								A = CS_0024_003C_003E8__locals90.lqPJtFPK59w(num17, 140.0),
								B = CS_0024_003C_003E8__locals90.I2xJtY94Nxi(z, 140.0)
							});
						}
						else
						{
							double y3 = (CS_0024_003C_003E8__locals90.Qv5JttxDuSP.Y + CS_0024_003C_003E8__locals90.l0fJzVAjZIJ.Y) * 0.5;
							double depthStart = ((!((num16 == CS_0024_003C_003E8__locals90.n - 1) & flag4)) ? (htRoofSystem_0.StrutSection ?? YfNM0AKsVyl()) : (htRoofSystem_0.EaveStrutSection ?? iYNM0Fl3SK6())).DepthStart;
							HtPoint3 b2 = new HtPoint3((CS_0024_003C_003E8__locals90.Yn6JtpVVjH9.Value.Item3(num17) + CS_0024_003C_003E8__locals90.sctJtzEusXo.Value.Item3(num17)) * 0.5, y3, num17 - depthStart * 0.5 - 30.0);
							layout.Items.Add(new Item
							{
								Key = text6 + ":K1",
								Mark = "GC-K",
								OQkJtcoD8cT = Sec.Wall,
								Side = text4,
								View = view,
								g4uJtjvZa5M = text6,
								qUrJtNe4iju = "Chevron",
								A = CS_0024_003C_003E8__locals90.lqPJtFPK59w(z, 140.0),
								B = b2
							});
							layout.Items.Add(new Item
							{
								Key = text6 + ":K2",
								Mark = "GC-K",
								OQkJtcoD8cT = Sec.Wall,
								Side = text4,
								View = view,
								g4uJtjvZa5M = text6,
								qUrJtNe4iju = "Chevron",
								A = CS_0024_003C_003E8__locals90.I2xJtY94Nxi(z, 140.0),
								B = b2
							});
						}
						if (num16 < CS_0024_003C_003E8__locals90.n - 1 || (htRoofSystem_0.WallBraceType == "Chevron" && !flag4))
						{
							layout.Items.Add(new Item
							{
								Key = text6 + ":TC",
								Role = "TieStrut",
								Mark = "TC-COT",
								OQkJtcoD8cT = Sec.Strut,
								Side = text4,
								View = view,
								A = CS_0024_003C_003E8__locals90.lqPJtFPK59w(num17, 16.0),
								B = CS_0024_003C_003E8__locals90.I2xJtY94Nxi(num17, 16.0),
								G0oJtT1Gmlb = CS_0024_003C_003E8__locals90.Yn6JtpVVjH9.Value.Item4,
								m2LJt3CktTb = CS_0024_003C_003E8__locals90.sctJtzEusXo.Value.Item4
							});
						}
					}
					if (htRoofSystem_0.WallBraceType == "Chevron" && num15 < 3000.0)
					{
						layout.Warn.Add("khoảng " + CS_0024_003C_003E8__locals90.Qv5JttxDuSP.Name + " hẹp cho giằng chữ Λ");
					}
				}
			}
			if (htRoofSystem_0.GableBraceType != "None")
			{
				array = new string[2] { "G1", "G2" };
				foreach (string YipJzUB5J4O in array)
				{
					if (!htRoofSystem_0.GableBraceSides.Contains(YipJzUB5J4O))
					{
						continue;
					}
					WallFace wallFace = WallGirtGenerator.NIsMX62HBvS(htSteelModel_0, YipJzUB5J4O);
					if (wallFace != null && wallFace.kYsMr8OSCcG.Count >= 2)
					{
						int num18 = wallFace.kYsMr8OSCcG.Count - 1;
						IEnumerable<int> enumerable = ((!(htRoofSystem_0.GableBracePanels == "All")) ? new int[2]
						{
							0,
							num18 - 1
						}.Distinct() : Enumerable.Range(0, num18));
						List<WallOpening> list8 = new List<WallOpening>();
						HtRoofSystem htRoofSystem = htSteelModel_0.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.Wall == YipJzUB5J4O);
						if (htRoofSystem != null)
						{
							try
							{
								WallGirtPreviewData? wallGirtPreviewData = WallGirtGenerator.Preview(htSteelModel_0, htRoofSystem);
								object obj;
								if (wallGirtPreviewData == null)
								{
									obj = null;
								}
								else
								{
									obj = wallGirtPreviewData.Openings;
									if (obj != null)
									{
										goto IL_011f;
									}
								}
								obj = list8;
								goto IL_011f;
								IL_011f:
								list8 = (List<WallOpening>)obj;
							}
							catch
							{
							}
						}
						foreach (int item4 in enumerable)
						{
							_003C_003Ec__DisplayClass20_4 CS_0024_003C_003E8__locals94 = new _003C_003Ec__DisplayClass20_4();
							CS_0024_003C_003E8__locals94.XVoJzxffUTv = wallFace.kYsMr8OSCcG[item4];
							CS_0024_003C_003E8__locals94.bmqJzmnfiEn = wallFace.kYsMr8OSCcG[item4 + 1];
							if (CS_0024_003C_003E8__locals94.XVoJzxffUTv.Host == null || CS_0024_003C_003E8__locals94.bmqJzmnfiEn.Host == null)
							{
								continue;
							}
							CS_0024_003C_003E8__locals94.Km4JzcYRoCJ = (double num24) => CS_0024_003C_003E8__locals94.XVoJzxffUTv.U + 150.0;
							CS_0024_003C_003E8__locals94.U68Jz3toxtI = (double num24) => CS_0024_003C_003E8__locals94.bmqJzmnfiEn.U - 150.0;
							try
							{
								List<V3> list_ = HtPartSolidBuilder.RUOMwCVryiR(CS_0024_003C_003E8__locals94.XVoJzxffUTv.Host, bool_0: false).Faces.SelectMany((SolidFace f) => f.Vertices).ToList();
								List<V3> list_2 = HtPartSolidBuilder.RUOMwCVryiR(CS_0024_003C_003E8__locals94.bmqJzmnfiEn.Host, bool_0: false).Faces.SelectMany((SolidFace f) => f.Vertices).ToList();
								CS_0024_003C_003E8__locals94.Km4JzcYRoCJ = FXNM0tsMCfr(list_, bool_0: true);
								CS_0024_003C_003E8__locals94.U68Jz3toxtI = FXNM0tsMCfr(list_2, bool_0: false);
							}
							catch
							{
							}
							CS_0024_003C_003E8__locals94.kevJzjrX2l0 = CS_0024_003C_003E8__locals94.Km4JzcYRoCJ(wallFace.R3hMrWwPfMk + 1500.0) + 40.0;
							CS_0024_003C_003E8__locals94.uLKJzN1LEBd = CS_0024_003C_003E8__locals94.U68Jz3toxtI(wallFace.R3hMrWwPfMk + 1500.0) - 40.0;
							double num19 = CS_0024_003C_003E8__locals94.uLKJzN1LEBd - CS_0024_003C_003E8__locals94.kevJzjrX2l0;
							string text7 = ((CS_0024_003C_003E8__locals94.XVoJzxffUTv.Name.Length <= 0) ? "?" : CS_0024_003C_003E8__locals94.XVoJzxffUTv.Name) + "-" + ((CS_0024_003C_003E8__locals94.bmqJzmnfiEn.Name.Length <= 0) ? "?" : CS_0024_003C_003E8__locals94.bmqJzmnfiEn.Name);
							if (num19 >= 1200.0)
							{
								double num20 = wallFace.R3hMrWwPfMk + 320.0;
								double num21 = new double[4]
								{
									CS_0024_003C_003E8__locals94.XVoJzxffUTv.TopZ,
									CS_0024_003C_003E8__locals94.bmqJzmnfiEn.TopZ,
									wallFace.TopZ(CS_0024_003C_003E8__locals94.XVoJzxffUTv.U),
									wallFace.TopZ(CS_0024_003C_003E8__locals94.bmqJzmnfiEn.U)
								}.Min() - 300.0;
								if (!(num21 - num20 >= 1500.0))
								{
									continue;
								}
								if (list8.Any((WallOpening o) => !(o.U1 <= CS_0024_003C_003E8__locals94.kevJzjrX2l0) && o.U0 < CS_0024_003C_003E8__locals94.uLKJzN1LEBd))
								{
									layout.Warn.Add("cửa trùng ô giằng đầu hồi " + YipJzUB5J4O + " " + text7);
								}
								int num22 = ((htRoofSystem_0.WallBraceTiers <= 0) ? Math.Max(1, Math.Min(4, (int)Math.Round((num21 - num20) / Math.Max(1500.0, num19)))) : htRoofSystem_0.WallBraceTiers);
								CS_0024_003C_003E8__locals94.pdKJzTgwr4B = CS_0024_003C_003E8__locals94.XVoJzxffUTv.Host.Start.Y;
								CS_0024_003C_003E8__locals94.RM2JzZB3JL0 = CS_0024_003C_003E8__locals94.bmqJzmnfiEn.Host.Start.Y;
								string text8 = string.Format(CultureInfo.InvariantCulture, "GB{0}{1:00}", YipJzUB5J4O, item4 + 1);
								for (int num23 = 0; num23 < num22; num23++)
								{
									double z2 = num20 + (num21 - num20) * (double)num23 / (double)num22;
									double z3 = num20 + (num21 - num20) * (double)(num23 + 1) / (double)num22;
									string text9 = text8 + ":" + (num23 + 1).ToString(CultureInfo.InvariantCulture);
									if (!(htRoofSystem_0.GableBraceType == "Single"))
									{
										layout.Items.Add(new Item
										{
											Key = text9 + ":D1",
											Mark = "GDH-X",
											OQkJtcoD8cT = Sec.Wall,
											Side = YipJzUB5J4O,
											View = "gable",
											g4uJtjvZa5M = text9,
											A = CS_0024_003C_003E8__locals94.PMoJze7Fkvf(z2),
											B = CS_0024_003C_003E8__locals94.vLCJzlINopm(z3)
										});
										layout.Items.Add(new Item
										{
											Key = text9 + ":D2",
											Mark = "GDH-X",
											OQkJtcoD8cT = Sec.Wall,
											Side = YipJzUB5J4O,
											View = "gable",
											g4uJtjvZa5M = text9,
											A = CS_0024_003C_003E8__locals94.PMoJze7Fkvf(z3),
											B = CS_0024_003C_003E8__locals94.vLCJzlINopm(z2)
										});
									}
									else
									{
										layout.Items.Add(new Item
										{
											Key = text9 + ":D",
											Mark = "GDH",
											OQkJtcoD8cT = Sec.Wall,
											Side = YipJzUB5J4O,
											View = "gable",
											A = CS_0024_003C_003E8__locals94.PMoJze7Fkvf(z2),
											B = CS_0024_003C_003E8__locals94.vLCJzlINopm(z3)
										});
									}
									if (num23 < num22 - 1)
									{
										layout.Items.Add(new Item
										{
											Key = text9 + ":TC",
											Role = "TieStrut",
											Mark = "TC-DH",
											OQkJtcoD8cT = Sec.Strut,
											Side = YipJzUB5J4O,
											View = "gable",
											A = CS_0024_003C_003E8__locals94.Jn4JzMCqlR9(z3),
											B = CS_0024_003C_003E8__locals94.QUuJz9jhPC1(z3),
											G0oJtT1Gmlb = CS_0024_003C_003E8__locals94.XVoJzxffUTv.Host,
											m2LJt3CktTb = CS_0024_003C_003E8__locals94.bmqJzmnfiEn.Host
										});
									}
								}
							}
							else
							{
								layout.Warn.Add("ô đầu hồi " + YipJzUB5J4O + " " + text7 + " quá hẹp để giằng");
							}
						}
					}
					else
					{
						layout.Warn.Add("không nhận ra mặt " + WallGirtGenerator.BDqMXvX3X0L(YipJzUB5J4O));
					}
				}
			}
			return layout;
		}
		string_1 = "Không tìm thấy ít nhất 2 khung kèo để bố trí giằng.";
		return null;
	}

	public static BracingPreviewData? Preview(HtSteelModel model, HtRoofSystem sys, out string error)
	{
		Layout layout = N2RM0zfMW2L(model, sys, out error);
		if (layout == null)
		{
			return null;
		}
		BracingPreviewData bracingPreviewData2 = new BracingPreviewData
		{
			XMin = Math.Min(layout.xY5JtZ9mLlU[0].xBxM68V4NZP, (layout.a6wJtP73nsK.Count <= 0) ? layout.xY5JtZ9mLlU[0].xBxM68V4NZP : layout.a6wJtP73nsK[0].xBxM68V4NZP),
			XMax = ((layout.a6wJtP73nsK.Count <= 0) ? layout.xY5JtZ9mLlU[0].xSfM6S0F7B1 : layout.a6wJtP73nsK[0].xBxM68V4NZP),
			XRidge = layout.xY5JtZ9mLlU[0].xSfM6S0F7B1,
			BracedBays = layout.gwhJtRicExy,
			PurlinX = layout.GZGJtJOY1gp,
			WallTopZ = layout.lCyJtDfLbYZ,
			Warning = ((layout.Warn.Count <= 0) ? string.Empty : ("⚠ " + string.Join(" · ", layout.Warn.Distinct())))
		};
		foreach (RoofFrameSlope item in layout.xY5JtZ9mLlU)
		{
			bracingPreviewData2.FrameY.Add(item.Y);
			bracingPreviewData2.FrameNames.Add(item.Name);
		}
		foreach (Item item2 in layout.Items)
		{
			string kind = ((item2.Role == "TieStrut") ? "strut" : "brace");
			if (!(item2.View == "roof"))
			{
				if (item2.View == "gable")
				{
					((!(item2.Side == "G1")) ? bracingPreviewData2.GableG2Lines : bracingPreviewData2.GableG1Lines).Add(new BracingLine
					{
						X0 = item2.A.X,
						Y0 = item2.A.Z,
						X1 = item2.B.X,
						Y1 = item2.B.Z,
						Kind = kind
					});
				}
				else
				{
					((item2.View == "wallA") ? bracingPreviewData2.WallALines : bracingPreviewData2.WallBLines).Add(new BracingLine
					{
						X0 = item2.A.Y,
						Y0 = item2.A.Z,
						X1 = item2.B.Y,
						Y1 = item2.B.Z,
						Kind = kind
					});
				}
			}
			else
			{
				bracingPreviewData2.RoofLines.Add(new BracingLine
				{
					X0 = item2.A.Y,
					Y0 = item2.A.X,
					X1 = item2.B.Y,
					Y1 = item2.B.X,
					Kind = kind
				});
			}
		}
		int num = Enumerable.Count(layout.Items, (Item i) => i.Role == "Bracing");
		int num2 = Enumerable.Count(layout.Items, (Item i) => i.Role == "TieStrut");
		int num3 = Enumerable.Count(layout.Items, (Item i) => i.View == "gable" && i.Role == "Bracing");
		bracingPreviewData2.Summary = string.Format(CultureInfo.InvariantCulture, "{0} khoảng giằng · {1} thanh giằng{3} · {2} thanh chống", layout.gwhJtRicExy.Count, num, num2, (num3 <= 0) ? string.Empty : (" (đầu hồi " + num3.ToString(CultureInfo.InvariantCulture) + ")"));
		return bracingPreviewData2;
	}

	private static void kULM2VS3jb3(HtSteelModel htSteelModel_0)
	{
		List<string> list = (from p in htSteelModel_0.Parts
			where !p.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal) && (p.Id.Contains(":RBRACE:") || p.Id.Contains(":WBRACE:") || p.Id.Contains(":STRUT:") || p.Id.StartsWith("SYS:RBRACE:", StringComparison.Ordinal) || p.Id.StartsWith("SYS:WBRACE:", StringComparison.Ordinal) || p.Id.StartsWith("SYS:STRUT:", StringComparison.Ordinal))
			select p.Id).ToList();
		if (list.Count == 0)
		{
			return;
		}
		HashSet<string> liWJzRZrRCU = new HashSet<string>(list, StringComparer.Ordinal);
		foreach (HtConnectionComponent item in htSteelModel_0.Components.Where((HtConnectionComponent c) => liWJzRZrRCU.Contains(c.PrimaryPartId) || liWJzRZrRCU.Contains(c.SecondaryPartId)).ToList())
		{
			SteelModelConnectionGenerator.BDUMQ3vEMBd(htSteelModel_0, item);
		}
		PartEditOperations.Delete(htSteelModel_0, list);
		foreach (string item2 in list)
		{
			if (!htSteelModel_0.DetachedPartIds.Contains(item2))
			{
				htSteelModel_0.DetachedPartIds.Add(item2);
			}
		}
	}

	public static int nuSM2nwxFkv(HtSteelModel htSteelModel_0, HtRoofSystem htRoofSystem_0, bool bool_0)
	{
		htRoofSystem_0.Kind = "Bracing";
		if (!htSteelModel_0.RoofSystems.Contains(htRoofSystem_0))
		{
			htSteelModel_0.RoofSystems.Add(htRoofSystem_0);
		}
		if (string.IsNullOrEmpty(htRoofSystem_0.Id))
		{
			htRoofSystem_0.Id = "BRACE-" + Guid.NewGuid().ToString("N").Substring(0, 6);
		}
		RoofPurlinGenerator.PTsMrPdXArE(htSteelModel_0, htRoofSystem_0);
		if (bool_0)
		{
			kULM2VS3jb3(htSteelModel_0);
		}
		Layout L = N2RM0zfMW2L(htSteelModel_0, htRoofSystem_0, out var string_);
		if (L == null)
		{
			LastReport = string_;
			return 0;
		}
		HtISection htISection = htRoofSystem_0.RoofBraceSection ?? MakM0oc4iwr();
		HtISection htISection2 = htRoofSystem_0.WallBraceSection ?? by2M0kAUdsd();
		HtISection htISection3 = htRoofSystem_0.StrutSection ?? YfNM0AKsVyl();
		HtISection htISection4 = htRoofSystem_0.EaveStrutSection ?? iYNM0Fl3SK6();
		Dictionary<string, List<HtPart>> dictionary = new Dictionary<string, List<HtPart>>(StringComparer.Ordinal);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.Ordinal);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<(Item, HtPart)> list = new List<(Item, HtPart)>();
		foreach (Item item2 in L.Items)
		{
			HtISection htISection5;
			if (item2.OQkJtcoD8cT != Sec.Roof)
			{
				if (item2.OQkJtcoD8cT == Sec.Wall)
				{
					htISection5 = htISection2;
				}
				else
				{
					htISection5 = ((item2.OQkJtcoD8cT != Sec.Eave) ? htISection3 : htISection4);
				}
			}
			else
			{
				htISection5 = htISection;
			}
			HtPoint3 htPoint = item2.A;
			HtPoint3 htPoint2 = item2.B;
			double double_ = 0.0;
			if (item2.Role == "Bracing" && SteelModelConnectionGenerator.i0yMQg7tyoc(htISection5))
			{
				V3 a = new V3(htPoint2.X - htPoint.X, htPoint2.Y - htPoint.Y, htPoint2.Z - htPoint.Z).Normalize();
				V3 v = ((Math.Abs(a.Y) >= 0.05) ? V3.Cross(a, new V3(0.0, 1.0, 0.0)).Normalize() : new V3(0.0, 1.0, 0.0));
				if (!(v.Z >= -0.01) || (Math.Abs(v.Z) <= 0.01 && v.X + v.Y < 0.0))
				{
					v = -v;
				}
				if (item2.Key.EndsWith(":D2", StringComparison.Ordinal) || item2.Key.EndsWith(":K2", StringComparison.Ordinal))
				{
					v = -v;
				}
				double num4 = Math.Max(25.0, htISection5.DepthStart) * 0.5 + 5.0;
				htPoint = new HtPoint3(htPoint.X + v.X * num4, htPoint.Y + v.Y * num4, htPoint.Z + v.Z * num4);
				htPoint2 = new HtPoint3(htPoint2.X + v.X * num4, htPoint2.Y + v.Y * num4, htPoint2.Z + v.Z * num4);
				double_ = RoofPurlinGenerator.UBfMrvK8Rob(htPoint, htPoint2, v);
			}
			list.Add((item2, RoofPurlinGenerator.XPPMrBOfYYy(htSteelModel_0, htRoofSystem_0, item2.Key, HtPartKind.Beam, item2.Role, item2.Mark, htPoint, htPoint2, htISection5, HtSectionAnchor.Center, double_, bool_0: false)));
			if (item2.Role == "TieStrut")
			{
				num2++;
			}
			else
			{
				num++;
			}
		}
		foreach (var (item, htPart) in list)
		{
			if (!htRoofSystem_0.BraceConnections)
			{
				break;
			}
			if (item.g4uJtjvZa5M.Length > 0)
			{
				if (!dictionary.TryGetValue(item.g4uJtjvZa5M, out var value))
				{
					value = (dictionary[item.g4uJtjvZa5M] = new List<HtPart>());
				}
				value.Add(htPart);
				dictionary2[item.g4uJtjvZa5M] = item.qUrJtNe4iju;
			}
			else if (item.Role == "Bracing")
			{
				try
				{
					string text = SteelModelConnectionGenerator.aAbMQdlXty2(htSteelModel_0, htPart);
					if (text != null)
					{
						htRoofSystem_0.ComponentIds.Add(text);
						num3++;
					}
				}
				catch
				{
				}
			}
			if (!(item.Role == "TieStrut"))
			{
				continue;
			}
			HtPart[] array = new HtPart[2] { item.G0oJtT1Gmlb, item.m2LJt3CktTb };
			foreach (HtPart htPart2 in array)
			{
				if (htPart2 == null)
				{
					continue;
				}
				try
				{
					if (SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_TIESTRUT_CONN", htPart.Id, htPart2.Id, null, null) > 0)
					{
						htRoofSystem_0.ComponentIds.Add("COMP:PEB:STRUT:" + htPart.Id + ":" + htPart2.Id);
						num3++;
					}
				}
				catch
				{
				}
			}
		}
		foreach (KeyValuePair<string, List<HtPart>> item3 in dictionary.Where((KeyValuePair<string, List<HtPart>> k) => k.Value.Count == 2))
		{
			List<HtPart> value2 = item3.Value;
			try
			{
				string string_2 = ((!dictionary2.TryGetValue(item3.Key, out var value3)) ? "FullXBrace" : value3);
				if (SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel_0, "PEB_BRACE_GUSSET", value2[0].Id, value2[1].Id, string_2, null) > 0)
				{
					htRoofSystem_0.ComponentIds.Add("COMP:PEB:BRACE:" + value2[0].Id);
					num3++;
				}
			}
			catch
			{
			}
		}
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
		LastReport = string.Format(CultureInfo.InvariantCulture, "Hệ giằng: {0} khoảng ({1}) · {2} thanh giằng, {3} thanh chống, {4} liên kết{5}.", L.gwhJtRicExy.Count, string.Join(", ", from num5 in L.gwhJtRicExy
			orderby num5
			select L.xY5JtZ9mLlU[num5].Name + "-" + L.xY5JtZ9mLlU[num5 + 1].Name), num, num2, num3, (L.Warn.Count <= 0) ? string.Empty : (" · ⚠ " + string.Join("; ", L.Warn.Distinct())));
		return num + num2;
	}

	static BracingSystemGenerator()
	{
		dFsM2Hu2yxf = string.Empty;
	}

	[CompilerGenerated]
	internal static HtPoint3 xuAM2sOWRsL(RoofFrameSlope roofFrameSlope_0, double double_0, double double_1)
	{
		HtPoint3 htPoint = roofFrameSlope_0.AH7M62Hh0iZ(double_0);
		return new HtPoint3(htPoint.X, double_1, htPoint.Z - 110.0);
	}

	internal static bool Xs0XGWQuO0tSYDtghrMA()
	{
		return DHtpqOQu7bQsXwtauW3h == null;
	}
}
