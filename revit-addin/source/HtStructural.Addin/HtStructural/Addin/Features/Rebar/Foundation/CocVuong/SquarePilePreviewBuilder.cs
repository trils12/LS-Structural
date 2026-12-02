using System;
using System.Globalization;
using System.Linq;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public static class SquarePilePreviewBuilder
{
	internal static object LunaY2QLMvklbwFPXExU;

	public static SquarePilePreviewScene IYWigek1Q4b(SquarePileDetailModel squarePileDetailModel_0, string string_0)
	{
		if (squarePileDetailModel_0 != null)
		{
			SquarePilePreviewScene squarePilePreviewScene2 = new SquarePilePreviewScene
			{
				Width = 1120.0,
				Height = 960.0
			};
			double alPROntPUVi = 785.0;
			double C0lROV6TnyG = Math.Max(1.0, squarePileDetailModel_0.LengthMm);
			double num = Math.Max(46.0, Math.Min(66.0, squarePileDetailModel_0.WidthMm * 0.18));
			double num2 = 880.0;
			double num3 = num2 - num / 2.0;
			double num4 = num2 + num / 2.0;
			Func<double, double> func = (double station) => 105.0 + Math.Max(0.0, Math.Min(C0lROV6TnyG, station)) / C0lROV6TnyG * alPROntPUVi;
			tOPigmtZ2KC(squarePilePreviewScene2, squarePileDetailModel_0);
			AddLine(squarePilePreviewScene2, 380.0, 45.0, 380.0, 925.0, "#9EABB5", 0.8, "", "DIVIDER", "Structure");
			AddText(squarePilePreviewScene2, 720.0, 22.0, $"MẶT ĐỨNG CỌC {squarePileDetailModel_0.HostMark} ({squarePileDetailModel_0.SegmentKindText.ToUpperInvariant()})", "#DCE4EA", 14.0, "Bold");
			AddText(squarePilePreviewScene2, 740.0, 46.0, $"{squarePileDetailModel_0.DimensionDisplay} · Bê tông B25 / C25 · Lớp bảo vệ c={squarePileDetailModel_0.CoverMm:0}mm", "#9EABB5", 12.0, "Normal");
			double num5 = ((!squarePileDetailModel_0.IsTipSegment) ? 0.0 : Math.Max(30.0, squarePileDetailModel_0.TipLengthMm / C0lROV6TnyG * alPROntPUVi));
			double num6 = 890.0 - num5;
			double num7 = num * 0.28;
			if (squarePileDetailModel_0.IsTipSegment)
			{
				t6Tigj7IB7v(squarePilePreviewScene2, num3, 105.0, num, num6 - 105.0, "#9EABB5", "#15202830", 1.4, "PILE_BODY", "Structure");
				string string_1 = string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1} {2:F1},{3:F1} {4:F1},{5:F1} {6:F1},{7:F1}", num3, num6, num4, num6, num2 + num7 / 2.0, 890.0, num2 - num7 / 2.0, 890.0);
				VmPigcTRSFe(squarePilePreviewScene2, string_1, "#9EABB5", "#15202830", 1.4, "PILE_BODY", "Structure");
				AddLine(squarePilePreviewScene2, num2 - num7 / 2.0, 890.0, num2 + num7 / 2.0, 890.0, "#9EABB5", 1.4, "", "PILE_BODY", "Structure");
				AddLine(squarePilePreviewScene2, num3, num6, num4, num6, "#9EABB5", 0.8, "4 3", "PILE_BODY", "Structure");
			}
			else
			{
				t6Tigj7IB7v(squarePilePreviewScene2, num3, 105.0, num, alPROntPUVi, "#9EABB5", "#15202830", 1.4, "PILE_BODY", "Structure");
				AddLine(squarePilePreviewScene2, num3 - 4.0, 890.0, num4 + 4.0, 890.0, "#9EABB5", 1.8, "", "PILE_BODY", "Structure");
			}
			double num8 = Math.Max(5.0, squarePileDetailModel_0.CoverMm / squarePileDetailModel_0.WidthMm * num);
			double num9 = num3 + num8;
			double num10 = num4 - num8;
			double num11 = 111.0;
			double num12 = (squarePileDetailModel_0.IsTipSegment ? 882.0 : 884.0);
			if (!squarePileDetailModel_0.IsTipSegment)
			{
				AddLine(squarePilePreviewScene2, num9, num11, num9, num12, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
				AddLine(squarePilePreviewScene2, num9, num12, num9 + 6.0, num12, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
			}
			else
			{
				AddLine(squarePilePreviewScene2, num9, num11, num9, num6, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
				AddLine(squarePilePreviewScene2, num9, num6, num2 - (num7 / 2.0 - 2.0), num12, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
			}
			if (!squarePileDetailModel_0.IsTipSegment)
			{
				AddLine(squarePilePreviewScene2, num10, num11, num10, num12, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
				AddLine(squarePilePreviewScene2, num10, num12, num10 - 6.0, num12, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
			}
			else
			{
				AddLine(squarePilePreviewScene2, num10, num11, num10, num6, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
				AddLine(squarePilePreviewScene2, num10, num6, num2 + (num7 / 2.0 - 2.0), num12, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
			}
			if (squarePileDetailModel_0.HasTopHook90)
			{
				AddLine(squarePilePreviewScene2, num9, num11, num9 + 6.0, num11, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
				AddLine(squarePilePreviewScene2, num10, num11, num10 - 6.0, num11, "#4A9FE5", 2.2, "", "MAIN_BAR", "MainBar");
			}
			if (squarePileDetailModel_0.IsTipSegment && squarePileDetailModel_0.HasCenterTipBar)
			{
				double y = num6 - 25.0;
				double y2 = 902.0;
				AddLine(squarePilePreviewScene2, num2, y, num2, y2, "#FF7043", 2.8, "", "TIP_CENTER_BAR", "TipBar");
				t6Tigj7IB7v(squarePilePreviewScene2, num2 - 4.0, 887.0, 8.0, 6.0, "#FF7043", "#FF7043", 1.0, "TIP_CENTER_BAR", "TipBar");
			}
			double num13 = (double)(squarePileDetailModel_0.EndMeshLayerCount + 1) * 6.0;
			double val = 105.0 + num13;
			double val2 = (squarePileDetailModel_0.IsTipSegment ? num6 : (890.0 - num13));
			foreach (SquarePileStirrupZone stirrupZone in squarePileDetailModel_0.StirrupZones)
			{
				double val3 = func(stirrupZone.StartMm);
				double val4 = func(stirrupZone.EndMm);
				double num14 = Math.Min(val2, Math.Max(val, val3));
				double num15 = Math.Min(val2, Math.Max(val, val4));
				double num16 = Math.Abs(num15 - num14);
				if (num16 >= 3.0)
				{
					double num17 = Math.Max(5.0, stirrupZone.SpacingMm / 50.0 * 6.5);
					int num18 = Math.Max(1, (int)Math.Round(num16 / num17));
					for (int num19 = 0; num19 <= num18; num19++)
					{
						double num20 = num14 + (num15 - num14) * (double)num19 / (double)num18;
						AddLine(squarePilePreviewScene2, num3 + 3.0, num20, num4 - 3.0, num20, "#26A69A", 1.4, "", stirrupZone.Id, "Stirrup");
					}
				}
			}
			if (squarePileDetailModel_0.IsTipSegment)
			{
				for (int num21 = 1; num21 <= 5; num21++)
				{
					double num22 = num6 + (double)num21 * (num5 / 6.0);
					double num23 = (890.0 - num22) / Math.Max(1.0, 890.0 - num6);
					double num24 = Math.Max(num7 / 2.0, (num / 2.0 - 4.0) * num23);
					AddLine(squarePilePreviewScene2, num2 - num24, num22, num2 + num24, num22, "#66C6CD", 1.4, "", "TIP_SPIRAL", "Stirrup");
				}
			}
			if (squarePileDetailModel_0.HasTopEndMesh && squarePileDetailModel_0.EndMeshLayerCount > 0)
			{
				for (int num25 = 1; num25 <= squarePileDetailModel_0.EndMeshLayerCount; num25++)
				{
					double num26 = 113.0 + (double)num25 * 6.5;
					AddLine(squarePilePreviewScene2, num3 + 2.0, num26, num4 - 2.0, num26, "#FFA726", 2.0, "", "TOP_MESH", "Mesh");
				}
			}
			if (squarePileDetailModel_0.IsBodySegment && squarePileDetailModel_0.HasBottomEndMesh && squarePileDetailModel_0.EndMeshLayerCount > 0)
			{
				for (int num27 = 1; num27 <= squarePileDetailModel_0.EndMeshLayerCount; num27++)
				{
					double num28 = 882.0 - (double)num27 * 6.5;
					AddLine(squarePilePreviewScene2, num3 + 2.0, num28, num4 - 2.0, num28, "#FFA726", 2.0, "", "BOT_MESH", "Mesh");
				}
			}
			if (squarePileDetailModel_0.HasSteelPlates)
			{
				double num29 = Math.Max(22.0, (double)(squarePileDetailModel_0.EndMeshLayerCount + 1) * 6.5);
				t6Tigj7IB7v(squarePilePreviewScene2, num3 - 2.0, 107.0, num + 4.0, num29, "#FFCA28", "#35FFCA28", 1.8, "STEEL_PLATE", "Plate");
				if (squarePileDetailModel_0.IsBodySegment)
				{
					t6Tigj7IB7v(squarePilePreviewScene2, num3 - 2.0, 890.0 - num29 - 2.0, num + 4.0, num29, "#FFCA28", "#35FFCA28", 1.8, "STEEL_PLATE", "Plate");
				}
			}
			double liftingLugDistanceMm = squarePileDetailModel_0.LiftingLugDistanceMm;
			double num30 = func(liftingLugDistanceMm);
			double num31 = func(squarePileDetailModel_0.LengthMm - liftingLugDistanceMm);
			if (squarePileDetailModel_0.HasLiftingLugs)
			{
				gLQigxfftAQ(squarePilePreviewScene2, num2, num30, num, "LUG_1");
				gLQigxfftAQ(squarePilePreviewScene2, num2, num31, num, "LUG_2");
			}
			double x = num3 - 4.0;
			double num32 = num3 - 32.0;
			foreach (SquarePileStirrupZone stirrupZone2 in squarePileDetailModel_0.StirrupZones)
			{
				double num33 = func(stirrupZone2.StartMm);
				double num34 = func(stirrupZone2.EndMm);
				vfTigT5hafv(squarePilePreviewScene2, num32, num34, num32, num33, $"{stirrupZone2.LengthMm:0}", "#F4F7FA", "DIM_ZONES");
				AddLine(squarePilePreviewScene2, x, num33, num32 - 4.0, num33, "#F4F7FA", 0.8, "", "DIM_ZONES", "Dimension");
				AddLine(squarePilePreviewScene2, x, num34, num32 - 4.0, num34, "#F4F7FA", 0.8, "", "DIM_ZONES", "Dimension");
			}
			double num35 = num3 - 72.0;
			if (squarePileDetailModel_0.HasLiftingLugs)
			{
				vfTigT5hafv(squarePilePreviewScene2, num35, num30, num35, 105.0, $"{liftingLugDistanceMm:0}", "#F4F7FA", "DIM_LUG");
				AddLine(squarePilePreviewScene2, x, 105.0, num35 - 4.0, 105.0, "#F4F7FA", 0.8, "", "DIM_LUG", "Dimension");
				AddLine(squarePilePreviewScene2, x, num30, num35 - 4.0, num30, "#F4F7FA", 0.8, "", "DIM_LUG", "Dimension");
				double value = squarePileDetailModel_0.LengthMm - 2.0 * liftingLugDistanceMm;
				vfTigT5hafv(squarePilePreviewScene2, num35, num31, num35, num30, $"{value:0}", "#F4F7FA", "DIM_LUG");
				AddLine(squarePilePreviewScene2, x, num31, num35 - 4.0, num31, "#F4F7FA", 0.8, "", "DIM_LUG", "Dimension");
				vfTigT5hafv(squarePilePreviewScene2, num35, 890.0, num35, num31, $"{liftingLugDistanceMm:0}", "#F4F7FA", "DIM_LUG");
				AddLine(squarePilePreviewScene2, x, 890.0, num35 - 4.0, 890.0, "#F4F7FA", 0.8, "", "DIM_LUG", "Dimension");
			}
			double num36 = num3 - 112.0;
			double num37 = ((!squarePileDetailModel_0.HasSteelPlates) ? ((double)squarePileDetailModel_0.EndMeshLayerCount * squarePileDetailModel_0.EndMeshSpacingMm) : squarePileDetailModel_0.PlateLengthMm);
			if (!(num37 >= 100.0))
			{
				num37 = 200.0;
			}
			double num38 = func(num37);
			vfTigT5hafv(squarePilePreviewScene2, num36, num38, num36, 105.0, $"{num37:0}", "#F4F7FA", "DIM_STRUCT");
			AddLine(squarePilePreviewScene2, x, 105.0, num36 - 4.0, 105.0, "#F4F7FA", 0.8, "", "DIM_STRUCT", "Dimension");
			AddLine(squarePilePreviewScene2, x, num38, num36 - 4.0, num38, "#F4F7FA", 0.8, "", "DIM_STRUCT", "Dimension");
			if (!squarePileDetailModel_0.IsTipSegment)
			{
				double value2 = squarePileDetailModel_0.LengthMm - 2.0 * num37;
				double num39 = func(squarePileDetailModel_0.LengthMm - num37);
				vfTigT5hafv(squarePilePreviewScene2, num36, num39, num36, num38, $"{value2:0}", "#F4F7FA", "DIM_STRUCT");
				AddLine(squarePilePreviewScene2, x, num39, num36 - 4.0, num39, "#F4F7FA", 0.8, "", "DIM_STRUCT", "Dimension");
				vfTigT5hafv(squarePilePreviewScene2, num36, 890.0, num36, num39, $"{num37:0}", "#F4F7FA", "DIM_STRUCT");
				AddLine(squarePilePreviewScene2, x, 890.0, num36 - 4.0, 890.0, "#F4F7FA", 0.8, "", "DIM_STRUCT", "Dimension");
			}
			else
			{
				double value3 = squarePileDetailModel_0.LengthMm - num37 - squarePileDetailModel_0.TipLengthMm;
				vfTigT5hafv(squarePilePreviewScene2, num36, num6, num36, num38, $"{value3:0}", "#F4F7FA", "DIM_STRUCT");
				AddLine(squarePilePreviewScene2, x, num6, num36 - 4.0, num6, "#F4F7FA", 0.8, "", "DIM_STRUCT", "Dimension");
				vfTigT5hafv(squarePilePreviewScene2, num36, 890.0, num36, num6, $"{squarePileDetailModel_0.TipLengthMm:0}", "#F4F7FA", "DIM_STRUCT");
				AddLine(squarePilePreviewScene2, x, 890.0, num36 - 4.0, 890.0, "#F4F7FA", 0.8, "", "DIM_STRUCT", "Dimension");
			}
			double num40 = num3 - 152.0;
			vfTigT5hafv(squarePilePreviewScene2, num40, 890.0, num40, 105.0, $"{squarePileDetailModel_0.LengthMm:0}", "#F4F7FA", "DIM_TOTAL");
			AddLine(squarePilePreviewScene2, x, 105.0, num40 - 4.0, 105.0, "#F4F7FA", 0.8, "", "DIM_TOTAL", "Dimension");
			AddLine(squarePilePreviewScene2, x, 890.0, num40 - 4.0, 890.0, "#F4F7FA", 0.8, "", "DIM_TOTAL", "Dimension");
			squarePilePreviewScene2.YpQiqpAidAC(string_0);
			return squarePilePreviewScene2;
		}
		throw new ArgumentNullException("model");
	}

	public static SquarePilePreviewScene FUKigljPgFs(SquarePileDetailModel squarePileDetailModel_0, string string_0)
	{
		if (squarePileDetailModel_0 != null)
		{
			SquarePilePreviewScene squarePilePreviewScene2 = new SquarePilePreviewScene
			{
				Width = 640.0,
				Height = 640.0
			};
			double num = 310.0;
			double num2 = 280.0;
			double num3 = 250.0;
			double num4 = 185.0;
			double num5 = 155.0;
			AddText(squarePilePreviewScene2, 130.0, 25.0, $"MẶT CẮT 1-1 (TIẾT DIỆN CỌC {squarePileDetailModel_0.WidthMm:0}x{squarePileDetailModel_0.HeightMm:0})", "#DCE4EA", 14.0, "Bold");
			AddText(squarePilePreviewScene2, 160.0, 48.0, $"4 Thép chủ Ø{squarePileDetailModel_0.MainBarDiameterMm:0} · Đai hộp Ø{squarePileDetailModel_0.StirrupZones.FirstOrDefault()?.DiameterMm ?? 6.0:0}", "#9EABB5", 12.0, "Normal");
			t6Tigj7IB7v(squarePilePreviewScene2, num4, num5, num3, num3, "#9EABB5", "#15202830", 2.0, "PILE_BODY", "Structure");
			double num6 = Math.Max(12.0, squarePileDetailModel_0.CoverMm / squarePileDetailModel_0.WidthMm * num3);
			double num7 = num4 + num6;
			double num8 = num5 + num6;
			double num9 = num3 - 2.0 * num6;
			t6Tigj7IB7v(squarePilePreviewScene2, num7, num8, num9, num9, "#26A69A", "#00000000", 2.2, "STIRRUP", "Stirrup");
			double num10 = num7 + num9;
			double num11 = num8;
			AddLine(squarePilePreviewScene2, num10, num11, num10 - 22.0, num11 + 22.0, "#26A69A", 2.2, "", "STIRRUP", "Stirrup");
			AddLine(squarePilePreviewScene2, num10, num11 + 6.0, num10 - 22.0, num11 + 28.0, "#26A69A", 2.2, "", "STIRRUP", "Stirrup");
			double num12 = Math.Max(6.0, squarePileDetailModel_0.MainBarDiameterMm * 0.45);
			double num13 = num6 + num12 + 2.0;
			JGOigNKt93N(squarePilePreviewScene2, num4 + num13 - num12, num5 + num13 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
			JGOigNKt93N(squarePilePreviewScene2, num4 + num3 - num13 - num12, num5 + num13 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
			JGOigNKt93N(squarePilePreviewScene2, num4 + num13 - num12, num5 + num3 - num13 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
			JGOigNKt93N(squarePilePreviewScene2, num4 + num3 - num13 - num12, num5 + num3 - num13 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
			if (squarePileDetailModel_0.TotalMainBarCount >= 8)
			{
				JGOigNKt93N(squarePilePreviewScene2, num - num12, num5 + num13 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
				JGOigNKt93N(squarePilePreviewScene2, num - num12, num5 + num3 - num13 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
				JGOigNKt93N(squarePilePreviewScene2, num4 + num13 - num12, num2 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
				JGOigNKt93N(squarePilePreviewScene2, num4 + num3 - num13 - num12, num2 - num12, num12 * 2.0, num12 * 2.0, "#4A9FE5", "#4A9FE5", 1.0, "MAIN_BAR", "MainBar");
			}
			double num14 = num5 + num3 + 40.0;
			WwSig32lxSy(squarePilePreviewScene2, num4, num14, num4 + num3, num14, $"{squarePileDetailModel_0.WidthMm:0}", "#F4F7FA", "DIM_SEC");
			AddLine(squarePilePreviewScene2, num4, num5 + num3 + 2.0, num4, num14 + 4.0, "#F4F7FA", 0.8, "", "DIM_SEC", "Dimension");
			AddLine(squarePilePreviewScene2, num4 + num3, num5 + num3 + 2.0, num4 + num3, num14 + 4.0, "#F4F7FA", 0.8, "", "DIM_SEC", "Dimension");
			double num15 = num4 + num3 + 40.0;
			vfTigT5hafv(squarePilePreviewScene2, num15, num5 + num3, num15, num5, $"{squarePileDetailModel_0.HeightMm:0}", "#F4F7FA", "DIM_SEC");
			AddLine(squarePilePreviewScene2, num4 + num3 + 2.0, num5, num15 + 4.0, num5, "#F4F7FA", 0.8, "", "DIM_SEC", "Dimension");
			AddLine(squarePilePreviewScene2, num4 + num3 + 2.0, num5 + num3, num15 + 4.0, num5 + num3, "#F4F7FA", 0.8, "", "DIM_SEC", "Dimension");
			AddText(squarePilePreviewScene2, num - 120.0, num14 + 40.0, $"Lớp bảo vệ cốt thép c = {squarePileDetailModel_0.CoverMm:0} mm", "#F4F7FA", 12.0, "Bold");
			AddText(squarePilePreviewScene2, num - 100.0, num14 + 64.0, squarePileDetailModel_0.MainBarDisplay + " (Thép CB300-V / CB400-V)", "#4A9FE5", 12.0, "Bold");
			squarePilePreviewScene2.YpQiqpAidAC(string_0);
			return squarePilePreviewScene2;
		}
		throw new ArgumentNullException("model");
	}

	public static SquarePilePreviewScene nYAigMrxi9i(SquarePileDetailModel squarePileDetailModel_0, string string_0)
	{
		if (squarePileDetailModel_0 != null)
		{
			SquarePilePreviewScene squarePilePreviewScene2 = new SquarePilePreviewScene
			{
				Width = 740.0,
				Height = 680.0
			};
			double num = 115.0;
			double num2 = 200.0;
			double num3 = 420.0;
			double num4 = 170.0;
			double num5 = 370.0;
			AddText(squarePilePreviewScene2, 90.0, 25.0, "CHI TIẾT ĐẦU CỌC & LƯỚI THÉP (MẶT CẮT 2-2)", "#DCE4EA", 14.0, "Bold");
			AddText(squarePilePreviewScene2, 110.0, 48.0, $"Cụm {squarePileDetailModel_0.EndMeshLayerCount} lưới Ø{squarePileDetailModel_0.EndMeshBarDiameterMm:0}a50 + Hộp bản mã góc -154x100x6", "#9EABB5", 12.0, "Normal");
			t6Tigj7IB7v(squarePilePreviewScene2, num4, num, num2, num3, "#9EABB5", "#15202830", 1.8, "PILE_BODY", "Structure");
			double num6 = 45.0 * (double)squarePileDetailModel_0.EndMeshLayerCount + 20.0;
			t6Tigj7IB7v(squarePilePreviewScene2, 166.0, 119.0, 208.0, num6, "#FFCA28", "#35FFCA28", 2.2, "STEEL_PLATE", "Plate");
			AddText(squarePilePreviewScene2, 390.0, 155.0, "Hộp bản mã -154x100x6 (Ốp 4 cạnh)", "#FFCA28", 12.0, "Bold", 0.0, "STEEL_PLATE", "Plate");
			double num7 = 188.0;
			double num8 = 352.0;
			AddLine(squarePilePreviewScene2, num7, 125.0, num7, 535.0, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddLine(squarePilePreviewScene2, num8, 125.0, num8, 535.0, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddLine(squarePilePreviewScene2, num7, 125.0, 213.0, 125.0, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddLine(squarePilePreviewScene2, num8, 125.0, 327.0, 125.0, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddText(squarePilePreviewScene2, 390.0, 130.0, $"4 Thép chủ Ø{squarePileDetailModel_0.MainBarDiameterMm:0} uốn móc 90°", "#4A9FE5", 12.0, "Bold", 0.0, "MAIN_BAR", "MainBar");
			for (int i = 1; i <= squarePileDetailModel_0.EndMeshLayerCount; i++)
			{
				double num9 = num + 10.0 + (double)(i * 45);
				AddLine(squarePilePreviewScene2, num4 + 4.0, num9, num5 - 4.0, num9, "#FFA726", 2.4, "", "TOP_MESH", "Mesh");
				for (int j = 1; j <= 4; j++)
				{
					double num10 = num4 + (double)j * (num2 / 5.0);
					JGOigNKt93N(squarePilePreviewScene2, num10 - 3.0, num9 - 3.0, 6.0, 6.0, "#FFA726", "#FFA726", 1.0, "TOP_MESH", "Mesh");
				}
			}
			AddText(squarePilePreviewScene2, num5 + 20.0, num + 110.0, $"{squarePileDetailModel_0.EndMeshLayerCount} Lưới thép Ø{squarePileDetailModel_0.EndMeshBarDiameterMm:0}a{squarePileDetailModel_0.EndMeshGridSpacingMm:0} (Ca-rô)", "#FFA726", 12.0, "Bold", 0.0, "TOP_MESH", "Mesh");
			double num11 = num + num6 + 25.0;
			for (int k = 0; k < 4; k++)
			{
				double num12 = num11 + (double)(k * 35);
				if (num12 < num + num3 - 10.0)
				{
					AddLine(squarePilePreviewScene2, num4 + 6.0, num12, num5 - 6.0, num12, "#26A69A", 1.8, "", "STIRRUP", "Stirrup");
				}
			}
			AddText(squarePilePreviewScene2, num5 + 20.0, num11 + 40.0, "Đai hộp Ø6/Ø8 a100", "#26A69A", 12.0, "Bold", 0.0, "STIRRUP", "Stirrup");
			vfTigT5hafv(squarePilePreviewScene2, num4 - 45.0, num + num6 + 4.0, num4 - 45.0, num + 4.0, $"{squarePileDetailModel_0.PlateLengthMm:0}", "#F4F7FA", "DIM_TOP");
			AddLine(squarePilePreviewScene2, num4 - 4.0, num + 4.0, num4 - 49.0, num + 4.0, "#F4F7FA", 0.8, "", "DIM_TOP", "Dimension");
			AddLine(squarePilePreviewScene2, num4 - 4.0, num + num6 + 4.0, num4 - 49.0, num + num6 + 4.0, "#F4F7FA", 0.8, "", "DIM_TOP", "Dimension");
			WwSig32lxSy(squarePilePreviewScene2, num4, num + num3 + 35.0, num5, num + num3 + 35.0, $"{squarePileDetailModel_0.WidthMm:0}", "#F4F7FA", "DIM_TOP");
			AddLine(squarePilePreviewScene2, num4, num + num3 + 2.0, num4, num + num3 + 41.0, "#F4F7FA", 0.8, "", "DIM_TOP", "Dimension");
			AddLine(squarePilePreviewScene2, num5, num + num3 + 2.0, num5, num + num3 + 41.0, "#F4F7FA", 0.8, "", "DIM_TOP", "Dimension");
			squarePilePreviewScene2.YpQiqpAidAC(string_0);
			return squarePilePreviewScene2;
		}
		throw new ArgumentNullException("model");
	}

	public static SquarePilePreviewScene uPfig9q7oL5(SquarePileDetailModel squarePileDetailModel_0, string string_0)
	{
		if (squarePileDetailModel_0 != null)
		{
			SquarePilePreviewScene squarePilePreviewScene2 = new SquarePilePreviewScene
			{
				Width = 740.0,
				Height = 700.0
			};
			double num = 270.0;
			double num2 = 120.0;
			double num3 = 220.0;
			double double_ = 130.0;
			double num4 = 200.0;
			double num5 = 160.0;
			double num6 = 380.0;
			double num7 = 250.0;
			double num8 = 450.0;
			double num9 = 60.0;
			AddText(squarePilePreviewScene2, 90.0, 25.0, "CHI TIẾT MŨI CỌC DẪN HƯỚNG (P-2)", "#DCE4EA", 14.0, "Bold");
			AddText(squarePilePreviewScene2, 80.0, 48.0, "Mũi kim tự tháp vát tù 60mm + Thép tim Ø22 + Đai xoắn 4 cạnh Ø6", "#9EABB5", 12.0, "Normal");
			t6Tigj7IB7v(squarePilePreviewScene2, num5, num2, num3, double_, "#9EABB5", "#15202830", 1.8, "PILE_BODY", "Structure");
			string string_1 = string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1} {2:F1},{3:F1} {4:F1},{5:F1} {6:F1},{7:F1}", num5, num7, num6, num7, 300.0, num8, 240.0, num8);
			VmPigcTRSFe(squarePilePreviewScene2, string_1, "#9EABB5", "#15202830", 1.8, "PILE_BODY", "Structure");
			AddLine(squarePilePreviewScene2, 240.0, num8, 300.0, num8, "#9EABB5", 1.8, "", "PILE_BODY", "Structure");
			AddLine(squarePilePreviewScene2, num5, num7, num6, num7, "#9EABB5", 0.8, "4 3", "PILE_BODY", "Structure");
			AddLine(squarePilePreviewScene2, num, 200.0, num, 475.0, "#FF7043", 3.5, "", "TIP_CENTER_BAR", "TipBar");
			t6Tigj7IB7v(squarePilePreviewScene2, 262.0, 445.0, 16.0, 10.0, "#FF7043", "#FF7043", 1.0, "TIP_CENTER_BAR", "TipBar");
			AddText(squarePilePreviewScene2, 295.0, 460.0, $"Thép tim mũi Ø{squarePileDetailModel_0.CenterTipBarDiameterMm:0} (Nhô dài 50mm, L={squarePileDetailModel_0.CenterTipBarLengthMm:0}mm)", "#FF7043", 12.0, "Bold", 0.0, "TIP_CENTER_BAR", "TipBar");
			double num10 = 178.0;
			double num11 = 362.0;
			double x = 245.0;
			double x2 = 295.0;
			AddLine(squarePilePreviewScene2, num10, num2, num10, num7, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddLine(squarePilePreviewScene2, num11, num2, num11, num7, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddLine(squarePilePreviewScene2, num10, num7, x, 440.0, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddLine(squarePilePreviewScene2, num11, num7, x2, 440.0, "#4A9FE5", 2.6, "", "MAIN_BAR", "MainBar");
			AddText(squarePilePreviewScene2, 400.0, 275.0, "4 Thép chủ uốn xiên\nsong song cạnh vát mũi", "#4A9FE5", 12.0, "Bold", 0.0, "MAIN_BAR", "MainBar");
			for (int i = 1; i <= 5; i++)
			{
				double num12 = num7 + (double)i * (num4 / 6.0);
				double num13 = (num8 - num12) / num4;
				double num14 = (num3 / 2.0 - 18.0) * num13 + (num9 / 2.0 - 5.0) * (1.0 - num13);
				AddLine(squarePilePreviewScene2, num - num14, num12, num + num14, num12, "#66C6CD", 2.0, "", "TIP_SPIRAL", "Stirrup");
			}
			AddText(squarePilePreviewScene2, num6 + 20.0, num7 + 95.0, $"Đai xoắn 4 cạnh Ø{squarePileDetailModel_0.TipSpiralDiameterMm:0}", "#66C6CD", 12.0, "Bold", 0.0, "TIP_SPIRAL", "Stirrup");
			double num15 = num5 - 45.0;
			vfTigT5hafv(squarePilePreviewScene2, num15, num8, num15, num7, $"{squarePileDetailModel_0.TipLengthMm:0}", "#F4F7FA", "DIM_TIP");
			AddLine(squarePilePreviewScene2, num5 - 4.0, num7, num15 - 4.0, num7, "#F4F7FA", 0.8, "", "DIM_TIP", "Dimension");
			AddLine(squarePilePreviewScene2, num - num9 / 2.0 - 4.0, num8, num15 - 4.0, num8, "#F4F7FA", 0.8, "", "DIM_TIP", "Dimension");
			WwSig32lxSy(squarePilePreviewScene2, num - num9 / 2.0, num8 + 40.0, num + num9 / 2.0, num8 + 40.0, "60", "#F4F7FA", "DIM_TIP");
			AddLine(squarePilePreviewScene2, num - num9 / 2.0, num8 + 2.0, num - num9 / 2.0, num8 + 44.0, "#F4F7FA", 0.8, "", "DIM_TIP", "Dimension");
			AddLine(squarePilePreviewScene2, num + num9 / 2.0, num8 + 2.0, num + num9 / 2.0, num8 + 44.0, "#F4F7FA", 0.8, "", "DIM_TIP", "Dimension");
			double num16 = num2 - 35.0;
			WwSig32lxSy(squarePilePreviewScene2, num5, num16, num6, num16, $"{squarePileDetailModel_0.WidthMm:0}", "#F4F7FA", "DIM_TIP");
			AddLine(squarePilePreviewScene2, num5, num16 - 4.0, num5, num2, "#F4F7FA", 0.8, "", "DIM_TIP", "Dimension");
			AddLine(squarePilePreviewScene2, num6, num16 - 4.0, num6, num2, "#F4F7FA", 0.8, "", "DIM_TIP", "Dimension");
			squarePilePreviewScene2.YpQiqpAidAC(string_0);
			return squarePilePreviewScene2;
		}
		throw new ArgumentNullException("model");
	}

	private static void gLQigxfftAQ(SquarePilePreviewScene squarePilePreviewScene_0, double double_0, double double_1, double double_2, string string_0)
	{
		double num = 10.0;
		double num2 = 12.0;
		double num3 = 25.0;
		double num4 = double_0 + double_2 / 2.0;
		double num5 = num4 + num2;
		AddLine(squarePilePreviewScene_0, num4, double_1 - num, num5, double_1 - num, "#AB47BC", 2.2, "", string_0, "Lug");
		AddLine(squarePilePreviewScene_0, num5, double_1 - num, num5, double_1 + num, "#AB47BC", 2.2, "", string_0, "Lug");
		AddLine(squarePilePreviewScene_0, num5, double_1 + num, num4, double_1 + num, "#AB47BC", 2.2, "", string_0, "Lug");
		AddLine(squarePilePreviewScene_0, num4, double_1 - num, double_0 - 6.0, double_1 - num, "#AB47BC", 2.2, "", string_0, "Lug");
		AddLine(squarePilePreviewScene_0, num4, double_1 + num, double_0 - 6.0, double_1 + num, "#AB47BC", 2.2, "", string_0, "Lug");
		AddLine(squarePilePreviewScene_0, double_0 - 6.0, double_1 - num, double_0 - 6.0, double_1 - num - num3, "#AB47BC", 2.2, "", string_0, "Lug");
		AddLine(squarePilePreviewScene_0, double_0 - 6.0, double_1 + num, double_0 - 6.0, double_1 + num + num3, "#AB47BC", 2.2, "", string_0, "Lug");
	}

	private static void tOPigmtZ2KC(SquarePilePreviewScene squarePilePreviewScene_0, SquarePileDetailModel squarePileDetailModel_0)
	{
		double x = 25.0;
		double num = 80.0;
		AddText(squarePilePreviewScene_0, x, num, "1. CỤM LƯỚI ĐẦU CỌC CHỐNG VỠ", "#FFA726", 13.0, "Bold");
		AddText(squarePilePreviewScene_0, x, 102.0, $"• Bố trí {squarePileDetailModel_0.EndMeshLayerCount} lớp lưới thép Ø{squarePileDetailModel_0.EndMeshBarDiameterMm:0}a{squarePileDetailModel_0.EndMeshGridSpacingMm:0} (Ca-rô)", "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, 122.0, "• Khoảng cách lớp: a = 50 mm (Dưới móc thép chủ)", "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, 142.0, "• Tác dụng: Chịu ứng suất cục bộ búa ép/đóng lớn", "#9EABB5", 11.0, "Normal");
		double num2 = 195.0;
		if (!squarePileDetailModel_0.IsTipSegment)
		{
			AddText(squarePilePreviewScene_0, x, num2, "2. CHI TIẾT ĐẦU DƯỚI NỐI CỌC (P-1)", "#DCE4EA", 13.0, "Bold");
			AddText(squarePilePreviewScene_0, x, num2 + 22.0, "• Hộp thép bản mã góc -154x100x6 hàn nối", "#DCE4EA", 12.0, "Normal");
			AddText(squarePilePreviewScene_0, x, num2 + 42.0, $"• Cụm {squarePileDetailModel_0.EndMeshLayerCount} lưới thép Ø{squarePileDetailModel_0.EndMeshBarDiameterMm:0}a50", "#DCE4EA", 12.0, "Normal");
		}
		else
		{
			AddText(squarePilePreviewScene_0, x, num2, "2. CHI TIẾT MŨI CỌC KIM TỰ THÁP (P-2)", "#FF7043", 13.0, "Bold");
			AddText(squarePilePreviewScene_0, x, num2 + 22.0, $"• Chiều dài vát: L_mũi = {squarePileDetailModel_0.TipLengthMm:0} mm (Mũi tù 50-60mm)", "#DCE4EA", 12.0, "Normal");
			AddText(squarePilePreviewScene_0, x, num2 + 42.0, $"• Thép dẫn hướng tim: 1Ø{squarePileDetailModel_0.CenterTipBarDiameterMm:0} (Nhô 50mm)", "#DCE4EA", 12.0, "Normal");
			AddText(squarePilePreviewScene_0, x, num2 + 62.0, $"• Đai xoắn 4 cạnh hình tháp: Ø{squarePileDetailModel_0.TipSpiralDiameterMm:0} ôm khít thép chủ", "#DCE4EA", 12.0, "Normal");
			AddText(squarePilePreviewScene_0, x, num2 + 82.0, "• 4 Thép chủ uốn xiên song song cạnh vát mũi", "#9EABB5", 11.0, "Normal");
		}
		double num3 = num + 255.0;
		AddText(squarePilePreviewScene_0, x, num3, "3. MÓC CẨU CỌC TỐI ƯU (0.207L)", "#AB47BC", 13.0, "Bold");
		AddText(squarePilePreviewScene_0, x, num3 + 22.0, $"• Số lượng: 2 móc tròn trơn Ø{squarePileDetailModel_0.LiftingLugDiameterMm:0}", "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, num3 + 42.0, $"• Vị trí: x = {squarePileDetailModel_0.LiftingLugDistanceMm:0} mm từ 2 mép đầu cọc", "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, num3 + 62.0, "• Chân bẻ 90° dọc Z dài 200mm khóa dưới lồng thép", "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, num3 + 82.0, "• Triệt tiêu mô-men uốn âm/dương khi cẩu lắp 2 điểm", "#9EABB5", 11.0, "Normal");
		double num4 = num + 395.0;
		AddText(squarePilePreviewScene_0, x, num4, "4. THỐNG KÊ CỐT THÉP CHÍNH", "#4A9FE5", 13.0, "Bold");
		AddText(squarePilePreviewScene_0, x, num4 + 22.0, "• Thép chủ dọc: " + squarePileDetailModel_0.MainBarDisplay, "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, num4 + 42.0, $"• Thép đai: {squarePileDetailModel_0.StirrupZones.Count} phân vùng (a50/a100/a200)", "#DCE4EA", 12.0, "Normal");
		AddText(squarePilePreviewScene_0, x, num4 + 62.0, $"• Lớp bê tông bảo vệ: c = {squarePileDetailModel_0.CoverMm:0} mm", "#DCE4EA", 12.0, "Normal");
	}

	private static void AddLine(SquarePilePreviewScene s, double x1, double y1, double x2, double y2, string stroke, double th, string dash, string gKey, string cat)
	{
		s.Lines.Add(new SquarePilePreviewLine
		{
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			Stroke = stroke,
			Thickness = th,
			BaseThickness = th,
			DashArray = dash,
			GroupKey = gKey,
			Category = cat
		});
	}

	private static void t6Tigj7IB7v(SquarePilePreviewScene squarePilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1, double double_4, string string_2, string string_3)
	{
		squarePilePreviewScene_0.Rectangles.Add(new SquarePilePreviewRect
		{
			X = double_0,
			Y = double_1,
			Width = Math.Max(0.1, double_2),
			Height = Math.Max(0.1, double_3),
			Stroke = string_0,
			Fill = string_1,
			Thickness = double_4,
			BaseThickness = double_4,
			GroupKey = string_2,
			Category = string_3
		});
	}

	private static void JGOigNKt93N(SquarePilePreviewScene squarePilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1, double double_4, string string_2, string string_3)
	{
		squarePilePreviewScene_0.Ellipses.Add(new SquarePilePreviewEllipse
		{
			X = double_0,
			Y = double_1,
			Width = Math.Max(0.1, double_2),
			Height = Math.Max(0.1, double_3),
			Stroke = string_0,
			Fill = string_1,
			Thickness = double_4,
			GroupKey = string_2,
			Category = string_3
		});
	}

	private static void VmPigcTRSFe(SquarePilePreviewScene squarePilePreviewScene_0, string string_0, string string_1, string string_2, double double_0, string string_3, string string_4)
	{
		squarePilePreviewScene_0.Polygons.Add(new SquarePilePreviewPolygon
		{
			Points = string_0,
			Stroke = string_1,
			Fill = string_2,
			Thickness = double_0,
			BaseThickness = double_0,
			GroupKey = string_3,
			Category = string_4
		});
	}

	private static void AddText(SquarePilePreviewScene s, double x, double y, string txt, string color, double sz, string weight, double rot = 0.0, string gKey = "", string cat = "")
	{
		s.Texts.Add(new SquarePilePreviewText
		{
			X = x,
			Y = y,
			Text = txt,
			Color = color,
			FontSize = sz,
			FontWeight = weight,
			Rotation = rot,
			GroupKey = gKey,
			Category = cat
		});
	}

	private static void vfTigT5hafv(SquarePilePreviewScene squarePilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1, string string_2)
	{
		double num = Math.Min(double_1, double_3);
		double num2 = Math.Max(double_1, double_3);
		double num3 = (num + num2) / 2.0;
		AddLine(squarePilePreviewScene_0, double_0, num, double_0, num2, string_1, 1.0, "", string_2, "Dimension");
		AddLine(squarePilePreviewScene_0, double_0 - 4.0, num, double_0 + 4.0, num, string_1, 1.2, "", string_2, "Dimension");
		AddLine(squarePilePreviewScene_0, double_0 - 4.0, num2, double_0 + 4.0, num2, string_1, 1.2, "", string_2, "Dimension");
		double num4 = (double)string_0.Length * 7.2;
		AddText(squarePilePreviewScene_0, double_0 - 20.0, num3 - num4 / 2.0, string_0, string_1, 11.5, "Bold", -90.0, string_2, "Dimension");
	}

	private static void WwSig32lxSy(SquarePilePreviewScene squarePilePreviewScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1, string string_2)
	{
		double num = Math.Min(double_0, double_2);
		double num2 = Math.Max(double_0, double_2);
		double num3 = (num + num2) / 2.0;
		AddLine(squarePilePreviewScene_0, num, double_1, num2, double_1, string_1, 1.0, "", string_2, "Dimension");
		AddLine(squarePilePreviewScene_0, num, double_1 - 4.0, num, double_1 + 4.0, string_1, 1.2, "", string_2, "Dimension");
		AddLine(squarePilePreviewScene_0, num2, double_1 - 4.0, num2, double_1 + 4.0, string_1, 1.2, "", string_2, "Dimension");
		double num4 = (double)string_0.Length * 7.2;
		AddText(squarePilePreviewScene_0, num3 - num4 / 2.0, double_1 - 18.0, string_0, string_1, 11.5, "Bold", 0.0, string_2, "Dimension");
	}

	internal static bool oOhjiVQL9vrmjgN8N2Jd()
	{
		return LunaY2QLMvklbwFPXExU == null;
	}
}
