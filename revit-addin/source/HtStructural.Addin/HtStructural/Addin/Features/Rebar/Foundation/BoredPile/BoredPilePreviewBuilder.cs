using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public static class BoredPilePreviewBuilder
{
	private const string Spiral = "#66C6CD";

	private const string Dimension = "#F4F7FA";

	private const string Text = "#DCE4EA";

	private const string Muted = "#9EABB5";

	private static readonly string[] cW2C7ovw9Hj;

	internal static object SnNOW1wY5alurkrIt1OW;

	public static string I66C78YdEiX(BoredPileMainBarLayer boredPileMainBarLayer_0, int int_0 = 0)
	{
		if (boredPileMainBarLayer_0 == null)
		{
			return "#4A9FE5";
		}
		if (boredPileMainBarLayer_0.Kind != BoredPileLayerKind.HeadDowel)
		{
			if (boredPileMainBarLayer_0.IsBase)
			{
				return "#4A9FE5";
			}
			int num = Math.Max(0, int_0 - 1);
			return cW2C7ovw9Hj[num % cW2C7ovw9Hj.Length];
		}
		return "#29B6F6";
	}

	public static BoredPilePreviewScene cU8C75Eo7kZ(BoredPileDetailModel boredPileDetailModel_0, string string_1)
	{
		if (boredPileDetailModel_0 != null)
		{
			BoredPilePreviewScene boredPilePreviewScene2 = new BoredPilePreviewScene
			{
				Width = 780.0,
				Height = 930.0
			};
			double uxTRmtw1wme = 780.0;
			double OC2Rmpa9Gqs = Math.Max(1.0, boredPileDetailModel_0.LengthMm);
			double num = Math.Max(32.0, Math.Min(45.0, boredPileDetailModel_0.DiameterMm * 0.038));
			double num2 = 135.0;
			double num3 = num2 - num / 2.0;
			double num4 = num2 + num / 2.0;
			double num5 = Math.Max(0.0, boredPileDetailModel_0.LengthMm - boredPileDetailModel_0.CageBottomClearanceMm);
			double val = 105.0 + num5 / OC2Rmpa9Gqs * uxTRmtw1wme;
			double num6 = Math.Min(875.0, val);
			Func<double, double> func = (double station) => 105.0 + Math.Max(0.0, Math.Min(OC2Rmpa9Gqs, station)) / OC2Rmpa9Gqs * uxTRmtw1wme;
			AddText(boredPilePreviewScene2, 120.0, 10.0, "MẶT ĐỨNG CỌC " + boredPileDetailModel_0.HostMark, "#DCE4EA", 11.0, "Bold");
			AddText(boredPilePreviewScene2, 120.0, 25.0, $"D{boredPileDetailModel_0.DiameterMm:0} · L={boredPileDetailModel_0.LengthMm:0} · cao độ theo tỷ lệ đứng", "#9EABB5", 8.0, "Normal");
			AddText(boredPilePreviewScene2, 420.0, 10.0, "SHOP 2D - THANH ĐỨNG ĐẠI DIỆN", "#DCE4EA", 11.0, "Bold");
			AddLine(boredPilePreviewScene2, 235.0, 42.0, 235.0, 900.0, "#9EABB5", 0.8, "", "SHOP_DIVIDER", "Structure");
			IVLC7E6amF3(boredPilePreviewScene2, num3, 105.0, num, uxTRmtw1wme, "#9EABB5", "#10182020", 1.2, "PILE", "Structure");
			AddLine(boredPilePreviewScene2, num3 - 5.0, 885.0, num4 + 5.0, 885.0, "#9EABB5", 2.0, "", "PILE", "Structure");
			for (int num7 = 0; num7 < 5; num7++)
			{
				double num8 = num3 + 3.0 + (double)num7 * (num / 4.0);
				AddLine(boredPilePreviewScene2, num8, 887.0, num8 - 5.0, 895.0, "#9EABB5", 0.9, "", "SOIL", "Structure");
			}
			AddLine(boredPilePreviewScene2, num3 - 8.0, 896.0, num4 + 8.0, 896.0, "#9EABB5", 0.8, "", "SOIL", "Structure");
			AddText(boredPilePreviewScene2, num2, 901.0, "ĐÁY CỌC", "#9EABB5", 8.0, "Bold", 0.0, "PILE", "Structure", centered: true);
			double num9 = num3 - 75.0;
			IGDC7a08a0V(boredPilePreviewScene2, num9, 885.0, num9, 105.0, $"{boredPileDetailModel_0.LengthMm:0}", "#F4F7FA", "DIM_LENGTH", bool_0: true);
			AddLine(boredPilePreviewScene2, num3 - 4.0, 105.0, num3, 105.0, "#F4F7FA", 0.8, "", "DIM_LENGTH", "Dimension");
			AddLine(boredPilePreviewScene2, num3 - 4.0, 885.0, num3, 885.0, "#F4F7FA", 0.8, "", "DIM_LENGTH", "Dimension");
			AddLine(boredPilePreviewScene2, num3 + 3.0, num6, num4 - 3.0, num6, "#9EABB5", 0.8, "4 3", "TIP_COVER", "Structure");
			AddText(boredPilePreviewScene2, num4 + 5.0, (num6 + 885.0) / 2.0 - 4.0, $"cover mũi {boredPileDetailModel_0.CageBottomClearanceMm:0}", "#9EABB5", 7.5, "Normal", 0.0, "TIP_COVER", "Structure");
			AddLine(boredPilePreviewScene2, num3 + 4.0, num6, num4 - 4.0, num6, "#FFA726", 2.2, "", "TOE_RING", "Ring");
			if (boredPileDetailModel_0.StiffenerRingSpacingMm > 0.0)
			{
				double stiffenerRingSpacingMm = boredPileDetailModel_0.StiffenerRingSpacingMm;
				for (double num10 = stiffenerRingSpacingMm; num10 < num5; num10 += stiffenerRingSpacingMm)
				{
					double num11 = func(num10);
					AddLine(boredPilePreviewScene2, num3 + 3.0, num11, num4 - 3.0, num11, "#FFA726", 1.2, "", "STIFFENER_RING", "Ring");
				}
			}
			double num12 = BQpC71mbY1h(boredPilePreviewScene2, boredPileDetailModel_0, num3, num4, 105.0, uxTRmtw1wme);
			IReadOnlyList<BoredPileMainBarLayer> readOnlyList = (from x in boredPileDetailModel_0.MainBarLayers
				orderby x.Kind, x.StartMm
				select x).ToList();
			foreach (BoredPileMainBarLayer item in readOnlyList)
			{
				double num13 = (item.IsBase ? (105.0 - num12) : func(item.StartMm));
				double num14 = (item.IsBase ? num6 : func(Math.Min(item.EndMm, boredPileDetailModel_0.LengthMm)));
				string stroke = I66C78YdEiX(item);
				int num15 = ((!item.IsBase) ? Math.Min(3, item.Quantity) : Math.Min(4, item.Quantity));
				for (int num16 = 0; num16 < num15; num16++)
				{
					double num17 = Math.Max(3.0, boredPileDetailModel_0.CoverMm / Math.Max(1.0, boredPileDetailModel_0.DiameterMm) * num);
					double num18 = Math.Max(1.0, num - 2.0 * num17);
					double num19 = ((!item.IsBase) ? (num3 + num17 + num18 * ((double)num16 + 0.5) / (double)num15) : (num3 + num17 + num18 * (double)num16 / (double)Math.Max(1, num15 - 1)));
					AddLine(boredPilePreviewScene2, num19, num13, num19, num14, stroke, item.IsBase ? 1.6 : 2.0, "", item.Id, "MainBar");
					if (item.IsBase)
					{
						double num20 = ((!(num19 >= num2 - 1.0)) ? 1 : ((num19 > num2 + 1.0) ? (-1) : 0));
						if (num20 != 0.0)
						{
							AddLine(boredPilePreviewScene2, num19, num14, num19 + num20 * 3.5, num14, stroke, 1.6, "", item.Id, "MainBar");
						}
					}
				}
				boredPilePreviewScene2.HitRegions.Add(new BoredPileHitRegion
				{
					GroupKey = item.Id,
					Left = num3 - 4.0,
					Top = Math.Min(num13, num14) - 5.0,
					Right = num4 + 8.0,
					Bottom = Math.Max(num13, num14) + 5.0
				});
			}
			if (boredPileDetailModel_0.HasHangingBars && boredPileDetailModel_0.HangingBarLengthMm > 0.0)
			{
				double num21 = Math.Max(45.0, 105.0 - boredPileDetailModel_0.HangingBarLengthMm / OC2Rmpa9Gqs * uxTRmtw1wme);
				double y = Math.Min(885.0, 105.0 + boredPileDetailModel_0.HangingBarWeldLengthMm / OC2Rmpa9Gqs * uxTRmtw1wme);
				string text = "#CE93D8";
				double num22 = num3 + 4.0;
				double num23 = num4 - 4.0;
				AddLine(boredPilePreviewScene2, num22, y, num22, num21, text, 1.6, "", "HANGING_BARS", "MainBar");
				AddLine(boredPilePreviewScene2, num22, num21, num22 - 3.0, num21, text, 1.6, "", "HANGING_BARS", "MainBar");
				AddLine(boredPilePreviewScene2, num22 - 3.0, num21, num22 - 3.0, num21 + 5.0, text, 1.6, "", "HANGING_BARS", "MainBar");
				AddLine(boredPilePreviewScene2, num23, y, num23, num21, text, 1.6, "", "HANGING_BARS", "MainBar");
				AddLine(boredPilePreviewScene2, num23, num21, num23 + 3.0, num21, text, 1.6, "", "HANGING_BARS", "MainBar");
				AddLine(boredPilePreviewScene2, num23 + 3.0, num21, num23 + 3.0, num21 + 5.0, text, 1.6, "", "HANGING_BARS", "MainBar");
				AddText(boredPilePreviewScene2, num4 + 8.0, num21 - 2.0, $"{boredPileDetailModel_0.HangingBarQuantity}Ø{boredPileDetailModel_0.HangingBarDiameterMm:0} (Treo lồng)", text, 7.5, "Bold", 0.0, "HANGING_BARS", "Structure");
			}
			if (boredPileDetailModel_0.HasConcreteSpacers && !(boredPileDetailModel_0.SpacerSpacingMm <= 0.0))
			{
				double spacerSpacingMm = boredPileDetailModel_0.SpacerSpacingMm;
				for (double num24 = spacerSpacingMm; num24 < num5; num24 += spacerSpacingMm)
				{
					double num25 = func(num24);
					IVLC7E6amF3(boredPilePreviewScene2, num3 - 1.0, num25 - 2.5, 4.0, 5.0, "#90A4AE", "#37474F", 1.0, "SPACER", "Spacer");
					IVLC7E6amF3(boredPilePreviewScene2, num4 - 3.0, num25 - 2.5, 4.0, 5.0, "#90A4AE", "#37474F", 1.0, "SPACER", "Spacer");
				}
			}
			double num26 = num9 + 14.0;
			double num27 = num26 + 16.0;
			foreach (BoredPileSpiralZone item2 in boredPileDetailModel_0.SpiralZones.OrderBy((BoredPileSpiralZone x) => x.StartMm))
			{
				double num28 = Math.Max(0.0, item2.StartMm);
				double num29 = Math.Min(num5, item2.EndMm);
				if (!(num29 <= num28))
				{
					double num30 = func(num28);
					double num31 = func(num29);
					double num32 = Math.Abs(num31 - num30);
					AddLine(boredPilePreviewScene2, num3 - 4.0, num30, num3, num30, "#F4F7FA", 0.8, "", item2.Id, "Dimension");
					AddLine(boredPilePreviewScene2, num3 - 4.0, num31, num3, num31, "#F4F7FA", 0.8, "", item2.Id, "Dimension");
					if (num32 >= 35.0)
					{
						MW7C7gCAiYp(boredPilePreviewScene2, num27, num31, num27, num30, $"{num29 - num28:0}", "#F4F7FA", item2.Id, bool_0: true);
						AddText(boredPilePreviewScene2, num26, (num30 + num31) / 2.0 - (double)item2.Display.Length * 2.8, item2.Display, "#F4F7FA", 9.0, "Normal", -90.0, item2.Id, "Dimension");
					}
					else
					{
						r51C7qOS6DH(boredPilePreviewScene2, num27, num31, num27, num30, $"{num29 - num28:0}", "#F4F7FA", item2.Id);
						AddText(boredPilePreviewScene2, num26 - 10.0, (num30 + num31) / 2.0 - 4.5, item2.Display, "#F4F7FA", 8.5, "Normal", 0.0, item2.Id, "Dimension");
					}
					boredPilePreviewScene2.HitRegions.Add(new BoredPileHitRegion
					{
						GroupKey = item2.Id,
						Left = num26 - 4.0,
						Top = num30,
						Right = num4 + 4.0,
						Bottom = num31
					});
				}
			}
			IReadOnlyList<BoredPileCageSegment> readOnlyList2 = BoredPileCageCalculator.KrEC7Ij4fn9(boredPileDetailModel_0);
			for (int num33 = 0; num33 < readOnlyList2.Count - 1; num33++)
			{
				double endMm = readOnlyList2[num33].EndMm;
				double num34 = func(endMm);
				string key = $"JOINT_{num33 + 1}";
				AddLine(boredPilePreviewScene2, num3 - 4.0, num34, num4 + 4.0, num34, "#9EABB5", 1.0, "5 4", key, "Splice");
				AddText(boredPilePreviewScene2, num4 + 6.0, num34 - 4.0, $"N{num33 + 1}", "#9EABB5", 8.0, "Bold", 0.0, key, "Splice");
				AddLine(boredPilePreviewScene2, num4 + 24.0, num34, 570.0, num34, "#258899A6", 0.75, "4 4", key, "Splice");
			}
			if (boredPileDetailModel_0.SectionStationMm >= 0.0 && boredPileDetailModel_0.SectionStationMm <= boredPileDetailModel_0.LengthMm)
			{
				double num35 = func(boredPileDetailModel_0.SectionStationMm);
				AddLine(boredPilePreviewScene2, num3 - 12.0, num35, num4 + 12.0, num35, "#4A9FE5", 1.8, "6 3", "SECTION_CUT", "SectionCut");
				AddText(boredPilePreviewScene2, num4 + 15.0, num35 - 5.0, $"Cắt +{boredPileDetailModel_0.SectionStationMm:0}", "#4A9FE5", 8.5, "Bold", 0.0, "SECTION_CUT", "SectionCut");
			}
			sYAC7OYSowS(boredPilePreviewScene2, boredPileDetailModel_0, readOnlyList);
			cqkC77DPW5p(boredPilePreviewScene2, boredPileDetailModel_0, readOnlyList, readOnlyList2, 105.0, 885.0, num12, func);
			boredPilePreviewScene2.YvWCOgIkSlq(string_1);
			return boredPilePreviewScene2;
		}
		throw new ArgumentNullException("model");
	}

	public static BoredPilePreviewScene BpiC7uIZw0k(BoredPileDetailModel boredPileDetailModel_0, string string_1)
	{
		BoredPilePreviewScene boredPilePreviewScene2;
		double num;
		double num2;
		double num3;
		double num5;
		double num8;
		BoredPileSpiralZone? boredPileSpiralZone;
		double num9;
		if (boredPileDetailModel_0 != null)
		{
			boredPilePreviewScene2 = new BoredPilePreviewScene
			{
				Width = 420.0,
				Height = 360.0
			};
			num = 210.0;
			num2 = 170.0;
			num3 = 130.0;
			double num4 = Math.Max(300.0, boredPileDetailModel_0.DiameterMm);
			num5 = 260.0 / num4;
			double num6 = Math.Max(0.0, boredPileDetailModel_0.CoverMm);
			double num7 = Math.Max(8.0, num6 * num5);
			num8 = num3 - num7;
			boredPileSpiralZone = boredPileDetailModel_0.SpiralZones.FirstOrDefault((BoredPileSpiralZone x) => !(boredPileDetailModel_0.SectionStationMm < x.StartMm - 0.5) && boredPileDetailModel_0.SectionStationMm <= x.EndMm + 0.5);
			if (boredPileSpiralZone == null)
			{
				boredPileSpiralZone = boredPileDetailModel_0.SpiralZones.FirstOrDefault();
				if (boredPileSpiralZone != null)
				{
					goto IL_00f0;
				}
			}
			else if (boredPileSpiralZone != null)
			{
				goto IL_00f0;
			}
			num9 = 10.0;
			goto IL_00f5;
		}
		throw new ArgumentNullException("model");
		IL_00f0:
		num9 = boredPileSpiralZone.DiameterMm;
		goto IL_00f5;
		IL_00f5:
		double num10 = num9;
		double num11 = Math.Max(1.8, num10 * num5);
		List<BoredPileMainBarLayer> list = (from x in boredPileDetailModel_0.MainBarLayers
			where !(boredPileDetailModel_0.SectionStationMm < x.StartMm - 0.5) && boredPileDetailModel_0.SectionStationMm <= x.EndMm + 0.5
			orderby x.Kind
			select x).ToList();
		AddText(boredPilePreviewScene2, 14.0, 10.0, $"Mặt cắt tại +{boredPileDetailModel_0.SectionStationMm:0} mm", "#9EABB5", 11.0, "Bold");
		XQKC742usnn(boredPilePreviewScene2, num - num3, num2 - num3, num3 * 2.0, num3 * 2.0, "#9EABB5", "#10182020", 2.2, "SECTION", "Structure");
		XQKC742usnn(boredPilePreviewScene2, num - num8, num2 - num8, num8 * 2.0, num8 * 2.0, "#66C6CD", "Transparent", num11, "SECTION", "Spiral");
		double num12 = list.FirstOrDefault()?.DiameterMm ?? 16.0;
		double num13 = Math.Max(3.2, num12 * num5 / 2.0);
		double num14 = num8 - num11 / 2.0 - num13;
		for (int num15 = 0; num15 < list.Count; num15++)
		{
			BoredPileMainBarLayer boredPileMainBarLayer = list[num15];
			int num16 = boredPileDetailModel_0.MainBarLayers.IndexOf(boredPileMainBarLayer);
			if (num16 < 0)
			{
				num16 = num15;
			}
			double num17 = num14;
			double num18 = Math.Max(4.0, boredPileMainBarLayer.DiameterMm * num5 / 2.0);
			string text = I66C78YdEiX(boredPileMainBarLayer, num16);
			for (int num19 = 0; num19 < boredPileMainBarLayer.Quantity; num19++)
			{
				double num20 = (boredPileMainBarLayer.AngleOffsetDeg + (double)num19 * 360.0 / (double)boredPileMainBarLayer.Quantity) * Math.PI / 180.0 - Math.PI / 2.0;
				double num21 = num + num17 * Math.Cos(num20);
				double num22 = num2 + num17 * Math.Sin(num20);
				XQKC742usnn(boredPilePreviewScene2, num21 - num18, num22 - num18, num18 * 2.0, num18 * 2.0, text, text, 1.0, boredPileMainBarLayer.Id, "MainBar");
				boredPilePreviewScene2.HitRegions.Add(new BoredPileHitRegion
				{
					GroupKey = boredPileMainBarLayer.Id,
					Left = num21 - num18 - 6.0,
					Top = num22 - num18 - 6.0,
					Right = num21 + num18 + 6.0,
					Bottom = num22 + num18 + 6.0
				});
			}
		}
		double num23 = num14 - num13 - 2.0;
		if (!(boredPileDetailModel_0.StiffenerRingSpacingMm <= 0.0) && num23 > 25.0)
		{
			XQKC742usnn(boredPilePreviewScene2, num - num23, num2 - num23, num23 * 2.0, num23 * 2.0, "#FFA726", "Transparent", 2.0, "STIFFENER_RING", "Ring");
		}
		if (boredPileDetailModel_0.HasConcreteSpacers)
		{
			int num24 = Math.Max(1, boredPileDetailModel_0.ConcreteSpacerCountPerLevel);
			double num25 = Math.Max(5.0, boredPileDetailModel_0.ConcreteSpacerThicknessMm * num5);
			double num26 = num25 / 2.0;
			for (int num27 = 0; num27 < num24; num27++)
			{
				double num28 = (double)num27 * Math.PI * 2.0 / (double)num24;
				double num29 = Math.Cos(num28);
				double num30 = Math.Sin(num28);
				if (Math.Abs(num29) <= 0.99)
				{
					if (Math.Abs(num30) <= 0.99)
					{
						double num31 = (0.0 - num30) * num26;
						double num32 = num29 * num26;
						double num33 = num + num8 * num29;
						double num34 = num2 + num8 * num30;
						double num35 = num + num3 * num29;
						double num36 = num2 + num3 * num30;
						AddLine(boredPilePreviewScene2, num33 + num31, num34 + num32, num35 + num31, num36 + num32, "#ECEFF1", 1.2, "", "SPACER", "Spacer");
						AddLine(boredPilePreviewScene2, num35 + num31, num36 + num32, num35 - num31, num36 - num32, "#ECEFF1", 1.2, "", "SPACER", "Spacer");
						AddLine(boredPilePreviewScene2, num35 - num31, num36 - num32, num33 - num31, num34 - num32, "#ECEFF1", 1.2, "", "SPACER", "Spacer");
						AddLine(boredPilePreviewScene2, num33 - num31, num34 - num32, num33 + num31, num34 + num32, "#ECEFF1", 1.2, "", "SPACER", "Spacer");
					}
					else
					{
						double double_ = ((!(num30 <= 0.0)) ? (num2 + num8) : (num2 - num3));
						double double_2 = num3 - num8;
						IVLC7E6amF3(boredPilePreviewScene2, num - num26, double_, num25, double_2, "#ECEFF1", "#37474F", 1.2, "SPACER", "Spacer");
					}
				}
				else
				{
					double double_3 = ((num29 <= 0.0) ? (num - num3) : (num + num8));
					double double_4 = num3 - num8;
					IVLC7E6amF3(boredPilePreviewScene2, double_3, num2 - num26, double_4, num25, "#ECEFF1", "#37474F", 1.2, "SPACER", "Spacer");
				}
			}
		}
		if (boredPileDetailModel_0.HasUltrasonicTubes)
		{
			double double_5 = Math.Max(1.4, boredPileDetailModel_0.TubeRetainingBarDiameterMm * num5);
			double double_6 = Math.Max(8.0, boredPileDetailModel_0.TubeRetainingBarWeldLengthMm * num5);
			if (boredPileDetailModel_0.HasTipTube && boredPileDetailModel_0.TipTubeCount > 0)
			{
				double num37 = Math.Max(6.0, boredPileDetailModel_0.TipTubeDiameterMm * num5 / 2.0);
				double num38 = num23 - num37;
				double num39 = -Math.PI / 2.0;
				double num40 = num + num38 * Math.Cos(num39);
				double num41 = num2 + num38 * Math.Sin(num39);
				if (boredPileDetailModel_0.HasTubeRetainingBars)
				{
					WOkC7KiP3in(boredPilePreviewScene2, num, num2, num23, num39, num38, num37, double_5, double_6, "TIP_TUBE");
				}
				XQKC742usnn(boredPilePreviewScene2, num40 - num37, num41 - num37, num37 * 2.0, num37 * 2.0, "#FFD54F", "#302814", 1.8, "TIP_TUBE", "Tube");
				double num42 = Math.Max(2.5, num37 - 1.8 * num5);
				XQKC742usnn(boredPilePreviewScene2, num40 - num42, num41 - num42, num42 * 2.0, num42 * 2.0, "#FFD54F", "#0C1218", 0.9, "TIP_TUBE", "Tube");
			}
			if (boredPileDetailModel_0.UltrasonicTubeCount > 0)
			{
				double num43 = Math.Max(4.5, boredPileDetailModel_0.UltrasonicTubeDiameterMm * num5 / 2.0);
				double num44 = num23 - num43;
				int ultrasonicTubeCount = boredPileDetailModel_0.UltrasonicTubeCount;
				for (int num45 = 0; num45 < ultrasonicTubeCount; num45++)
				{
					double num46 = (boredPileDetailModel_0.HasTipTube ? (-Math.PI / 2.0 + (double)(num45 + 1) * (Math.PI * 2.0 / (double)(ultrasonicTubeCount + 1))) : ((double)num45 * Math.PI * 2.0 / (double)ultrasonicTubeCount - Math.PI / 2.0));
					double num47 = num + num44 * Math.Cos(num46);
					double num48 = num2 + num44 * Math.Sin(num46);
					if (boredPileDetailModel_0.HasTubeRetainingBars)
					{
						WOkC7KiP3in(boredPilePreviewScene2, num, num2, num23, num46, num44, num43, double_5, double_6, "TUBE");
					}
					XQKC742usnn(boredPilePreviewScene2, num47 - num43, num48 - num43, num43 * 2.0, num43 * 2.0, "#FF4081", "#331824", 1.6, "TUBE", "Tube");
					double num49 = Math.Max(2.0, num43 - 1.8 * num5);
					XQKC742usnn(boredPilePreviewScene2, num47 - num49, num48 - num49, num49 * 2.0, num49 * 2.0, "#FF4081", "#0C1218", 0.9, "TUBE", "Tube");
				}
			}
		}
		AddText(boredPilePreviewScene2, num, num2 - 10.0, $"D{boredPileDetailModel_0.DiameterMm:0}", "#FFFFFF", 16.0, "Bold", 0.0, "SECTION", "Structure", centered: true);
		AddText(boredPilePreviewScene2, num, num2 + 12.0, $"c = {boredPileDetailModel_0.CoverMm:0} mm", "#9EABB5", 10.0, "Normal", 0.0, "SECTION", "Structure", centered: true);
		string text2 = ((list.Count <= 0) ? "Không có thép" : string.Join(" + ", list.Select((BoredPileMainBarLayer x) => $"{x.Quantity}Ø{x.DiameterMm:0}")));
		AddText(boredPilePreviewScene2, num, num2 + 148.0, text2, "#DCE4EA", 11.0, "Bold", 0.0, "SECTION", "Structure", centered: true);
		boredPilePreviewScene2.YvWCOgIkSlq(string_1);
		return boredPilePreviewScene2;
	}

	private static double BQpC71mbY1h(BoredPilePreviewScene boredPilePreviewScene_0, BoredPileDetailModel boredPileDetailModel_0, double double_0, double double_1, double double_2, double double_3)
	{
		double double_4 = double_1 - double_0 + 36.0;
		double num = 28.0;
		double double_5 = double_0 - 18.0;
		double double_6 = double_2 - num;
		IVLC7E6amF3(boredPilePreviewScene_0, double_5, double_6, double_4, num, "#9EABB5", "#08182020", 1.2, "CAP", "Structure");
		double num2 = Math.Max(6.0, boredPileDetailModel_0.DowelLengthMm / Math.Max(1.0, boredPileDetailModel_0.LengthMm) * double_3);
		MW7C7gCAiYp(boredPilePreviewScene_0, double_1 + 12.0, double_2, double_1 + 12.0, double_2 - num2, $"{boredPileDetailModel_0.DowelLengthMm:0}", "#F4F7FA", "DOWEL", bool_0: true);
		boredPilePreviewScene_0.HitRegions.Add(new BoredPileHitRegion
		{
			GroupKey = "DOWEL",
			Left = double_0 - 4.0,
			Top = double_2 - num2 - 4.0,
			Right = double_1 + 26.0,
			Bottom = double_2 + 16.0
		});
		return num2;
	}

	private static void cqkC77DPW5p(BoredPilePreviewScene boredPilePreviewScene_0, BoredPileDetailModel boredPileDetailModel_0, IReadOnlyList<BoredPileMainBarLayer> ireadOnlyList_0, IReadOnlyList<BoredPileCageSegment> ireadOnlyList_1, double double_0, double double_1, double double_2, Func<double, double> func_0)
	{
		double num = 250.0;
		double num2 = 110.0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			BoredPileMainBarLayer boredPileMainBarLayer = ireadOnlyList_0[i];
			string text = I66C78YdEiX(boredPileMainBarLayer, i);
			IReadOnlyList<BoredPileCageSegment> readOnlyList = ((!boredPileMainBarLayer.IsBase) ? BoredPileCageCalculator.vjPC72eJ1p1(boredPileMainBarLayer, boredPileDetailModel_0.StockLengthMm, boredPileDetailModel_0.LapMultiplier) : ireadOnlyList_1);
			double num3 = num + (double)i * num2;
			double num4 = num3 + 35.0;
			double num5 = num4 + 38.0;
			AddText(boredPilePreviewScene_0, num4, double_0 - 18.0, boredPileMainBarLayer.Name, text, 8.5, "Bold", 0.0, boredPileMainBarLayer.Id, "ShopBar", centered: true);
			foreach (BoredPileCageSegment item in readOnlyList)
			{
				double num6 = ((item.Number > 1) ? (num4 + ((item.Number % 2 != 0) ? (-5.0) : 5.0)) : num4);
				double num7 = ((item.StartMm >= 0.0) ? func_0(item.StartMm) : (double_0 - Math.Abs(item.StartMm) / Math.Max(1.0, boredPileDetailModel_0.DowelLengthMm) * double_2));
				double num8 = func_0(item.EndMm);
				double num9 = Math.Abs(num8 - num7);
				string display = boredPileMainBarLayer.Display;
				string object_ = $"{item.LengthMm:0}";
				double x = num6 - 18.0;
				double num10 = num6 + 16.0;
				AddLine(boredPilePreviewScene_0, num6, num7, num6, num8, text, 1.8, "", boredPileMainBarLayer.Id, "ShopBar");
				AddLine(boredPilePreviewScene_0, num6 + 2.0, num7, num10 + 2.0, num7, "#F4F7FA", 0.8, "", boredPileMainBarLayer.Id, "Dimension");
				AddLine(boredPilePreviewScene_0, num6 + 2.0, num8, num10 + 2.0, num8, "#F4F7FA", 0.8, "", boredPileMainBarLayer.Id, "Dimension");
				if (num9 >= 40.0)
				{
					AddText(boredPilePreviewScene_0, x, (num7 + num8) / 2.0 - (double)display.Length * 2.8, display, text, 9.0, "Bold", -90.0, boredPileMainBarLayer.Id, "ShopBar");
					MW7C7gCAiYp(boredPilePreviewScene_0, num10, num8, num10, num7, object_, "#F4F7FA", $"SHOP_LENGTH_{boredPileMainBarLayer.Id}_{item.Number}", bool_0: true);
				}
				else
				{
					AddText(boredPilePreviewScene_0, num6 - (double)display.Length * 6.0 - 6.0, (num7 + num8) / 2.0 - 5.0, display, text, 8.5, "Bold", 0.0, boredPileMainBarLayer.Id, "ShopBar");
					r51C7qOS6DH(boredPilePreviewScene_0, num10, num8, num10, num7, object_, "#F4F7FA", $"SHOP_LENGTH_{boredPileMainBarLayer.Id}_{item.Number}");
				}
			}
			foreach (BoredPileCageSegment item2 in readOnlyList.Skip(1))
			{
				double num11 = func_0(item2.LapStartMm);
				double num12 = func_0(item2.LapEndMm);
				string key = $"SHOP_{boredPileMainBarLayer.Id}_{item2.Number}";
				AddLine(boredPilePreviewScene_0, num5, num11, num5, num12, "#F4F7FA", 1.0, "", key, "Dimension");
				AddLine(boredPilePreviewScene_0, num5 - 2.5, num11, num5 + 2.5, num11, "#F4F7FA", 1.0, "", key, "Dimension");
				AddLine(boredPilePreviewScene_0, num5 - 2.5, num12, num5 + 2.5, num12, "#F4F7FA", 1.0, "", key, "Dimension");
				double value = item2.LapEndMm - item2.LapStartMm;
				AddText(boredPilePreviewScene_0, num5 + 5.0, (num11 + num12) / 2.0 - 4.5, $"{value:0}", "#F4F7FA", 8.5, "Normal", 0.0, key, "Dimension");
			}
			boredPilePreviewScene_0.HitRegions.Add(new BoredPileHitRegion
			{
				GroupKey = boredPileMainBarLayer.Id,
				Left = num3 - 5.0,
				Top = 20.0,
				Right = num3 + num2 - 5.0,
				Bottom = double_1 + 5.0
			});
		}
	}

	private static void sYAC7OYSowS(BoredPilePreviewScene boredPilePreviewScene_0, BoredPileDetailModel boredPileDetailModel_0, IReadOnlyList<BoredPileMainBarLayer> ireadOnlyList_0)
	{
		double num = 55.0;
		AddText(boredPilePreviewScene_0, 600.0, 37.0, "CHÚ GIẢI", "#DCE4EA", 8.5, "Bold", 0.0, "LEGEND", "Legend");
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			BoredPileMainBarLayer boredPileMainBarLayer = ireadOnlyList_0[i];
			string text = I66C78YdEiX(boredPileMainBarLayer, i);
			AddLine(boredPilePreviewScene_0, 600.0, num + 4.0, 612.0, num + 4.0, text, 2.2, "", boredPileMainBarLayer.Id, "Legend");
			AddText(boredPilePreviewScene_0, 616.0, num, boredPileMainBarLayer.Name + ": " + boredPileMainBarLayer.Display, text, 7.5, "Normal", 0.0, boredPileMainBarLayer.Id, "Legend");
			num += 17.0;
		}
		AddLine(boredPilePreviewScene_0, 600.0, num + 4.0, 612.0, num + 4.0, "#66C6CD", 2.0, "", "LEGEND", "Legend");
		AddText(boredPilePreviewScene_0, 616.0, num, "Đai xoắn", "#66C6CD", 7.5, "Normal", 0.0, "LEGEND", "Legend");
		num += 17.0;
		AddLine(boredPilePreviewScene_0, 600.0, num + 4.0, 612.0, num + 4.0, "#FFA726", 2.0, "", "LEGEND", "Legend");
		AddText(boredPilePreviewScene_0, 616.0, num, $"Thép giá Ø{boredPileDetailModel_0.StiffenerRingDiameterMm:0}a{boredPileDetailModel_0.StiffenerRingSpacingMm:0}", "#FFA726", 7.5, "Normal", 0.0, "LEGEND", "Legend");
	}

	private static void r51C7qOS6DH(BoredPilePreviewScene boredPilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, object object_1, string string_1, string string_2)
	{
		AddLine(boredPilePreviewScene_0, double_0, double_1, double_2, double_3, string_1, 1.0, "", string_2, "Dimension");
		AddLine(boredPilePreviewScene_0, double_0 - 3.0, double_1, double_0 + 3.0, double_1, string_1, 1.0, "", string_2, "Dimension");
		AddLine(boredPilePreviewScene_0, double_2 - 3.0, double_3, double_2 + 3.0, double_3, string_1, 1.0, "", string_2, "Dimension");
		AddText(boredPilePreviewScene_0, double_0 + 5.0, (double_1 + double_3) / 2.0 - 4.5, object_1, string_1, 8.5, "Normal", 0.0, string_2, "Dimension");
	}

	private static void MW7C7gCAiYp(BoredPilePreviewScene boredPilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, object object_1, string string_1, string string_2, bool bool_0)
	{
		AddLine(boredPilePreviewScene_0, double_0, double_1, double_2, double_3, string_1, 1.0, "", string_2, "Dimension");
		if (bool_0)
		{
			AddLine(boredPilePreviewScene_0, double_0 - 3.0, double_1, double_0 + 3.0, double_1, string_1, 1.0, "", string_2, "Dimension");
			AddLine(boredPilePreviewScene_0, double_2 - 3.0, double_3, double_2 + 3.0, double_3, string_1, 1.0, "", string_2, "Dimension");
			AddText(boredPilePreviewScene_0, double_0 + 8.0, (double_1 + double_3) / 2.0 - (double)((string)(object_1 ?? "")).Length * 3.0, object_1, string_1, 10.0, "Normal", -90.0, string_2, "Dimension");
		}
		else
		{
			AddLine(boredPilePreviewScene_0, double_0, double_1 - 3.0, double_0, double_1 + 3.0, string_1, 1.0, "", string_2, "Dimension");
			AddLine(boredPilePreviewScene_0, double_2, double_3 - 3.0, double_2, double_3 + 3.0, string_1, 1.0, "", string_2, "Dimension");
			AddText(boredPilePreviewScene_0, (double_0 + double_2) / 2.0 - (double)((string)(object_1 ?? "")).Length * 3.0, double_1 - 15.0, object_1, string_1, 10.0, "Normal", 0.0, string_2, "Dimension");
		}
	}

	private static void IGDC7a08a0V(BoredPilePreviewScene boredPilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_1, string string_2, string string_3, bool bool_0)
	{
		AddLine(boredPilePreviewScene_0, double_0, double_1, double_2, double_3, string_2, 1.0, "", string_3, "Dimension");
		if (bool_0)
		{
			AddLine(boredPilePreviewScene_0, double_0 - 3.0, double_1, double_0 + 3.0, double_1, string_2, 1.0, "", string_3, "Dimension");
			AddLine(boredPilePreviewScene_0, double_2 - 3.0, double_3, double_2 + 3.0, double_3, string_2, 1.0, "", string_3, "Dimension");
			AddText(boredPilePreviewScene_0, double_0 - 15.0, (double_1 + double_3) / 2.0 - (double)(string_1 ?? "").Length * 3.0, string_1, string_2, 10.0, "Normal", -90.0, string_3, "Dimension");
		}
		else
		{
			AddLine(boredPilePreviewScene_0, double_0, double_1 - 3.0, double_0, double_1 + 3.0, string_2, 1.0, "", string_3, "Dimension");
			AddLine(boredPilePreviewScene_0, double_2, double_3 - 3.0, double_2, double_3 + 3.0, string_2, 1.0, "", string_3, "Dimension");
			AddText(boredPilePreviewScene_0, (double_0 + double_2) / 2.0 - (double)(string_1 ?? "").Length * 3.0, double_1 - 15.0, string_1, string_2, 10.0, "Normal", 0.0, string_3, "Dimension");
		}
	}

	private static void WOkC7KiP3in(BoredPilePreviewScene boredPilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, object object_1)
	{
		string stroke = "#E040FB";
		string stroke2 = "#FF80AB";
		double num = Math.Cos(double_3);
		double num2 = Math.Sin(double_3);
		double num3 = double_0 + double_4 * num;
		double num4 = double_1 + double_4 * num2;
		double num5 = double_5 + double_6 / 2.0;
		double num6 = num;
		double num7 = num2;
		double num8 = 0.0 - num2;
		double num9 = num;
		int num10 = 10;
		double num11 = -1.35;
		double num12 = 1.35;
		double x = 0.0;
		double y = 0.0;
		for (int i = 0; i <= num10; i++)
		{
			double num13 = (double)i / (double)num10;
			double num14 = num11 + num13 * (num12 - num11);
			double num15 = num3 + num5 * ((0.0 - num6) * Math.Cos(num14) + num8 * Math.Sin(num14));
			double num16 = num4 + num5 * ((0.0 - num7) * Math.Cos(num14) + num9 * Math.Sin(num14));
			if (i > 0)
			{
				AddLine(boredPilePreviewScene_0, x, y, num15, num16, stroke, double_6, "", object_1, "Ring");
			}
			x = num15;
			y = num16;
		}
		double x2 = num3 + num5 * ((0.0 - num6) * Math.Cos(num11) + num8 * Math.Sin(num11));
		double y2 = num4 + num5 * ((0.0 - num7) * Math.Cos(num11) + num9 * Math.Sin(num11));
		double x3 = num3 + num5 * ((0.0 - num6) * Math.Cos(num12) + num8 * Math.Sin(num12));
		double y3 = num4 + num5 * ((0.0 - num7) * Math.Cos(num12) + num9 * Math.Sin(num12));
		double num17 = Math.Max(20.0, double_2 - 1.0);
		double num18 = (double_5 + 6.0) / double_2;
		double num19 = double_7 / double_2;
		double num20 = double_3 - num18;
		double num21 = double_0 + num17 * Math.Cos(num20);
		double num22 = double_1 + num17 * Math.Sin(num20);
		double num23 = double_3 + num18;
		double num24 = double_0 + num17 * Math.Cos(num23);
		double num25 = double_1 + num17 * Math.Sin(num23);
		AddLine(boredPilePreviewScene_0, x2, y2, num21, num22, stroke, double_6, "", object_1, "Ring");
		AddLine(boredPilePreviewScene_0, x3, y3, num24, num25, stroke, double_6, "", object_1, "Ring");
		int num26 = 8;
		double x4 = num21;
		double y4 = num22;
		for (int j = 1; j <= num26; j++)
		{
			double num27 = num20 - (double)j / (double)num26 * num19;
			double num28 = double_0 + num17 * Math.Cos(num27);
			double num29 = double_1 + num17 * Math.Sin(num27);
			AddLine(boredPilePreviewScene_0, x4, y4, num28, num29, stroke, double_6, "", object_1, "Ring");
			if (j % 2 == 0)
			{
				double num30 = Math.Cos(num27);
				double num31 = Math.Sin(num27);
				double num32 = 0.0 - Math.Sin(num27);
				double num33 = Math.Cos(num27);
				double x5 = num28 - 1.0 * num30 - 1.5 * num32;
				double y5 = num29 - 1.0 * num31 - 1.5 * num33;
				double x6 = num28 + 2.5 * num30 + 1.5 * num32;
				double y6 = num29 + 2.5 * num31 + 1.5 * num33;
				AddLine(boredPilePreviewScene_0, x5, y5, x6, y6, stroke2, 0.9, "", object_1, "Ring");
			}
			x4 = num28;
			y4 = num29;
		}
		x4 = num24;
		y4 = num25;
		for (int k = 1; k <= num26; k++)
		{
			double num34 = num23 + (double)k / (double)num26 * num19;
			double num35 = double_0 + num17 * Math.Cos(num34);
			double num36 = double_1 + num17 * Math.Sin(num34);
			AddLine(boredPilePreviewScene_0, x4, y4, num35, num36, stroke, double_6, "", object_1, "Ring");
			if (k % 2 == 0)
			{
				double num37 = Math.Cos(num34);
				double num38 = Math.Sin(num34);
				double num39 = 0.0 - Math.Sin(num34);
				double num40 = Math.Cos(num34);
				double x7 = num35 - 1.0 * num37 + 1.5 * num39;
				double y7 = num36 - 1.0 * num38 + 1.5 * num40;
				double x8 = num35 + 2.5 * num37 - 1.5 * num39;
				double y8 = num36 + 2.5 * num38 - 1.5 * num40;
				AddLine(boredPilePreviewScene_0, x7, y7, x8, y8, stroke2, 0.9, "", object_1, "Ring");
			}
			x4 = num35;
			y4 = num36;
		}
	}

	private static void AddLine(BoredPilePreviewScene scene, double x1, double y1, double x2, double y2, string stroke, double thickness, string dash, object key, object category)
	{
		scene.Lines.Add(new BoredPilePreviewLine
		{
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			Stroke = stroke,
			BaseThickness = thickness,
			Thickness = thickness,
			DashArray = dash,
			GroupKey = (string)(key ?? ""),
			Category = (string)(category ?? "")
		});
	}

	private static void IVLC7E6amF3(BoredPilePreviewScene boredPilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_1, string string_2, double double_4, object object_1, object object_2)
	{
		boredPilePreviewScene_0.Rectangles.Add(new BoredPilePreviewRect
		{
			X = double_0,
			Y = double_1,
			Width = Math.Max(0.0, double_2),
			Height = Math.Max(0.0, double_3),
			Stroke = string_1,
			Fill = string_2,
			BaseThickness = double_4,
			Thickness = double_4,
			GroupKey = (string)(object_1 ?? ""),
			Category = (string)(object_2 ?? "")
		});
	}

	private static void XQKC742usnn(BoredPilePreviewScene boredPilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_1, string string_2, double double_4, object object_1, object object_2)
	{
		boredPilePreviewScene_0.Ellipses.Add(new BoredPilePreviewEllipse
		{
			X = double_0,
			Y = double_1,
			Width = Math.Max(0.0, double_2),
			Height = Math.Max(0.0, double_3),
			Stroke = string_1,
			Fill = string_2,
			BaseThickness = double_4,
			Thickness = double_4,
			GroupKey = (string)(object_1 ?? ""),
			Category = (string)(object_2 ?? "")
		});
	}

	private static void AddText(BoredPilePreviewScene scene, double x, double y, object text, string color, double size, string weight, double rotation = 0.0, string key = "", string category = "Text", bool centered = false)
	{
		scene.Texts.Add(new BoredPilePreviewText
		{
			X = (centered ? (x - Math.Max(12.0, (double)((string)(text ?? "")).Length * size * 0.25)) : x),
			Y = y,
			Text = (string)(text ?? ""),
			Color = color,
			BaseFontSize = size,
			FontSize = size,
			FontWeight = weight,
			Rotation = rotation,
			GroupKey = (key ?? ""),
			Category = (category ?? "")
		});
	}

	static BoredPilePreviewBuilder()
	{
		cW2C7ovw9Hj = new string[6] { "#FF7043", "#FFCA28", "#26A69A", "#AB47BC", "#42A5F5", "#8D6E63" };
	}

	internal static bool E6BmBNwYuDOmWfXvnxC1()
	{
		return SnNOW1wY5alurkrIt1OW == null;
	}
}
