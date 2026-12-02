using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public static class Section2DSceneBuilder
{
	public sealed class pLJD12RLmV9yWPW4fYs0
	{
		public string Key = "DH";

		public string Label = "MẶT CẮT ĐIỂN HÌNH";

		public int TopAdd;

		public int guXRLj2tEDh;

		public int StirrupSpacing = 100;

		public string StirrupText = "";

		private static object k4YCfg0Ae77vuHPQyZh6;

		internal static bool zwDE530Alwdi2fvR5UgR()
		{
			return k4YCfg0Ae77vuHPQyZh6 == null;
		}
	}

	private sealed class RCpcnwRLN60wJIscwAOx
	{
		public int Kind;

		public double U3ZRLckoS4n;

		public double lUYRLTXJN3i;

		public double SXRRL3mjROH;

		public string Label;

		public string Mark;

		public List<double> p3sRLZVVrRi;

		private static object Ctjtcs0A91rIBM9jy56K;

		internal static bool FjUykw0AxdMXHUIigR1F()
		{
			return Ctjtcs0A91rIBM9jy56K == null;
		}
	}

	[ThreadStatic]
	private static double nHNCDK3a2KR;

	[ThreadStatic]
	private static double MLyCDE12njA;

	private static object Vdhlrbw4nvTc0Vemws6X;

	public static Section2DScene OA3CJkd68EY(Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, Section2DSubViewMode section2DSubViewMode_0)
	{
		Section2DScene result = new Section2DScene();
		if (section2DElementItem_0 == null)
		{
			return result;
		}
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		result = nexCDnQI5yB(section2DPresentationSpec_0);
		switch (section2DElementItem_0.Category)
		{
		case Section2DCategory.Foundation:
			if (section2DElementItem_0.FoundationSubType != FoundationSubType.StripFooting)
			{
				if (section2DElementItem_0.FoundationSubType != FoundationSubType.PileCapFooting)
				{
					if (section2DSubViewMode_0 != Section2DSubViewMode.Section33)
					{
						KIpCDUhGNYb(result, section2DElementItem_0, section2DPresentationSpec_0, section2DSubViewMode_0 == Section2DSubViewMode.Section22);
					}
					else
					{
						ticCDLMcHsG(result, section2DElementItem_0, section2DPresentationSpec_0);
					}
				}
				else if (section2DSubViewMode_0 != Section2DSubViewMode.Section33)
				{
					tTICDeU1NFF(result, section2DElementItem_0, section2DPresentationSpec_0, section2DSubViewMode_0 == Section2DSubViewMode.Section22);
				}
				else
				{
					siiCDldMCR2(result, section2DElementItem_0, section2DPresentationSpec_0);
				}
			}
			else if (section2DSubViewMode_0 != Section2DSubViewMode.Section33)
			{
				rZjCDCFXnZY(result, section2DElementItem_0, section2DPresentationSpec_0, section2DSubViewMode_0 == Section2DSubViewMode.Section22);
			}
			else
			{
				OksCDiQMuKh(result, section2DElementItem_0, section2DPresentationSpec_0);
			}
			break;
		case Section2DCategory.Beam:
			zs8CJzyeAIV(result, section2DElementItem_0, section2DPresentationSpec_0);
			break;
		case Section2DCategory.Wall:
			ChjCDH3pgu6(result, section2DElementItem_0, section2DPresentationSpec_0);
			break;
		case Section2DCategory.Column:
			S3pCDsq6uAJ(result, section2DElementItem_0, section2DPresentationSpec_0);
			break;
		}
		if (section2DElementItem_0.Category != Section2DCategory.Beam && result.MjACBvYn88h(out var rect_))
		{
			double num = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale) * 0.9;
			eAlCJpLG82k(result, rect_.Left - num, rect_.Top - num, rect_.Right + num, rect_.Bottom + num, "THEP_MANH");
		}
		if (section2DPresentationSpec_0.ShowRebarScheduleTable)
		{
			HCTCDMkQjtF(result, section2DElementItem_0, section2DPresentationSpec_0);
		}
		return result;
	}

	private static void rJvCJAqgWKJ(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, int int_0, int int_1, int int_2, bool bool_0)
	{
		//IL_0fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(150.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(200.0, section2DElementItem_0.HeightMm);
		double num3 = num * 0.5;
		double num4 = num2 * 0.5;
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num5 = Math.Max(20.0, Math.Min(num * 0.2, section2DRebarSpec.CoverMm));
		double num6 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2));
		PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		bool flag = section2DPresentationSpec_0.ShowSlabCut && !(section2DElementItem_0.SlabLeftThickMm <= 10.0) && section2DElementItem_0.SlabLeftThickMm < num2 * 0.85;
		bool flag2 = section2DPresentationSpec_0.ShowSlabCut && !(section2DElementItem_0.SlabRightThickMm <= 10.0) && section2DElementItem_0.SlabRightThickMm < num2 * 0.85;
		double num7 = Math.Max(75.0, Math.Min(105.0, num * 0.28));
		double num8 = (flag ? (0.0 - num3 - num7) : (0.0 - num3));
		double num9 = (flag2 ? (num3 + num7) : num3);
		if (!(flag | flag2))
		{
			p2WCD3HJTuw(section2DScene_0, 0.0 - num3, 0.0 - num4, num3, num4, "THEP_BE_TONG");
		}
		else
		{
			double num10 = (flag ? section2DElementItem_0.SlabLeftThickMm : 0.0);
			double num11 = (flag2 ? section2DElementItem_0.SlabRightThickMm : 0.0);
			AddLine(section2DScene_0, num8, num4, num9, num4, "THEP_BE_TONG");
			List<Point> list = new List<Point>();
			if (flag)
			{
				list.Add(new Point(num8, num4 - num10));
				list.Add(new Point(0.0 - num3, num4 - num10));
			}
			else
			{
				list.Add(new Point(0.0 - num3, num4));
			}
			list.Add(new Point(0.0 - num3, 0.0 - num4));
			list.Add(new Point(num3, 0.0 - num4));
			if (flag2)
			{
				list.Add(new Point(num3, num4 - num11));
				list.Add(new Point(num9, num4 - num11));
			}
			else
			{
				list.Add(new Point(num3, num4));
			}
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = list,
				Layer = "THEP_BE_TONG"
			});
			if (flag)
			{
				zZNCD7LnJ09(section2DScene_0, num8, num4 - num10 - 16.0, num4 + 16.0, "THEP_BE_TONG_PHU");
			}
			if (flag2)
			{
				zZNCD7LnJ09(section2DScene_0, num9, num4 - num11 - 16.0, num4 + 16.0, "THEP_BE_TONG_PHU");
			}
		}
		double num12 = Math.Max(3.0, (double)section2DRebarSpec.BeamStirrupDia * 0.5);
		double num13 = Math.Max(7.5, (double)section2DRebarSpec.BeamTopMainDia * 0.52);
		double num14 = Math.Max(7.5, (double)section2DRebarSpec.BeamBotMainDia * 0.52);
		double num15 = 0.0 - num3 + num5;
		double num16 = num3 - num5;
		double num17 = 0.0 - num4 + num5;
		double num18 = num4 - num5;
		double double_ = Math.Max(50.0, num16 - num15);
		double num19 = Math.Max(70.0, num18 - num17);
		double num20 = num12 + num13;
		double num21 = num12 + num14;
		double double_2 = 0.5 * (num20 + num21);
		snRCDPgQMnr(section2DScene_0, num15, num17, num16, num18, double_2, section2DRebarSpec.BeamStirrupDia, bool_0: true, bool_1: false);
		double num22 = num18 - num20;
		double num23 = num17 + num21;
		int num24 = Math.Max(2, section2DRebarSpec.BeamTopMainCount);
		int num25 = Math.Max(2, section2DRebarSpec.BeamBotMainCount);
		List<double> list2 = H6RCDcAfPXr(num15 + num20, num16 - num20, num24);
		List<double> list3 = H6RCDcAfPXr(num15 + num21, num16 - num21, num25);
		foreach (double item2 in list2)
		{
			VcDCDr8xm56(section2DScene_0, item2, num22, num13);
		}
		foreach (double item3 in list3)
		{
			VcDCDr8xm56(section2DScene_0, item3, num23, num14);
		}
		double num26 = 26.0;
		double num27 = Math.Max(7.5, (double)section2DRebarSpec.BeamTopAddDia * 0.52);
		bool flag3;
		double num28 = ((!(flag3 = int_0 == 1 && num24 % 2 == 0)) ? (num22 - num13 - num26 - num27) : num22);
		List<double> list4 = new List<double>();
		if (int_0 > 0)
		{
			list4 = QJgCDT1avQs(num15 + num12 + num27, num16 - num12 - num27, int_0, list2);
			foreach (double item4 in list4)
			{
				VcDCDr8xm56(section2DScene_0, item4, num28, num27);
			}
		}
		double num29 = Math.Max(7.5, (double)section2DRebarSpec.BeamBotAddDia * 0.52);
		bool flag4;
		double num30 = ((!(flag4 = int_1 == 1 && num25 % 2 == 0)) ? (num23 + num14 + num26 + num29) : num23);
		List<double> list5 = new List<double>();
		if (int_1 > 0)
		{
			list5 = QJgCDT1avQs(num15 + num12 + num29, num16 - num12 - num29, int_1, list3);
			foreach (double item5 in list5)
			{
				VcDCDr8xm56(section2DScene_0, item5, num30, num29);
			}
		}
		double num31 = 0.0;
		List<double> list6 = new List<double>();
		double num32 = num15 + num20;
		double num33 = num16 - num20;
		if (section2DRebarSpec.BeamSideBarPairs > 0)
		{
			double num34 = Math.Max(6.2, (double)section2DRebarSpec.BeamSideBarDia * 0.5);
			double num35 = ((int_0 <= 0) ? num22 : num28);
			double num36 = ((int_1 > 0) ? num30 : num23);
			num32 = num15 + num12 + num34;
			num33 = num16 - num12 - num34;
			for (int i = 1; i <= section2DRebarSpec.BeamSideBarPairs; i++)
			{
				double num37 = (double)i / (double)(section2DRebarSpec.BeamSideBarPairs + 1);
				double num38 = num36 + (num35 - num36) * num37;
				list6.Add(num38);
				num31 = num38;
				VcDCDr8xm56(section2DScene_0, num32, num38, num34);
				VcDCDr8xm56(section2DScene_0, num33, num38, num34);
			}
		}
		tEgCDwO34YA(section2DScene_0, section2DRebarSpec, num15, num17, num16, num18, num23, num22, list2, list3, list6, num32, num33, num13, num14, num12, section2DRebarSpec.BeamStirrupDia);
		int_2 = Math.Max(50, int_2);
		string text = $"{num24}Ø{section2DRebarSpec.BeamTopMainDia}";
		string text2 = ((int_0 <= 0) ? "" : $"{int_0}Ø{section2DRebarSpec.BeamTopAddDia}");
		string text3 = $"{num25}Ø{section2DRebarSpec.BeamBotMainDia}";
		string text4 = ((int_1 <= 0) ? "" : $"{int_1}Ø{section2DRebarSpec.BeamBotAddDia}");
		string text5 = ((section2DRebarSpec.BeamSideBarPairs <= 0) ? "" : $"{section2DRebarSpec.BeamSideBarPairs * 2}Ø{section2DRebarSpec.BeamSideBarDia}");
		string text6 = $"Ø{section2DRebarSpec.BeamStirrupDia}a{int_2}";
		int num39 = ((section2DRebarSpec.BeamSideBarPairs <= 0) ? 6 : 7);
		List<List<Section2DStirrupShape>> list7 = new List<List<Section2DStirrupShape>>();
		List<string> list8 = new List<string>();
		foreach (Section2DStirrupShape item6 in section2DScene_0.TieRecords.OrderBy((Section2DStirrupShape r) => (!(r.Kind == "BOX")) ? 1 : 0))
		{
			string item = $"{item6.Kind}|{Math.Round(item6.A / 5.0) * 5.0:F0}|{Math.Round(item6.B / 5.0) * 5.0:F0}";
			int num40 = list8.IndexOf(item);
			if (num40 < 0)
			{
				list8.Add(item);
				list7.Add(new List<Section2DStirrupShape>());
				num40 = list8.Count - 1;
			}
			list7[num40].Add(item6);
		}
		bool flag5 = section2DPresentationSpec_0.TagStyle == Section2DTagStyle.TopBottomComb;
		double num41 = ((int_0 <= 0) ? num22 : num28);
		double num42 = ((int_1 <= 0) ? num23 : num30);
		double val = ((section2DRebarSpec.BeamSideBarPairs <= 0) ? (0.5 * (num41 + num42) + 0.12 * num19) : (0.5 * (num41 + list6[list6.Count - 1])));
		val = Math.Max(num17 + 0.1 * num19, Math.Min(num18 - 0.1 * num19, val));
		List<RCpcnwRLN60wJIscwAOx> list9 = new List<RCpcnwRLN60wJIscwAOx>();
		if (!flag5 && !string.IsNullOrEmpty(text2))
		{
			list9.Add(new RCpcnwRLN60wJIscwAOx
			{
				Kind = 2,
				U3ZRLckoS4n = num28,
				Label = text2,
				Mark = "2",
				p3sRLZVVrRi = list4,
				lUYRLTXJN3i = num28
			});
		}
		list9.Add(new RCpcnwRLN60wJIscwAOx
		{
			Kind = 5,
			U3ZRLckoS4n = val,
			Label = text6,
			Mark = "5",
			p3sRLZVVrRi = new List<double> { num16 },
			lUYRLTXJN3i = val
		});
		if (!string.IsNullOrEmpty(text5))
		{
			list9.Add(new RCpcnwRLN60wJIscwAOx
			{
				Kind = 6,
				U3ZRLckoS4n = num31,
				Label = text5,
				Mark = "6",
				p3sRLZVVrRi = new List<double> { num32, num33 },
				lUYRLTXJN3i = num31
			});
		}
		foreach (List<Section2DStirrupShape> item7 in list7)
		{
			Section2DStirrupShape wMLA5VCvfCZH1gHYTXr1 = item7[0];
			bool flag6 = string.Equals(wMLA5VCvfCZH1gHYTXr1.Kind, "CTIE_H", StringComparison.OrdinalIgnoreCase);
			string label = ((item7.Count <= 1) ? $"Ø{wMLA5VCvfCZH1gHYTXr1.Dia}a{int_2}" : $"{item7.Count}xØ{wMLA5VCvfCZH1gHYTXr1.Dia}a{int_2}");
			list9.Add(new RCpcnwRLN60wJIscwAOx
			{
				Kind = (flag6 ? 7 : 5),
				U3ZRLckoS4n = ((!flag6) ? wMLA5VCvfCZH1gHYTXr1.Py : (wMLA5VCvfCZH1gHYTXr1.Py - 30.0)),
				lUYRLTXJN3i = wMLA5VCvfCZH1gHYTXr1.Py,
				Label = label,
				Mark = num39++.ToString(CultureInfo.InvariantCulture),
				p3sRLZVVrRi = new List<double> { wMLA5VCvfCZH1gHYTXr1.Px }
			});
		}
		if (!flag5 && !string.IsNullOrEmpty(text4))
		{
			list9.Add(new RCpcnwRLN60wJIscwAOx
			{
				Kind = 4,
				U3ZRLckoS4n = num30,
				Label = text4,
				Mark = "4",
				p3sRLZVVrRi = list5,
				lUYRLTXJN3i = num30
			});
		}
		int num43 = 0;
		string[] array = new string[6] { text, text2, text3, text4, text5, text6 };
		foreach (string text7 in array)
		{
			if (!string.IsNullOrEmpty(text7) && text7.Length > num43)
			{
				num43 = text7.Length;
			}
		}
		foreach (RCpcnwRLN60wJIscwAOx item8 in list9)
		{
			if (!string.IsNullOrEmpty(item8.Label) && item8.Label.Length > num43)
			{
				num43 = item8.Label.Length;
			}
		}
		double num45 = Math.Max(num6 * 2.5, (double)num43 * num6 * 0.48 + num6 * 0.55);
		double num46 = num9 + Math.Max(36.0, num6 * 0.95) + num45;
		double num47 = Math.Max(56.0, num6 * 2.15);
		double num48 = Math.Max(66.0, num6 * 1.65);
		double num49 = num4 + 46.0;
		double num50 = 0.0 - num4 - 48.0;
		QwTCDIOdi4a(list9, num4, 0.0 - num4, num48);
		if (!bool_0 && list9.Count > 0)
		{
			num49 = Math.Max(num49, list9[0].SXRRL3mjROH + num48);
			num50 = Math.Min(num50, list9[list9.Count - 1].SXRRL3mjROH - num48);
		}
		if (!bool_0)
		{
			LWLCDfwYtdW(section2DScene_0, list2, num22, num49, num46, num45, text, "1", num6);
			if (flag5 && !string.IsNullOrEmpty(text2))
			{
				double double_3 = ((!flag3) ? Math.Max(num13 + num27 + 8.0, 22.0) : 0.0);
				LWLCDfwYtdW(section2DScene_0, list4, num28, num49 + num47, num46, num45, text2, "2", num6, double_3);
			}
			LWLCDfwYtdW(section2DScene_0, list3, num23, num50, num46, num45, text3, "3", num6);
			if (flag5 && !string.IsNullOrEmpty(text4))
			{
				double double_4 = ((!flag4) ? Math.Max(num14 + num29 + 8.0, 22.0) : 0.0);
				LWLCDfwYtdW(section2DScene_0, list5, num30, num50 - num47, num46, num45, text4, "4", num6, double_4);
				num50 -= num47;
			}
			foreach (RCpcnwRLN60wJIscwAOx item9 in list9)
			{
				if (item9.Kind != 7)
				{
					if (item9.Kind != 5)
					{
						TQQCDyqbrAP(section2DScene_0, item9.p3sRLZVVrRi, item9.lUYRLTXJN3i, num46, num45, item9.SXRRL3mjROH, item9.Label, item9.Mark, num6);
						continue;
					}
					double double_5 = ((item9.p3sRLZVVrRi == null || item9.p3sRLZVVrRi.Count <= 0) ? num16 : item9.p3sRLZVVrRi[0]);
					Rf7CDW5A3Dd(section2DScene_0, double_5, item9.lUYRLTXJN3i, num46, num45, item9.SXRRL3mjROH, item9.Label, item9.Mark, num6);
				}
				else
				{
					double double_6 = ((item9.p3sRLZVVrRi != null && item9.p3sRLZVVrRi.Count > 0) ? item9.p3sRLZVVrRi[0] : 0.0);
					srXCDS5RXSw(section2DScene_0, double_6, item9.lUYRLTXJN3i, num46, num45, item9.SXRRL3mjROH, item9.Label, item9.Mark, num6);
				}
			}
		}
		if (section2DPresentationSpec_0.TagStyle == Section2DTagStyle.SideWithStirrupDetail || section2DPresentationSpec_0.ShowStirrupCallout)
		{
			double double_7 = ((!bool_0) ? (num46 + num6 * 1.8 + 85.0) : (num9 + num6 * 2.0));
			ud9CD8KK4Ho(section2DScene_0, double_7, num17, double_, num19, double_2, section2DRebarSpec.BeamStirrupDia, section2DRebarSpec.BeamStirrupLegs, "Đai " + text6, num6, section2DElementItem_0);
		}
		double num51 = Math.Max(72.0, section2DPresentationSpec_0.DimOffsetMm * 0.52);
		double num52 = num8 - num51;
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			LLTCD03wNj9(section2DScene_0, num8, 0.0 - num4, num8, num4, num52, $"{num2:F0}");
		}
		if (!bool_0)
		{
			double double_8 = num52 - 42.0;
			YXBCD5G1uxf(section2DScene_0, double_8, num4, "±0.000", num6);
		}
		double num53 = num50 - Math.Max(82.0, num6 * 2.05);
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			U15CDXRt07L(section2DScene_0, 0.0 - num3, num50 - 12.0, num3, num50 - 12.0, num53, $"{num:F0}");
		}
		if (section2DPresentationSpec_0.ShowGridLine && !bool_0)
		{
			double num54 = ((section2DPresentationSpec_0.TagStyle != Section2DTagStyle.TopBottomComb || int_0 <= 0) ? num49 : (num49 + num47)) + Math.Max(78.0, num6 * 1.9);
			double y = num53 - 20.0;
			AddLine(section2DScene_0, 0.0, y, 0.0, num54, "THEP_TRUC", dashed: true);
			yM8CD1ILhBH(section2DScene_0, 0.0, num54 + 38.0, 36.0, section2DElementItem_0.GridAxisName, num6);
		}
	}

	public static List<pLJD12RLmV9yWPW4fYs0> wtsCJFWi3KT(Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		object obj;
		if (section2DElementItem_0 != null)
		{
			obj = section2DElementItem_0.RebarSpec;
			if (obj != null)
			{
				goto IL_0012;
			}
		}
		else
		{
			obj = null;
		}
		obj = new Section2DRebarSpec();
		goto IL_0012;
		IL_0012:
		Section2DRebarSpec section2DRebarSpec = (Section2DRebarSpec)obj;
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		int num = Math.Max(section2DRebarSpec.BeamTopAddLeftCount, section2DRebarSpec.BeamTopAddRightCount);
		int beamBotAddMidCount = section2DRebarSpec.BeamBotAddMidCount;
		bool flag = num > 0 || beamBotAddMidCount > 0;
		bool num2 = section2DPresentationSpec_0.BeamSectionMode == Section2DBeamSectionMode.SupportAndSpan || ((section2DPresentationSpec_0.BeamSectionMode == Section2DBeamSectionMode.Auto) & flag);
		int num3 = Math.Max(50, section2DRebarSpec.BeamStirrupSupportSpacing);
		int num4 = Math.Max(50, section2DRebarSpec.BeamStirrupMidSpacing);
		List<pLJD12RLmV9yWPW4fYs0> list = new List<pLJD12RLmV9yWPW4fYs0>();
		if (num2)
		{
			list.Add(new pLJD12RLmV9yWPW4fYs0
			{
				Key = "GOI",
				Label = "MẶT CẮT GỐI (1-1)",
				TopAdd = num,
				guXRLj2tEDh = 0,
				StirrupSpacing = num3,
				StirrupText = $"a{num3}"
			});
			list.Add(new pLJD12RLmV9yWPW4fYs0
			{
				Key = "NHIP",
				Label = "MẶT CẮT NHỊP (2-2)",
				TopAdd = 0,
				guXRLj2tEDh = beamBotAddMidCount,
				StirrupSpacing = num4,
				StirrupText = $"a{num4}"
			});
		}
		else
		{
			list.Add(new pLJD12RLmV9yWPW4fYs0
			{
				Key = "DH",
				Label = "MẶT CẮT ĐIỂN HÌNH",
				TopAdd = 0,
				guXRLj2tEDh = 0,
				StirrupSpacing = num3,
				StirrupText = ((num3 != num4) ? $"a{num3}/{num4}" : $"a{num3}")
			});
		}
		return list;
	}

	public static string kjyCJYPAxTa(Section2DElementItem section2DElementItem_0)
	{
		string text = $"{section2DElementItem_0.WidthMm:F0}x{section2DElementItem_0.HeightMm:F0}";
		string text2 = (section2DElementItem_0.Mark ?? "").Trim();
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "D" + text, StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return text2 + " (" + text + ")";
	}

	private static List<string> LErCJd7ZSlR(Section2DElementItem section2DElementItem_0, string string_0, List<Section2DStirrupShape> list_0)
	{
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		List<string> list = new List<string>();
		string text = $"- THÉP LỚP TRÊN: {Math.Max(2, section2DRebarSpec.BeamTopMainCount)}Ø{section2DRebarSpec.BeamTopMainDia}";
		if (((pLJD12RLmV9yWPW4fYs0)(object)string_0).TopAdd > 0)
		{
			text += $" + {((pLJD12RLmV9yWPW4fYs0)(object)string_0).TopAdd}Ø{section2DRebarSpec.BeamTopAddDia}";
		}
		list.Add(text);
		string text2 = $"- THÉP LỚP DƯỚI: {Math.Max(2, section2DRebarSpec.BeamBotMainCount)}Ø{section2DRebarSpec.BeamBotMainDia}";
		if (((pLJD12RLmV9yWPW4fYs0)(object)string_0).guXRLj2tEDh > 0)
		{
			text2 += $" + {((pLJD12RLmV9yWPW4fYs0)(object)string_0).guXRLj2tEDh}Ø{section2DRebarSpec.BeamBotAddDia}";
		}
		list.Add(text2);
		string text3 = $"- THÉP ĐAI: ĐAI KÍN Ø{section2DRebarSpec.BeamStirrupDia}{((pLJD12RLmV9yWPW4fYs0)(object)string_0).StirrupText}";
		int num = 0;
		int num2 = 0;
		if (list_0 != null)
		{
			foreach (Section2DStirrupShape item in list_0)
			{
				if (item != null)
				{
					if (!(item.Kind == "BOX"))
					{
						num2++;
					}
					else
					{
						num++;
					}
				}
			}
		}
		if (num > 0)
		{
			text3 += $", {num} ĐAI KÍN TRONG Ø{section2DRebarSpec.BeamStirrupDia}{((pLJD12RLmV9yWPW4fYs0)(object)string_0).StirrupText}";
		}
		if (num2 > 0)
		{
			text3 += $", {num2} ĐAI C Ø{section2DRebarSpec.BeamStirrupDia}{((pLJD12RLmV9yWPW4fYs0)(object)string_0).StirrupText}";
		}
		list.Add(text3);
		if (section2DRebarSpec.BeamSideBarPairs > 0)
		{
			list.Add($"- THÉP CẠNH: {section2DRebarSpec.BeamSideBarPairs * 2}Ø{section2DRebarSpec.BeamSideBarDia}");
		}
		if (((pLJD12RLmV9yWPW4fYs0)(object)string_0).Key == "GOI" && section2DRebarSpec.BeamTopAddLeftCount != section2DRebarSpec.BeamTopAddRightCount)
		{
			list.Add($"  (GC gối trái {section2DRebarSpec.BeamTopAddLeftCount}Ø{section2DRebarSpec.BeamTopAddDia} / gối phải {section2DRebarSpec.BeamTopAddRightCount}Ø{section2DRebarSpec.BeamTopAddDia})");
		}
		return list;
	}

	private static void eAlCJpLG82k(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		section2DScene_0.Lines.Add(new Section2DLineSegment
		{
			A = new Point(double_2, double_3),
			B = new Point(double_4, double_3),
			Layer = string_0,
			Dashed = true,
			IsSymbol = true
		});
		section2DScene_0.Lines.Add(new Section2DLineSegment
		{
			A = new Point(double_4, double_3),
			B = new Point(double_4, double_5),
			Layer = string_0,
			Dashed = true,
			IsSymbol = true
		});
		section2DScene_0.Lines.Add(new Section2DLineSegment
		{
			A = new Point(double_4, double_5),
			B = new Point(double_2, double_5),
			Layer = string_0,
			Dashed = true,
			IsSymbol = true
		});
		section2DScene_0.Lines.Add(new Section2DLineSegment
		{
			A = new Point(double_2, double_5),
			B = new Point(double_2, double_3),
			Layer = string_0,
			Dashed = true,
			IsSymbol = true
		});
	}

	private static Section2DScene Gh9CJtGZFyT(Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, out Rect rect_0, bool bool_0 = true)
	{
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		Section2DScene aEXX97CBJkqOyUKQTaV10 = new Section2DScene();
		double num = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale);
		bool flag = section2DPresentationSpec_0.BeamNoteStyle == Section2DBeamNoteStyle.List;
		List<pLJD12RLmV9yWPW4fYs0> list = wtsCJFWi3KT(section2DElementItem_0, section2DPresentationSpec_0);
		string text = kjyCJYPAxTa(section2DElementItem_0);
		double num2 = num * 3.0;
		double num3 = num * 1.6;
		List<Tuple<Section2DScene, Rect, pLJD12RLmV9yWPW4fYs0, List<string>, double, string>> list2 = new List<Tuple<Section2DScene, Rect, pLJD12RLmV9yWPW4fYs0, List<string>, double, string>>();
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		foreach (pLJD12RLmV9yWPW4fYs0 item4 in list)
		{
			Section2DScene aEXX97CBJkqOyUKQTaV11 = new Section2DScene();
			rJvCJAqgWKJ(aEXX97CBJkqOyUKQTaV11, section2DElementItem_0, section2DPresentationSpec_0, item4.TopAdd, item4.guXRLj2tEDh, item4.StirrupSpacing, flag);
			if (!aEXX97CBJkqOyUKQTaV11.MjACBvYn88h(out var rect_1))
			{
				continue;
			}
			List<string> list3 = (flag ? LErCJd7ZSlR(section2DElementItem_0, (string)(object)item4, aEXX97CBJkqOyUKQTaV11.TieRecords) : new List<string>());
			string text2 = "DẦM " + text + ", " + item4.Label;
			double val = 0.0;
			foreach (string item5 in list3)
			{
				val = Math.Max(val, (double)item5.Length * num * 0.62);
			}
			double val2 = (double)text2.Length * num * 0.62;
			double item = Math.Max(rect_1.Width, Math.Max(val, val2)) + num2;
			list2.Add(Tuple.Create<Section2DScene, Rect, pLJD12RLmV9yWPW4fYs0, List<string>, double, string>(aEXX97CBJkqOyUKQTaV11, rect_1, item4, list3, item, text2));
			num4 = Math.Max(num4, rect_1.Bottom);
			num5 = Math.Min(num5, rect_1.Top);
		}
		if (list2.Count != 0)
		{
			double num6 = num4 + num * 1.5;
			double num7 = num5;
			double num8 = 0.0;
			foreach (Tuple<Section2DScene, Rect, pLJD12RLmV9yWPW4fYs0, List<string>, double, string> item6 in list2)
			{
				Rect item2 = item6.Item2;
				double item3 = item6.Item5;
				double num9 = num8 + item3 * 0.5;
				double double_ = num9 - (item2.Left + item2.Width * 0.5);
				aEXX97CBJkqOyUKQTaV10.XBjCBbPVWve(item6.Item1, double_, 0.0);
				foreach (Section2DStirrupShape tieRecord in item6.Item1.TieRecords)
				{
					aEXX97CBJkqOyUKQTaV10.TieRecords.Add(tieRecord);
				}
				AddText(aEXX97CBJkqOyUKQTaV10, num9, num6, item6.Item6, num, "THEP_GHI_CHU", TextAlign.Center);
				if (item6.Item4.Count > 0)
				{
					double num10 = 0.0;
					foreach (string item7 in item6.Item4)
					{
						num10 = Math.Max(num10, (double)item7.Length * num * 0.62);
					}
					double x = num9 - num10 * 0.5;
					double num11 = num5 - num * 1.4;
					foreach (string item8 in item6.Item4)
					{
						AddText(aEXX97CBJkqOyUKQTaV10, x, num11, item8, num, "THEP_GHI_CHU");
						num7 = Math.Min(num7, num11 - num * 0.6);
						num11 -= num3;
					}
				}
				num8 += item3;
			}
			double num12 = num * 0.8;
			rect_0 = new Rect(0.0 - num12, num7 - num12, num8 + 2.0 * num12, num6 + num * 1.2 + num12 - (num7 - num12));
			if (bool_0)
			{
				eAlCJpLG82k(aEXX97CBJkqOyUKQTaV10, rect_0.Left, rect_0.Top, rect_0.Right, rect_0.Bottom, "THEP_MANH");
			}
			return aEXX97CBJkqOyUKQTaV10;
		}
		rect_0 = new Rect(0.0, 0.0, 1.0, 1.0);
		return aEXX97CBJkqOyUKQTaV10;
	}

	private static void zs8CJzyeAIV(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		Section2DScene aEXX97CBJkqOyUKQTaV10 = Gh9CJtGZFyT(section2DElementItem_0, section2DPresentationSpec_0, out var rect_, bool_0: false);
		section2DScene_0.XBjCBbPVWve(aEXX97CBJkqOyUKQTaV10, 0.0, 0.0);
		foreach (Section2DStirrupShape tieRecord in aEXX97CBJkqOyUKQTaV10.TieRecords)
		{
			section2DScene_0.TieRecords.Add(tieRecord);
		}
		double num = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		double double_ = rect_.Left + rect_.Width * 0.5;
		double double_2 = rect_.Top - num * 1.8;
		H63CDuDLitv(section2DScene_0, double_, double_2, "CHI TIẾT DẦM " + kjyCJYPAxTa(section2DElementItem_0), section2DPresentationSpec_0.ViewScale, num, $"L = {section2DElementItem_0.LengthMm:F0}   ·   SCK: {section2DElementItem_0.Count}   ·   TL 1 : {section2DPresentationSpec_0.ViewScale}");
		if (section2DScene_0.MjACBvYn88h(out var rect_2))
		{
			double num2 = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale) * 0.8;
			eAlCJpLG82k(section2DScene_0, rect_2.Left - num2, rect_2.Top - num2, rect_2.Right + num2, rect_2.Bottom + num2, "THEP_MANH");
		}
	}

	public static Section2DScene x80CDVSgrp5(IList<Section2DElementItem> ilist_0, Section2DPresentationSpec section2DPresentationSpec_0, string string_0)
	{
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		Section2DScene aEXX97CBJkqOyUKQTaV10 = nexCDnQI5yB(section2DPresentationSpec_0);
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return aEXX97CBJkqOyUKQTaV10;
		}
		double num = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale);
		double num2 = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		double num3 = 720.0 * (double)Math.Max(10, section2DPresentationSpec_0.ViewScale);
		double num4 = num * 1.5;
		double num5 = num * 1.5;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double val = 0.0;
		foreach (Section2DElementItem item in ilist_0)
		{
			if (item != null && item.Category == Section2DCategory.Beam)
			{
				Section2DScene aEXX97CBJkqOyUKQTaV9_ = Gh9CJtGZFyT(item, section2DPresentationSpec_0, out var rect_);
				if (!(num6 <= 0.0) && num6 + rect_.Width > num3)
				{
					num6 = 0.0;
					num7 -= num8 + num5;
					num8 = 0.0;
				}
				aEXX97CBJkqOyUKQTaV10.XBjCBbPVWve(aEXX97CBJkqOyUKQTaV9_, num6 - rect_.Left, num7 - rect_.Bottom);
				num6 += rect_.Width + num4;
				num8 = Math.Max(num8, rect_.Height);
				val = Math.Max(val, num6);
			}
		}
		double num9 = num7 - num8 - num2 * 2.0;
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? ("MẶT CẮT DẦM ĐIỂN HÌNH - " + string_0.ToUpperInvariant()) : "MẶT CẮT DẦM ĐIỂN HÌNH");
		AddText(aEXX97CBJkqOyUKQTaV10, 0.0, num9, text, num2, "THEP_NAME", TextAlign.Left, bold: true);
		AddLine(aEXX97CBJkqOyUKQTaV10, 0.0, num9 - num2 * 0.62, (double)text.Length * num2 * 0.62, num9 - num2 * 0.62, "THEP_NAME");
		AddText(aEXX97CBJkqOyUKQTaV10, 0.0, num9 - num2 * 0.62 - num * 0.9, $"TL 1 : {section2DPresentationSpec_0.ViewScale}", num, "THEP_GHI_CHU");
		aEXX97CBJkqOyUKQTaV10.BarNodes.Clear();
		return aEXX97CBJkqOyUKQTaV10;
	}

	private static Section2DScene nexCDnQI5yB(Section2DPresentationSpec section2DPresentationSpec_0)
	{
		Section2DScene aEXX97CBJkqOyUKQTaV10 = new Section2DScene();
		nHNCDK3a2KR = ((section2DPresentationSpec_0.TextHeightPaperMm <= 0.5) ? 2.0 : section2DPresentationSpec_0.TextHeightPaperMm);
		MLyCDE12njA = ((section2DPresentationSpec_0.TitleHeightPaperMm <= 0.5) ? 2.5 : section2DPresentationSpec_0.TitleHeightPaperMm);
		aEXX97CBJkqOyUKQTaV10.FontFamilyName = (string.IsNullOrWhiteSpace(section2DPresentationSpec_0.FontFamilyName) ? "Arial" : section2DPresentationSpec_0.FontFamilyName);
		aEXX97CBJkqOyUKQTaV10.TextHeightModelMm = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale);
		aEXX97CBJkqOyUKQTaV10.TitleHeightModelMm = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		return aEXX97CBJkqOyUKQTaV10;
	}

	private static void S3pCDsq6uAJ(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		double num = Math.Max(150.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(150.0, section2DElementItem_0.HeightMm);
		double num3 = num * 0.5;
		double num4 = num2 * 0.5;
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num5 = Math.Max(22.0, Math.Min(Math.Min(num, num2) * 0.18, section2DRebarSpec.CoverMm));
		double num6 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		p2WCD3HJTuw(section2DScene_0, 0.0 - num3, 0.0 - num4, num3, num4, "THEP_BE_TONG");
		double num7 = Math.Max(3.0, (double)section2DRebarSpec.ColTieDia * 0.5);
		double num8 = Math.Max(7.5, (double)section2DRebarSpec.ColCornerDia * 0.52);
		double num9 = Math.Max(7.0, (double)section2DRebarSpec.ColSideDia * 0.5);
		double num10 = 0.0 - num3 + num5;
		double num11 = num3 - num5;
		double num12 = 0.0 - num4 + num5;
		double num13 = num4 - num5;
		double double_2 = Math.Max(50.0, num11 - num10);
		double double_3 = Math.Max(50.0, num13 - num12);
		double num14 = num7 + num8;
		snRCDPgQMnr(section2DScene_0, num10, num12, num11, num13, num14, section2DRebarSpec.ColTieDia, bool_0: true, bool_1: false);
		int int_ = Math.Max(2, section2DRebarSpec.ColBarsX);
		int int_2 = Math.Max(2, section2DRebarSpec.ColBarsY);
		List<double> list = H6RCDcAfPXr(num10 + num14, num11 - num14, int_);
		List<double> list2 = H6RCDcAfPXr(num12 + num14, num13 - num14, int_2);
		int num15 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				if (i == 0 || i == list.Count - 1 || j == 0 || j == list2.Count - 1)
				{
					bool flag = (i == 0 || i == list.Count - 1) && (j == 0 || j == list2.Count - 1);
					VcDCDr8xm56(section2DScene_0, list[i], list2[j], flag ? num8 : num9);
					num15++;
				}
			}
		}
		dKhCDQhDWFd(section2DScene_0, section2DRebarSpec, num10, num12, num11, num13, list, list2, num9, num7, section2DRebarSpec.ColTieDia);
		int value = Math.Max(0, num15 - 4);
		bool flag2 = aakCDBRMkS5(section2DRebarSpec);
		string text = $"Ø{section2DRebarSpec.ColTieDia}a{section2DRebarSpec.ColTieSpacing}";
		string text2 = (flag2 ? $"4Ø{section2DRebarSpec.ColCornerDia}" : $"{num15}Ø{section2DRebarSpec.ColCornerDia}");
		string text3 = (flag2 ? $"{value}Ø{section2DRebarSpec.ColSideDia}" : "");
		int num16 = 1;
		num16 = 2;
		int num17 = 1;
		string string_ = num17.ToString(CultureInfo.InvariantCulture);
		string string_2 = (flag2 ? num16++.ToString(CultureInfo.InvariantCulture) : "");
		string mark = num16++.ToString(CultureInfo.InvariantCulture);
		List<RCpcnwRLN60wJIscwAOx> list3 = new List<RCpcnwRLN60wJIscwAOx>
		{
			new RCpcnwRLN60wJIscwAOx
			{
				Kind = 5,
				U3ZRLckoS4n = 0.0,
				lUYRLTXJN3i = 0.0,
				Label = text,
				Mark = mark,
				p3sRLZVVrRi = new List<double> { num11 }
			}
		};
		List<List<Section2DStirrupShape>> list4 = new List<List<Section2DStirrupShape>>();
		List<string> list5 = new List<string>();
		foreach (Section2DStirrupShape item2 in section2DScene_0.TieRecords.OrderBy((Section2DStirrupShape r) => (!(r.Kind == "BOX")) ? 1 : 0))
		{
			string item = $"{item2.Kind}|{Math.Round(item2.A / 5.0) * 5.0:F0}|{Math.Round(item2.B / 5.0) * 5.0:F0}";
			int num18 = list5.IndexOf(item);
			if (num18 < 0)
			{
				list5.Add(item);
				list4.Add(new List<Section2DStirrupShape>());
				num18 = list5.Count - 1;
			}
			list4[num18].Add(item2);
		}
		foreach (List<Section2DStirrupShape> item3 in list4)
		{
			Section2DStirrupShape wMLA5VCvfCZH1gHYTXr1 = item3[0];
			bool flag3 = string.Equals(wMLA5VCvfCZH1gHYTXr1.Kind, "CTIE_H", StringComparison.OrdinalIgnoreCase);
			string label = ((item3.Count <= 1) ? $"Ø{section2DRebarSpec.ColTieDia}a{section2DRebarSpec.ColTieSpacing}" : $"{item3.Count}xØ{section2DRebarSpec.ColTieDia}a{section2DRebarSpec.ColTieSpacing}");
			list3.Add(new RCpcnwRLN60wJIscwAOx
			{
				Kind = ((!flag3) ? 5 : 7),
				U3ZRLckoS4n = ((!flag3) ? wMLA5VCvfCZH1gHYTXr1.Py : (wMLA5VCvfCZH1gHYTXr1.Py - 30.0)),
				lUYRLTXJN3i = wMLA5VCvfCZH1gHYTXr1.Py,
				Label = label,
				Mark = num16++.ToString(CultureInfo.InvariantCulture),
				p3sRLZVVrRi = new List<double> { wMLA5VCvfCZH1gHYTXr1.Px }
			});
		}
		int num19 = Math.Max(text2.Length, text3.Length);
		foreach (RCpcnwRLN60wJIscwAOx item4 in list3)
		{
			if (!string.IsNullOrEmpty(item4.Label) && item4.Label.Length > num19)
			{
				num19 = item4.Label.Length;
			}
		}
		double num20 = Math.Max(num6 * 2.4, (double)num19 * num6 * 0.48 + num6 * 0.52);
		double num21 = Math.Max(34.0, num6 * 0.9);
		double num22 = num3 + num21 + num20;
		double num23 = num4 + 46.0;
		double num24 = Math.Max(56.0, num6 * 2.15);
		List<double> list_ = new List<double>
		{
			list[0],
			list[list.Count - 1]
		};
		List<double> list6 = new List<double>();
		for (int num25 = 1; num25 < list.Count - 1; num25++)
		{
			list6.Add(list[num25]);
		}
		if (flag2)
		{
			LWLCDfwYtdW(section2DScene_0, list_, list2[list2.Count - 1], num23, num22, num20, text2, string_, num6);
			if (list6.Count > 0)
			{
				LWLCDfwYtdW(section2DScene_0, list6, list2[list2.Count - 1], num23 + num24, num22, num20, text3, string_2, num6);
			}
		}
		else
		{
			LWLCDfwYtdW(section2DScene_0, list, list2[list2.Count - 1], num23, num22, num20, text2, string_, num6);
		}
		double double_4 = num20;
		double num26 = num22;
		QwTCDIOdi4a(list3, num4 - num6, 0.0 - num4 + num6, Math.Max(66.0, num6 * 1.65));
		foreach (RCpcnwRLN60wJIscwAOx item5 in list3)
		{
			if (item5.Kind != 7)
			{
				Rf7CDW5A3Dd(section2DScene_0, item5.p3sRLZVVrRi[0], item5.lUYRLTXJN3i, num26, double_4, item5.SXRRL3mjROH, item5.Label, item5.Mark, num6);
			}
			else
			{
				srXCDS5RXSw(section2DScene_0, item5.p3sRLZVVrRi[0], item5.lUYRLTXJN3i, num26, double_4, item5.SXRRL3mjROH, item5.Label, item5.Mark, num6);
			}
		}
		if (section2DPresentationSpec_0.TagStyle == Section2DTagStyle.SideWithStirrupDetail || section2DPresentationSpec_0.ShowStirrupCallout)
		{
			double double_5 = Math.Max(num22, num26) + num6 * 1.8 + 80.0;
			ud9CD8KK4Ho(section2DScene_0, double_5, num12, double_2, double_3, num8 + num7, section2DRebarSpec.ColTieDia, 2, "Đai " + text, num6, section2DElementItem_0);
		}
		double num27 = Math.Max(68.0, section2DPresentationSpec_0.DimOffsetMm * 0.5);
		double num28 = Math.Max(75.0, num6 * 3.0);
		double num29 = 0.0 - num4 - num27;
		double num30 = 0.0 - num3 - num27;
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			U15CDXRt07L(section2DScene_0, 0.0 - num3, 0.0 - num4, 0.0, 0.0 - num4, num29, $"{num3:F0}");
			U15CDXRt07L(section2DScene_0, 0.0, 0.0 - num4, num3, 0.0 - num4, num29, $"{num3:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num3, 0.0 - num4, 0.0 - num3, 0.0, num30, $"{num4:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num3, 0.0, 0.0 - num3, num4, num30, $"{num4:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double num31 = (section2DPresentationSpec_0.ShowDetailDims ? (num29 - num28) : num29);
			double double_6 = (section2DPresentationSpec_0.ShowDetailDims ? (num30 - num28) : num30);
			double num32 = (section2DPresentationSpec_0.ShowDetailDims ? num29 : (0.0 - num4));
			double num33 = ((!section2DPresentationSpec_0.ShowDetailDims) ? (0.0 - num3) : num30);
			U15CDXRt07L(section2DScene_0, 0.0 - num3, num32, num3, num32, num31, $"{num:F0}");
			LLTCD03wNj9(section2DScene_0, num33, 0.0 - num4, num33, num4, double_6, $"{num2:F0}");
			num29 = num31;
		}
		if (section2DPresentationSpec_0.ShowGridLine)
		{
			double num34 = num23 + ((!flag2) ? 0.0 : num24) + 72.0;
			AddLine(section2DScene_0, 0.0, num29 - 18.0, 0.0, num34, "THEP_TRUC", dashed: true);
			AddLine(section2DScene_0, 0.0 - num3 - 40.0, 0.0, num3 + 40.0, 0.0, "THEP_TRUC", dashed: true);
			yM8CD1ILhBH(section2DScene_0, 0.0, num34 + 36.0, 34.0, section2DElementItem_0.GridAxisName, num6);
		}
		double double_7 = num29 - 75.0;
		H63CDuDLitv(section2DScene_0, 0.0, double_7, $"MẶT CẮT CỘT {section2DElementItem_0.Mark} ({num:F0}x{num2:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void ChjCDH3pgu6(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(150.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(800.0, section2DElementItem_0.LengthMm);
		double num3 = num2 * 0.5;
		double num4 = num * 0.5;
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num5 = Math.Max(20.0, Math.Min(num * 0.16, section2DRebarSpec.CoverMm));
		double num6 = Math.Max(220.0, Math.Min(num2 * 0.3, section2DRebarSpec.WallBoundaryLengthMm));
		double num7 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		p2WCD3HJTuw(section2DScene_0, 0.0 - num3, 0.0 - num4, num3, num4, "THEP_BE_TONG");
		AddLine(section2DScene_0, 0.0 - num3 + num6, 0.0 - num4, 0.0 - num3 + num6, num4, "THEP_MANH", dashed: true);
		AddLine(section2DScene_0, num3 - num6, 0.0 - num4, num3 - num6, num4, "THEP_MANH", dashed: true);
		double num8 = Math.Max(3.0, (double)section2DRebarSpec.WallBoundaryTieDia * 0.5);
		double num9 = Math.Max(3.5, (double)section2DRebarSpec.WallWebHorizDia * 0.5);
		double num10 = Math.Max(7.0, (double)section2DRebarSpec.WallBoundaryDia * 0.52);
		double num11 = Math.Max(6.0, (double)section2DRebarSpec.WallWebVertDia * 0.5);
		double num12 = 0.0 - num4 + num5;
		double num13 = num4 - num5;
		double num14 = 0.0 - num3 + num5;
		double num15 = 0.0 - num3 + num6 - 12.0;
		double num16 = num3 - num6 + 12.0;
		double num17 = num3 - num5;
		double num18 = num8 + num10;
		snRCDPgQMnr(section2DScene_0, num14, num12, num15, num13, num18, section2DRebarSpec.WallBoundaryTieDia, bool_0: true, bool_1: false);
		snRCDPgQMnr(section2DScene_0, num16, num12, num17, num13, num18, section2DRebarSpec.WallBoundaryTieDia, bool_0: false, bool_1: true);
		double num19 = num13 - num8;
		double num20 = num12 + num8;
		double num21 = Math.Min(45.0, (num19 - num20) * 0.35);
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num14 + num8, num19 - num21),
				new Point(num14 + num8, num19),
				new Point(num17 - num8, num19),
				new Point(num17 - num8, num19 - num21)
			},
			Layer = "THEP_THEP_DAI"
		});
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num14 + num8, num20 + num21),
				new Point(num14 + num8, num20),
				new Point(num17 - num8, num20),
				new Point(num17 - num8, num20 + num21)
			},
			Layer = "THEP_THEP_DAI"
		});
		int num22 = Math.Max(2, section2DRebarSpec.WallBoundaryPairs);
		double num23 = num19 - num9 - num10;
		double double_2 = num20 + num9 + num10;
		List<double> list = H6RCDcAfPXr(num14 + num18, num15 - num18, num22);
		for (int i = 0; i < list.Count; i++)
		{
			double double_3 = list[i];
			VcDCDr8xm56(section2DScene_0, double_3, num23, num10);
			VcDCDr8xm56(section2DScene_0, double_3, double_2, num10);
			if (i > 0 && i < list.Count - 1)
			{
				gkJCDJB7csT(section2DScene_0, double_3, double_2, num23, num10, num8, section2DRebarSpec.WallBoundaryTieDia);
			}
		}
		List<double> list2 = H6RCDcAfPXr(num16 + num18, num17 - num18, num22);
		for (int j = 0; j < list2.Count; j++)
		{
			double double_4 = list2[j];
			VcDCDr8xm56(section2DScene_0, double_4, num23, num10);
			VcDCDr8xm56(section2DScene_0, double_4, double_2, num10);
			if (j > 0 && j < list2.Count - 1)
			{
				gkJCDJB7csT(section2DScene_0, double_4, double_2, num23, num10, num8, section2DRebarSpec.WallBoundaryTieDia);
			}
		}
		double num24 = num19 - num9 - num11;
		double double_5 = num20 + num9 + num11;
		double num25 = Math.Max(120.0, num16 - num15 - 80.0);
		int int_ = Math.Max(2, (int)Math.Round(num25 / Math.Max(100.0, section2DRebarSpec.WallWebVertSpacing)));
		List<double> list3 = H6RCDcAfPXr(num15 + 45.0, num16 - 45.0, int_);
		for (int k = 0; k < list3.Count; k++)
		{
			double double_6 = list3[k];
			VcDCDr8xm56(section2DScene_0, double_6, num24, num11);
			VcDCDr8xm56(section2DScene_0, double_6, double_5, num11);
			if (k % 2 == 0)
			{
				gkJCDJB7csT(section2DScene_0, double_6, double_5, num24, num11, num8, section2DRebarSpec.WallCTieDia);
			}
		}
		int value = num22 * 2;
		string text = $"{value}Ø{section2DRebarSpec.WallBoundaryDia} + Đai Ø{section2DRebarSpec.WallBoundaryTieDia}a{section2DRebarSpec.WallBoundaryTieSpacing}";
		string text2 = $"2 lớp Ø{section2DRebarSpec.WallWebVertDia}a{section2DRebarSpec.WallWebVertSpacing}";
		string text3 = $"2 lớp Ø{section2DRebarSpec.WallWebHorizDia}a{section2DRebarSpec.WallWebHorizSpacing}";
		string text4 = $"Đai C Ø{section2DRebarSpec.WallCTieDia}a{section2DRebarSpec.WallCTieSpacing}";
		double num26 = Math.Max(num7 * 2.8, (double)text.Length * num7 * 0.48 + num7 * 0.55);
		double num27 = num4 + num7 * 1.55;
		LWLCDfwYtdW(section2DScene_0, list, num23, num27, num15 + 25.0 + num26, num26, text, "1", num7);
		double num28 = Math.Max(num7 * 2.6, (double)text2.Length * num7 * 0.48 + num7 * 0.55);
		List<double> list4 = ((list3.Count < 2) ? list3 : new List<double>
		{
			list3[list3.Count - 2],
			list3[list3.Count - 1]
		});
		double num29 = list4[list4.Count - 1] + 35.0;
		double double_7 = ((list4[0] >= num15 + num26 + num7 * 2.5) ? num27 : (num27 + num7 * 2.3));
		LWLCDfwYtdW(section2DScene_0, list4, num24, double_7, num29 + num28, num28, text2, "2", num7);
		double num30 = Math.Max(num7 * 2.6, (double)Math.Max(text3.Length, text4.Length) * num7 * 0.48 + num7 * 0.55);
		double double_8 = num3 + num7 * 1.0 + num30;
		double double_9 = Math.Max(num4 * 0.55, num7 * 1.25);
		double double_10 = 0.0 - Math.Max(num4 * 0.55, num7 * 1.25);
		Rf7CDW5A3Dd(section2DScene_0, num17 - 25.0, num19, double_8, num30, double_9, text3, "3", num7);
		Rf7CDW5A3Dd(section2DScene_0, list3[list3.Count - 1] - num11, 0.0, double_8, num30, double_10, text4, "4", num7);
		double num31 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num7 * 1.65));
		double num32 = Math.Max(85.0, num7 * 2.25);
		double num33 = 0.0 - num4 - num31;
		double num34 = ((!section2DPresentationSpec_0.ShowDetailDims) ? num33 : (num33 - num32));
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			U15CDXRt07L(section2DScene_0, 0.0 - num3, 0.0 - num4, 0.0 - num3 + num6, 0.0 - num4, num33, $"{num6:F0}");
			U15CDXRt07L(section2DScene_0, 0.0 - num3 + num6, 0.0 - num4, num3 - num6, 0.0 - num4, num33, $"{num2 - 2.0 * num6:F0}");
			U15CDXRt07L(section2DScene_0, num3 - num6, 0.0 - num4, num3, 0.0 - num4, num33, $"{num6:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double num35 = ((!section2DPresentationSpec_0.ShowDetailDims) ? (0.0 - num4) : num33);
			U15CDXRt07L(section2DScene_0, 0.0 - num3, num35, num3, num35, num34, $"{num2:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num3, 0.0 - num4, 0.0 - num3, num4, 0.0 - num3 - num31, $"{num:F0}");
		}
		double double_11 = (section2DPresentationSpec_0.ShowOuterDims ? num34 : num33) - num7 * 1.85;
		H63CDuDLitv(section2DScene_0, 0.0, double_11, $"MẶT CẮT VÁCH {section2DElementItem_0.Mark} ({num:F0}x{num2:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void KIpCDUhGNYb(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, bool bool_0)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		double num = (bool_0 ? Math.Max(600.0, section2DElementItem_0.LengthMm) : Math.Max(600.0, section2DElementItem_0.WidthMm));
		double num2 = Math.Max(250.0, section2DElementItem_0.HeightMm);
		double num3 = Math.Max(150.0, Math.Min(num2, section2DElementItem_0.BaseHeightH1Mm));
		double num4 = Math.Max(0.0, num2 - num3);
		double num5 = ((!bool_0) ? Math.Max(150.0, section2DElementItem_0.ColWidthMm) : Math.Max(150.0, section2DElementItem_0.ColDepthMm));
		double num6 = 50.0;
		double num7 = 400.0;
		double num8 = num * 0.5;
		double num9 = num5 * 0.5;
		double num10 = Math.Min(num8, num9 + num6);
		double num11 = 0.0;
		double num12 = num3;
		double num13 = num2;
		double num14 = num2 + num7;
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num15 = Math.Max(35.0, Math.Min(75.0, section2DRebarSpec.CoverMm));
		double num16 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2 + num7));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		double foundLeanConcreteThickMm = section2DRebarSpec.FoundLeanConcreteThickMm;
		double num17 = ((foundLeanConcreteThickMm <= 10.0) ? 0.0 : 100.0);
		if (!(foundLeanConcreteThickMm <= 10.0))
		{
			p2WCD3HJTuw(section2DScene_0, 0.0 - num8 - num17, 0.0 - foundLeanConcreteThickMm, num8 + num17, 0.0, "THEP_BE_TONG_PHU");
		}
		List<Point> points = new List<Point>
		{
			new Point(0.0 - num8, num11),
			new Point(num8, num11),
			new Point(num8, num12),
			new Point(num10, num13),
			new Point(num9, num13),
			new Point(num9, num14),
			new Point(0.0 - num9, num14),
			new Point(0.0 - num9, num13),
			new Point(0.0 - num10, num13),
			new Point(0.0 - num8, num12),
			new Point(0.0 - num8, num11)
		};
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = points,
			Layer = "THEP_BE_TONG"
		});
		AddLine(section2DScene_0, 0.0 - num9, num13, num9, num13, "THEP_BE_TONG_PHU", dashed: true);
		Rb4CDORMKT3(section2DScene_0, 0.0 - num9 - 28.0, num9 + 28.0, num14, "THEP_BE_TONG_PHU");
		double num18 = 0.0 - num8 + num15;
		double num19 = num8 - num15;
		double num20 = Math.Max(6.5, (double)section2DRebarSpec.FoundBotXDia * 0.52);
		double num21 = Math.Max(6.5, (double)section2DRebarSpec.FoundBotYDia * 0.52);
		double num22 = Math.Min(num3 - num15 * 1.15, Math.Max(80.0, section2DRebarSpec.FoundHookHeightMm));
		double num23;
		double num24;
		int num25;
		double num26;
		double num27;
		if (!bool_0)
		{
			num23 = num11 + num15;
			num24 = num21;
			num25 = section2DRebarSpec.FoundBotYSpacing;
			num26 = num23 + num20 * 0.35 + num24;
			num27 = num26 + num24;
		}
		else
		{
			num24 = num20;
			num25 = section2DRebarSpec.FoundBotXSpacing;
			num26 = num11 + num15 + num24;
			num23 = num26 + num24 + num21 * 0.35;
			num27 = num23 + num21 * 0.5;
		}
		List<Point> list = new List<Point>();
		if (!(num22 <= 15.0))
		{
			list.Add(new Point(num18, num23 + num22));
		}
		list.Add(new Point(num18, num23));
		list.Add(new Point(num19, num23));
		if (!(num22 <= 15.0))
		{
			list.Add(new Point(num19, num23 + num22));
		}
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = list,
			Layer = "THEP_THEP_CHINH"
		});
		int int_ = Math.Max(5, (int)Math.Round((num19 - num18) / Math.Max(80.0, num25)) + 1);
		List<double> list2 = H6RCDcAfPXr(num18 + num24 + 14.0, num19 - num24 - 14.0, int_);
		foreach (double item in list2)
		{
			VcDCDr8xm56(section2DScene_0, item, num26, num24);
		}
		if (section2DRebarSpec.FoundHasTopMesh)
		{
			double num28 = Math.Max(6.0, (double)section2DRebarSpec.FoundTopXDia * 0.5);
			double num29 = ((num4 >= 25.0) ? num12 : num13) - num15 * 0.75;
			double num30 = Math.Min(90.0, (num29 - num27) * 0.45);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num18 + 10.0, num29 - num30),
					new Point(num18 + 10.0, num29),
					new Point(num19 - 10.0, num29),
					new Point(num19 - 10.0, num29 - num30)
				},
				Layer = "THEP_THEP_CHINH"
			});
			int int_2 = Math.Max(4, (int)Math.Round((num19 - num18) / Math.Max(100.0, section2DRebarSpec.FoundTopXSpacing)));
			foreach (double item2 in H6RCDcAfPXr(num18 + 35.0, num19 - 35.0, int_2))
			{
				VcDCDr8xm56(section2DScene_0, item2, num29 - num28 - 2.0, num28);
			}
		}
		double num31 = 35.0;
		double num32 = 0.0 - num9 + num31;
		double num33 = num9 - num31;
		double num34 = Math.Min(210.0, Math.Max(110.0, (num8 - num9) * 0.42));
		double num35 = num27 + 3.0;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num32 - num34, num35),
				new Point(num32, num35),
				new Point(num32, num14 - 18.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num33 + num34, num35),
				new Point(num33, num35),
				new Point(num33, num14 - 18.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		if (section2DRebarSpec.FoundColStarterCount >= 6)
		{
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(75.0, num35),
					new Point(0.0, num35),
					new Point(0.0, num14 - 18.0)
				},
				Layer = "THEP_THEP_CHINH"
			});
		}
		double num36 = num35 + 65.0;
		double num37 = 0.5 * (num35 + num13);
		if (!(num36 >= num13 - 30.0))
		{
			AddLine(section2DScene_0, num32 - 4.0, num36, num33 + 4.0, num36, "THEP_THEP_DAI", dashed: true);
		}
		if (!(num37 <= num36 + 40.0) && num37 < num13 - 20.0)
		{
			AddLine(section2DScene_0, num32 - 4.0, num37, num33 + 4.0, num37, "THEP_THEP_DAI", dashed: true);
		}
		for (double num38 = num13 + 50.0; num38 <= num14 - 50.0; num38 += Math.Max(80.0, section2DRebarSpec.FoundColTieSpacing))
		{
			AddLine(section2DScene_0, num32 - 4.0, num38, num33 + 4.0, num38, "THEP_THEP_DAI");
		}
		string text = $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}";
		string text2 = $"Ø{section2DRebarSpec.FoundBotYDia}a{section2DRebarSpec.FoundBotYSpacing}";
		string text3 = $"{section2DRebarSpec.FoundColStarterCount}Ø{section2DRebarSpec.FoundColStarterDia}";
		string text4 = $"Đai Ø{section2DRebarSpec.FoundColTieDia}a{section2DRebarSpec.FoundColTieSpacing}";
		int num39 = Math.Max(Math.Max(text.Length, text2.Length), Math.Max(text3.Length, text4.Length));
		double num40 = Math.Max(num16 * 2.6, (double)num39 * num16 * 0.48 + num16 * 0.55);
		double double_2 = num8 + num17 + num16 * 1.0 + num40;
		Rf7CDW5A3Dd(section2DScene_0, num33, num13 + num7 * 0.68, double_2, num40, num13 + num7 * 0.68, text3, "3", num16);
		Rf7CDW5A3Dd(section2DScene_0, num33, num13 + num7 * 0.25, double_2, num40, num13 + num7 * 0.25, text4, "4", num16);
		double num41 = 0.0 - foundLeanConcreteThickMm - Math.Max(55.0, num16 * 1.35);
		List<double> list_ = ((list2.Count >= 3) ? new List<double>
		{
			list2[list2.Count - 3],
			list2[list2.Count - 2],
			list2[list2.Count - 1]
		} : list2);
		if (!bool_0)
		{
			Rf7CDW5A3Dd(section2DScene_0, num19 - 25.0, num23 + num22 * 0.45, double_2, num40, num12 * 0.65, text, "1", num16);
			LWLCDfwYtdW(section2DScene_0, list_, num26, num41, double_2, num40, text2, "2", num16);
		}
		else
		{
			Rf7CDW5A3Dd(section2DScene_0, num19 - 25.0, num23 + num22 * 0.45, double_2, num40, num12 * 0.65, text2, "2", num16);
			LWLCDfwYtdW(section2DScene_0, list_, num26, num41, double_2, num40, text, "1", num16);
		}
		double num42 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num16 * 1.65));
		double num43 = Math.Max(85.0, num16 * 2.25);
		double num44 = 0.0 - num8 - num17;
		double num45 = num44 - num42;
		double num46 = num45 - num43;
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			if (!(foundLeanConcreteThickMm <= 10.0))
			{
				LLTCD03wNj9(section2DScene_0, num44, 0.0 - foundLeanConcreteThickMm, 0.0 - num8, 0.0, num45, $"{foundLeanConcreteThickMm:F0}");
			}
			LLTCD03wNj9(section2DScene_0, 0.0 - num8, 0.0, 0.0 - num8, num12, num45, $"{num3:F0}");
			if (num4 > 5.0)
			{
				LLTCD03wNj9(section2DScene_0, 0.0 - num8, num12, 0.0 - num10, num13, num45, $"{num4:F0}");
			}
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double double_3 = ((!section2DPresentationSpec_0.ShowDetailDims) ? num45 : num46);
			double num47 = (section2DPresentationSpec_0.ShowDetailDims ? num45 : (0.0 - num8));
			LLTCD03wNj9(section2DScene_0, num47, 0.0, num47, num13, double_3, $"{num2:F0}");
		}
		double num48 = num41 - Math.Max(72.0, num16 * 1.65);
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			U15CDXRt07L(section2DScene_0, 0.0 - num8, num41 - 8.0, num8, num41 - 8.0, num48, $"{num:F0}");
		}
		if (section2DPresentationSpec_0.ShowGridLine)
		{
			double num49 = num14 + Math.Max(75.0, num16 * 1.6);
			double num50 = Math.Max(34.0, num16 * 0.72);
			AddLine(section2DScene_0, 0.0, num48 - 18.0, 0.0, num49, "THEP_TRUC", dashed: true);
			yM8CD1ILhBH(section2DScene_0, 0.0, num49 + num50, num50, section2DElementItem_0.GridAxisName, num16);
		}
		string value = ((!bool_0) ? "1-1" : "2-2");
		double double_4 = num48 - Math.Max(82.0, num16 * 1.85);
		H63CDuDLitv(section2DScene_0, 0.0, double_4, $"MC: {value} - {section2DElementItem_0.Mark} ({section2DElementItem_0.WidthMm:F0}x{section2DElementItem_0.LengthMm:F0}x{num2:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void ticCDLMcHsG(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(600.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(600.0, section2DElementItem_0.LengthMm);
		double num3 = Math.Max(150.0, section2DElementItem_0.ColWidthMm);
		double num4 = Math.Max(150.0, section2DElementItem_0.ColDepthMm);
		double num5 = num * 0.5;
		double num6 = num2 * 0.5;
		double num7 = num3 * 0.5;
		double num8 = num4 * 0.5;
		double num9 = Math.Min(num5, num7 + 50.0);
		double num10 = Math.Min(num6, num8 + 50.0);
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num11 = ((section2DRebarSpec.FoundLeanConcreteThickMm <= 10.0) ? 0.0 : 100.0);
		double num12 = Math.Max(35.0, section2DRebarSpec.CoverMm);
		double num13 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		if (!(num11 <= 10.0))
		{
			p2WCD3HJTuw(section2DScene_0, 0.0 - num5 - num11, 0.0 - num6 - num11, num5 + num11, num6 + num11, "THEP_BE_TONG_PHU");
		}
		p2WCD3HJTuw(section2DScene_0, 0.0 - num5, 0.0 - num6, num5, num6, "THEP_BE_TONG");
		if (!(section2DElementItem_0.ChamferHeightH2Mm <= 10.0))
		{
			p2WCD3HJTuw(section2DScene_0, 0.0 - num9, 0.0 - num10, num9, num10, "THEP_BE_TONG_PHU");
			AddLine(section2DScene_0, 0.0 - num5, 0.0 - num6, 0.0 - num9, 0.0 - num10, "THEP_BE_TONG_PHU");
			AddLine(section2DScene_0, num5, 0.0 - num6, num9, 0.0 - num10, "THEP_BE_TONG_PHU");
			AddLine(section2DScene_0, num5, num6, num9, num10, "THEP_BE_TONG_PHU");
			AddLine(section2DScene_0, 0.0 - num5, num6, 0.0 - num9, num10, "THEP_BE_TONG_PHU");
		}
		p2WCD3HJTuw(section2DScene_0, 0.0 - num7, 0.0 - num8, num7, num8, "THEP_BE_TONG");
		double num14 = Math.Min(28.0, Math.Min(num3, num4) * 0.16);
		double num15 = Math.Max(6.5, (double)section2DRebarSpec.FoundColStarterDia * 0.52);
		double num16 = Math.Max(3.0, (double)section2DRebarSpec.FoundColTieDia * 0.5);
		double num17 = 0.0 - num7 + num14;
		double num18 = num7 - num14;
		double num19 = 0.0 - num8 + num14;
		double num20 = num8 - num14;
		double num21 = num15 + num16;
		snRCDPgQMnr(section2DScene_0, num17, num19, num18, num20, num21, section2DRebarSpec.FoundColTieDia, bool_0: true, bool_1: false);
		int int_ = ((section2DRebarSpec.FoundColStarterCount < 8) ? 2 : 3);
		int int_2 = ((section2DRebarSpec.FoundColStarterCount < 6) ? 2 : 3);
		List<double> list = H6RCDcAfPXr(num17 + num21, num18 - num21, int_);
		List<double> list2 = H6RCDcAfPXr(num19 + num21, num20 - num21, int_2);
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				if (i == 0 || i == list.Count - 1 || j == 0 || j == list2.Count - 1)
				{
					VcDCDr8xm56(section2DScene_0, list[i], list2[j], num15);
				}
			}
		}
		double num22 = (0.0 - num6) * 0.52;
		double num23 = 0.0 - num5 + num12;
		double num24 = num5 - num12;
		double num25 = 45.0;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num23 + num25, num22 + 20.0),
				new Point(num23, num22 + 20.0),
				new Point(num23, num22),
				new Point(num24, num22),
				new Point(num24, num22 + 20.0),
				new Point(num24 - num25, num22 + 20.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		double num26 = num5 * 0.52;
		double num27 = 0.0 - num6 + num12;
		double num28 = num6 - num12;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num26 - 20.0, num27 + num25),
				new Point(num26 - 20.0, num27),
				new Point(num26, num27),
				new Point(num26, num28),
				new Point(num26 - 20.0, num28),
				new Point(num26 - 20.0, num28 - num25)
			},
			Layer = "THEP_THEP_CHINH"
		});
		double num29 = Math.Max(140.0, num13 * 4.5);
		double double_2 = num5 + num11 + num13 * 1.35 + num29;
		Rf7CDW5A3Dd(section2DScene_0, 0.5 * (num26 + num24), num22, double_2, num29, num22, $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}", "1", num13);
		Rf7CDW5A3Dd(section2DScene_0, num26, num6 * 0.35, double_2, num29, num6 * 0.35, $"Ø{section2DRebarSpec.FoundBotYDia}a{section2DRebarSpec.FoundBotYSpacing}", "2", num13);
		double num30 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num13 * 1.65));
		double num31 = Math.Max(85.0, num13 * 2.25);
		double num32 = 0.0 - num6 - num11 - num30;
		double num33 = 0.0 - num5 - num11 - num30;
		double num34 = (section2DPresentationSpec_0.ShowDetailDims ? (num32 - num31) : num32);
		double double_3 = ((!section2DPresentationSpec_0.ShowDetailDims) ? num33 : (num33 - num31));
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			U15CDXRt07L(section2DScene_0, 0.0 - num5, 0.0 - num6 - num11, 0.0 - num7, 0.0 - num6 - num11, num32, $"{num5 - num7:F0}");
			U15CDXRt07L(section2DScene_0, 0.0 - num7, 0.0 - num6 - num11, num7, 0.0 - num6 - num11, num32, $"{num3:F0}");
			U15CDXRt07L(section2DScene_0, num7, 0.0 - num6 - num11, num5, 0.0 - num6 - num11, num32, $"{num5 - num7:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num5 - num11, 0.0 - num6, 0.0 - num5 - num11, 0.0 - num8, num33, $"{num6 - num8:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num5 - num11, 0.0 - num8, 0.0 - num5 - num11, num8, num33, $"{num4:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num5 - num11, num8, 0.0 - num5 - num11, num6, num33, $"{num6 - num8:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double num35 = (section2DPresentationSpec_0.ShowDetailDims ? num32 : (0.0 - num6 - num11));
			double num36 = (section2DPresentationSpec_0.ShowDetailDims ? num33 : (0.0 - num5 - num11));
			U15CDXRt07L(section2DScene_0, 0.0 - num5, num35, num5, num35, num34, $"{num:F0}");
			LLTCD03wNj9(section2DScene_0, num36, 0.0 - num6, num36, num6, double_3, $"{num2:F0}");
		}
		double double_4 = ((!section2DPresentationSpec_0.ShowOuterDims) ? num32 : num34) - Math.Max(82.0, num13 * 1.85);
		H63CDuDLitv(section2DScene_0, 0.0, double_4, $"MẶT BẰNG MÓNG ĐƠN {section2DElementItem_0.Mark} ({num:F0}x{num2:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void rZjCDCFXnZY(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, bool bool_0)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num = Math.Max(35.0, Math.Min(65.0, section2DRebarSpec.CoverMm));
		if (bool_0)
		{
			double num2 = Math.Min(2600.0, Math.Max(1400.0, section2DElementItem_0.LengthMm * 0.55));
			double num3 = num2 * 0.5;
			double num4 = Math.Max(250.0, section2DElementItem_0.HeightMm);
			double num5 = Math.Max(num4 + 120.0, section2DRebarSpec.FoundStripBeamHeightMm);
			double num6 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num2, num5));
			double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
			double foundLeanConcreteThickMm = section2DRebarSpec.FoundLeanConcreteThickMm;
			if (!(foundLeanConcreteThickMm <= 10.0))
			{
				p2WCD3HJTuw(section2DScene_0, 0.0 - num3 - 60.0, 0.0 - foundLeanConcreteThickMm, num3 + 60.0, 0.0, "THEP_BE_TONG_PHU");
			}
			p2WCD3HJTuw(section2DScene_0, 0.0 - num3, 0.0, num3, num5, "THEP_BE_TONG");
			AddLine(section2DScene_0, 0.0 - num3, num4, num3, num4, "THEP_BE_TONG_PHU", dashed: true);
			double num7 = num5 - 35.0;
			double num8 = 45.0;
			double num9 = Math.Min(160.0, num5 * 0.25);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(0.0 - num3 + 35.0, num7 - num9),
					new Point(0.0 - num3 + 35.0, num7),
					new Point(num3 - 35.0, num7),
					new Point(num3 - 35.0, num7 - num9)
				},
				Layer = "THEP_THEP_CHINH"
			});
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(0.0 - num3 + 35.0, num8 + num9),
					new Point(0.0 - num3 + 35.0, num8),
					new Point(num3 - 35.0, num8),
					new Point(num3 - 35.0, num8 + num9)
				},
				Layer = "THEP_THEP_CHINH"
			});
			int int_ = Math.Max(8, (int)Math.Round((num2 - 120.0) / Math.Max(120.0, section2DRebarSpec.FoundStripStirrupSpacing)));
			List<double> list = H6RCDcAfPXr(0.0 - num3 + 80.0, num3 - 80.0, int_);
			double double_2 = Math.Max(6.0, (double)section2DRebarSpec.FoundBotXDia * 0.5);
			foreach (double item in list)
			{
				AddLine(section2DScene_0, item, num8, item, num7, "THEP_THEP_DAI");
				VcDCDr8xm56(section2DScene_0, item, 25.0, double_2);
			}
			double num10 = Math.Max(145.0, num6 * 4.5);
			double double_3 = num3 + num6 * 1.45 + num10;
			Rf7CDW5A3Dd(section2DScene_0, num3 - 60.0, num7, double_3, num10, num7, $"{section2DRebarSpec.FoundStripTopCount}Ø{section2DRebarSpec.FoundStripTopDia}", "3", num6);
			Rf7CDW5A3Dd(section2DScene_0, list[list.Count - 2], 0.5 * (num8 + num7), double_3, num10, 0.5 * (num8 + num7), $"Đai Ø{section2DRebarSpec.FoundStripStirrupDia}a{section2DRebarSpec.FoundStripStirrupSpacing}", "5", num6);
			Rf7CDW5A3Dd(section2DScene_0, num3 - 60.0, num8, double_3, num10, num8 + 35.0, $"{section2DRebarSpec.FoundStripBotCount}Ø{section2DRebarSpec.FoundStripBotDia}", "4", num6);
			Rf7CDW5A3Dd(section2DScene_0, list[list.Count - 1], 25.0, double_3, num10, -20.0, $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}", "1", num6);
			double num11 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num6 * 1.65));
			LLTCD03wNj9(section2DScene_0, 0.0 - num3, 0.0, 0.0 - num3, num5, 0.0 - num3 - num11, $"{num5:F0}");
			double num12 = 0.0 - foundLeanConcreteThickMm - num11;
			U15CDXRt07L(section2DScene_0, 0.0 - num3, 0.0 - foundLeanConcreteThickMm, num3, 0.0 - foundLeanConcreteThickMm, num12, $"L = {section2DElementItem_0.LengthMm:F0}");
			double double_4 = num12 - Math.Max(82.0, num6 * 1.85);
			H63CDuDLitv(section2DScene_0, 0.0, double_4, $"MC DỌC MÓNG BĂNG 2-2 - {section2DElementItem_0.Mark} (L={section2DElementItem_0.LengthMm:F0})", section2DPresentationSpec_0.ViewScale, double_);
			return;
		}
		double num13 = Math.Max(900.0, section2DElementItem_0.WidthMm);
		double num14 = Math.Max(220.0, Math.Min(num13 * 0.48, section2DRebarSpec.FoundStripBeamWidthMm));
		double num15 = Math.Max(250.0, section2DElementItem_0.HeightMm);
		double num16 = Math.Max(150.0, Math.Min(num15, section2DElementItem_0.BaseHeightH1Mm));
		double num17 = Math.Max(0.0, num15 - num16);
		double num18 = Math.Max(num15 + 120.0, section2DRebarSpec.FoundStripBeamHeightMm);
		double num19 = num13 * 0.5;
		double o6iRLRVwspI = num14 * 0.5;
		double num20 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num13, num18));
		double double_5 = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		double foundLeanConcreteThickMm2 = section2DRebarSpec.FoundLeanConcreteThickMm;
		double num21 = ((foundLeanConcreteThickMm2 <= 10.0) ? 0.0 : 100.0);
		if (foundLeanConcreteThickMm2 > 10.0)
		{
			p2WCD3HJTuw(section2DScene_0, 0.0 - num19 - num21, 0.0 - foundLeanConcreteThickMm2, num19 + num21, 0.0, "THEP_BE_TONG_PHU");
		}
		List<Point> points = new List<Point>
		{
			new Point(0.0 - num19, 0.0),
			new Point(num19, 0.0),
			new Point(num19, num16),
			new Point(o6iRLRVwspI, num15),
			new Point(o6iRLRVwspI, num18),
			new Point(0.0 - o6iRLRVwspI, num18),
			new Point(0.0 - o6iRLRVwspI, num15),
			new Point(0.0 - num19, num16),
			new Point(0.0 - num19, 0.0)
		};
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = points,
			Layer = "THEP_BE_TONG"
		});
		AddLine(section2DScene_0, 0.0 - o6iRLRVwspI, num15, o6iRLRVwspI, num15, "THEP_BE_TONG_PHU", dashed: true);
		double num22 = 0.0 - num19 + num;
		double num23 = num19 - num;
		double num24 = num;
		double num25 = Math.Min(num16 - num * 1.1, Math.Max(80.0, section2DRebarSpec.FoundHookHeightMm));
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num22, num24 + num25),
				new Point(num22, num24),
				new Point(num23, num24),
				new Point(num23, num24 + num25)
			},
			Layer = "THEP_THEP_CHINH"
		});
		double num26 = Math.Max(6.0, (double)section2DRebarSpec.FoundBotYDia * 0.5);
		double num27 = num24 + Math.Max(6.5, (double)section2DRebarSpec.FoundBotXDia * 0.45) + num26;
		int int_2 = Math.Max(6, (int)Math.Round((num23 - num22) / Math.Max(90.0, section2DRebarSpec.FoundBotYSpacing)) + 1);
		List<double> list2 = H6RCDcAfPXr(num22 + 25.0, num23 - 25.0, int_2);
		foreach (double item2 in list2)
		{
			if (Math.Abs(item2) > o6iRLRVwspI - num * 0.5)
			{
				VcDCDr8xm56(section2DScene_0, item2, num27, num26);
			}
		}
		double num28 = 30.0;
		double num29 = 0.0 - o6iRLRVwspI + num28;
		double num30 = o6iRLRVwspI - num28;
		double num31 = num24 + 6.0;
		double num32 = num18 - num28;
		double num33 = Math.Max(7.0, (double)section2DRebarSpec.FoundStripTopDia * 0.52);
		double num34 = Math.Max(7.0, (double)section2DRebarSpec.FoundStripBotDia * 0.52);
		double num35 = Math.Max(3.2, (double)section2DRebarSpec.FoundStripStirrupDia * 0.5);
		double num36 = Math.Max(num33, num34) + num35;
		snRCDPgQMnr(section2DScene_0, num29, num31, num30, num32, num36, section2DRebarSpec.FoundStripStirrupDia, bool_0: true, bool_1: false);
		List<double> list3 = H6RCDcAfPXr(num29 + num36, num30 - num36, section2DRebarSpec.FoundStripTopCount);
		foreach (double item3 in list3)
		{
			VcDCDr8xm56(section2DScene_0, item3, num32 - num36, num33);
		}
		List<double> list4 = H6RCDcAfPXr(num29 + num36, num30 - num36, section2DRebarSpec.FoundStripBotCount);
		foreach (double item4 in list4)
		{
			VcDCDr8xm56(section2DScene_0, item4, num31 + num36, num34);
		}
		double num37 = Math.Max(145.0, num20 * 4.5);
		double double_6 = num19 + num21 + num20 * 1.35 + num37;
		double double_7 = num18 + Math.Max(55.0, num20 * 1.45);
		LWLCDfwYtdW(section2DScene_0, list3, num32 - num36, double_7, double_6, num37, $"{section2DRebarSpec.FoundStripTopCount}Ø{section2DRebarSpec.FoundStripTopDia}", "3", num20);
		Rf7CDW5A3Dd(section2DScene_0, num30, 0.5 * (num15 + num18), double_6, num37, 0.5 * (num15 + num18), $"Đai Ø{section2DRebarSpec.FoundStripStirrupDia}a{section2DRebarSpec.FoundStripStirrupSpacing}", "5", num20);
		Rf7CDW5A3Dd(section2DScene_0, list4[list4.Count - 1], num31 + num36, double_6, num37, num16 + 35.0, $"{section2DRebarSpec.FoundStripBotCount}Ø{section2DRebarSpec.FoundStripBotDia}", "4", num20);
		Rf7CDW5A3Dd(section2DScene_0, num23 - 20.0, num24 + num25 * 0.45, double_6, num37, num16 * 0.45, $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}", "1", num20);
		List<double> list5 = list2.FindAll((double x) => x > o6iRLRVwspI);
		if (list5.Count > 0)
		{
			double double_8 = 0.0 - foundLeanConcreteThickMm2 - Math.Max(55.0, num20 * 1.35);
			LWLCDfwYtdW(section2DScene_0, list5, num27, double_8, double_6, num37, $"Ø{section2DRebarSpec.FoundBotYDia}a{section2DRebarSpec.FoundBotYSpacing}", "2", num20);
		}
		double num38 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num20 * 1.65));
		double num39 = Math.Max(85.0, num20 * 2.25);
		double num40 = 0.0 - num19 - num21 - num38;
		double num41 = num40 - num39;
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			LLTCD03wNj9(section2DScene_0, 0.0 - num19, 0.0, 0.0 - num19, num16, num40, $"{num16:F0}");
			if (!(num17 <= 5.0))
			{
				LLTCD03wNj9(section2DScene_0, 0.0 - num19, num16, 0.0 - o6iRLRVwspI, num15, num40, $"{num17:F0}");
			}
			if (!(num18 <= num15 + 5.0))
			{
				LLTCD03wNj9(section2DScene_0, 0.0 - o6iRLRVwspI, num15, 0.0 - o6iRLRVwspI, num18, num40, $"{num18 - num15:F0}");
			}
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double double_9 = ((!section2DPresentationSpec_0.ShowDetailDims) ? num40 : num41);
			double num42 = (section2DPresentationSpec_0.ShowDetailDims ? num40 : (0.0 - num19));
			LLTCD03wNj9(section2DScene_0, num42, 0.0, num42, num18, double_9, $"{num18:F0}");
		}
		double num43 = 0.0 - foundLeanConcreteThickMm2 - Math.Max(68.0, num20 * 1.55);
		double num44 = num43 - Math.Max(78.0, num20 * 1.75);
		double num45 = ((!section2DPresentationSpec_0.ShowDetailDims) ? num44 : (num44 - num39));
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			double value = num19 - o6iRLRVwspI;
			U15CDXRt07L(section2DScene_0, 0.0 - num19, num43, 0.0 - o6iRLRVwspI, num43, num44, $"{value:F0}");
			U15CDXRt07L(section2DScene_0, 0.0 - o6iRLRVwspI, num43, o6iRLRVwspI, num43, num44, $"{num14:F0}");
			U15CDXRt07L(section2DScene_0, o6iRLRVwspI, num43, num19, num43, num44, $"{value:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double num46 = (section2DPresentationSpec_0.ShowDetailDims ? num44 : num43);
			U15CDXRt07L(section2DScene_0, 0.0 - num19, num46, num19, num46, num45, $"{num13:F0}");
		}
		if (section2DPresentationSpec_0.ShowGridLine)
		{
			double num47 = num18 + Math.Max(140.0, num20 * 3.0);
			double num48 = Math.Max(34.0, num20 * 0.72);
			AddLine(section2DScene_0, 0.0, num45 - 15.0, 0.0, num47, "THEP_TRUC", dashed: true);
			yM8CD1ILhBH(section2DScene_0, 0.0, num47 + num48, num48, section2DElementItem_0.GridAxisName, num20);
		}
		double double_10 = ((!section2DPresentationSpec_0.ShowOuterDims) ? num44 : num45) - Math.Max(155.0, num20 * 3.1);
		H63CDuDLitv(section2DScene_0, 0.0, double_10, $"MC NGANG MÓNG BĂNG 1-1 - {section2DElementItem_0.Mark} (B={num13:F0}, Dầm {num14:F0}x{num18:F0})", section2DPresentationSpec_0.ViewScale, double_5);
	}

	private static void OksCDiQMuKh(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num = Math.Max(900.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(220.0, Math.Min(num * 0.48, section2DRebarSpec.FoundStripBeamWidthMm));
		double num3 = Math.Min(2800.0, Math.Max(1600.0, section2DElementItem_0.LengthMm * 0.6));
		double num4 = num * 0.5;
		double num5 = num2 * 0.5;
		double num6 = num3 * 0.5;
		double num7 = Math.Max(35.0, section2DRebarSpec.CoverMm);
		double num8 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num3));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		p2WCD3HJTuw(section2DScene_0, 0.0 - num4, 0.0 - num6, num4, num6, "THEP_BE_TONG");
		AddLine(section2DScene_0, 0.0 - num5, 0.0 - num6, 0.0 - num5, num6, "THEP_BE_TONG");
		AddLine(section2DScene_0, num5, 0.0 - num6, num5, num6, "THEP_BE_TONG");
		double num9 = Math.Max(200.0, section2DElementItem_0.ColDepthMm);
		p2WCD3HJTuw(section2DScene_0, 0.0 - num5, (0.0 - num9) * 0.5, num5, num9 * 0.5, "THEP_BE_TONG");
		double num10 = (0.0 - num6) * 0.45;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(0.0 - num4 + num7 + 40.0, num10 + 22.0),
				new Point(0.0 - num4 + num7, num10 + 22.0),
				new Point(0.0 - num4 + num7, num10),
				new Point(num4 - num7, num10),
				new Point(num4 - num7, num10 + 22.0),
				new Point(num4 - num7 - 40.0, num10 + 22.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		double num11 = 0.5 * (num5 + num4);
		AddLine(section2DScene_0, num11, 0.0 - num6 + num7, num11, num6 - num7, "THEP_THEP_CHINH");
		double num12 = Math.Max(145.0, num8 * 4.5);
		double double_2 = num4 + num8 * 1.35 + num12;
		Rf7CDW5A3Dd(section2DScene_0, num4 - num7 - 20.0, num10, double_2, num12, num10, $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}", "1", num8);
		Rf7CDW5A3Dd(section2DScene_0, num11, num6 * 0.35, double_2, num12, num6 * 0.35, $"Ø{section2DRebarSpec.FoundBotYDia}a{section2DRebarSpec.FoundBotYSpacing}", "2", num8);
		double num13 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num8 * 1.65));
		double num14 = Math.Max(85.0, num8 * 2.25);
		double num15 = 0.0 - num6 - num13;
		double num16 = num15 - num14;
		U15CDXRt07L(section2DScene_0, 0.0 - num4, 0.0 - num6, 0.0 - num5, 0.0 - num6, num15, $"{num4 - num5:F0}");
		U15CDXRt07L(section2DScene_0, 0.0 - num5, 0.0 - num6, num5, 0.0 - num6, num15, $"{num2:F0}");
		U15CDXRt07L(section2DScene_0, num5, 0.0 - num6, num4, 0.0 - num6, num15, $"{num4 - num5:F0}");
		U15CDXRt07L(section2DScene_0, 0.0 - num4, num15, num4, num15, num16, $"{num:F0}");
		LLTCD03wNj9(section2DScene_0, 0.0 - num4, 0.0 - num6, 0.0 - num4, num6, 0.0 - num4 - num13, $"L = {section2DElementItem_0.LengthMm:F0}");
		double double_3 = num16 - Math.Max(82.0, num8 * 1.85);
		H63CDuDLitv(section2DScene_0, 0.0, double_3, $"MẶT BẰNG MÓNG BĂNG {section2DElementItem_0.Mark} ({num:F0}x{section2DElementItem_0.LengthMm:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void tTICDeU1NFF(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0, bool bool_0)
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num = (bool_0 ? Math.Max(900.0, section2DElementItem_0.LengthMm) : Math.Max(900.0, section2DElementItem_0.WidthMm));
		double num2 = Math.Max(450.0, section2DElementItem_0.HeightMm);
		double num3 = (bool_0 ? Math.Max(200.0, section2DElementItem_0.ColDepthMm) : Math.Max(200.0, section2DElementItem_0.ColWidthMm));
		double num4 = 400.0;
		double num5 = num * 0.5;
		double num6 = num3 * 0.5;
		double num7 = num2;
		double num8 = num2 + num4;
		double num9 = Math.Max(200.0, Math.Min(num * 0.32, section2DRebarSpec.FoundPileDiaMm));
		double num10 = num9 * 0.5;
		double num11 = Math.Max(50.0, Math.Min(200.0, section2DRebarSpec.FoundPileEmbedMm));
		double num12 = -460.0;
		double num13 = Math.Min(Math.Max(num9 * 1.5, num - num9 * 1.6), Math.Max(num9 * 1.8, section2DRebarSpec.FoundPileSpacingMm));
		List<double> list = new List<double>();
		if (section2DRebarSpec.FoundPileCount != 1)
		{
			if ((section2DRebarSpec.FoundPileCount >= 6) & bool_0)
			{
				list.Add((0.0 - num13) * 0.5);
				list.Add(0.0);
				list.Add(num13 * 0.5);
			}
			else
			{
				list.Add((0.0 - num13) * 0.5);
				list.Add(num13 * 0.5);
			}
		}
		else
		{
			list.Add(0.0);
		}
		double num14 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2 + num4 + 460.0));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		List<Point> points = new List<Point>
		{
			new Point(0.0 - num5, 0.0),
			new Point(num5, 0.0),
			new Point(num5, num7),
			new Point(num6, num7),
			new Point(num6, num8),
			new Point(0.0 - num6, num8),
			new Point(0.0 - num6, num7),
			new Point(0.0 - num5, num7),
			new Point(0.0 - num5, 0.0)
		};
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = points,
			Layer = "THEP_BE_TONG"
		});
		AddLine(section2DScene_0, 0.0 - num6, num7, num6, num7, "THEP_BE_TONG_PHU", dashed: true);
		Rb4CDORMKT3(section2DScene_0, 0.0 - num6 - 28.0, num6 + 28.0, num8, "THEP_BE_TONG_PHU");
		double foundLeanConcreteThickMm = section2DRebarSpec.FoundLeanConcreteThickMm;
		double num15 = ((foundLeanConcreteThickMm <= 10.0) ? 0.0 : 100.0);
		if (!(foundLeanConcreteThickMm <= 10.0))
		{
			p2WCD3HJTuw(section2DScene_0, 0.0 - num5 - num15, 0.0 - foundLeanConcreteThickMm, num5 + num15, 0.0, "THEP_BE_TONG_PHU");
		}
		foreach (double item in list)
		{
			double num16 = item - num10;
			double num17 = item + num10;
			AddLine(section2DScene_0, num16, num12, num16, 0.0, "THEP_BE_TONG");
			AddLine(section2DScene_0, num17, num12, num17, 0.0, "THEP_BE_TONG");
			AddLine(section2DScene_0, num16, 0.0, num16, num11, "THEP_BE_TONG_PHU", dashed: true);
			AddLine(section2DScene_0, num17, 0.0, num17, num11, "THEP_BE_TONG_PHU", dashed: true);
			AddLine(section2DScene_0, num16, num11, num17, num11, "THEP_BE_TONG_PHU", dashed: true);
			Rb4CDORMKT3(section2DScene_0, num16 - 22.0, num17 + 22.0, num12, "THEP_BE_TONG_PHU");
			double num18 = num16 + 35.0;
			double num19 = num17 - 35.0;
			double num20 = 85.0;
			double num21 = Math.Min(num7 - 70.0, num11 + 280.0);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num18, num12 + 45.0),
					new Point(num18, num11),
					new Point(num18 - num20, num21)
				},
				Layer = "THEP_THEP_CHINH"
			});
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num19, num12 + 45.0),
					new Point(num19, num11),
					new Point(num19 + num20, num21)
				},
				Layer = "THEP_THEP_CHINH"
			});
		}
		double num22 = Math.Max(40.0, section2DRebarSpec.CoverMm);
		double num23 = 0.0 - num5 + num22;
		double num24 = num5 - num22;
		double num25 = Math.Max(6.5, (double)section2DRebarSpec.FoundBotXDia * 0.52);
		double num26 = Math.Max(6.5, (double)section2DRebarSpec.FoundBotYDia * 0.52);
		double num27 = num11 + 16.0;
		double num28 = num27 + num25 * 0.4 + num26;
		double num29 = Math.Min(num2 - num27 - num22, Math.Max(120.0, section2DRebarSpec.FoundHookHeightMm));
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num23, num27 + num29),
				new Point(num23, num27),
				new Point(num24, num27),
				new Point(num24, num27 + num29)
			},
			Layer = "THEP_THEP_CHINH"
		});
		int int_ = Math.Max(5, (int)Math.Round((num24 - num23) / Math.Max(80.0, section2DRebarSpec.FoundBotYSpacing)) + 1);
		List<double> list2 = H6RCDcAfPXr(num23 + 20.0, num24 - 20.0, int_);
		foreach (double item2 in list2)
		{
			VcDCDr8xm56(section2DScene_0, item2, num28, num26);
		}
		double num30 = 0.0 - num6 + 35.0;
		double num31 = num6 - 35.0;
		double num32 = Math.Min(210.0, Math.Max(110.0, (num5 - num6) * 0.42));
		double num33 = num28 + num26 + 4.0;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num30 - num32, num33),
				new Point(num30, num33),
				new Point(num30, num8 - 18.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num31 + num32, num33),
				new Point(num31, num33),
				new Point(num31, num8 - 18.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		for (double num34 = num7 + 50.0; num34 <= num8 - 50.0; num34 += Math.Max(80.0, section2DRebarSpec.FoundColTieSpacing))
		{
			AddLine(section2DScene_0, num30 - 4.0, num34, num31 + 4.0, num34, "THEP_THEP_DAI");
		}
		double num35 = Math.Max(145.0, num14 * 4.5);
		double double_2 = num5 + num15 + num14 * 1.35 + num35;
		Rf7CDW5A3Dd(section2DScene_0, num31, num7 + num4 * 0.68, double_2, num35, num7 + num4 * 0.68, $"{section2DRebarSpec.FoundColStarterCount}Ø{section2DRebarSpec.FoundColStarterDia}", "3", num14);
		Rf7CDW5A3Dd(section2DScene_0, num31, num7 + num4 * 0.22, double_2, num35, num7 + num4 * 0.22, $"Đai Ø{section2DRebarSpec.FoundColTieDia}a{section2DRebarSpec.FoundColTieSpacing}", "4", num14);
		Rf7CDW5A3Dd(section2DScene_0, num24 - 20.0, num27 + num29 * 0.55, double_2, num35, num2 * 0.68, $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}", "1", num14);
		Rf7CDW5A3Dd(section2DScene_0, list2[list2.Count - 1], num28, double_2, num35, num2 * 0.32, $"Ø{section2DRebarSpec.FoundBotYDia}a{section2DRebarSpec.FoundBotYSpacing}", "2", num14);
		double num36 = list[list.Count - 1];
		Rf7CDW5A3Dd(section2DScene_0, num36 + num10 - 35.0, -180.0, double_2, num35, -180.0, $"Neo cọc 6Ø{section2DRebarSpec.FoundPileAnchorDia}", "5", num14);
		double num37 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num14 * 1.65));
		double num38 = Math.Max(85.0, num14 * 2.25);
		double num39 = 0.0 - num5 - num15 - num37;
		double num40 = num39 - num38;
		if (section2DPresentationSpec_0.ShowDetailDims)
		{
			LLTCD03wNj9(section2DScene_0, 0.0 - num5, 0.0, 0.0 - num5, num11, num39, $"{num11:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num5, num11, 0.0 - num5, num7, num39, $"{num2 - num11:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double double_3 = (section2DPresentationSpec_0.ShowDetailDims ? num40 : num39);
			double num41 = ((!section2DPresentationSpec_0.ShowDetailDims) ? (0.0 - num5) : num39);
			LLTCD03wNj9(section2DScene_0, num41, 0.0, num41, num7, double_3, $"{num2:F0}");
		}
		double num42 = num12 - num37;
		double num43 = ((!section2DPresentationSpec_0.ShowDetailDims) ? num42 : (num42 - num38));
		if (section2DPresentationSpec_0.ShowDetailDims && list.Count >= 2)
		{
			double num44 = list[0];
			double num45 = list[list.Count - 1];
			U15CDXRt07L(section2DScene_0, 0.0 - num5, 0.0, num44, num12, num42, $"{num5 + num44:F0}");
			U15CDXRt07L(section2DScene_0, num44, num12, num45, num12, num42, $"{num45 - num44:F0}");
			U15CDXRt07L(section2DScene_0, num45, num12, num5, 0.0, num42, $"{num5 - num45:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			double num46 = ((section2DPresentationSpec_0.ShowDetailDims && list.Count >= 2) ? num42 : num12);
			U15CDXRt07L(section2DScene_0, 0.0 - num5, num46, num5, num46, num43, $"{num:F0}");
		}
		string value = ((!bool_0) ? "1-1" : "2-2");
		double double_4 = (section2DPresentationSpec_0.ShowOuterDims ? num43 : num42) - Math.Max(155.0, num14 * 3.1);
		H63CDuDLitv(section2DScene_0, 0.0, double_4, $"MC ĐÀI CỌC {value} - {section2DElementItem_0.Mark} ({section2DRebarSpec.FoundPileCount} CỌC D{num9:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void siiCDldMCR2(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num = Math.Max(900.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(900.0, section2DElementItem_0.LengthMm);
		double num3 = Math.Max(200.0, section2DElementItem_0.ColWidthMm);
		double num4 = Math.Max(200.0, section2DElementItem_0.ColDepthMm);
		double num5 = num * 0.5;
		double num6 = num2 * 0.5;
		double num7 = num3 * 0.5;
		double num8 = num4 * 0.5;
		double num9 = Math.Max(200.0, Math.Min(Math.Min(num, num2) * 0.3, section2DRebarSpec.FoundPileDiaMm));
		double num10 = num9 * 0.5;
		double num11 = Math.Min(num - num9 * 1.4, Math.Max(num9 * 1.6, section2DRebarSpec.FoundPileSpacingMm));
		double num12 = Math.Min(num2 - num9 * 1.4, Math.Max(num9 * 1.6, section2DRebarSpec.FoundPileSpacingMm));
		double num13 = VYMCDNo4b5h(section2DPresentationSpec_0.ViewScale, Math.Max(num, num2));
		double double_ = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		p2WCD3HJTuw(section2DScene_0, 0.0 - num5, 0.0 - num6, num5, num6, "THEP_BE_TONG");
		p2WCD3HJTuw(section2DScene_0, 0.0 - num7, 0.0 - num8, num7, num8, "THEP_BE_TONG");
		double num14 = Math.Min(28.0, Math.Min(num3, num4) * 0.16);
		double num15 = Math.Max(6.5, (double)section2DRebarSpec.FoundColStarterDia * 0.52);
		double num16 = Math.Max(3.0, (double)section2DRebarSpec.FoundColTieDia * 0.5);
		double num17 = 0.0 - num7 + num14;
		double num18 = num7 - num14;
		double num19 = 0.0 - num8 + num14;
		double num20 = num8 - num14;
		double num21 = num15 + num16;
		snRCDPgQMnr(section2DScene_0, num17, num19, num18, num20, num21, section2DRebarSpec.FoundColTieDia, bool_0: true, bool_1: false);
		List<double> list = H6RCDcAfPXr(num17 + num21, num18 - num21, 2);
		List<double> list2 = H6RCDcAfPXr(num19 + num21, num20 - num21, 3);
		foreach (double item in list)
		{
			foreach (double item2 in list2)
			{
				VcDCDr8xm56(section2DScene_0, item, item2, num15);
			}
		}
		List<Point> list3 = new List<Point>();
		if (section2DRebarSpec.FoundPileCount != 1)
		{
			if (section2DRebarSpec.FoundPileCount != 2)
			{
				if (section2DRebarSpec.FoundPileCount != 3)
				{
					if (section2DRebarSpec.FoundPileCount < 6)
					{
						list3.Add(new Point((0.0 - num11) * 0.5, (0.0 - num12) * 0.5));
						list3.Add(new Point(num11 * 0.5, (0.0 - num12) * 0.5));
						list3.Add(new Point((0.0 - num11) * 0.5, num12 * 0.5));
						list3.Add(new Point(num11 * 0.5, num12 * 0.5));
					}
					else
					{
						double[] array = new double[3]
						{
							(0.0 - num11) * 0.5,
							0.0,
							num11 * 0.5
						};
						foreach (double num22 in array)
						{
							list3.Add(new Point(num22, (0.0 - num12) * 0.5));
							list3.Add(new Point(num22, num12 * 0.5));
						}
					}
				}
				else
				{
					list3.Add(new Point((0.0 - num11) * 0.5, (0.0 - num12) * 0.4));
					list3.Add(new Point(num11 * 0.5, (0.0 - num12) * 0.4));
					list3.Add(new Point(0.0, num12 * 0.45));
				}
			}
			else
			{
				list3.Add(new Point((0.0 - num11) * 0.5, 0.0));
				list3.Add(new Point(num11 * 0.5, 0.0));
			}
		}
		else
		{
			list3.Add(new Point(0.0, 0.0));
		}
		foreach (Point item3 in list3)
		{
			Point current3 = item3;
			p2WCD3HJTuw(section2DScene_0, current3.X - num10, current3.Y - num10, current3.X + num10, current3.Y + num10, "THEP_BE_TONG_PHU");
			AddLine(section2DScene_0, current3.X - num10 * 0.65, current3.Y, current3.X + num10 * 0.65, current3.Y, "THEP_TRUC", dashed: true);
			AddLine(section2DScene_0, current3.X, current3.Y - num10 * 0.65, current3.X, current3.Y + num10 * 0.65, "THEP_TRUC", dashed: true);
		}
		double num23 = Math.Max(40.0, section2DRebarSpec.CoverMm);
		double num24 = 45.0;
		double num25 = (0.0 - num6) * 0.22;
		double num26 = 0.0 - num5 + num23;
		double num27 = num5 - num23;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num26 + num24, num25 + 20.0),
				new Point(num26, num25 + 20.0),
				new Point(num26, num25),
				new Point(num27, num25),
				new Point(num27, num25 + 20.0),
				new Point(num27 - num24, num25 + 20.0)
			},
			Layer = "THEP_THEP_CHINH"
		});
		double num28 = num5 * 0.22;
		double num29 = 0.0 - num6 + num23;
		double num30 = num6 - num23;
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(num28 - 20.0, num29 + num24),
				new Point(num28 - 20.0, num29),
				new Point(num28, num29),
				new Point(num28, num30),
				new Point(num28 - 20.0, num30),
				new Point(num28 - 20.0, num30 - num24)
			},
			Layer = "THEP_THEP_CHINH"
		});
		double num31 = Math.Max(145.0, num13 * 4.5);
		double double_2 = num5 + num13 * 1.35 + num31;
		Rf7CDW5A3Dd(section2DScene_0, num5 - num23 - 20.0, num25, double_2, num31, num25, $"Ø{section2DRebarSpec.FoundBotXDia}a{section2DRebarSpec.FoundBotXSpacing}", "1", num13);
		Rf7CDW5A3Dd(section2DScene_0, num28, num6 * 0.3, double_2, num31, num6 * 0.3, $"Ø{section2DRebarSpec.FoundBotYDia}a{section2DRebarSpec.FoundBotYSpacing}", "2", num13);
		double num32 = Math.Max(75.0, Math.Max(section2DPresentationSpec_0.DimOffsetMm * 0.52, num13 * 1.65));
		double num33 = Math.Max(85.0, num13 * 2.25);
		double num34 = 0.0 - num6 - num32;
		double num35 = num34 - num33;
		double double_3 = 0.0 - num5 - num32;
		if (section2DPresentationSpec_0.ShowDetailDims && section2DRebarSpec.FoundPileCount >= 2)
		{
			double value = (num - num11) * 0.5;
			U15CDXRt07L(section2DScene_0, 0.0 - num5, 0.0 - num6, (0.0 - num11) * 0.5, 0.0 - num6, num34, $"{value:F0}");
			U15CDXRt07L(section2DScene_0, (0.0 - num11) * 0.5, 0.0 - num6, num11 * 0.5, 0.0 - num6, num34, $"{num11:F0}");
			U15CDXRt07L(section2DScene_0, num11 * 0.5, 0.0 - num6, num5, 0.0 - num6, num34, $"{value:F0}");
		}
		if (section2DPresentationSpec_0.ShowOuterDims)
		{
			U15CDXRt07L(section2DScene_0, 0.0 - num5, num34, num5, num34, num35, $"{num:F0}");
			LLTCD03wNj9(section2DScene_0, 0.0 - num5, 0.0 - num6, 0.0 - num5, num6, double_3, $"{num2:F0}");
		}
		double double_4 = num35 - Math.Max(155.0, num13 * 3.1);
		H63CDuDLitv(section2DScene_0, 0.0, double_4, $"MẶT BẰNG ĐÀI CỌC {section2DElementItem_0.Mark} ({section2DRebarSpec.FoundPileCount} CỌC D{num9:F0})", section2DPresentationSpec_0.ViewScale, double_);
	}

	private static void HCTCDMkQjtF(Section2DScene section2DScene_0, Section2DElementItem section2DElementItem_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		List<Section2DBarScheduleRow> list = Section2DBarScheduleBuilder.nQ2CvLP9LmL(section2DElementItem_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		double vJRRLD80c93 = double.MaxValue;
		double SuGRLbqWYNs = double.MaxValue;
		double YmuRLvl9q1d = double.MinValue;
		double zPeRLBC9xIj = double.MinValue;
		Action<Point> action = (Point pt) =>
		{
			if (!(pt.X >= vJRRLD80c93))
			{
				vJRRLD80c93 = pt.X;
			}
			if (!(pt.Y >= SuGRLbqWYNs))
			{
				SuGRLbqWYNs = pt.Y;
			}
			if (!(pt.X <= YmuRLvl9q1d))
			{
				YmuRLvl9q1d = pt.X;
			}
			if (pt.Y > zPeRLBC9xIj)
			{
				zPeRLBC9xIj = pt.Y;
			}
		};
		foreach (Section2DLineSegment line in section2DScene_0.Lines)
		{
			action(line.A);
			action(line.B);
		}
		foreach (Section2DPolyline poly in section2DScene_0.Polys)
		{
			foreach (Point point in poly.Points)
			{
				action(point);
			}
		}
		foreach (Section2DCircle circle in section2DScene_0.Circles)
		{
			Point center = circle.Center;
			double num = center.X - circle.Radius;
			center = circle.Center;
			action(new Point(num, center.Y - circle.Radius));
			center = circle.Center;
			double num2 = center.X + circle.Radius;
			center = circle.Center;
			action(new Point(num2, center.Y + circle.Radius));
		}
		foreach (Section2DDimension dim in section2DScene_0.Dims)
		{
			action(dim.P1);
			action(dim.P2);
			action(dim.LinePos);
		}
		foreach (Section2DText text4 in section2DScene_0.Texts)
		{
			action(text4.Pos);
		}
		if (!(vJRRLD80c93 <= YmuRLvl9q1d))
		{
			return;
		}
		double num3 = Math.Max(600.0, Math.Max(YmuRLvl9q1d - vJRRLD80c93, zPeRLBC9xIj - SuGRLbqWYNs));
		double num4 = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale);
		double num5 = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		double num6 = num4 * 3.85;
		double num7 = num4 * 2.4;
		double num8 = num5 * 2.15;
		double[] array = new double[7]
		{
			num4 * 4.0,
			num4 * 19.5,
			num4 * 4.5,
			num4 * 6.4,
			num4 * 5.6,
			num4 * 5.6,
			num4 * 6.6
		};
		double num9 = 0.0;
		double[] array2 = array;
		foreach (double num11 in array2)
		{
			num9 += num11;
		}
		double num12 = YmuRLvl9q1d + Math.Max(150.0, num3 * 0.17);
		double num13 = zPeRLBC9xIj;
		double num14 = num8 + num7 + (double)(list.Count + 1) * num6;
		double num15 = num13 - num14;
		p2WCD3HJTuw(section2DScene_0, num12, num15, num12 + num9, num13, "THEP_BE_TONG");
		double num16 = num13 - num8;
		AddLine(section2DScene_0, num12, num16, num12 + num9, num16, "THEP_BE_TONG");
		AddText(section2DScene_0, num12 + num9 * 0.5, num13 - num8 * 0.5, $"BẢNG THỐNG KÊ THÉP - {section2DElementItem_0.Mark} ({section2DElementItem_0.Count} CK)", num5, "THEP_NAME", TextAlign.Center, bold: true);
		double num17 = num16 - num7;
		AddLine(section2DScene_0, num12, num17, num12 + num9, num17, "THEP_BE_TONG");
		string[] array3 = new string[7] { "SH", "HÌNH DẠNG (mm)", "Ø", "DÀI", "SL/CK", "TỔNG", "KL(kg)" };
		double num18 = num12;
		for (int num19 = 0; num19 < array.Length; num19++)
		{
			double x = num18 + array[num19] * 0.5;
			AddText(section2DScene_0, x, num16 - num7 * 0.5, array3[num19], num4, "THEP_GHI_CHU", TextAlign.Center);
			num18 += array[num19];
			if (num19 < array.Length - 1)
			{
				AddLine(section2DScene_0, num18, num15 + num6, num18, num16, "THEP_MANH");
			}
		}
		double num20 = 0.0;
		for (int num21 = 0; num21 < list.Count; num21++)
		{
			Section2DBarScheduleRow section2DBarScheduleRow2 = list[num21];
			num20 += section2DBarScheduleRow2.TotalWeightKg;
			double num22 = num17 - (double)num21 * num6;
			double num23 = num22 - num6;
			double num24 = 0.5 * (num22 + num23);
			AddLine(section2DScene_0, num12, num23, num12 + num9, num23, "THEP_MANH");
			double num25 = num12;
			double num26 = num25 + array[0] * 0.5;
			section2DScene_0.Circles.Add(new Section2DCircle
			{
				Center = new Point(num26, num24),
				Radius = num4 * 0.65,
				Layer = "THEP_DIM",
				Filled = false
			});
			AddText(section2DScene_0, num26, num24, section2DBarScheduleRow2.BarPos.ToString(), num4, "THEP_GHI_CHU", TextAlign.Center);
			num25 += array[0];
			ygRCDxmHFRV(section2DScene_0, section2DBarScheduleRow2, num25, num23, array[1], num6, num4);
			num25 += array[1];
			AddText(section2DScene_0, num25 + array[2] * 0.5, num24, $"Ø{section2DBarScheduleRow2.DiaMm}", num4, "THEP_GHI_CHU", TextAlign.Center);
			num25 += array[2];
			AddText(section2DScene_0, num25 + array[3] * 0.5, num24, $"{section2DBarScheduleRow2.LengthOneMm:F0}", num4, "THEP_GHI_CHU", TextAlign.Center);
			num25 += array[3];
			AddText(section2DScene_0, num25 + array[4] * 0.5, num24, $"{section2DBarScheduleRow2.BarsPerElement}", num4, "THEP_GHI_CHU", TextAlign.Center);
			num25 += array[4];
			AddText(section2DScene_0, num25 + array[5] * 0.5, num24, $"{section2DBarScheduleRow2.TotalBars}", num4, "THEP_GHI_CHU", TextAlign.Center);
			num25 += array[5];
			AddText(section2DScene_0, num25 + array[6] * 0.5, num24, $"{section2DBarScheduleRow2.TotalWeightKg:F1}", num4, "THEP_GHI_CHU", TextAlign.Center);
		}
		double y = num15 + num6 * 0.5;
		double num27 = num12 + array[0] + array[1] + array[2] + array[3] + array[4] + array[5];
		AddLine(section2DScene_0, num27, num15, num27, num15 + num6, "THEP_MANH");
		AddText(section2DScene_0, num12 + (num27 - num12) * 0.5, y, "TỔNG KHỐI LƯỢNG THÉP (kg)", num4, "THEP_GHI_CHU", TextAlign.Center);
		AddText(section2DScene_0, num27 + array[6] * 0.5, y, $"{num20:F1}", num4, "THEP_GHI_CHU", TextAlign.Center);
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		string text = "Ghi chú: " + MaterialStrengthHelper.uIXCvvtulgr(section2DRebarSpec);
		if (section2DElementItem_0.Category != Section2DCategory.Beam)
		{
			AddText(section2DScene_0, num12, num15 - num4 * 1.2, text, num4, "THEP_GHI_CHU");
			return;
		}
		int beamTopMainDia = section2DRebarSpec.BeamTopMainDia;
		int beamBotMainDia = section2DRebarSpec.BeamBotMainDia;
		text += $"; L0 = {section2DElementItem_0.ClearLengthMm:F0} (gối {section2DElementItem_0.SupportLeftMm:F0}/{section2DElementItem_0.SupportRightMm:F0})";
		AddText(section2DScene_0, num12, num15 - num4 * 1.2, text, num4, "THEP_GHI_CHU");
		string text2 = $"Lớp trên Ø{beamTopMainDia}: neo Lan = {MaterialStrengthHelper.BgnCvD1sc91(section2DRebarSpec, beamTopMainDia):F0}, nối Llap = {MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, beamTopMainDia):F0}";
		string text3 = $"Lớp dưới Ø{beamBotMainDia}: neo Lan = {MaterialStrengthHelper.BgnCvD1sc91(section2DRebarSpec, beamBotMainDia, bool_0: true):F0}, nối Llap = {MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, beamBotMainDia, bool_0: true):F0}";
		AddText(section2DScene_0, num12, num15 - num4 * 2.6, text2, num4, "THEP_GHI_CHU");
		AddText(section2DScene_0, num12, num15 - num4 * 4.0, text3, num4, "THEP_GHI_CHU");
	}

	public static Section2DScene y8VCD9ZHVkk(IList<Section2DElementItem> ilist_0, Section2DPresentationSpec section2DPresentationSpec_0, string string_0)
	{
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		string lpERLQW0nuE = string_0;
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		Section2DScene gQMRL6Z9gfE = nexCDnQI5yB(section2DPresentationSpec_0);
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return gQMRL6Z9gfE;
		}
		double xKZRLyP5ZfM = X9xCDma7pMB(section2DPresentationSpec_0.ViewScale);
		double P94RL0XQL0N = PCcCDjK0gU8(section2DPresentationSpec_0.ViewScale);
		double num = xKZRLyP5ZfM * 3.85;
		double num2 = xKZRLyP5ZfM * 2.2;
		double cb6RLfYpa5q = xKZRLyP5ZfM * 2.4;
		double WLtRLX0SK75 = P94RL0XQL0N * 2.15;
		double CxyRLS35TA6 = 250.0 * (double)Math.Max(10, section2DPresentationSpec_0.ViewScale);
		double AVyRLW1C0lo = xKZRLyP5ZfM * 4.0;
		double[] J4nRL2IAh4W = new double[8]
		{
			xKZRLyP5ZfM * 4.0,
			xKZRLyP5ZfM * 19.5,
			xKZRLyP5ZfM * 4.5,
			xKZRLyP5ZfM * 6.4,
			xKZRLyP5ZfM * 5.2,
			xKZRLyP5ZfM * 4.6,
			xKZRLyP5ZfM * 5.6,
			xKZRLyP5ZfM * 6.6
		};
		string[] b6SRLIZogsq = new string[8] { "SH", "HÌNH DẠNG (mm)", "Ø", "DÀI", "SL/CK", "SCK", "TỔNG", "KL(kg)" };
		double W = 0.0;
		double[] array = J4nRL2IAh4W;
		foreach (double num3 in array)
		{
			W += num3;
		}
		List<Tuple<int, Section2DElementItem, Section2DBarScheduleRow, double>> list = new List<Tuple<int, Section2DElementItem, Section2DBarScheduleRow, double>>();
		SortedDictionary<int, double[]> sortedDictionary = new SortedDictionary<int, double[]>();
		double num4 = 0.0;
		foreach (Section2DElementItem item3 in ilist_0)
		{
			if (item3 == null || item3.Category != Section2DCategory.Beam)
			{
				continue;
			}
			List<Section2DBarScheduleRow> list2 = Section2DBarScheduleBuilder.nQ2CvLP9LmL(item3);
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			list.Add(Tuple.Create<int, Section2DElementItem, Section2DBarScheduleRow, double>(0, item3, null, 0.0));
			double num5 = 0.0;
			foreach (Section2DBarScheduleRow item4 in list2)
			{
				list.Add(Tuple.Create(1, item3, item4, 0.0));
				num5 += item4.TotalWeightKg;
				if (!sortedDictionary.TryGetValue(item4.DiaMm, out var value))
				{
					value = new double[2];
					sortedDictionary[item4.DiaMm] = value;
				}
				value[0] += item4.TotalLengthM;
				value[1] += item4.TotalWeightKg;
			}
			list.Add(Tuple.Create<int, Section2DElementItem, Section2DBarScheduleRow, double>(2, item3, null, num5));
			num4 += num5;
		}
		double gimRLrQt3H3 = 0.0;
		double aQ6RLhPo8ox = 0.0;
		double u6wRLGUBCLD = 0.0;
		int KtjRLwSh0kq = 0;
		e3ZCDq30iST();
		foreach (Tuple<int, Section2DElementItem, Section2DBarScheduleRow, double> item5 in list)
		{
			if (item5.Item1 != 0)
			{
				if (item5.Item1 != 1)
				{
					fNwCDaMLIVj(num2);
					double num6 = gimRLrQt3H3 + W - J4nRL2IAh4W[J4nRL2IAh4W.Length - 1];
					AddLine(gQMRL6Z9gfE, num6, u6wRLGUBCLD, num6, u6wRLGUBCLD - num2, "THEP_MANH");
					AddText(gQMRL6Z9gfE, num6 - xKZRLyP5ZfM * 0.6, u6wRLGUBCLD - num2 * 0.5, "Cộng " + kjyCJYPAxTa(item5.Item2) + " (kg)", xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Right);
					AddText(gQMRL6Z9gfE, num6 + J4nRL2IAh4W[J4nRL2IAh4W.Length - 1] * 0.5, u6wRLGUBCLD - num2 * 0.5, $"{item5.Item4:F1}", xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center, bold: true);
					u6wRLGUBCLD -= num2;
					AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_BE_TONG");
					continue;
				}
				fNwCDaMLIVj(num);
				Section2DBarScheduleRow item = item5.Item3;
				double num7 = u6wRLGUBCLD;
				double num8 = u6wRLGUBCLD - num;
				double num9 = 0.5 * (num7 + num8);
				double num10 = gimRLrQt3H3;
				for (int j = 0; j < J4nRL2IAh4W.Length - 1; j++)
				{
					num10 += J4nRL2IAh4W[j];
					AddLine(gQMRL6Z9gfE, num10, num7, num10, num8, "THEP_MANH");
				}
				num10 = gimRLrQt3H3;
				double num11 = num10 + J4nRL2IAh4W[0] * 0.5;
				gQMRL6Z9gfE.Circles.Add(new Section2DCircle
				{
					Center = new Point(num11, num9),
					Radius = xKZRLyP5ZfM * 0.65,
					Layer = "THEP_DIM",
					Filled = false
				});
				AddText(gQMRL6Z9gfE, num11, num9, item.BarPos.ToString(CultureInfo.InvariantCulture), xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center);
				num10 += J4nRL2IAh4W[0];
				ygRCDxmHFRV(gQMRL6Z9gfE, item, num10, num8, J4nRL2IAh4W[1], num, xKZRLyP5ZfM);
				num10 += J4nRL2IAh4W[1];
				string[] array2 = new string[6]
				{
					$"Ø{item.DiaMm}",
					$"{item.LengthOneMm:F0}",
					$"{item.BarsPerElement}",
					$"{item.ElementCount}",
					$"{item.TotalBars}",
					$"{item.TotalWeightKg:F1}"
				};
				for (int k = 0; k < array2.Length; k++)
				{
					AddText(gQMRL6Z9gfE, num10 + J4nRL2IAh4W[k + 2] * 0.5, num9, array2[k], xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center);
					num10 += J4nRL2IAh4W[k + 2];
				}
				u6wRLGUBCLD = num8;
				AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_MANH");
			}
			else
			{
				fNwCDaMLIVj(num2 + num);
				Section2DElementItem item2 = item5.Item2;
				AddText(gQMRL6Z9gfE, gimRLrQt3H3 + xKZRLyP5ZfM * 0.6, u6wRLGUBCLD - num2 * 0.5, $"{kjyCJYPAxTa(item2)}   -   SCK: {item2.Count}   -   L = {item2.LengthMm:F0}   -   {item2.LevelName}", xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Left, bold: true);
				u6wRLGUBCLD -= num2;
				AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_MANH");
			}
		}
		double[] array3 = new double[3]
		{
			W * 0.3,
			W * 0.35,
			W * 0.35
		};
		fNwCDaMLIVj(num2 * 2.0);
		AddText(gQMRL6Z9gfE, gimRLrQt3H3 + W * 0.5, u6wRLGUBCLD - num2 * 0.5, "TỔNG HỢP THEO ĐƯỜNG KÍNH", xKZRLyP5ZfM, "THEP_NAME", TextAlign.Center, bold: true);
		u6wRLGUBCLD -= num2;
		AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_BE_TONG");
		string[] array4 = new string[3] { "Ø (mm)", "TỔNG DÀI (m)", "KL (kg)" };
		double num12 = gimRLrQt3H3;
		for (int l = 0; l < 3; l++)
		{
			AddText(gQMRL6Z9gfE, num12 + array3[l] * 0.5, u6wRLGUBCLD - num2 * 0.5, array4[l], xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center);
			num12 += array3[l];
			if (l < 2)
			{
				AddLine(gQMRL6Z9gfE, num12, u6wRLGUBCLD, num12, u6wRLGUBCLD - num2, "THEP_MANH");
			}
		}
		u6wRLGUBCLD -= num2;
		AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_MANH");
		foreach (KeyValuePair<int, double[]> item6 in sortedDictionary)
		{
			fNwCDaMLIVj(num2);
			string[] array5 = new string[3]
			{
				$"Ø{item6.Key}",
				$"{item6.Value[0]:F2}",
				$"{item6.Value[1]:F1}"
			};
			double num13 = gimRLrQt3H3;
			for (int m = 0; m < 3; m++)
			{
				AddText(gQMRL6Z9gfE, num13 + array3[m] * 0.5, u6wRLGUBCLD - num2 * 0.5, array5[m], xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center);
				num13 += array3[m];
				if (m < 2)
				{
					AddLine(gQMRL6Z9gfE, num13, u6wRLGUBCLD, num13, u6wRLGUBCLD - num2, "THEP_MANH");
				}
			}
			u6wRLGUBCLD -= num2;
			AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_MANH");
		}
		fNwCDaMLIVj(num2);
		double num14 = gimRLrQt3H3 + array3[0] + array3[1];
		AddLine(gQMRL6Z9gfE, num14, u6wRLGUBCLD, num14, u6wRLGUBCLD - num2, "THEP_MANH");
		AddText(gQMRL6Z9gfE, num14 - xKZRLyP5ZfM * 0.6, u6wRLGUBCLD - num2 * 0.5, "TỔNG CỘNG (kg)", xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Right, bold: true);
		AddText(gQMRL6Z9gfE, num14 + array3[2] * 0.5, u6wRLGUBCLD - num2 * 0.5, $"{num4:F1}", xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center, bold: true);
		u6wRLGUBCLD -= num2;
		LboCDg5sOLa();
		Section2DElementItem? section2DElementItem = ilist_0.FirstOrDefault((Section2DElementItem section2DElementItem2) => section2DElementItem2 != null);
		object obj;
		if (section2DElementItem != null)
		{
			obj = section2DElementItem.RebarSpec;
			if (obj != null)
			{
				goto IL_0e2f;
			}
		}
		else
		{
			obj = null;
		}
		obj = new Section2DRebarSpec();
		goto IL_0e2f;
		IL_0e2f:
		Section2DRebarSpec section2DRebarSpec_ = (Section2DRebarSpec)obj;
		AddText(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD - xKZRLyP5ZfM * 1.2, "Ghi chú: " + MaterialStrengthHelper.uIXCvvtulgr(section2DRebarSpec_), xKZRLyP5ZfM, "THEP_GHI_CHU");
		gQMRL6Z9gfE.BarNodes.Clear();
		return gQMRL6Z9gfE;
		void LboCDg5sOLa()
		{
			p2WCD3HJTuw(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, aQ6RLhPo8ox, "THEP_BE_TONG");
		}
		void e3ZCDq30iST()
		{
			u6wRLGUBCLD = aQ6RLhPo8ox;
			string text = ((KtjRLwSh0kq != 0) ? (lpERLQW0nuE + " (tiếp)") : lpERLQW0nuE);
			AddText(gQMRL6Z9gfE, gimRLrQt3H3 + W * 0.5, u6wRLGUBCLD - WLtRLX0SK75 * 0.5, text, P94RL0XQL0N, "THEP_NAME", TextAlign.Center, bold: true);
			u6wRLGUBCLD -= WLtRLX0SK75;
			AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_BE_TONG");
			double num15 = gimRLrQt3H3;
			for (int n = 0; n < J4nRL2IAh4W.Length; n++)
			{
				AddText(gQMRL6Z9gfE, num15 + J4nRL2IAh4W[n] * 0.5, u6wRLGUBCLD - cb6RLfYpa5q * 0.5, b6SRLIZogsq[n], xKZRLyP5ZfM, "THEP_GHI_CHU", TextAlign.Center);
				num15 += J4nRL2IAh4W[n];
				if (n < J4nRL2IAh4W.Length - 1)
				{
					AddLine(gQMRL6Z9gfE, num15, u6wRLGUBCLD, num15, u6wRLGUBCLD - cb6RLfYpa5q, "THEP_MANH");
				}
			}
			u6wRLGUBCLD -= cb6RLfYpa5q;
			AddLine(gQMRL6Z9gfE, gimRLrQt3H3, u6wRLGUBCLD, gimRLrQt3H3 + W, u6wRLGUBCLD, "THEP_BE_TONG");
		}
		void fNwCDaMLIVj(double double_2)
		{
			if (aQ6RLhPo8ox - u6wRLGUBCLD + double_2 > CxyRLS35TA6)
			{
				LboCDg5sOLa();
				KtjRLwSh0kq++;
				gimRLrQt3H3 += W + AVyRLW1C0lo;
				e3ZCDq30iST();
			}
		}
	}

	private static void ygRCDxmHFRV(Section2DScene section2DScene_0, Section2DBarScheduleRow section2DBarScheduleRow_0, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		double num = double_6 * 3.35;
		double num2 = double_2 + num;
		double num3 = double_2 + double_4 - num;
		double num4 = 0.5 * (num2 + num3);
		switch (section2DBarScheduleRow_0.ShapeCode)
		{
		case "STIRRUP_RECT":
		{
			double num17 = double_4 * 0.42;
			double num18 = double_5 * 0.54;
			double num19 = Math.Max(1.0, section2DBarScheduleRow_0.DimA_Mm);
			double num20 = Math.Max(1.0, section2DBarScheduleRow_0.DimB_Mm);
			double num21 = Math.Min(num17 / num19, num18 / num20);
			double num22 = Math.Max(double_6 * 1.48, num19 * num21);
			double num23 = Math.Max(double_6 * 1.38, num20 * num21);
			double num24 = double_2 + double_4 * 0.5;
			double num25 = double_3 + double_5 * 0.3;
			double num26 = num24 - num22 * 0.5;
			double num27 = num24 + num22 * 0.5;
			double num28 = num25 + num23;
			double num29 = Math.Max(2.0, Math.Min(num22, num23) * 0.14);
			double num30 = Math.Max(double_6 * 0.42, Math.Min(num22, num23) * 0.32);
			double num31 = 0.70710678;
			double num32 = num27 - num29;
			double num33 = num28 - num29;
			List<Point> list2 = new List<Point>();
			Point val3 = new Point(num32 + num29 * num31, num33 - num29 * num31);
			list2.Add(new Point(val3.X - num30 * num31, val3.Y - num30 * num31));
			EOfCDb1Mxnx(list2, num32, num33, num29, -45.0, 90.0);
			EOfCDb1Mxnx(list2, num26 + num29, num28 - num29, num29, 90.0, 180.0);
			EOfCDb1Mxnx(list2, num26 + num29, num25 + num29, num29, 180.0, 270.0);
			EOfCDb1Mxnx(list2, num27 - num29, num25 + num29, num29, 270.0, 360.0);
			EOfCDb1Mxnx(list2, num32, num33, num29, 0.0, 135.0);
			Point val4 = new Point(num32 - num29 * num31, num33 + num29 * num31);
			list2.Add(new Point(val4.X - num30 * num31, val4.Y - num30 * num31));
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = list2,
				Layer = "THEP_THEP_DAI"
			});
			AddText(section2DScene_0, num24, num25 - double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			AddText(section2DScene_0, num26 - double_6 * 0.4, 0.5 * (num25 + num28), $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
			if (!(section2DBarScheduleRow_0.DimC_Mm <= 0.0))
			{
				AddText(section2DScene_0, num27 + double_6 * 0.4, num28 - num23 * 0.22, $"{section2DBarScheduleRow_0.DimC_Mm:F0}", double_6, "THEP_GHI_CHU");
			}
			break;
		}
		case "U_HOOK_UP":
		case "U_HOOK":
		{
			double num15 = double_3 + double_5 * 0.44;
			double num16 = double_3 + double_5 * 0.84;
			double y3 = 0.5 * (num15 + num16);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num2, num16),
					new Point(num2, num15),
					new Point(num3, num15),
					new Point(num3, num16)
				},
				Layer = "THEP_THEP_CHINH"
			});
			AddText(section2DScene_0, num4, num15 - double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				double value2 = ((section2DBarScheduleRow_0.DimC_Mm <= 0.0) ? section2DBarScheduleRow_0.DimB_Mm : section2DBarScheduleRow_0.DimC_Mm);
				AddText(section2DScene_0, num2 - double_6 * 0.4, y3, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
				AddText(section2DScene_0, num3 + double_6 * 0.4, y3, $"{value2:F0}", double_6, "THEP_GHI_CHU");
			}
			break;
		}
		case "L_BAR":
		{
			double num43 = double_3 + double_5 * 0.44;
			double num44 = double_3 + double_5 * 0.84;
			double y4 = 0.5 * (num43 + num44);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num2, num44),
					new Point(num2, num43),
					new Point(num3, num43)
				},
				Layer = "THEP_THEP_CHINH"
			});
			AddText(section2DScene_0, num4, num43 - double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				AddText(section2DScene_0, num2 - double_6 * 0.4, y4, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
			}
			break;
		}
		default:
		{
			double num36 = double_3 + double_5 * 0.38;
			AddLine(section2DScene_0, num2, num36, num3, num36, "THEP_THEP_CHINH");
			AddText(section2DScene_0, num4, num36 + double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			break;
		}
		case "L_BAR_DOWN":
		{
			double num13 = double_3 + double_5 * 0.56;
			double num14 = double_3 + double_5 * 0.16;
			double y2 = 0.5 * (num14 + num13);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num2, num14),
					new Point(num2, num13),
					new Point(num3, num13)
				},
				Layer = "THEP_THEP_CHINH"
			});
			AddText(section2DScene_0, num4, num13 + double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				AddText(section2DScene_0, num2 - double_6 * 0.4, y2, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
			}
			break;
		}
		case "C_TIE":
		{
			double num7 = double_2 + double_4 * 0.25;
			double num8 = double_2 + double_4 * 0.75;
			double num9 = double_3 + double_5 * 0.44;
			double num10 = Math.Max(2.5, double_5 * 0.1);
			double num11 = Math.Max(double_6 * 0.42, double_5 * 0.21);
			double num12 = 0.70710678;
			List<Point> list = new List<Point>();
			Point val = new Point(num7 - num10 * num12, num9 - num10 * num12);
			list.Add(new Point(val.X + num11 * num12, val.Y - num11 * num12));
			EOfCDb1Mxnx(list, num7, num9, num10, 225.0, 90.0);
			EOfCDb1Mxnx(list, num8, num9, num10, 90.0, -45.0);
			Point val2 = new Point(num8 + num10 * num12, num9 - num10 * num12);
			list.Add(new Point(val2.X - num11 * num12, val2.Y - num11 * num12));
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = list,
				Layer = "THEP_THEP_DAI"
			});
			AddText(section2DScene_0, 0.5 * (num7 + num8), num9 + num10 + double_6 * 0.54, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				AddText(section2DScene_0, num7 - num10 - double_6 * 0.32, num9 - num11 * 0.35, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
				AddText(section2DScene_0, num8 + num10 + double_6 * 0.32, num9 - num11 * 0.35, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU");
			}
			break;
		}
		case "C_TIE_V":
		{
			double num37 = double_2 + double_4 * 0.5;
			double num38 = double_3 + double_5 * 0.22;
			double num39 = double_3 + double_5 * 0.78;
			double num40 = Math.Max(2.5, double_5 * 0.095);
			double num41 = Math.Max(double_6 * 0.42, double_5 * 0.2);
			double num42 = 0.70710678;
			List<Point> list3 = new List<Point>();
			Point val5 = new Point(num37 + num40 * num42, num38 - num40 * num42);
			list3.Add(new Point(val5.X + num41 * num42, val5.Y + num41 * num42));
			EOfCDb1Mxnx(list3, num37, num38, num40, 315.0, 180.0);
			EOfCDb1Mxnx(list3, num37, num39, num40, 180.0, 45.0);
			Point val6 = new Point(num37 + num40 * num42, num39 + num40 * num42);
			list3.Add(new Point(val6.X + num41 * num42, val6.Y - num41 * num42));
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = list3,
				Layer = "THEP_THEP_DAI"
			});
			AddText(section2DScene_0, num37 - num40 - double_6 * 0.42, 0.5 * (num38 + num39), $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				AddText(section2DScene_0, num37 + num40 + num41 * num42 + double_6 * 0.35, num39 - num41 * 0.25, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU");
			}
			break;
		}
		case "PILE_FLARE":
		{
			double num34 = double_3 + double_5 * 0.38;
			double num35 = double_3 + double_5 * 0.8;
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num2, num34),
					new Point(num4, num34),
					new Point(num3, num35)
				},
				Layer = "THEP_THEP_CHINH"
			});
			AddText(section2DScene_0, 0.5 * (num2 + num4), num34 - double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				AddText(section2DScene_0, 0.5 * (num4 + num3), 0.5 * (num34 + num35) + double_6 * 0.48, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			}
			break;
		}
		case "U_HOOK_DOWN":
		{
			double num5 = double_3 + double_5 * 0.56;
			double num6 = double_3 + double_5 * 0.16;
			double y = 0.5 * (num6 + num5);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(num2, num6),
					new Point(num2, num5),
					new Point(num3, num5),
					new Point(num3, num6)
				},
				Layer = "THEP_THEP_CHINH"
			});
			AddText(section2DScene_0, num4, num5 + double_6 * 0.56, $"{section2DBarScheduleRow_0.DimA_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Center);
			if (section2DBarScheduleRow_0.DimB_Mm > 0.0)
			{
				double value = ((!(section2DBarScheduleRow_0.DimC_Mm <= 0.0)) ? section2DBarScheduleRow_0.DimC_Mm : section2DBarScheduleRow_0.DimB_Mm);
				AddText(section2DScene_0, num2 - double_6 * 0.4, y, $"{section2DBarScheduleRow_0.DimB_Mm:F0}", double_6, "THEP_GHI_CHU", TextAlign.Right);
				AddText(section2DScene_0, num3 + double_6 * 0.4, y, $"{value:F0}", double_6, "THEP_GHI_CHU");
			}
			break;
		}
		}
	}

	private static double X9xCDma7pMB(int int_0)
	{
		int num = Math.Max(5, Math.Min(100, int_0));
		double num2 = ((nHNCDK3a2KR <= 0.5) ? 2.0 : nHNCDK3a2KR);
		return (double)num * num2;
	}

	private static double PCcCDjK0gU8(int int_0)
	{
		int num = Math.Max(5, Math.Min(100, int_0));
		double num2 = ((MLyCDE12njA <= 0.5) ? 2.5 : MLyCDE12njA);
		return (double)num * num2;
	}

	private static double VYMCDNo4b5h(int int_0, double double_2)
	{
		return X9xCDma7pMB(int_0);
	}

	private static List<double> H6RCDcAfPXr(double double_2, double double_3, int int_0)
	{
		List<double> list = new List<double>();
		int_0 = Math.Max(1, int_0);
		if (int_0 == 1 || !(Math.Abs(double_3 - double_2) >= 0.001))
		{
			list.Add(0.5 * (double_2 + double_3));
			return list;
		}
		for (int i = 0; i < int_0; i++)
		{
			double num = (double)i / (double)(int_0 - 1);
			list.Add(double_2 + (double_3 - double_2) * num);
		}
		return list;
	}

	private static List<double> QJgCDT1avQs(double double_2, double double_3, int int_0, List<double> list_0)
	{
		List<double> list = new List<double>();
		if (int_0 > 0)
		{
			if (list_0 == null || list_0.Count < 2 || int_0 > list_0.Count)
			{
				switch (int_0)
				{
				default:
					return H6RCDcAfPXr(double_2, double_3, int_0);
				case 1:
					list.Add(0.5 * (double_2 + double_3));
					return list;
				case 2:
					list.Add(double_2);
					list.Add(double_3);
					return list;
				}
			}
			List<double> list2 = new List<double>(list_0);
			list2.Sort();
			int count = list2.Count;
			double item = 0.5 * (list2[0] + list2[count - 1]);
			int num = int_0 / 2;
			for (int i = 0; i < num; i++)
			{
				list.Add(list2[i]);
				list.Add(list2[count - 1 - i]);
			}
			if (int_0 % 2 == 1)
			{
				list.Add(item);
			}
			list.Sort();
			return list;
		}
		return list;
	}

	private static void AddLine(Section2DScene sc, double x1, double y1, double x2, double y2, string layer, bool dashed = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		sc.Lines.Add(new Section2DLineSegment
		{
			A = new Point(x1, y1),
			B = new Point(x2, y2),
			Layer = layer,
			Dashed = dashed
		});
	}

	private static void p2WCD3HJTuw(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(double_2, double_3),
				new Point(double_4, double_3),
				new Point(double_4, double_5),
				new Point(double_2, double_5),
				new Point(double_2, double_3)
			},
			Layer = string_0
		});
	}

	private static void THvCDZwNgSy(Section2DScene section2DScene_0, double double_2, double double_3, double double_4)
	{
		AddLine(section2DScene_0, double_2, double_4, double_3, double_4, "THEP_THEP_DAI");
	}

	private static void snRCDPgQMnr(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, int int_0, bool bool_0, bool bool_1)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(7.0, Math.Min(double_6, Math.Min(double_4 - double_2, double_5 - double_3) * 0.25));
		double val = Math.Max(48.0, 6.5 * (double)Math.Max(6, int_0));
		double val2 = Math.Min(double_4 - double_2, double_5 - double_3) * 0.34;
		double num2 = Math.Max(26.0, Math.Min(val, val2));
		double num3 = 0.70710678;
		List<Point> list = new List<Point>();
		if (bool_0)
		{
			double num4 = double_4 - num;
			double num5 = double_5 - num;
			Point val3 = new Point(num4 + num * num3, num5 - num * num3);
			list.Add(new Point(val3.X - num2 * num3, val3.Y - num2 * num3));
			EOfCDb1Mxnx(list, num4, num5, num, -45.0, 90.0);
			EOfCDb1Mxnx(list, double_2 + num, double_5 - num, num, 90.0, 180.0);
			EOfCDb1Mxnx(list, double_2 + num, double_3 + num, num, 180.0, 270.0);
			EOfCDb1Mxnx(list, double_4 - num, double_3 + num, num, 270.0, 360.0);
			EOfCDb1Mxnx(list, num4, num5, num, 0.0, 135.0);
			Point val4 = new Point(num4 - num * num3, num5 + num * num3);
			list.Add(new Point(val4.X - num2 * num3, val4.Y - num2 * num3));
		}
		else if (bool_1)
		{
			double num6 = double_2 + num;
			double num7 = double_5 - num;
			Point val5 = new Point(num6 - num * num3, num7 - num * num3);
			list.Add(new Point(val5.X + num2 * num3, val5.Y - num2 * num3));
			EOfCDb1Mxnx(list, num6, num7, num, 225.0, 90.0);
			EOfCDb1Mxnx(list, double_4 - num, double_5 - num, num, 90.0, 0.0);
			EOfCDb1Mxnx(list, double_4 - num, double_3 + num, num, 0.0, -90.0);
			EOfCDb1Mxnx(list, double_2 + num, double_3 + num, num, -90.0, -180.0);
			EOfCDb1Mxnx(list, num6, num7, num, 180.0, 45.0);
			Point val6 = new Point(num6 + num * num3, num7 + num * num3);
			list.Add(new Point(val6.X + num2 * num3, val6.Y - num2 * num3));
		}
		else
		{
			EOfCDb1Mxnx(list, double_2 + num, double_3 + num, num, 180.0, 270.0);
			EOfCDb1Mxnx(list, double_4 - num, double_3 + num, num, 270.0, 360.0);
			EOfCDb1Mxnx(list, double_4 - num, double_5 - num, num, 0.0, 90.0);
			EOfCDb1Mxnx(list, double_2 + num, double_5 - num, num, 90.0, 180.0);
			if (list.Count > 0)
			{
				list.Add(list[0]);
			}
		}
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = list,
			Layer = "THEP_THEP_DAI"
		});
	}

	private static void rGmCDR3YGPm(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, int int_0)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		double num = double_8 + double_9;
		double num2 = Math.Max(38.0, 5.8 * (double)Math.Max(6, int_0));
		double num3 = 0.70710678;
		List<Point> list = new List<Point>();
		Point val = new Point(double_6 + num * num3, double_5 - num * num3);
		list.Add(new Point(val.X - num2 * num3, val.Y - num2 * num3));
		EOfCDb1Mxnx(list, double_6, double_5, num, -45.0, 135.0);
		EOfCDb1Mxnx(list, double_2, double_7, num, 135.0, 225.0);
		EOfCDb1Mxnx(list, double_6, double_3, num, 225.0, 315.0);
		EOfCDb1Mxnx(list, double_4, double_7, num, -45.0, 45.0);
		EOfCDb1Mxnx(list, double_6, double_5, num, 45.0, 135.0);
		Point val2 = new Point(double_6 - num * num3, double_5 + num * num3);
		list.Add(new Point(val2.X - num2 * num3, val2.Y - num2 * num3));
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = list,
			Layer = "THEP_THEP_DAI"
		});
	}

	private static void gkJCDJB7csT(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, int int_0)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		double num = double_5 + double_6;
		double num2 = Math.Max(30.0, Math.Min((double_4 - double_3) * 0.25, 5.2 * (double)Math.Max(6, int_0)));
		double num3 = 0.70710678;
		List<Point> list = new List<Point>();
		Point val = new Point(double_2 + num * num3, double_3 - num * num3);
		list.Add(new Point(val.X + num2 * num3, val.Y + num2 * num3));
		EOfCDb1Mxnx(list, double_2, double_3, num, 315.0, 180.0);
		EOfCDb1Mxnx(list, double_2, double_4, num, 180.0, 45.0);
		Point val2 = new Point(double_2 + num * num3, double_4 + num * num3);
		list.Add(new Point(val2.X + num2 * num3, val2.Y - num2 * num3));
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = list,
			Layer = "THEP_THEP_DAI"
		});
	}

	private static void XHyCDDtAFk3(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, int int_0)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		double num = double_5 + double_6;
		double num2 = Math.Max(30.0, Math.Min((double_3 - double_2) * 0.24, 5.2 * (double)Math.Max(6, int_0)));
		double num3 = 0.70710678;
		List<Point> list = new List<Point>();
		Point val = new Point(double_2 - num * num3, double_4 - num * num3);
		list.Add(new Point(val.X + num2 * num3, val.Y - num2 * num3));
		EOfCDb1Mxnx(list, double_2, double_4, num, 225.0, 90.0);
		EOfCDb1Mxnx(list, double_3, double_4, num, 90.0, -45.0);
		Point val2 = new Point(double_3 + num * num3, double_4 - num * num3);
		list.Add(new Point(val2.X - num2 * num3, val2.Y - num2 * num3));
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = list,
			Layer = "THEP_THEP_DAI"
		});
	}

	private static void EOfCDb1Mxnx(List<Point> list_0, double double_2, double double_3, double double_4, double double_5, double double_6)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int num = 6;
		for (int i = 0; i <= num; i++)
		{
			double num2 = (double)i / (double)num;
			double num3 = (double_5 + (double_6 - double_5) * num2) * Math.PI / 180.0;
			list_0.Add(new Point(double_2 + double_4 * Math.Cos(num3), double_3 + double_4 * Math.Sin(num3)));
		}
	}

	public static List<Section2DStirrupShape> AATCDvWu2m1(Section2DElementItem section2DElementItem_0)
	{
		List<Section2DStirrupShape> list = new List<Section2DStirrupShape>();
		if (section2DElementItem_0 != null)
		{
			Section2DPresentationSpec section2DPresentationSpec_ = new Section2DPresentationSpec();
			Section2DScene aEXX97CBJkqOyUKQTaV10 = new Section2DScene();
			double num = nHNCDK3a2KR;
			double mLyCDE12njA = MLyCDE12njA;
			try
			{
				if (section2DElementItem_0.Category != Section2DCategory.Beam)
				{
					if (section2DElementItem_0.Category == Section2DCategory.Column)
					{
						S3pCDsq6uAJ(aEXX97CBJkqOyUKQTaV10, section2DElementItem_0, section2DPresentationSpec_);
					}
				}
				else
				{
					pLJD12RLmV9yWPW4fYs0 pLJD12RLmV9yWPW4fYs1 = wtsCJFWi3KT(section2DElementItem_0, section2DPresentationSpec_)[0];
					rJvCJAqgWKJ(aEXX97CBJkqOyUKQTaV10, section2DElementItem_0, section2DPresentationSpec_, pLJD12RLmV9yWPW4fYs1.TopAdd, pLJD12RLmV9yWPW4fYs1.guXRLj2tEDh, pLJD12RLmV9yWPW4fYs1.StirrupSpacing, bool_0: true);
				}
			}
			finally
			{
				nHNCDK3a2KR = num;
				MLyCDE12njA = mLyCDE12njA;
			}
			list.AddRange(aEXX97CBJkqOyUKQTaV10.TieRecords);
			return list;
		}
		return list;
	}

	public static bool aakCDBRMkS5(Section2DRebarSpec section2DRebarSpec_0)
	{
		if (section2DRebarSpec_0 == null)
		{
			return false;
		}
		if (Math.Max(4, 2 * (Math.Max(2, section2DRebarSpec_0.ColBarsX) + Math.Max(2, section2DRebarSpec_0.ColBarsY)) - 4) <= 4)
		{
			return false;
		}
		return section2DRebarSpec_0.ColSideDia != section2DRebarSpec_0.ColCornerDia;
	}

	[Obsolete("Khong con tu sinh dai long trong mac dinh - nguoi dung tu pick tren Canvas")]
	public static List<CustomStirrupLink> iK4CDGQq8f1(Section2DElementItem section2DElementItem_0, Section2DSubViewMode section2DSubViewMode_0)
	{
		List<CustomStirrupLink> list = new List<CustomStirrupLink>();
		if (section2DElementItem_0 == null || section2DElementItem_0.Category != Section2DCategory.Beam)
		{
			return list;
		}
		Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
		double num = Math.Max(150.0, section2DElementItem_0.WidthMm);
		double num2 = Math.Max(200.0, section2DElementItem_0.HeightMm);
		double num3 = Math.Max(15.0, Math.Min(num * 0.25, section2DRebarSpec.CoverMm));
		double num4 = num * 0.5;
		double num5 = num2 * 0.5;
		double num6 = Math.Max(3.0, (double)section2DRebarSpec.BeamStirrupDia * 0.5);
		double num7 = Math.Max(7.5, (double)section2DRebarSpec.BeamTopMainDia * 0.52);
		double num8 = Math.Max(7.5, (double)section2DRebarSpec.BeamBotMainDia * 0.52);
		double num9 = 0.0 - num4 + num3;
		double num10 = num4 - num3;
		double num11 = 0.0 - num5 + num3;
		double num12 = num5 - num3;
		double num13 = num6 + num7;
		double num14 = num6 + num8;
		double num15 = num12 - num13;
		double num16 = num11 + num14;
		int num17 = Math.Max(2, section2DRebarSpec.BeamTopMainCount);
		if (section2DRebarSpec.BeamStirrupLegs < 4 || num17 >= 4)
		{
			if (section2DRebarSpec.BeamStirrupLegs == 3 && num17 < 3)
			{
				num17 = 3;
			}
		}
		else
		{
			num17 = 4;
		}
		List<double> list2 = H6RCDcAfPXr(num9 + num13, num10 - num13, num17);
		if (section2DRebarSpec.BeamStirrupLegs != 3 || list2.Count < 3)
		{
			if (section2DRebarSpec.BeamStirrupLegs != 4 || list2.Count < 4)
			{
				if (section2DRebarSpec.BeamStirrupLegs >= 6 && list2.Count >= 6)
				{
					list.Add(new CustomStirrupLink
					{
						LinkType = "BOX",
						X0 = list2[1],
						Y0 = num15,
						X1 = list2[2],
						Y1 = num15,
						R0 = num7,
						R1 = num7
					});
					list.Add(new CustomStirrupLink
					{
						LinkType = "BOX",
						X0 = list2[list2.Count - 3],
						Y0 = num15,
						X1 = list2[list2.Count - 2],
						Y1 = num15,
						R0 = num7,
						R1 = num7
					});
				}
			}
			else
			{
				list.Add(new CustomStirrupLink
				{
					LinkType = "BOX",
					X0 = list2[1],
					Y0 = num15,
					X1 = list2[list2.Count - 2],
					Y1 = num15,
					R0 = num7,
					R1 = num7
				});
			}
		}
		else
		{
			double num18 = list2[list2.Count / 2];
			list.Add(new CustomStirrupLink
			{
				LinkType = "CTIE_V",
				X0 = num18,
				Y0 = num16,
				X1 = num18,
				Y1 = num15,
				R0 = num8,
				R1 = num7
			});
		}
		if (section2DRebarSpec.BeamSideBarPairs > 0)
		{
			double num19 = 26.0;
			int num20 = ((section2DSubViewMode_0 == Section2DSubViewMode.Section11) ? section2DRebarSpec.BeamTopAddLeftCount : ((section2DSubViewMode_0 == Section2DSubViewMode.Section33) ? section2DRebarSpec.BeamTopAddRightCount : 0));
			double num21 = Math.Max(7.5, (double)section2DRebarSpec.BeamTopAddDia * 0.52);
			double num22 = num15 - num7 - num19 - num21;
			int num23 = ((section2DSubViewMode_0 == Section2DSubViewMode.Section22) ? section2DRebarSpec.BeamBotAddMidCount : 0);
			double num24 = Math.Max(7.5, (double)section2DRebarSpec.BeamBotAddDia * 0.52);
			double num25 = num16 + num8 + num19 + num24;
			double num26 = Math.Max(6.2, (double)section2DRebarSpec.BeamSideBarDia * 0.5);
			double num27 = ((num20 <= 0) ? num15 : num22);
			double num28 = ((num23 <= 0) ? num16 : num25);
			double x = num9 + num6 + num26;
			double x2 = num10 - num6 - num26;
			for (int i = 1; i <= section2DRebarSpec.BeamSideBarPairs; i++)
			{
				double num29 = (double)i / (double)(section2DRebarSpec.BeamSideBarPairs + 1);
				double num30 = num28 + (num27 - num28) * num29;
				list.Add(new CustomStirrupLink
				{
					LinkType = "CTIE_H",
					X0 = x,
					Y0 = num30,
					X1 = x2,
					Y1 = num30,
					R0 = num26,
					R1 = num26
				});
			}
		}
		return list;
	}

	private static Section2DBarPoint bkpCDh6Pa69(Section2DScene section2DScene_0, int int_0, double double_2, double double_3)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (section2DScene_0?.BarNodes == null || section2DScene_0.BarNodes.Count == 0)
		{
			return null;
		}
		Section2DBarPoint section2DBarPoint = null;
		double num = 28.0;
		foreach (Section2DBarPoint barNode in section2DScene_0.BarNodes)
		{
			Point center = barNode.Center;
			double num2 = center.X - double_2;
			center = barNode.Center;
			double num3 = center.Y - double_3;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 < num)
			{
				num = num4;
				section2DBarPoint = barNode;
			}
		}
		if (section2DBarPoint != null)
		{
			return section2DBarPoint;
		}
		return null;
	}

	private static void tEgCDwO34YA(Section2DScene section2DScene_0, Section2DRebarSpec section2DRebarSpec_0, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, List<double> list_0, List<double> list_1, List<double> list_2, double double_8, double double_9, double double_10, double double_11, double double_12, int int_0)
	{
		if (section2DRebarSpec_0 == null)
		{
			return;
		}
		if (section2DRebarSpec_0.CustomStirrupLinks == null || section2DRebarSpec_0.CustomStirrupLinks.Count <= 0)
		{
			if (section2DRebarSpec_0.UseCustomPickedStirrups)
			{
				return;
			}
			double num = 0.5 * (double_10 + double_11) + double_12;
			if (section2DRebarSpec_0.BeamStirrupLegs != 3 || list_0 == null || list_0.Count < 3)
			{
				if (section2DRebarSpec_0.BeamStirrupLegs != 4 || list_0 == null || list_0.Count < 4)
				{
					if (section2DRebarSpec_0.BeamStirrupLegs >= 6 && list_0 != null && list_0.Count >= 6)
					{
						double num2 = Math.Max(double_2, list_0[1] - num);
						double num3 = Math.Min(double_4, list_0[2] + num);
						if (!(num3 - num2 <= 18.0))
						{
							snRCDPgQMnr(section2DScene_0, num2, double_3, num3, double_5, num, int_0, bool_0: false, bool_1: true);
							section2DScene_0.TieRecords.Add(new Section2DStirrupShape
							{
								Kind = "BOX",
								A = num3 - num2,
								B = double_5 - double_3,
								Dia = int_0,
								Px = num3,
								Py = 0.5 * (double_3 + double_5)
							});
						}
						double num4 = Math.Max(double_2, list_0[list_0.Count - 3] - num);
						double num5 = Math.Min(double_4, list_0[list_0.Count - 2] + num);
						if (num5 - num4 > 18.0)
						{
							snRCDPgQMnr(section2DScene_0, num4, double_3, num5, double_5, num, int_0, bool_0: true, bool_1: false);
							section2DScene_0.TieRecords.Add(new Section2DStirrupShape
							{
								Kind = "BOX",
								A = num5 - num4,
								B = double_5 - double_3,
								Dia = int_0,
								Px = num5,
								Py = 0.5 * (double_3 + double_5)
							});
						}
					}
				}
				else
				{
					double num6 = Math.Max(double_2, list_0[1] - num);
					double num7 = Math.Min(double_4, list_0[list_0.Count - 2] + num);
					if (num7 - num6 > 18.0 && double_5 - double_3 > 18.0)
					{
						snRCDPgQMnr(section2DScene_0, num6, double_3, num7, double_5, num, int_0, bool_0: false, bool_1: true);
						section2DScene_0.TieRecords.Add(new Section2DStirrupShape
						{
							Kind = "BOX",
							A = num7 - num6,
							B = double_5 - double_3,
							Dia = int_0,
							Px = num7,
							Py = 0.5 * (double_3 + double_5)
						});
					}
				}
			}
			else
			{
				double num8 = list_0[list_0.Count / 2];
				double num9 = 0.5 * (double_10 + double_11);
				gkJCDJB7csT(section2DScene_0, num8, double_6, double_7, num9, double_12, int_0);
				section2DScene_0.TieRecords.Add(new Section2DStirrupShape
				{
					Kind = "CTIE_V",
					A = double_7 - double_6 + 2.0 * (num9 + double_12),
					Dia = int_0,
					Px = num8 - (num9 + double_12),
					Py = 0.5 * (double_6 + double_7)
				});
			}
			if (list_2 == null || list_2.Count <= 0)
			{
				return;
			}
			double val = Math.Max(6.2, (double)section2DRebarSpec_0.BeamSideBarDia * 0.5);
			double val2 = Math.Max(3.0, Math.Min(double_8 - double_2, double_4 - double_9) - double_12);
			double num10 = Math.Min(val, val2);
			double px = double_8 + 0.62 * (double_9 - double_8);
			{
				foreach (double item in list_2)
				{
					XHyCDDtAFk3(section2DScene_0, double_8, double_9, item, num10, double_12, int_0);
					section2DScene_0.TieRecords.Add(new Section2DStirrupShape
					{
						Kind = "CTIE_H",
						A = double_9 - double_8 + 2.0 * (num10 + double_12),
						Dia = int_0,
						Px = px,
						Py = item + num10 + double_12
					});
				}
				return;
			}
		}
		mAUCD6GwOeG(section2DScene_0, section2DRebarSpec_0, double_2, double_3, double_4, double_5, double_6, double_7, Math.Max(double_10, double_11), double_12, int_0);
	}

	private static void dKhCDQhDWFd(Section2DScene section2DScene_0, Section2DRebarSpec section2DRebarSpec_0, double double_2, double double_3, double double_4, double double_5, List<double> list_0, List<double> list_1, double double_6, double double_7, int int_0)
	{
		if (section2DRebarSpec_0 == null)
		{
			return;
		}
		if (section2DRebarSpec_0.CustomStirrupLinks == null || section2DRebarSpec_0.CustomStirrupLinks.Count <= 0)
		{
			if (section2DRebarSpec_0.UseCustomPickedStirrups || section2DRebarSpec_0.ColTiePattern == ColumnTiePattern.SingleBox)
			{
				return;
			}
			double num = double_6 + double_7;
			if (section2DRebarSpec_0.ColTiePattern != ColumnTiePattern.BoxWithDiamond || list_0.Count < 3 || list_1.Count < 3)
			{
				if (section2DRebarSpec_0.ColTiePattern != ColumnTiePattern.BoxWithCrossTies)
				{
					if (section2DRebarSpec_0.ColTiePattern != ColumnTiePattern.DoubleBox)
					{
						return;
					}
					if (list_0.Count >= 4)
					{
						double num2 = Math.Max(double_2, list_0[1] - num);
						double num3 = Math.Min(double_4, list_0[list_0.Count - 2] + num);
						if (num3 - num2 > 18.0)
						{
							snRCDPgQMnr(section2DScene_0, num2, double_3, num3, double_5, num, int_0, bool_0: false, bool_1: true);
							section2DScene_0.TieRecords.Add(new Section2DStirrupShape
							{
								Kind = "BOX",
								A = num3 - num2,
								B = double_5 - double_3,
								Dia = int_0,
								Px = num3,
								Py = 0.5 * (double_3 + double_5)
							});
						}
					}
					if (list_1.Count >= 4)
					{
						double num4 = Math.Max(double_3, list_1[1] - num);
						double num5 = Math.Min(double_5, list_1[list_1.Count - 2] + num);
						if (num5 - num4 > 18.0)
						{
							snRCDPgQMnr(section2DScene_0, double_2, num4, double_4, num5, num, int_0, bool_0: true, bool_1: false);
							section2DScene_0.TieRecords.Add(new Section2DStirrupShape
							{
								Kind = "BOX",
								A = double_4 - double_2,
								B = num5 - num4,
								Dia = int_0,
								Px = double_4,
								Py = num5
							});
						}
					}
				}
				else
				{
					for (int i = 1; i < list_0.Count - 1; i++)
					{
						double num6 = list_0[i];
						gkJCDJB7csT(section2DScene_0, num6, list_1[0], list_1[list_1.Count - 1], double_6, double_7, int_0);
						section2DScene_0.TieRecords.Add(new Section2DStirrupShape
						{
							Kind = "CTIE_V",
							A = list_1[list_1.Count - 1] - list_1[0] + 2.0 * num,
							Dia = int_0,
							Px = num6 - num,
							Py = 0.5 * (list_1[0] + list_1[list_1.Count - 1])
						});
					}
					for (int j = 1; j < list_1.Count - 1; j++)
					{
						double num7 = list_1[j];
						XHyCDDtAFk3(section2DScene_0, list_0[0], list_0[list_0.Count - 1], num7, double_6, double_7, int_0);
						section2DScene_0.TieRecords.Add(new Section2DStirrupShape
						{
							Kind = "CTIE_H",
							A = list_0[list_0.Count - 1] - list_0[0] + 2.0 * num,
							Dia = int_0,
							Px = list_0[0] + 0.62 * (list_0[list_0.Count - 1] - list_0[0]),
							Py = num7 + num
						});
					}
				}
			}
			else
			{
				double num8 = list_0[0];
				double num9 = list_0[list_0.Count - 1];
				double num10 = list_1[0];
				double num11 = list_1[list_1.Count - 1];
				double num12 = list_0[list_0.Count / 2];
				double num13 = list_1[list_1.Count / 2];
				rGmCDR3YGPm(section2DScene_0, num8, num10, num9, num11, num12, num13, double_6, double_7, int_0);
				double num14 = Math.Sqrt(Math.Pow(num12 - num8, 2.0) + Math.Pow(num13 - num10, 2.0)) + 2.0 * num;
				section2DScene_0.TieRecords.Add(new Section2DStirrupShape
				{
					Kind = "BOX",
					A = num14,
					B = num14,
					Dia = int_0,
					Px = 0.5 * (num12 + num9),
					Py = 0.5 * (num13 + num11)
				});
			}
		}
		else
		{
			mAUCD6GwOeG(section2DScene_0, section2DRebarSpec_0, double_2, double_3, double_4, double_5, list_1[0], list_1[list_1.Count - 1], double_6, double_7, int_0);
		}
	}

	private static void mAUCD6GwOeG(Section2DScene section2DScene_0, Section2DRebarSpec section2DRebarSpec_0, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, int int_0)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		if (section2DRebarSpec_0?.CustomStirrupLinks == null || section2DRebarSpec_0.CustomStirrupLinks.Count == 0)
		{
			return;
		}
		for (int i = 0; i < section2DRebarSpec_0.CustomStirrupLinks.Count; i++)
		{
			CustomStirrupLink customStirrupLink = section2DRebarSpec_0.CustomStirrupLinks[i];
			if (customStirrupLink == null)
			{
				continue;
			}
			Section2DBarPoint section2DBarPoint = bkpCDh6Pa69(section2DScene_0, customStirrupLink.StartBarIndex, customStirrupLink.X0, customStirrupLink.Y0);
			Section2DBarPoint section2DBarPoint2 = bkpCDh6Pa69(section2DScene_0, customStirrupLink.EndBarIndex, customStirrupLink.X1, customStirrupLink.Y1);
			Point center;
			double num;
			if (section2DBarPoint != null)
			{
				center = section2DBarPoint.Center;
				num = center.X;
			}
			else
			{
				num = customStirrupLink.X0;
			}
			double num2 = num;
			double num3;
			if (section2DBarPoint == null)
			{
				num3 = customStirrupLink.Y0;
			}
			else
			{
				center = section2DBarPoint.Center;
				num3 = center.Y;
			}
			double num4 = num3;
			double num5 = section2DBarPoint?.Radius ?? ((customStirrupLink.R0 <= 1.0) ? double_8 : customStirrupLink.R0);
			double num6;
			if (section2DBarPoint2 == null)
			{
				num6 = customStirrupLink.X1;
			}
			else
			{
				center = section2DBarPoint2.Center;
				num6 = center.X;
			}
			double num7 = num6;
			double num8;
			if (section2DBarPoint2 == null)
			{
				num8 = customStirrupLink.Y1;
			}
			else
			{
				center = section2DBarPoint2.Center;
				num8 = center.Y;
			}
			double num9 = num8;
			double num10 = section2DBarPoint2?.Radius ?? ((!(customStirrupLink.R1 <= 1.0)) ? customStirrupLink.R1 : double_8);
			double num11 = Math.Min(num2, num7);
			double num12 = Math.Max(num2, num7);
			double num13 = Math.Min(num4, num9);
			double num14 = Math.Max(num4, num9);
			double num15 = 0.5 * (num5 + num10);
			if (string.Equals(customStirrupLink.LinkType, "CTIE_V", StringComparison.OrdinalIgnoreCase))
			{
				double num16 = 0.5 * (num2 + num7);
				double num17 = ((Math.Abs(num14 - num13) <= 20.0) ? (double_3 + double_9 + num15) : num13);
				double num18 = ((Math.Abs(num14 - num13) <= 20.0) ? (double_5 - double_9 - num15) : num14);
				double val = Math.Max(3.0, Math.Min(num17 - double_3, double_5 - num18) - double_9);
				double num19 = Math.Min(num15, val);
				gkJCDJB7csT(section2DScene_0, num16, num17, num18, num19, double_9, int_0);
				section2DScene_0.TieRecords.Add(new Section2DStirrupShape
				{
					Kind = "CTIE_V",
					A = num18 - num17 + 2.0 * (num19 + double_9),
					Dia = int_0,
					Px = num16 - (num19 + double_9),
					Py = 0.5 * (num17 + num18)
				});
				continue;
			}
			if (string.Equals(customStirrupLink.LinkType, "CTIE_H", StringComparison.OrdinalIgnoreCase))
			{
				double num20 = 0.5 * (num4 + num9);
				double num21 = ((!(Math.Abs(num12 - num11) <= 20.0)) ? num11 : (double_2 + double_9 + num15));
				double num22 = ((Math.Abs(num12 - num11) <= 20.0) ? (double_4 - double_9 - num15) : num12);
				double val2 = Math.Max(3.0, Math.Min(num21 - double_2, double_4 - num22) - double_9);
				double num23 = Math.Min(num15, val2);
				XHyCDDtAFk3(section2DScene_0, num21, num22, num20, num23, double_9, int_0);
				double px = num21 + 0.62 * (num22 - num21);
				double py = num20 + num23 + double_9;
				section2DScene_0.TieRecords.Add(new Section2DStirrupShape
				{
					Kind = "CTIE_H",
					A = num22 - num21 + 2.0 * (num23 + double_9),
					Dia = int_0,
					Px = px,
					Py = py
				});
				continue;
			}
			double num24 = num5 + double_9;
			double num25 = num10 + double_9;
			double double_10 = 0.5 * (num24 + num25);
			double num26 = ((!(Math.Abs(num12 - num11) <= 15.0)) ? Math.Max(double_2, num11 - num24) : double_2);
			double num27 = ((!(Math.Abs(num12 - num11) <= 15.0)) ? Math.Min(double_4, num12 + num25) : double_4);
			double num28 = ((Math.Abs(num14 - num13) <= 40.0) ? double_3 : Math.Max(double_3, num13 - num24));
			double num29 = ((!(Math.Abs(num14 - num13) <= 40.0)) ? Math.Min(double_5, num14 + num25) : double_5);
			if (num27 - num26 > 18.0 && num29 - num28 > 18.0)
			{
				bool flag = i % 2 == 1;
				snRCDPgQMnr(section2DScene_0, num26, num28, num27, num29, double_10, int_0, flag, !flag);
				section2DScene_0.TieRecords.Add(new Section2DStirrupShape
				{
					Kind = "BOX",
					A = num27 - num26,
					B = num29 - num28,
					Dia = int_0,
					Px = num27,
					Py = 0.5 * (num28 + num29)
				});
			}
		}
	}

	private static void VcDCDr8xm56(Section2DScene section2DScene_0, double double_2, double double_3, double double_4)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		double radius = Math.Max(4.0, double_4);
		section2DScene_0.Circles.Add(new Section2DCircle
		{
			Center = new Point(double_2, double_3),
			Radius = radius,
			Layer = "THEP_THEP_CHINH",
			Filled = true
		});
		section2DScene_0.BarNodes.Add(new Section2DBarPoint
		{
			Index = section2DScene_0.BarNodes.Count,
			Center = new Point(double_2, double_3),
			LocalCenter = new Point(double_2, double_3),
			Radius = radius
		});
	}

	private static void AddText(Section2DScene sc, double x, double y, string text, double height, string layer, TextAlign align = TextAlign.Left, bool bold = false, double angleDeg = 0.0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrWhiteSpace(text))
		{
			sc.Texts.Add(new Section2DText
			{
				Pos = new Point(x, y),
				Text = text,
				Height = height,
				Layer = layer,
				Align = align,
				Bold = bold,
				AngleDeg = angleDeg
			});
		}
	}

	private static void U15CDXRt07L(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		section2DScene_0.Dims.Add(new Section2DDimension
		{
			P1 = new Point(double_2, double_3),
			P2 = new Point(double_4, double_5),
			LinePos = new Point(0.5 * (double_2 + double_4), double_6),
			Vertical = false,
			TextOverride = string_0
		});
	}

	private static void LLTCD03wNj9(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		section2DScene_0.Dims.Add(new Section2DDimension
		{
			P1 = new Point(double_2, double_3),
			P2 = new Point(double_4, double_5),
			LinePos = new Point(double_6, 0.5 * (double_3 + double_5)),
			Vertical = true,
			TextOverride = string_0
		});
	}

	private static void IxLCD2BQ49n(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, string string_0, string string_1, double double_6)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(double_6 * 1.5, (double)(string_0?.Length ?? 4) * double_6 * 0.48);
		double val = Math.Max(double_6 * 2.2, num + double_6 * 0.5);
		double num2 = Math.Max(double_4, val);
		double val2 = double_3 - num2;
		double num3 = double_6 * 0.65;
		AddLine(section2DScene_0, Math.Min(double_2, val2), double_5, double_3, double_5, "THEP_DIM");
		double x = double_3 - (num * 0.5 + double_6 * 0.25);
		AddText(section2DScene_0, x, double_5 + double_6 * 0.78, string_0, double_6, "THEP_GHI_CHU", TextAlign.Center);
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			double num4 = double_3 + num3;
			section2DScene_0.Circles.Add(new Section2DCircle
			{
				Center = new Point(num4, double_5),
				Radius = num3,
				Layer = "THEP_GHI_CHU",
				Filled = false
			});
			AddText(section2DScene_0, num4, double_5, string_1, double_6, "THEP_GHI_CHU", TextAlign.Center);
		}
	}

	private static void LWLCDfwYtdW(Section2DScene section2DScene_0, List<double> list_0, double double_2, double double_3, double double_4, double double_5, string string_0, string string_1, double double_6, double double_7 = 0.0)
	{
		if (list_0 == null || list_0.Count == 0 || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = ((double_3 < double_2) ? (-1.0) : 1.0);
		foreach (double item in list_0)
		{
			AddLine(section2DScene_0, item - 5.0, double_2 - 5.0, item + 5.0, double_2 + 5.0, "THEP_DIM");
			if (double_7 <= 0.5)
			{
				AddLine(section2DScene_0, item, double_2, item, double_3, "THEP_DIM");
				if (item < num)
				{
					num = item;
				}
				continue;
			}
			double num3 = ((item <= 1.0) ? double_7 : (0.0 - double_7));
			double num4 = item + num3;
			double num5 = double_2 + num2 * double_7;
			AddLine(section2DScene_0, item, double_2, num4, num5, "THEP_DIM");
			AddLine(section2DScene_0, num4, num5, num4, double_3, "THEP_DIM");
			if (num4 < num)
			{
				num = num4;
			}
		}
		IxLCD2BQ49n(section2DScene_0, num, double_4, double_5, double_3, string_0, string_1, double_6);
	}

	private static void QwTCDIOdi4a(List<RCpcnwRLN60wJIscwAOx> list_0, double double_2, double double_3, double double_4)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		list_0.Sort((RCpcnwRLN60wJIscwAOx a, RCpcnwRLN60wJIscwAOx b) => b.U3ZRLckoS4n.CompareTo(a.U3ZRLckoS4n));
		list_0[0].SXRRL3mjROH = Math.Min(list_0[0].U3ZRLckoS4n, double_2);
		for (int num = 1; num < list_0.Count; num++)
		{
			list_0[num].SXRRL3mjROH = Math.Min(list_0[num].U3ZRLckoS4n, list_0[num - 1].SXRRL3mjROH - double_4);
		}
		double num2 = double_3 - list_0[list_0.Count - 1].SXRRL3mjROH;
		if (!(num2 > 0.0))
		{
			return;
		}
		double val = Math.Max(0.0, double_2 - list_0[0].SXRRL3mjROH);
		double num3 = Math.Min(num2, val);
		if (!(num3 > 0.0))
		{
			return;
		}
		foreach (RCpcnwRLN60wJIscwAOx item in list_0)
		{
			item.SXRRL3mjROH += num3;
		}
	}

	private static void TQQCDyqbrAP(Section2DScene section2DScene_0, List<double> list_0, double double_2, double double_3, double double_4, double double_5, string string_0, string string_1, double double_6)
	{
		if (list_0 == null || list_0.Count == 0 || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		double num = list_0[0];
		foreach (double item in list_0)
		{
			if (!(item >= num))
			{
				num = item;
			}
			AddLine(section2DScene_0, item - 5.5, double_2 - 5.5, item + 5.5, double_2 + 5.5, "THEP_DIM");
		}
		double num2 = double_3 - double_4;
		if (Math.Abs(double_5 - double_2) <= 1.0)
		{
			IxLCD2BQ49n(section2DScene_0, num, double_3, double_4, double_5, string_0, string_1, double_6);
			return;
		}
		double num3 = num2 - 18.0;
		AddLine(section2DScene_0, num, double_2, num3, double_2, "THEP_DIM");
		AddLine(section2DScene_0, num3, double_2, num2, double_5, "THEP_DIM");
		IxLCD2BQ49n(section2DScene_0, num2, double_3, double_4, double_5, string_0, string_1, double_6);
	}

	private static void srXCDS5RXSw(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0, string string_1, double double_7)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (!(Math.Abs(double_6 - double_3) >= 22.0))
			{
				double_6 = double_3 - 26.0;
			}
			AddLine(section2DScene_0, double_2 - 5.5, double_3 - 5.5, double_2 + 5.5, double_3 + 5.5, "THEP_DIM");
			AddLine(section2DScene_0, double_2, double_3, double_2, double_6, "THEP_DIM");
			IxLCD2BQ49n(section2DScene_0, double_2, double_4, double_5, double_6, string_0, string_1, double_7);
		}
	}

	private static void Rf7CDW5A3Dd(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0, string string_1, double double_7)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			AddLine(section2DScene_0, double_2 - 5.5, double_3 - 5.5, double_2 + 5.5, double_3 + 5.5, "THEP_DIM");
			double num = double_4 - double_5;
			if (Math.Abs(double_6 - double_3) <= 1.0)
			{
				IxLCD2BQ49n(section2DScene_0, double_2, double_4, double_5, double_6, string_0, string_1, double_7);
				return;
			}
			double num2 = Math.Max(double_2 + 4.0, num - 18.0);
			AddLine(section2DScene_0, double_2, double_3, num2, double_3, "THEP_DIM");
			AddLine(section2DScene_0, num2, double_3, num, double_6, "THEP_DIM");
			IxLCD2BQ49n(section2DScene_0, num, double_4, double_5, double_6, string_0, string_1, double_7);
		}
	}

	private static void ud9CD8KK4Ho(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, double double_5, double double_6, int int_0, int int_1, string string_0, double double_7, Section2DElementItem section2DElementItem_0 = null, Section2DSubViewMode section2DSubViewMode_0 = Section2DSubViewMode.Section11)
	{
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(60.0, double_4);
		double num2 = Math.Max(60.0, double_5);
		double num3 = Math.Max(8.0, double_6);
		snRCDPgQMnr(section2DScene_0, double_2, double_3, double_2 + num, double_3 + num2, num3, int_0, bool_0: true, bool_1: false);
		AddText(section2DScene_0, double_2 + num * 0.5, double_3 - double_7 * 0.72, $"{num:F0}", double_7, "THEP_DIM", TextAlign.Center);
		AddText(section2DScene_0, double_2 + num + 14.0, double_3 + num2 * 0.5, $"{num2:F0}", double_7, "THEP_DIM");
		AddText(section2DScene_0, double_2 + num * 0.5, double_3 + num2 + double_7 * 0.78, string_0, double_7, "THEP_GHI_CHU", TextAlign.Center);
		double num4 = double_2 + num + Math.Max(75.0, double_7 * 2.8);
		double num5 = Math.Max(3.0, (double)int_0 * 0.5);
		double num6 = (0.0 - num) * 0.5;
		double num7 = num * 0.5;
		double num8 = double_3 + num2;
		List<CustomStirrupLink> list = section2DElementItem_0?.RebarSpec?.CustomStirrupLinks;
		if (list == null || list.Count <= 0)
		{
			if (int_1 >= 4)
			{
				double num9 = Math.Round(num * 0.42, 0);
				snRCDPgQMnr(section2DScene_0, num4, double_3, num4 + num9, double_3 + num2, num3 * 0.85, int_0, bool_0: false, bool_1: true);
				AddText(section2DScene_0, num4 + num9 * 0.5, double_3 - double_7 * 0.72, $"{num9:F0}", double_7, "THEP_DIM", TextAlign.Center);
				AddText(section2DScene_0, num4 + num9 + 12.0, double_3 + num2 * 0.5, $"{num2:F0}", double_7, "THEP_DIM");
				AddText(section2DScene_0, num4 + num9 * 0.5, double_3 + num2 + double_7 * 0.78, $"Đai lồng Ø{int_0}", double_7, "THEP_GHI_CHU", TextAlign.Center);
			}
			return;
		}
		double num10 = Math.Max(7.5, (double)(section2DElementItem_0?.RebarSpec?.BeamTopMainDia ?? 20) * 0.52);
		for (int i = 0; i < list.Count; i++)
		{
			CustomStirrupLink customStirrupLink = list[i];
			if (customStirrupLink == null)
			{
				continue;
			}
			Section2DBarPoint section2DBarPoint = bkpCDh6Pa69(section2DScene_0, customStirrupLink.StartBarIndex, customStirrupLink.X0, customStirrupLink.Y0);
			Section2DBarPoint section2DBarPoint2 = bkpCDh6Pa69(section2DScene_0, customStirrupLink.EndBarIndex, customStirrupLink.X1, customStirrupLink.Y1);
			double val;
			Point center;
			if (section2DBarPoint == null)
			{
				val = customStirrupLink.X0;
			}
			else
			{
				center = section2DBarPoint.Center;
				val = center.X;
			}
			double num11;
			if (section2DBarPoint != null)
			{
				center = section2DBarPoint.Center;
				num11 = center.Y;
			}
			else
			{
				num11 = customStirrupLink.Y0;
			}
			double num12 = num11;
			double num13 = section2DBarPoint?.Radius ?? ((customStirrupLink.R0 <= 1.0) ? num10 : customStirrupLink.R0);
			double num14;
			if (section2DBarPoint2 != null)
			{
				center = section2DBarPoint2.Center;
				num14 = center.X;
			}
			else
			{
				num14 = customStirrupLink.X1;
			}
			double val2 = num14;
			double num15;
			if (section2DBarPoint2 != null)
			{
				center = section2DBarPoint2.Center;
				num15 = center.Y;
			}
			else
			{
				num15 = customStirrupLink.Y1;
			}
			double num16 = num15;
			double num17 = section2DBarPoint2?.Radius ?? ((customStirrupLink.R1 <= 1.0) ? num10 : customStirrupLink.R1);
			double num18 = Math.Min(val, val2);
			double num19 = Math.Max(val, val2);
			double num20 = Math.Min(num12, num16);
			double num21 = Math.Max(num12, num16);
			double num22 = 0.5 * (num13 + num17);
			if (string.Equals(customStirrupLink.LinkType, "CTIE_H", StringComparison.OrdinalIgnoreCase))
			{
				double num23 = 0.5 * (num12 + num16);
				double num24 = ((Math.Abs(num19 - num18) <= 20.0) ? (num6 + num5 + num22) : num18);
				double num25 = ((Math.Abs(num19 - num18) <= 20.0) ? (num7 - num5 - num22) : num19);
				double val3 = Math.Max(3.0, Math.Min(num24 - num6, num7 - num25) - num5);
				double num26 = Math.Min(num22, val3);
				double num27 = num25 - num24 + 2.0 * (num26 + num5);
				double num28 = num4 + (num26 + num5);
				double double_8 = num28 + (num25 - num24);
				XHyCDDtAFk3(section2DScene_0, num28, double_8, num23, num26, num5, int_0);
				AddText(section2DScene_0, num4 + num27 * 0.5, num23 - num26 - num5 - double_7 * 0.75, $"{num27:F0}", double_7, "THEP_DIM", TextAlign.Center);
				AddText(section2DScene_0, num4 + num27 * 0.5, num23 + num26 + num5 + double_7 * 0.78, $"Đai C Ø{int_0}", double_7, "THEP_GHI_CHU", TextAlign.Center);
				num4 += num27 + Math.Max(55.0, double_7 * 2.0);
			}
			else if (!string.Equals(customStirrupLink.LinkType, "CTIE_V", StringComparison.OrdinalIgnoreCase))
			{
				double num29 = num13 + num5;
				double num30 = num17 + num5;
				double double_9 = 0.5 * (num29 + num30);
				double num31 = ((!(Math.Abs(num19 - num18) <= 15.0)) ? Math.Max(num6, num18 - num29) : num6);
				double num32 = ((Math.Abs(num19 - num18) <= 15.0) ? num7 : Math.Min(num7, num19 + num30));
				double num33 = ((Math.Abs(num21 - num20) <= 40.0) ? double_3 : Math.Max(double_3, num20 - num29));
				double num34 = ((Math.Abs(num21 - num20) <= 40.0) ? num8 : Math.Min(num8, num21 + num30));
				double num35 = num32 - num31;
				double num36 = num34 - num33;
				if (num35 > 18.0 && num36 > 18.0)
				{
					snRCDPgQMnr(section2DScene_0, num4, num33, num4 + num35, num34, double_9, int_0, bool_0: false, bool_1: true);
					AddText(section2DScene_0, num4 + num35 * 0.5, num33 - double_7 * 0.72, $"{num35:F0}", double_7, "THEP_DIM", TextAlign.Center);
					AddText(section2DScene_0, num4 + num35 + 12.0, num33 + num36 * 0.5, $"{num36:F0}", double_7, "THEP_DIM");
					AddText(section2DScene_0, num4 + num35 * 0.5, num34 + double_7 * 0.78, $"Đai lồng Ø{int_0}", double_7, "THEP_GHI_CHU", TextAlign.Center);
					num4 += num35 + Math.Max(65.0, double_7 * 2.4);
				}
			}
			else
			{
				double num37 = ((Math.Abs(num21 - num20) <= 20.0) ? (double_3 + num5 + num22) : num20);
				double num38 = ((Math.Abs(num21 - num20) <= 20.0) ? (num8 - num5 - num22) : num21);
				double val4 = Math.Max(3.0, Math.Min(num37 - double_3, num8 - num38) - num5);
				double num39 = Math.Min(num22, val4);
				double value = num38 - num37 + 2.0 * (num39 + num5);
				double num40 = num4 + 20.0;
				gkJCDJB7csT(section2DScene_0, num40, num37, num38, num39, num5, int_0);
				AddText(section2DScene_0, num40 + num39 + num5 + 12.0, 0.5 * (num37 + num38), $"{value:F0}", double_7, "THEP_DIM");
				AddText(section2DScene_0, num40, num38 + num39 + num5 + double_7 * 0.78, $"Đai C Ø{int_0}", double_7, "THEP_GHI_CHU", TextAlign.Center);
				num4 += Math.Max(70.0, double_7 * 2.6);
			}
		}
	}

	private static void YXBCD5G1uxf(Section2DScene section2DScene_0, double double_2, double double_3, string string_0, double double_4)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		double num = 18.0;
		double num2 = 11.0;
		double num3 = Math.Max(78.0, (double)string_0.Length * double_4 * 0.64);
		AddLine(section2DScene_0, double_2 - num2 - 8.0, double_3, double_2 + num2 + 6.0, double_3, "THEP_DIM");
		section2DScene_0.Polys.Add(new Section2DPolyline
		{
			Points = new List<Point>
			{
				new Point(double_2, double_3),
				new Point(double_2 - num2, double_3 + num),
				new Point(double_2 + num2, double_3 + num),
				new Point(double_2, double_3)
			},
			Layer = "THEP_DIM"
		});
		AddLine(section2DScene_0, double_2 - num3, double_3 + num, double_2, double_3 + num, "THEP_DIM");
		AddText(section2DScene_0, double_2 - num3 * 0.5, double_3 + num + double_4 * 0.78, string_0, double_4, "THEP_GHI_CHU", TextAlign.Center);
	}

	private static void H63CDuDLitv(Section2DScene section2DScene_0, double double_2, double double_3, string string_0, int int_0, double double_4, string string_1 = null)
	{
		double num = X9xCDma7pMB(int_0);
		AddText(section2DScene_0, double_2, double_3, string_0, double_4, "THEP_NAME", TextAlign.Center, bold: true);
		double num2 = Math.Max(90.0, (double)string_0.Length * double_4 * 0.28);
		double num3 = double_3 - double_4 * 0.62;
		AddLine(section2DScene_0, double_2 - num2, num3, double_2 + num2, num3, "THEP_NAME");
		string text = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1 : $"TL 1 : {int_0}");
		AddText(section2DScene_0, double_2, num3 - num * 0.85, text, num, "THEP_GHI_CHU", TextAlign.Center);
	}

	private static void yM8CD1ILhBH(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, string string_0, double double_5)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		double num = ((section2DScene_0.TitleHeightModelMm <= 1.0) ? (double_5 * 1.25) : section2DScene_0.TitleHeightModelMm);
		double radius = Math.Max(double_4, num * 0.72);
		section2DScene_0.Circles.Add(new Section2DCircle
		{
			Center = new Point(double_2, double_3),
			Radius = radius,
			Layer = "THEP_TRUC",
			Filled = false
		});
		AddText(section2DScene_0, double_2, double_3, (!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "1", num, "THEP_TRUC", TextAlign.Center, bold: true);
	}

	private static void zZNCD7LnJ09(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, string string_0)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Abs(double_4 - double_3);
		if (num >= 0.001)
		{
			double num2 = 0.5 * (double_3 + double_4);
			double num3 = Math.Min(13.0, num * 0.16);
			double num4 = Math.Min(10.0, num * 0.12);
			double num5 = ((double_4 < double_3) ? (-1.0) : 1.0);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(double_2, double_3),
					new Point(double_2, num2 - num5 * num3),
					new Point(double_2 - num4, num2 - num5 * num3 * 0.35),
					new Point(double_2 + num4, num2 + num5 * num3 * 0.35),
					new Point(double_2, num2 + num5 * num3),
					new Point(double_2, double_4)
				},
				Layer = string_0
			});
		}
	}

	private static void Rb4CDORMKT3(Section2DScene section2DScene_0, double double_2, double double_3, double double_4, string string_0)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Abs(double_3 - double_2);
		if (num >= 0.001)
		{
			double num2 = 0.5 * (double_2 + double_3);
			double num3 = Math.Min(14.0, num * 0.16);
			double num4 = Math.Min(10.5, num * 0.12);
			double num5 = ((double_3 < double_2) ? (-1.0) : 1.0);
			section2DScene_0.Polys.Add(new Section2DPolyline
			{
				Points = new List<Point>
				{
					new Point(double_2, double_4),
					new Point(num2 - num5 * num3, double_4),
					new Point(num2 - num5 * num3 * 0.35, double_4 + num4),
					new Point(num2 + num5 * num3 * 0.35, double_4 - num4),
					new Point(num2 + num5 * num3, double_4),
					new Point(double_3, double_4)
				},
				Layer = string_0
			});
		}
	}

	internal static bool oQm6BGw4sywJ7ONrutng()
	{
		return Vdhlrbw4nvTc0Vemws6X == null;
	}
}
