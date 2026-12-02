using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public static class Section2DBarScheduleBuilder
{
	internal static object YZn2ANw4Jhcbdkg6FjcG;

	private static void iUpCvsHSHpo(List<Section2DBarScheduleRow> list_0, Section2DElementItem section2DElementItem_0, Section2DRebarSpec section2DRebarSpec_0, int int_0, int int_1, string string_0, int int_2, int int_3, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0)
	{
		if (int_3 > 0 && int_2 > 0)
		{
			bool bool_1 = !bool_0;
			double num = MaterialStrengthHelper.BgnCvD1sc91(section2DRebarSpec_0, int_2, bool_1);
			double num2 = MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec_0, int_2, bool_1);
			AnchorHookLength anchorHookLength2 = RebarAnchorageCalculator.TSWCvXcK2VL(double_1, double_3, num, int_2, double_4);
			AnchorHookLength anchorHookLength3 = RebarAnchorageCalculator.TSWCvXcK2VL(double_2, double_3, num, int_2, double_4);
			double num3 = Math.Round(double_0 + anchorHookLength2.dQnCvQxwdE5 + anchorHookLength3.dQnCvQxwdE5, 0);
			double hook = anchorHookLength2.Hook;
			double hook2 = anchorHookLength3.Hook;
			double dimB_Mm = ((hook <= 0.5) ? hook2 : hook);
			double dimC_Mm = ((!(hook <= 0.5) && hook2 > 0.5 && !(Math.Abs(hook - hook2) <= 0.5)) ? hook2 : 0.0);
			double num4 = num3 + hook + hook2;
			int num5 = RebarAnchorageCalculator.Qh1Cv0lWgh1(num4, double_5, num2);
			double value = num4 + (double)num5 * num2;
			string text = $"{string_0} - neo Lan={num:F0}";
			if (num5 > 0)
			{
				text += $", nối {num5} chỗ x {num2:F0}";
			}
			list_0.Add(new Section2DBarScheduleRow
			{
				ElementMark = section2DElementItem_0.Mark,
				CategoryDisplay = section2DElementItem_0.CategoryDisplay,
				SectionSize = section2DElementItem_0.SectionSizeText,
				BarPos = int_1,
				Description = text,
				ShapeCode = RebarAnchorageCalculator.qYqCv2BUiHF(hook, hook2, bool_0),
				DiaMm = int_2,
				DimA_Mm = num3,
				DimB_Mm = dimB_Mm,
				DimC_Mm = dimC_Mm,
				LengthOneMm = Math.Round(value, 0),
				BarsPerElement = int_3,
				ElementCount = int_0
			});
		}
	}

	private static Section2DBarScheduleRow wigCvHJnCSB(Section2DElementItem section2DElementItem_0, int int_0, int int_1, double double_0, double double_1, int int_2, int int_3, string string_0)
	{
		return new Section2DBarScheduleRow
		{
			ElementMark = section2DElementItem_0.Mark,
			CategoryDisplay = section2DElementItem_0.CategoryDisplay,
			SectionSize = section2DElementItem_0.SectionSizeText,
			BarPos = 2,
			Description = $"Thép gia cường {string_0} (L0/{int_3} từ mép gối + neo)",
			ShapeCode = ((double_1 <= 0.5) ? "STRAIGHT" : "L_BAR_DOWN"),
			DiaMm = int_1,
			DimA_Mm = Math.Round(double_0, 0),
			DimB_Mm = double_1,
			LengthOneMm = Math.Round(double_0 + double_1, 0),
			BarsPerElement = int_2,
			ElementCount = int_0
		};
	}

	private static int anfCvU55svF(List<Section2DBarScheduleRow> list_0, Section2DElementItem section2DElementItem_0, List<Section2DStirrupShape> list_1, int int_0, double double_0, int int_1, int int_2, int int_3)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return int_3;
		}
		foreach (IGrouping<string, Section2DStirrupShape> item in (from r in list_1
			where r != null
			group r by $"{r.Kind}|{Math.Round(r.A / 5.0) * 5.0:F0}|{Math.Round(r.B / 5.0) * 5.0:F0}" into g
			orderby (!(g.First().Kind == "BOX")) ? 1 : 0
			select g).ToList())
		{
			Section2DStirrupShape wMLA5VCvfCZH1gHYTXr1 = item.First();
			double num = Math.Round(wMLA5VCvfCZH1gHYTXr1.A / 5.0) * 5.0;
			double num2 = Math.Round(wMLA5VCvfCZH1gHYTXr1.B / 5.0) * 5.0;
			bool flag = wMLA5VCvfCZH1gHYTXr1.Kind == "BOX";
			bool flag2 = string.Equals(wMLA5VCvfCZH1gHYTXr1.Kind, "CTIE_V", StringComparison.OrdinalIgnoreCase);
			list_0.Add(new Section2DBarScheduleRow
			{
				ElementMark = section2DElementItem_0.Mark,
				CategoryDisplay = section2DElementItem_0.CategoryDisplay,
				SectionSize = section2DElementItem_0.SectionSizeText,
				BarPos = int_3++,
				Description = ((!flag) ? ((!flag2) ? $"Đai C ngang (móc 135°) x{item.Count()}" : $"Đai C đứng (móc 135°) x{item.Count()}") : $"Đai kín lồng trong (móc 135°) x{item.Count()}"),
				ShapeCode = ((!flag) ? ((!flag2) ? "C_TIE" : "C_TIE_V") : "STIRRUP_RECT"),
				DiaMm = int_0,
				DimA_Mm = num,
				DimB_Mm = ((!flag) ? double_0 : num2),
				DimC_Mm = ((!flag) ? 0.0 : double_0),
				LengthOneMm = ((!flag) ? (num + 2.0 * double_0) : (2.0 * (num + num2) + 2.0 * double_0)),
				BarsPerElement = item.Count() * Math.Max(1, int_1),
				ElementCount = int_2
			});
		}
		return int_3;
	}

	public static List<Section2DBarScheduleRow> nQ2CvLP9LmL(Section2DElementItem section2DElementItem_0)
	{
		List<Section2DBarScheduleRow> list = new List<Section2DBarScheduleRow>();
		if (section2DElementItem_0 != null)
		{
			Section2DRebarSpec section2DRebarSpec = section2DElementItem_0.RebarSpec ?? new Section2DRebarSpec();
			double coverMm = section2DRebarSpec.CoverMm;
			int num = Math.Max(1, section2DElementItem_0.Count);
			if (section2DElementItem_0.Category != Section2DCategory.Beam)
			{
				if (section2DElementItem_0.Category != Section2DCategory.Column)
				{
					if (section2DElementItem_0.Category != Section2DCategory.Wall)
					{
						if (section2DElementItem_0.Category == Section2DCategory.Foundation)
						{
							double num2 = Math.Max(800.0, section2DElementItem_0.WidthMm);
							double num3 = Math.Max(800.0, section2DElementItem_0.LengthMm);
							double num4 = Math.Max(300.0, section2DElementItem_0.HeightMm);
							double num5 = Math.Round(Math.Min(num4 - 2.0 * coverMm, Math.Max(80.0, section2DRebarSpec.FoundHookHeightMm)), 0);
							if (section2DElementItem_0.FoundationSubType != FoundationSubType.StripFooting)
							{
								double num6 = Math.Round(num2 - 2.0 * coverMm, 0);
								int val = (int)Math.Floor((num3 - 2.0 * coverMm) / (double)Math.Max(75, section2DRebarSpec.FoundBotXSpacing)) + 1;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 1,
									Description = ((section2DElementItem_0.FoundationSubType != FoundationSubType.PileCapFooting) ? "Thép bản đáy móng phương X" : "Thép đáy đài cọc phương X"),
									ShapeCode = "U_HOOK",
									DiaMm = section2DRebarSpec.FoundBotXDia,
									DimA_Mm = num6,
									DimB_Mm = num5,
									LengthOneMm = num6 + 2.0 * num5,
									BarsPerElement = Math.Max(3, val),
									ElementCount = num
								});
								double num7 = Math.Round(num3 - 2.0 * coverMm, 0);
								int val2 = (int)Math.Floor((num2 - 2.0 * coverMm) / (double)Math.Max(75, section2DRebarSpec.FoundBotYSpacing)) + 1;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 2,
									Description = ((section2DElementItem_0.FoundationSubType != FoundationSubType.PileCapFooting) ? "Thép bản đáy móng phương Y" : "Thép đáy đài cọc phương Y"),
									ShapeCode = "U_HOOK",
									DiaMm = section2DRebarSpec.FoundBotYDia,
									DimA_Mm = num7,
									DimB_Mm = num5,
									LengthOneMm = num7 + 2.0 * num5,
									BarsPerElement = Math.Max(3, val2),
									ElementCount = num
								});
								double num8 = Math.Max(750.0, MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, section2DRebarSpec.FoundColStarterDia));
								double num9 = Math.Round(num4 + num8, 0);
								double num10 = 250.0;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 3,
									Description = "Thép chờ cổ cột (bẻ chân L)",
									ShapeCode = "L_BAR",
									DiaMm = section2DRebarSpec.FoundColStarterDia,
									DimA_Mm = num9,
									DimB_Mm = num10,
									LengthOneMm = num9 + num10,
									BarsPerElement = section2DRebarSpec.FoundColStarterCount,
									ElementCount = num
								});
								double num11 = Math.Round(Math.Max(100.0, section2DElementItem_0.ColWidthMm - 2.0 * coverMm), 0);
								double num12 = Math.Round(Math.Max(100.0, section2DElementItem_0.ColDepthMm - 2.0 * coverMm), 0);
								double num13 = Math.Round(Math.Max(75.0, 10.0 * (double)section2DRebarSpec.FoundColTieDia), 0);
								int barsPerElement = (int)Math.Ceiling((num4 + 450.0) / (double)Math.Max(50, section2DRebarSpec.FoundColTieSpacing)) + 1;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 4,
									Description = "Đai cổ cột (móc 135°)",
									ShapeCode = "STIRRUP_RECT",
									DiaMm = section2DRebarSpec.FoundColTieDia,
									DimA_Mm = num11,
									DimB_Mm = num12,
									DimC_Mm = num13,
									LengthOneMm = 2.0 * (num11 + num12) + 2.0 * num13,
									BarsPerElement = barsPerElement,
									ElementCount = num
								});
								if (section2DElementItem_0.FoundationSubType == FoundationSubType.PileCapFooting)
								{
									double num14 = Math.Round(35.0 * (double)section2DRebarSpec.FoundPileAnchorDia, 0);
									double num15 = 450.0;
									list.Add(new Section2DBarScheduleRow
									{
										ElementMark = section2DElementItem_0.Mark,
										CategoryDisplay = section2DElementItem_0.CategoryDisplay,
										SectionSize = section2DElementItem_0.SectionSizeText,
										BarPos = 5,
										Description = $"Thép neo đầu cọc D{section2DRebarSpec.FoundPileDiaMm:F0}",
										ShapeCode = "PILE_FLARE",
										DiaMm = section2DRebarSpec.FoundPileAnchorDia,
										DimA_Mm = num14,
										DimB_Mm = num15,
										LengthOneMm = num14 + num15,
										BarsPerElement = Math.Max(1, section2DRebarSpec.FoundPileCount) * 6,
										ElementCount = num
									});
								}
							}
							else
							{
								double num16 = Math.Round(num2 - 2.0 * coverMm, 0);
								int val3 = (int)Math.Floor((num3 - 2.0 * coverMm) / (double)Math.Max(75, section2DRebarSpec.FoundBotXSpacing)) + 1;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 1,
									Description = "Thép chịu lực cánh móng băng",
									ShapeCode = "U_HOOK",
									DiaMm = section2DRebarSpec.FoundBotXDia,
									DimA_Mm = num16,
									DimB_Mm = num5,
									LengthOneMm = num16 + 2.0 * num5,
									BarsPerElement = Math.Max(4, val3),
									ElementCount = num
								});
								double num17 = Math.Round(num3 - 2.0 * coverMm, 0);
								int val4 = (int)Math.Floor((num2 - 2.0 * coverMm) / (double)Math.Max(75, section2DRebarSpec.FoundBotYSpacing)) + 1;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 2,
									Description = "Thép phân bố dọc cánh móng",
									ShapeCode = "STRAIGHT",
									DiaMm = section2DRebarSpec.FoundBotYDia,
									DimA_Mm = num17,
									LengthOneMm = num17,
									BarsPerElement = Math.Max(4, val4),
									ElementCount = num
								});
								double num18 = Math.Max(200.0, section2DRebarSpec.FoundStripBeamWidthMm);
								double num19 = Math.Max(300.0, section2DRebarSpec.FoundStripBeamHeightMm);
								double num20 = Math.Round(num3 - 2.0 * coverMm, 0);
								double num21 = Math.Round(12.0 * (double)section2DRebarSpec.FoundStripTopDia, 0);
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 3,
									Description = "Thép chủ trên dầm móng",
									ShapeCode = "U_HOOK",
									DiaMm = section2DRebarSpec.FoundStripTopDia,
									DimA_Mm = num20,
									DimB_Mm = num21,
									LengthOneMm = num20 + 2.0 * num21,
									BarsPerElement = section2DRebarSpec.FoundStripTopCount,
									ElementCount = num
								});
								double num22 = Math.Round(num3 - 2.0 * coverMm, 0);
								double num23 = Math.Round(12.0 * (double)section2DRebarSpec.FoundStripBotDia, 0);
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 4,
									Description = "Thép chủ dưới dầm móng",
									ShapeCode = "U_HOOK",
									DiaMm = section2DRebarSpec.FoundStripBotDia,
									DimA_Mm = num22,
									DimB_Mm = num23,
									LengthOneMm = num22 + 2.0 * num23,
									BarsPerElement = section2DRebarSpec.FoundStripBotCount,
									ElementCount = num
								});
								double num24 = Math.Round(Math.Max(100.0, num18 - 2.0 * coverMm), 0);
								double num25 = Math.Round(Math.Max(150.0, num19 - 2.0 * coverMm), 0);
								double num26 = Math.Round(Math.Max(75.0, 10.0 * (double)section2DRebarSpec.FoundStripStirrupDia), 0);
								int barsPerElement2 = (int)Math.Ceiling(num3 / (double)Math.Max(50, section2DRebarSpec.FoundStripStirrupSpacing)) + 1;
								list.Add(new Section2DBarScheduleRow
								{
									ElementMark = section2DElementItem_0.Mark,
									CategoryDisplay = section2DElementItem_0.CategoryDisplay,
									SectionSize = section2DElementItem_0.SectionSizeText,
									BarPos = 5,
									Description = "Đai dầm móng (móc 135°)",
									ShapeCode = "STIRRUP_RECT",
									DiaMm = section2DRebarSpec.FoundStripStirrupDia,
									DimA_Mm = num24,
									DimB_Mm = num25,
									DimC_Mm = num26,
									LengthOneMm = 2.0 * (num24 + num25) + 2.0 * num26,
									BarsPerElement = barsPerElement2,
									ElementCount = num
								});
							}
						}
					}
					else
					{
						double num27 = Math.Max(150.0, section2DElementItem_0.WidthMm);
						double num28 = Math.Max(800.0, section2DElementItem_0.LengthMm);
						double num29 = Math.Max(1500.0, section2DElementItem_0.HeightMm);
						double num30 = Math.Min(num28 * 0.35, Math.Max(200.0, section2DRebarSpec.WallBoundaryLengthMm));
						int barsPerElement3 = section2DRebarSpec.WallBoundaryPairs * 4;
						double num31 = Math.Round(num29 + MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, section2DRebarSpec.WallBoundaryDia), 0);
						list.Add(new Section2DBarScheduleRow
						{
							ElementMark = section2DElementItem_0.Mark,
							CategoryDisplay = section2DElementItem_0.CategoryDisplay,
							SectionSize = section2DElementItem_0.SectionSizeText,
							BarPos = 1,
							Description = "Thép dọc trụ biên vách",
							ShapeCode = "STRAIGHT",
							DiaMm = section2DRebarSpec.WallBoundaryDia,
							DimA_Mm = num31,
							LengthOneMm = num31,
							BarsPerElement = barsPerElement3,
							ElementCount = num
						});
						double num32 = Math.Round(Math.Max(80.0, num30 - coverMm), 0);
						double num33 = Math.Round(Math.Max(80.0, num27 - 2.0 * coverMm), 0);
						double num34 = Math.Round(Math.Max(75.0, 10.0 * (double)section2DRebarSpec.WallBoundaryTieDia), 0);
						int barsPerElement4 = 2 * ((int)Math.Ceiling(num29 / (double)Math.Max(50, section2DRebarSpec.WallBoundaryTieSpacing)) + 1);
						list.Add(new Section2DBarScheduleRow
						{
							ElementMark = section2DElementItem_0.Mark,
							CategoryDisplay = section2DElementItem_0.CategoryDisplay,
							SectionSize = section2DElementItem_0.SectionSizeText,
							BarPos = 2,
							Description = "Đai kín trụ biên (móc 135°)",
							ShapeCode = "STIRRUP_RECT",
							DiaMm = section2DRebarSpec.WallBoundaryTieDia,
							DimA_Mm = num32,
							DimB_Mm = num33,
							DimC_Mm = num34,
							LengthOneMm = 2.0 * (num32 + num33) + 2.0 * num34,
							BarsPerElement = barsPerElement4,
							ElementCount = num
						});
						double num35 = Math.Max(200.0, num28 - 2.0 * num30);
						int barsPerElement5 = 2 * Math.Max(2, (int)Math.Floor(num35 / (double)Math.Max(75, section2DRebarSpec.WallWebVertSpacing)) + 1);
						double num36 = Math.Round(num29 + MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, section2DRebarSpec.WallWebVertDia), 0);
						list.Add(new Section2DBarScheduleRow
						{
							ElementMark = section2DElementItem_0.Mark,
							CategoryDisplay = section2DElementItem_0.CategoryDisplay,
							SectionSize = section2DElementItem_0.SectionSizeText,
							BarPos = 3,
							Description = "Thép dọc thân vách",
							ShapeCode = "STRAIGHT",
							DiaMm = section2DRebarSpec.WallWebVertDia,
							DimA_Mm = num36,
							LengthOneMm = num36,
							BarsPerElement = barsPerElement5,
							ElementCount = num
						});
						double num37 = Math.Round(num28 - 2.0 * coverMm, 0);
						double num38 = Math.Round(Math.Max(80.0, num27 - 2.0 * coverMm), 0);
						int barsPerElement6 = 2 * ((int)Math.Ceiling(num29 / (double)Math.Max(75, section2DRebarSpec.WallWebHorizSpacing)) + 1);
						list.Add(new Section2DBarScheduleRow
						{
							ElementMark = section2DElementItem_0.Mark,
							CategoryDisplay = section2DElementItem_0.CategoryDisplay,
							SectionSize = section2DElementItem_0.SectionSizeText,
							BarPos = 4,
							Description = "Thép ngang vách (bẻ neo 2 đầu)",
							ShapeCode = "U_HOOK",
							DiaMm = section2DRebarSpec.WallWebHorizDia,
							DimA_Mm = num37,
							DimB_Mm = num38,
							LengthOneMm = num37 + 2.0 * num38,
							BarsPerElement = barsPerElement6,
							ElementCount = num
						});
						double num39 = Math.Round(Math.Max(75.0, 10.0 * (double)section2DRebarSpec.WallCTieDia), 0);
						int barsPerElement7 = Math.Max(4, (int)(num35 * num29 / (double)(section2DRebarSpec.WallCTieSpacing * section2DRebarSpec.WallCTieSpacing)));
						list.Add(new Section2DBarScheduleRow
						{
							ElementMark = section2DElementItem_0.Mark,
							CategoryDisplay = section2DElementItem_0.CategoryDisplay,
							SectionSize = section2DElementItem_0.SectionSizeText,
							BarPos = 5,
							Description = "Đai C liên kết 2 lớp",
							ShapeCode = "C_TIE",
							DiaMm = section2DRebarSpec.WallCTieDia,
							DimA_Mm = num38,
							DimB_Mm = num39,
							LengthOneMm = num38 + 2.0 * num39,
							BarsPerElement = barsPerElement7,
							ElementCount = num
						});
					}
				}
				else
				{
					double num40 = Math.Max(150.0, section2DElementItem_0.WidthMm);
					double num41 = Math.Max(150.0, section2DElementItem_0.HeightMm);
					double num42 = Math.Max(1000.0, section2DElementItem_0.LengthMm);
					int num43 = Math.Max(4, 2 * (section2DRebarSpec.ColBarsX + section2DRebarSpec.ColBarsY) - 4);
					int barsPerElement8 = Math.Max(0, num43 - 4);
					bool flag = Section2DSceneBuilder.aakCDBRMkS5(section2DRebarSpec);
					int num44 = 1;
					double num45 = MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, section2DRebarSpec.ColCornerDia);
					double num46 = Math.Round(num42 + num45, 0);
					Section2DBarScheduleRow section2DBarScheduleRow2 = new Section2DBarScheduleRow
					{
						ElementMark = section2DElementItem_0.Mark,
						CategoryDisplay = section2DElementItem_0.CategoryDisplay,
						SectionSize = section2DElementItem_0.SectionSizeText
					};
					num44 = 2;
					section2DBarScheduleRow2.BarPos = 1;
					section2DBarScheduleRow2.Description = ((!flag) ? $"Thép dọc chủ cột (nối {num45:F0})" : $"Thép góc cột (nối {num45:F0})");
					section2DBarScheduleRow2.ShapeCode = "STRAIGHT";
					section2DBarScheduleRow2.DiaMm = section2DRebarSpec.ColCornerDia;
					section2DBarScheduleRow2.DimA_Mm = num46;
					section2DBarScheduleRow2.LengthOneMm = num46;
					section2DBarScheduleRow2.BarsPerElement = ((!flag) ? num43 : 4);
					section2DBarScheduleRow2.ElementCount = num;
					list.Add(section2DBarScheduleRow2);
					if (flag)
					{
						double num47 = MaterialStrengthHelper.RpFCvbFfBRw(section2DRebarSpec, section2DRebarSpec.ColSideDia);
						double num48 = Math.Round(num42 + num47, 0);
						list.Add(new Section2DBarScheduleRow
						{
							ElementMark = section2DElementItem_0.Mark,
							CategoryDisplay = section2DElementItem_0.CategoryDisplay,
							SectionSize = section2DElementItem_0.SectionSizeText,
							BarPos = num44++,
							Description = $"Thép cạnh cột (nối {num47:F0})",
							ShapeCode = "STRAIGHT",
							DiaMm = section2DRebarSpec.ColSideDia,
							DimA_Mm = num48,
							LengthOneMm = num48,
							BarsPerElement = barsPerElement8,
							ElementCount = num
						});
					}
					double num49 = Math.Round(Math.Max(80.0, num40 - 2.0 * coverMm), 0);
					double num50 = Math.Round(Math.Max(80.0, num41 - 2.0 * coverMm), 0);
					double num51 = Math.Round(Math.Max(75.0, 10.0 * (double)section2DRebarSpec.ColTieDia), 0);
					int num52 = (int)Math.Ceiling(num42 / (double)Math.Max(50, section2DRebarSpec.ColTieSpacing)) + 1;
					list.Add(new Section2DBarScheduleRow
					{
						ElementMark = section2DElementItem_0.Mark,
						CategoryDisplay = section2DElementItem_0.CategoryDisplay,
						SectionSize = section2DElementItem_0.SectionSizeText,
						BarPos = num44++,
						Description = "Đai bao ngoài (móc 135°)",
						ShapeCode = "STIRRUP_RECT",
						DiaMm = section2DRebarSpec.ColTieDia,
						DimA_Mm = num49,
						DimB_Mm = num50,
						DimC_Mm = num51,
						LengthOneMm = 2.0 * (num49 + num50) + 2.0 * num51,
						BarsPerElement = num52,
						ElementCount = num
					});
					num44 = anfCvU55svF(list, section2DElementItem_0, Section2DSceneBuilder.AATCDvWu2m1(section2DElementItem_0), section2DRebarSpec.ColTieDia, num51, num52, num, num44);
				}
			}
			else
			{
				double num53 = Math.Max(150.0, section2DElementItem_0.WidthMm);
				double num54 = Math.Max(200.0, section2DElementItem_0.HeightMm);
				Math.Max(1000.0, section2DElementItem_0.LengthMm);
				double supportLeftMm = section2DElementItem_0.SupportLeftMm;
				double supportRightMm = section2DElementItem_0.SupportRightMm;
				double num55 = Math.Max(500.0, section2DElementItem_0.ClearLengthMm);
				double stockBarLengthMm = section2DRebarSpec.StockBarLengthMm;
				iUpCvsHSHpo(list, section2DElementItem_0, section2DRebarSpec, num, 1, "Thép chủ lớp trên", section2DRebarSpec.BeamTopMainDia, section2DRebarSpec.BeamTopMainCount, num55, supportLeftMm, supportRightMm, coverMm, num54, stockBarLengthMm, bool_0: true);
				int num56 = ((section2DRebarSpec.BeamSupportBarRatio > 3) ? 4 : 3);
				double double_ = MaterialStrengthHelper.BgnCvD1sc91(section2DRebarSpec, section2DRebarSpec.BeamTopAddDia);
				double num57 = Math.Max(400.0, MaterialStrengthHelper.LZpCvB52eLq(num55 / (double)num56, 50.0));
				AnchorHookLength anchorHookLength2 = RebarAnchorageCalculator.TSWCvXcK2VL(supportLeftMm, coverMm, double_, section2DRebarSpec.BeamTopAddDia, num54);
				AnchorHookLength anchorHookLength3 = RebarAnchorageCalculator.TSWCvXcK2VL(supportRightMm, coverMm, double_, section2DRebarSpec.BeamTopAddDia, num54);
				double num58 = num57 + anchorHookLength2.dQnCvQxwdE5;
				double num59 = num57 + anchorHookLength3.dQnCvQxwdE5;
				if (section2DRebarSpec.BeamTopAddLeftCount <= 0 || section2DRebarSpec.BeamTopAddRightCount <= 0 || !(Math.Abs(num58 - num59) < 1.0) || !(Math.Abs(anchorHookLength2.Hook - anchorHookLength3.Hook) < 1.0))
				{
					if (section2DRebarSpec.BeamTopAddLeftCount > 0)
					{
						list.Add(wigCvHJnCSB(section2DElementItem_0, num, section2DRebarSpec.BeamTopAddDia, num58, anchorHookLength2.Hook, section2DRebarSpec.BeamTopAddLeftCount, num56, "gối trái"));
					}
					if (section2DRebarSpec.BeamTopAddRightCount > 0)
					{
						list.Add(wigCvHJnCSB(section2DElementItem_0, num, section2DRebarSpec.BeamTopAddDia, num59, anchorHookLength3.Hook, section2DRebarSpec.BeamTopAddRightCount, num56, "gối phải"));
					}
				}
				else
				{
					list.Add(wigCvHJnCSB(section2DElementItem_0, num, section2DRebarSpec.BeamTopAddDia, num58, anchorHookLength2.Hook, section2DRebarSpec.BeamTopAddLeftCount + section2DRebarSpec.BeamTopAddRightCount, num56, "2 gối"));
				}
				iUpCvsHSHpo(list, section2DElementItem_0, section2DRebarSpec, num, 3, "Thép chủ lớp dưới", section2DRebarSpec.BeamBotMainDia, section2DRebarSpec.BeamBotMainCount, num55, supportLeftMm, supportRightMm, coverMm, num54, stockBarLengthMm, bool_0: false);
				if (section2DRebarSpec.BeamBotAddMidCount > 0)
				{
					double num60 = Math.Max(600.0, MaterialStrengthHelper.LZpCvB52eLq(0.7 * num55, 50.0));
					list.Add(new Section2DBarScheduleRow
					{
						ElementMark = section2DElementItem_0.Mark,
						CategoryDisplay = section2DElementItem_0.CategoryDisplay,
						SectionSize = section2DElementItem_0.SectionSizeText,
						BarPos = 4,
						Description = "Thép gia cường nhịp dưới (0.7·L0)",
						ShapeCode = "STRAIGHT",
						DiaMm = section2DRebarSpec.BeamBotAddDia,
						DimA_Mm = num60,
						LengthOneMm = num60,
						BarsPerElement = section2DRebarSpec.BeamBotAddMidCount,
						ElementCount = num
					});
				}
				double num61 = Math.Round(Math.Max(80.0, num53 - 2.0 * coverMm), 0);
				double num62 = Math.Round(Math.Max(120.0, num54 - 2.0 * coverMm), 0);
				double num63 = Math.Round(Math.Max(75.0, 10.0 * (double)section2DRebarSpec.BeamStirrupDia) / 5.0, 0) * 5.0;
				int num64 = Math.Max(50, section2DRebarSpec.BeamStirrupSupportSpacing);
				int num65 = Math.Max(50, section2DRebarSpec.BeamStirrupMidSpacing);
				double num66 = 0.25 * num55;
				int num67 = (int)Math.Ceiling(Math.Max(0.0, num66 - 50.0) / (double)num64 - 1E-09) + 1;
				int num68 = Math.Max(0, (int)Math.Ceiling((num55 - 2.0 * num66) / (double)num65 - 1E-09) - 1);
				int num69 = Math.Max(4, 2 * num67 + num68);
				list.Add(new Section2DBarScheduleRow
				{
					ElementMark = section2DElementItem_0.Mark,
					CategoryDisplay = section2DElementItem_0.CategoryDisplay,
					SectionSize = section2DElementItem_0.SectionSizeText,
					BarPos = 5,
					Description = $"Thép đai dầm (móc 135°) - {num67}x2 gối a{num64} + {num68} nhịp a{num65}",
					ShapeCode = "STIRRUP_RECT",
					DiaMm = section2DRebarSpec.BeamStirrupDia,
					DimA_Mm = num61,
					DimB_Mm = num62,
					DimC_Mm = num63,
					LengthOneMm = 2.0 * (num61 + num62) + 2.0 * num63,
					BarsPerElement = num69,
					ElementCount = num
				});
				int int_ = 6;
				if (section2DRebarSpec.BeamSideBarPairs > 0)
				{
					double val5 = MaterialStrengthHelper.LZpCvB52eLq(15.0 * (double)section2DRebarSpec.BeamSideBarDia, 10.0);
					double num70 = ((supportLeftMm < 100.0) ? (0.0 - coverMm) : Math.Min(supportLeftMm - coverMm, val5));
					double num71 = ((supportRightMm < 100.0) ? (0.0 - coverMm) : Math.Min(supportRightMm - coverMm, val5));
					double num72 = Math.Round(num55 + num70 + num71, 0);
					list.Add(new Section2DBarScheduleRow
					{
						ElementMark = section2DElementItem_0.Mark,
						CategoryDisplay = section2DElementItem_0.CategoryDisplay,
						SectionSize = section2DElementItem_0.SectionSizeText,
						BarPos = int_++,
						Description = "Thép giá chống phình",
						ShapeCode = "STRAIGHT",
						DiaMm = section2DRebarSpec.BeamSideBarDia,
						DimA_Mm = num72,
						LengthOneMm = num72,
						BarsPerElement = section2DRebarSpec.BeamSideBarPairs * 2,
						ElementCount = num
					});
				}
				int_ = anfCvU55svF(list, section2DElementItem_0, Section2DSceneBuilder.AATCDvWu2m1(section2DElementItem_0), section2DRebarSpec.BeamStirrupDia, num63, num69, num, int_);
			}
			return list;
		}
		return list;
	}

	public static bool MnDCvCsswlH(IEnumerable<Section2DElementItem> ienumerable_0, out string string_0, out string string_1)
	{
		string_0 = "";
		string_1 = "";
		try
		{
			List<Section2DElementItem> list = (ienumerable_0 ?? Enumerable.Empty<Section2DElementItem>()).ToList();
			if (list.Count != 0)
			{
				string text = Path.Combine(Section2DPresetStorage.d0ACvMSdWdP(), "Exports");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string text2 = DateTime.Now.ToString("yyyyMMdd_HHmmss");
				string_0 = Path.Combine(text, "BangThongKe_Section2D_" + text2 + ".csv");
				string_1 = Path.Combine(text, "BangThongKe_Section2D_" + text2 + ".html");
				List<Section2DBarScheduleRow> list2 = new List<Section2DBarScheduleRow>();
				foreach (Section2DElementItem item in list)
				{
					list2.AddRange(nQ2CvLP9LmL(item));
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("PHẦN I: BẢNG TỔNG HỢP THIẾT KẾ CẤU KIỆN (DẦM - CỘT - VÁCH - MÓNG)");
				stringBuilder.AppendLine("STT,Phân loại,Ký hiệu (Mark),Tầng,Kích thước tiết diện (mm),Số lượng CK,Cấu hình cốt thép thiết kế");
				int num = 1;
				StringBuilder stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler;
				foreach (Section2DElementItem item2 in list)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 7, stringBuilder2);
					handler.AppendFormatted(num++);
					handler.AppendLiteral(",\"");
					handler.AppendFormatted(item2.CategoryDisplay);
					handler.AppendLiteral("\",\"");
					handler.AppendFormatted(item2.Mark);
					handler.AppendLiteral("\",\"");
					handler.AppendFormatted(item2.LevelName);
					handler.AppendLiteral("\",\"");
					handler.AppendFormatted(item2.SectionSizeText);
					handler.AppendLiteral("\",");
					handler.AppendFormatted(item2.Count);
					handler.AppendLiteral(",\"");
					handler.AppendFormatted(item2.RebarSummary);
					handler.AppendLiteral("\"");
					stringBuilder3.AppendLine(ref handler);
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("PHẦN II: BẢNG THỐNG KÊ CHI TIẾT CỐT THÉP (BAR BENDING SCHEDULE)");
				stringBuilder.AppendLine("Cấu kiện,Loại CK,Số hiệu,Mô tả thanh thép,Hình dạng,ĐK Ø (mm),A (mm),B (mm),C (mm),Dài 1 thanh (mm),SL/1 CK,Số CK,Tổng số thanh,Tổng dài (m),Đơn trọng (kg/m),Tổng khối lượng (kg)");
				foreach (Section2DBarScheduleRow item3 in list2)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 16, stringBuilder2);
					handler.AppendLiteral("\"");
					handler.AppendFormatted(item3.ElementMark);
					handler.AppendLiteral("\",\"");
					handler.AppendFormatted(item3.CategoryDisplay);
					handler.AppendLiteral("\",");
					handler.AppendFormatted(item3.BarPos);
					handler.AppendLiteral(",\"");
					handler.AppendFormatted(item3.Description);
					handler.AppendLiteral("\",\"");
					handler.AppendFormatted(item3.ShapeCode);
					handler.AppendLiteral("\",");
					handler.AppendFormatted(item3.DiaMm);
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.DimA_Mm, "F0");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.DimB_Mm, "F0");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.DimC_Mm, "F0");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.LengthOneMm, "F0");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.BarsPerElement);
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.ElementCount);
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.TotalBars);
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.TotalLengthM, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.UnitWeightKgPerM, "F3");
					handler.AppendLiteral(",");
					handler.AppendFormatted(item3.TotalWeightKg, "F2");
					stringBuilder4.AppendLine(ref handler);
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("PHẦN III: TỔNG HỢP KHỐI LƯỢNG THEO ĐƯỜNG KÍNH");
				stringBuilder.AppendLine("Đường kính Ø (mm),Tổng chiều dài (m),Đơn trọng (kg/m),Tổng khối lượng (kg)");
				foreach (IGrouping<int, Section2DBarScheduleRow> item4 in from x in list2
					group x by x.DiaMm into g
					orderby g.Key
					select g)
				{
					double value = item4.Sum((Section2DBarScheduleRow x) => x.TotalLengthM);
					double unitWeightKgPerM = item4.First().UnitWeightKgPerM;
					double value2 = item4.Sum((Section2DBarScheduleRow x) => x.TotalWeightKg);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(4, 4, stringBuilder2);
					handler.AppendLiteral("Ø");
					handler.AppendFormatted(item4.Key);
					handler.AppendLiteral(",");
					handler.AppendFormatted(value, "F2");
					handler.AppendLiteral(",");
					handler.AppendFormatted(unitWeightKgPerM, "F3");
					handler.AppendLiteral(",");
					handler.AppendFormatted(value2, "F2");
					stringBuilder5.AppendLine(ref handler);
				}
				double value3 = list2.Sum((Section2DBarScheduleRow x) => x.TotalWeightKg);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
				handler.AppendLiteral("TỔNG CỘNG,,,");
				handler.AppendFormatted(value3, "F2");
				stringBuilder6.AppendLine(ref handler);
				File.WriteAllText(string_0, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				StringBuilder stringBuilder7 = new StringBuilder();
				stringBuilder7.AppendLine("<!DOCTYPE html><html lang='vi'><head><meta charset='utf-8'/>");
				stringBuilder7.AppendLine("<title>Bảng Thống Kê Thiết Kế & Cốt Thép - HT Section 2D Studio</title>");
				stringBuilder7.AppendLine("<style>");
				stringBuilder7.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;margin:24px;color:#111827;background:#fff;font-size:12px;}");
				stringBuilder7.AppendLine("h1{font-size:18px;margin:0 0 4px 0;color:#0F172A;text-transform:uppercase;}");
				stringBuilder7.AppendLine("h2{font-size:14px;margin:18px 0 8px 0;color:#1E3A8A;border-left:4px solid #1E3A8A;padding-left:8px;}");
				stringBuilder7.AppendLine("table{width:100%;border-collapse:collapse;margin-bottom:14px;}");
				stringBuilder7.AppendLine("th,td{border:1px solid #94A3B8;padding:5px 7px;text-align:center;}");
				stringBuilder7.AppendLine("th{background:#E2E8F0;font-weight:700;color:#0F172A;}");
				stringBuilder7.AppendLine("td.left{text-align:left;} td.right{text-align:right;font-variant-numeric:tabular-nums;}");
				stringBuilder7.AppendLine("tr.total-row{background:#FEF3C7;font-weight:700;}");
				stringBuilder7.AppendLine("@media print{body{margin:10mm;}}");
				stringBuilder7.AppendLine("</style></head><body>");
				stringBuilder7.AppendLine("<h1>HỒ SƠ BẢNG BIỂU THIẾT KẾ & THỐNG KÊ CỐT THÉP KẾT CẤU</h1>");
				stringBuilder2 = stringBuilder7;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
				handler.AppendLiteral("<p>Ngày trích xuất: <b>");
				handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy HH:mm");
				handler.AppendLiteral("</b> — Công cụ: <b>HT Section 2D Detailing Studio</b></p>");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder7.AppendLine("<h2>I. BẢNG TỔNG HỢP THIẾT KẾ CẤU KIỆN (DẦM / CỘT / VÁCH / MÓNG)</h2>");
				stringBuilder7.AppendLine("<table><thead><tr><th>STT</th><th>Phân loại</th><th>Ký hiệu</th><th>Tầng</th><th>Kích thước (mm)</th><th>SL cấu kiện</th><th>Tổng hợp bố trí cốt thép</th></tr></thead><tbody>");
				int num2 = 1;
				foreach (Section2DElementItem item5 in list)
				{
					stringBuilder2 = stringBuilder7;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(92, 7, stringBuilder2);
					handler.AppendLiteral("<tr><td>");
					handler.AppendFormatted(num2++);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(item5.CategoryDisplay);
					handler.AppendLiteral("</td><td><b>");
					handler.AppendFormatted(item5.Mark);
					handler.AppendLiteral("</b></td><td>");
					handler.AppendFormatted(item5.LevelName);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(item5.SectionSizeText);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(item5.Count);
					handler.AppendLiteral("</td><td class='left'>");
					handler.AppendFormatted(item5.RebarSummary);
					handler.AppendLiteral("</td></tr>");
					stringBuilder9.AppendLine(ref handler);
				}
				stringBuilder7.AppendLine("</tbody></table>");
				stringBuilder7.AppendLine("<h2>II. BẢNG THỐNG KÊ CHI TIẾT CỐT THÉP (BAR BENDING SCHEDULE)</h2>");
				stringBuilder7.AppendLine("<table><thead><tr><th>Cấu kiện</th><th>Số hiệu</th><th>Mô tả</th><th>Hình dạng & Kích thước (mm)</th><th>Ø (mm)</th><th>Dài 1 thanh (mm)</th><th>SL/1 CK</th><th>Số CK</th><th>Tổng số thanh</th><th>Tổng dài (m)</th><th>Khối lượng (kg)</th></tr></thead><tbody>");
				foreach (Section2DBarScheduleRow item6 in list2)
				{
					string value4 = fLWCvidYCu0(item6);
					stringBuilder2 = stringBuilder7;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(256, 12, stringBuilder2);
					handler.AppendLiteral("<tr><td><b>");
					handler.AppendFormatted(item6.ElementMark);
					handler.AppendLiteral("</b><br/><span style='font-size:10px;color:#475569'>");
					handler.AppendFormatted(item6.CategoryDisplay);
					handler.AppendLiteral("</span></td><td><b>(");
					handler.AppendFormatted(item6.BarPos);
					handler.AppendLiteral(")</b></td><td class='left'>");
					handler.AppendFormatted(item6.Description);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("</td><td><b>Ø");
					handler.AppendFormatted(item6.DiaMm);
					handler.AppendLiteral("</b></td><td class='right'>");
					handler.AppendFormatted(item6.LengthOneMm, "F0");
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(item6.BarsPerElement);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(item6.ElementCount);
					handler.AppendLiteral("</td><td><b>");
					handler.AppendFormatted(item6.TotalBars);
					handler.AppendLiteral("</b></td><td class='right'>");
					handler.AppendFormatted(item6.TotalLengthM, "F2");
					handler.AppendLiteral("</td><td class='right'><b>");
					handler.AppendFormatted(item6.TotalWeightKg, "F2");
					handler.AppendLiteral("</b></td></tr>");
					stringBuilder10.AppendLine(ref handler);
				}
				stringBuilder2 = stringBuilder7;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(138, 2, stringBuilder2);
				handler.AppendLiteral("<tr class='total-row'><td colspan='9' class='right'>TỔNG KHỐI LƯỢNG CỐT THÉP:</td><td class='right'>");
				handler.AppendFormatted(list2.Sum((Section2DBarScheduleRow x) => x.TotalLengthM), "F2");
				handler.AppendLiteral(" m</td><td class='right'>");
				handler.AppendFormatted(value3, "F2");
				handler.AppendLiteral(" kg</td></tr>");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder7.AppendLine("</tbody></table>");
				stringBuilder7.AppendLine("<h2>III. TỔNG HỢP KHỐI LƯỢNG THEO ĐƯỜNG KÍNH THÉP</h2>");
				stringBuilder7.AppendLine("<table><thead><tr><th>Đường kính thép</th><th>Tổng chiều dài (m)</th><th>Đơn trọng tiêu chuẩn (kg/m)</th><th>Tổng khối lượng (kg)</th></tr></thead><tbody>");
				foreach (IGrouping<int, Section2DBarScheduleRow> item7 in from x in list2
					group x by x.DiaMm into g
					orderby g.Key
					select g)
				{
					stringBuilder2 = stringBuilder7;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(102, 4, stringBuilder2);
					handler.AppendLiteral("<tr><td><b>Ø");
					handler.AppendFormatted(item7.Key);
					handler.AppendLiteral("</b></td><td class='right'>");
					handler.AppendFormatted(item7.Sum((Section2DBarScheduleRow x) => x.TotalLengthM), "F2");
					handler.AppendLiteral("</td><td class='right'>");
					handler.AppendFormatted(item7.First().UnitWeightKgPerM, "F3");
					handler.AppendLiteral("</td><td class='right'><b>");
					handler.AppendFormatted(item7.Sum((Section2DBarScheduleRow x) => x.TotalWeightKg), "F2");
					handler.AppendLiteral("</b></td></tr>");
					stringBuilder12.AppendLine(ref handler);
				}
				stringBuilder2 = stringBuilder7;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(106, 2, stringBuilder2);
				handler.AppendLiteral("<tr class='total-row'><td>TỔNG CỘNG</td><td class='right'>");
				handler.AppendFormatted(list2.Sum((Section2DBarScheduleRow x) => x.TotalLengthM), "F2");
				handler.AppendLiteral(" m</td><td>—</td><td class='right'>");
				handler.AppendFormatted(value3, "F2");
				handler.AppendLiteral(" kg</td></tr>");
				stringBuilder13.AppendLine(ref handler);
				stringBuilder7.AppendLine("</tbody></table></body></html>");
				File.WriteAllText(string_1, stringBuilder7.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static string fLWCvidYCu0(Section2DBarScheduleRow section2DBarScheduleRow_0)
	{
		return section2DBarScheduleRow_0.ShapeCode switch
		{
			"L_BAR" => $"<svg width='120' height='32' viewBox='0 0 120 32'><polyline points='24,6 24,25 96,25' fill='none' stroke='#DC2626' stroke-width='2'/><text x='62' y='21' font-size='9' text-anchor='middle' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}</text><text x='19' y='17' font-size='8' text-anchor='end' fill='#1E293B'>{section2DBarScheduleRow_0.DimB_Mm:F0}</text></svg>", 
			"C_TIE" => $"<svg width='120' height='32' viewBox='0 0 120 32'><path d='M 32,22 L 25,15 A 4,4 0 0 1 29,9 L 91,9 A 4,4 0 0 1 95,15 L 88,22' fill='none' stroke='#D97706' stroke-width='1.8'/><text x='60' y='26' font-size='8.5' text-anchor='middle' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}</text><text x='20' y='19' font-size='8' text-anchor='end' fill='#1E293B'>{section2DBarScheduleRow_0.DimB_Mm:F0}</text><text x='100' y='19' font-size='8' text-anchor='start' fill='#1E293B'>{section2DBarScheduleRow_0.DimB_Mm:F0}</text></svg>", 
			"C_TIE_V" => $"<svg width='120' height='32' viewBox='0 0 120 32'><path d='M 64,9 L 58,4 A 3.5,3.5 0 0 0 52,7 L 52,25 A 3.5,3.5 0 0 0 58,28 L 64,23' fill='none' stroke='#D97706' stroke-width='1.8'/><text x='46' y='19' font-size='8.5' text-anchor='end' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}</text><text x='68' y='12' font-size='8' text-anchor='start' fill='#1E293B'>{section2DBarScheduleRow_0.DimB_Mm:F0}</text></svg>", 
			"PILE_FLARE" => $"<svg width='120' height='32' viewBox='0 0 120 32'><polyline points='22,26 52,26 94,8' fill='none' stroke='#DC2626' stroke-width='2'/><text x='60' y='22' font-size='8.5' text-anchor='middle' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}+{section2DBarScheduleRow_0.DimB_Mm:F0}</text></svg>", 
			"U_HOOK" => $"<svg width='120' height='32' viewBox='0 0 120 32'><polyline points='16,8 16,24 104,24 104,8' fill='none' stroke='#DC2626' stroke-width='2'/><text x='60' y='21' font-size='9' text-anchor='middle' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}</text><text x='10' y='18' font-size='8' text-anchor='end' fill='#1E293B'>{section2DBarScheduleRow_0.DimB_Mm:F0}</text></svg>", 
			"STIRRUP_RECT" => $"<svg width='120' height='32' viewBox='0 0 120 32'><rect x='30' y='6' width='56' height='20' rx='3' ry='3' fill='none' stroke='#D97706' stroke-width='1.8'/><line x1='85' y1='7' x2='76' y2='15' stroke='#D97706' stroke-width='1.8'/><line x1='81' y1='6' x2='72' y2='14' stroke='#D97706' stroke-width='1.8'/><text x='58' y='20' font-size='8.5' text-anchor='middle' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}x{section2DBarScheduleRow_0.DimB_Mm:F0}</text></svg>", 
			_ => $"<svg width='120' height='26' viewBox='0 0 120 26'><line x1='14' y1='14' x2='106' y2='14' stroke='#DC2626' stroke-width='2.2'/><text x='60' y='11' font-size='9' text-anchor='middle' fill='#1E293B'>{section2DBarScheduleRow_0.DimA_Mm:F0}</text></svg>", 
		};
	}

	internal static bool hY47LQw4DVsGde94F8Ob()
	{
		return YZn2ANw4Jhcbdkg6FjcG == null;
	}
}
