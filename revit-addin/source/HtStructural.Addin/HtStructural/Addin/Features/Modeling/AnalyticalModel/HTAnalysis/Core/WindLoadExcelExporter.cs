using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class WindLoadExcelExporter
{
	private static object Ls9Tlu6EIs8Ocxu2fPUj;

	public static void Export(string filePath, object vm)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (typeFromProgID == null)
		{
			throw new InvalidOperationException("Microsoft Excel không được cài đặt trên máy của bạn.");
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			val = Activator.CreateInstance(typeFromProgID);
			val.Visible = false;
			val.DisplayAlerts = false;
			val2 = val.Workbooks.Add();
			dynamic val3 = val2.ActiveSheet;
			val3.Cells.Font.Name = "Arial";
			val3.Cells.Font.Size = 10;
			WindLoadExcelExporter.RenderContent(val3, (WindLoadViewModel)vm);
			val3.Columns.AutoFit();
			val3.Columns["D:F"].ColumnWidth = 8;
			val3.Columns["I:J"].ColumnWidth = 8;
			val3.Columns["L:M"].ColumnWidth = 14;
			val3.Columns["N:N"].ColumnWidth = 8;
			val3.PageSetup.PrintArea = "A:N";
			val3.PageSetup.PrintGridlines = false;
			val.ActiveWindow.DisplayGridlines = false;
			int num = (filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? 51 : 56);
			val2.SaveAs(filePath, num);
		}
		finally
		{
			WindLoadExcelExporter.CleanupExcel(val, val2);
		}
	}

	private static void AssignText(dynamic sheet, int row, int col, object text)
	{
		sheet.Cells[row, col].Value2 = (string)text;
	}

	private static void AssignTextBoldColor(dynamic sheet, int row, int col, object text, Color color)
	{
		dynamic val = sheet.Cells[row, col];
		val.Value2 = (string)text;
		val.Font.Bold = true;
		val.Font.Color = ColorTranslator.ToOle(color);
	}

	private static void pnXNPxhGD9l(dynamic sheet, int int_0, int int_1, string string_0, object object_1, string string_1, Color color_0)
	{
		dynamic val = sheet.Cells[int_0, int_1];
		string text = "";
		if (!string.IsNullOrEmpty(string_0))
		{
			text = text + string_0 + " ";
		}
		text += object_1;
		if (!string.IsNullOrEmpty(string_1))
		{
			text = text + " " + string_1;
		}
		val.Value2 = text;
		val.Font.Color = ColorTranslator.ToOle(color_0);
		val.HorizontalAlignment = -4108;
	}

	private static void AssignLabelRight(dynamic sheet, int row, int col, object text)
	{
		dynamic val = sheet.Cells[row, col];
		val.Value2 = (string)text;
		val.HorizontalAlignment = -4152;
	}

	private static void RenderContent(dynamic sheet, WindLoadViewModel vm)
	{
		dynamic val = sheet.Range[sheet.Cells[1, 1], sheet.Cells[1, 13]];
		val.Merge();
		val.Value2 = "PHỤ LỤC TÍNH TOÁN TẢI TRỌNG GIÓ (TCVN 2737:2023)";
		val.Font.Bold = true;
		val.Font.Size = 14;
		val.Font.Color = ColorTranslator.ToOle(Color.Blue);
		val.HorizontalAlignment = -4108;
		sheet.Cells[5, 1].Value2 = "1. Thông số";
		sheet.Cells[5, 1].Font.Bold = true;
		double value = ((vm.Stories.Count <= 0) ? 0.0 : vm.Stories.Max((WindStoryItem s) => s.Bx));
		double value2 = ((vm.Stories.Count <= 0) ? 0.0 : vm.Stories.Max((WindStoryItem s) => s.By));
		Color red = Color.Red;
		Color blue = Color.Blue;
		WindLoadExcelExporter.AssignText(sheet, 7, 1, "- Loại kết cấu:");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 7, 10, "Kết cấu BT và BTCT", red);
		WindLoadExcelExporter.AssignText(sheet, 8, 1, "- Trạng thái kết cấu:");
		string text = ((vm.GfDetailX != null && vm.GfDetailX.IsRigid) ? "Kết cấu cứng (T < 1s)" : "Kết cấu mềm (T > 1s)");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 8, 10, text, red);
		WindLoadExcelExporter.AssignText(sheet, 9, 1, "- Vùng áp lực gió:");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 9, 10, vm.WindZones[vm.SelectedWindZoneIndex].ZoneName, blue);
		WindLoadExcelExporter.AssignText(sheet, 10, 1, "- Dạng địa hình:");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 10, 10, vm.Terrains[vm.SelectedTerrainIndex].TerrainName, blue);
		WindLoadExcelExporter.AssignText(sheet, 11, 1, "- Áp lực gió cơ sở (3s, Chu kỳ 20 năm):");
		WindLoadExcelExporter.AssignLabelRight(sheet, 11, 9, "W0 =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 11, 10, vm.W0.ToString("0.00"), red);
		sheet.Cells[11, 11].Value2 = "kN/m2";
		WindLoadExcelExporter.AssignText(sheet, 12, 1, "- Vận tốc gió (3s, Chu kỳ 50 năm):");
		WindLoadExcelExporter.AssignLabelRight(sheet, 12, 9, "V3s,50 =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 12, 10, vm.V3s50.ToString("0.0"), red);
		sheet.Cells[12, 11].Value2 = "m/s";
		WindLoadExcelExporter.AssignText(sheet, 13, 1, "- Áp lực gió 3s ứng với chu kỳ 10 năm:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 13, 9, "W3s,10 = γT*W0 =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 13, 10, vm.W3s10.ToString("0.00"), red);
		sheet.Cells[13, 11].Value2 = "kN/m2";
		WindLoadExcelExporter.AssignText(sheet, 14, 1, "- Bề rộng đón gió theo phương X:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 14, 9, "b_y =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 14, 10, Math.Round(value2, 2).ToString("0.0"), blue);
		sheet.Cells[14, 11].Value2 = "m";
		WindLoadExcelExporter.AssignText(sheet, 15, 1, "- Bề rộng đón gió theo phương Y:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 15, 9, "b_x =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 15, 10, Math.Round(value, 2).ToString("0.0"), blue);
		sheet.Cells[15, 11].Value2 = "m";
		WindLoadExcelExporter.AssignText(sheet, 16, 1, "- Chiều cao công trình tính từ mặt đất:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 16, 9, "h =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 16, 10, Math.Round(vm.BuildingH, 2).ToString("0.0"), blue);
		sheet.Cells[16, 11].Value2 = "m";
		WindLoadExcelExporter.AssignText(sheet, 17, 1, "- Chiều cao lan can tầng mái:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 17, 9, "h_lc =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 17, 10, Math.Round(vm.HeightParapet, 2).ToString("0.0"), blue);
		sheet.Cells[17, 11].Value2 = "m";
		WindLoadExcelExporter.AssignText(sheet, 18, 1, "- Hệ số đỉnh cho thành phần xung của gió:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 18, 9, "g_Q =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 18, 10, "3.4", red);
		WindLoadExcelExporter.AssignText(sheet, 19, 1, "- Hệ số đỉnh cho thành phần phản ứng của gió:");
		WindLoadExcelExporter.AssignLabelRight(sheet, 19, 9, "g_R =");
		double value3 = ((vm.GfDetailX == null) ? 3.4 : vm.GfDetailX.GR);
		WindLoadExcelExporter.AssignTextBoldColor(sheet, 19, 10, Math.Round(value3, 1).ToString("0.0"), red);
		dynamic val2 = sheet.Range[sheet.Cells[8, 4], sheet.Cells[15, 6]];
		val2.Borders[12].LineStyle = 1;
		val2.Borders[12].Weight = 1;
		val2.BorderAround(1, 2);
		dynamic val3 = sheet.Cells[10, 3];
		val3.Value2 = "Wind X →";
		val3.HorizontalAlignment = -4152;
		dynamic val4 = sheet.Cells[16, 5];
		val4.Value2 = "Wind Y ↑";
		val4.HorizontalAlignment = -4108;
		sheet.Columns["A:A"].ColumnWidth = 35;
		sheet.Columns["B:B"].ColumnWidth = 2;
		sheet.Columns["C:N"].ColumnWidth = 8.5;
		if (vm.GfDetailX != null)
		{
			WindTurbulenceParameters gfDetailX = vm.GfDetailX;
			WindLoadExcelExporter.AssignText(sheet, 21, 1, "- Độ rối ở độ cao tương đương z_s:");
			WindLoadExcelExporter.AssignLabelRight(sheet, 21, 9, "I(z_s) = c_r*(10/z_s)^1/6 =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 21, 10, gfDetailX.Izs.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, 21, 12, "với, c_r =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 21, 13, gfDetailX.Cr.ToString("0.00"), red);
			WindLoadExcelExporter.AssignText(sheet, 22, 1, "- Chiều dài rối tại độ cao tương đương z_s:");
			WindLoadExcelExporter.AssignLabelRight(sheet, 22, 9, "L(z_s) = L*(z_s/10)^ε =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 22, 10, gfDetailX.Lzs.ToString("0.00"), red);
			sheet.Cells[22, 11].Value2 = "m";
			WindLoadExcelExporter.AssignLabelRight(sheet, 22, 12, "với, L* =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 22, 13, gfDetailX.Lstar.ToString("0.00"), red);
			sheet.Cells[22, 14].Value2 = "m";
			WindLoadExcelExporter.AssignLabelRight(sheet, 23, 12, "ε =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 23, 13, gfDetailX.EpsilonVal.ToString("0.000"), red);
			WindLoadExcelExporter.AssignText(sheet, 24, 1, "- Vận tốc gió:");
			WindLoadExcelExporter.AssignLabelRight(sheet, 24, 9, "V(z_s)_3600,50 = b*(z_s/10)^ᾱ * V_3s,50 =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 24, 10, gfDetailX.Vzs.ToString("0.0"), red);
			sheet.Cells[24, 11].Value2 = "m/s";
			WindLoadExcelExporter.AssignLabelRight(sheet, 24, 12, "với, b_bar =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 24, 13, gfDetailX.BBar.ToString("0.00"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, 25, 9, "β =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 25, 10, gfDetailX.Beta.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, 25, 12, "ᾱ =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, 25, 13, gfDetailX.AlphaBarVal.ToString("0.000"), red);
		}
		int num = 27;
		WindLoadExcelExporter.AssignText(sheet, num, 1, "- Phương");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, num, 10, "Phương X", blue);
		WindLoadExcelExporter.AssignTextBoldColor(sheet, num, 13, "Phương Y", blue);
		WindLoadExcelExporter.AssignText(sheet, num + 1, 1, "- Chu kì dao động:");
		WindLoadExcelExporter.AssignLabelRight(sheet, num + 1, 9, "T_1 =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 1, 10, vm.T1XDisplay.ToString("0.000"), red);
		sheet.Cells[num + 1, 11].Value2 = "s";
		WindLoadExcelExporter.AssignLabelRight(sheet, num + 1, 12, "T_1 =");
		WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 1, 13, vm.T1YDisplay.ToString("0.000"), red);
		sheet.Cells[num + 1, 14].Value2 = "s";
		if (vm.GfDetailX != null && vm.GfDetailY != null)
		{
			WindTurbulenceParameters gfDetailX2 = vm.GfDetailX;
			WindTurbulenceParameters gfDetailY = vm.GfDetailY;
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 2, 9, "N_1 = n_1*L(z_s)/V(z_s)_3600,50 =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 2, 10, gfDetailX2.N1.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 2, 12, "N_1 = ... =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 2, 13, gfDetailY.N1.ToString("0.00000"), red);
			WindLoadExcelExporter.AssignText(sheet, num + 3, 1, "- Hệ số đỉnh cho thành phần cộng hưởng của gió:");
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 3, 9, "g_R =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 3, 10, gfDetailX2.GR.ToString("0.00"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 3, 12, "g_R =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 3, 13, gfDetailY.GR.ToString("0.0000"), red);
			WindLoadExcelExporter.AssignText(sheet, num + 4, 1, "- Hàm số dẫn xuất khí động:");
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 4, 9, "R_h =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 4, 10, gfDetailX2.Rh.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 4, 12, "R_h =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 4, 13, gfDetailY.Rh.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 5, 9, "R_B =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 5, 10, gfDetailX2.RB.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 5, 12, "R_B =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 5, 13, gfDetailY.RB.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 6, 9, "R_d =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 6, 10, gfDetailX2.Rd.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 6, 12, "R_d =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 6, 13, gfDetailY.Rd.ToString("0.000"), red);
			WindLoadExcelExporter.AssignText(sheet, num + 7, 1, "- Hệ số kể đến thành phần phản ứng nền:");
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 7, 9, "Q =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 7, 10, gfDetailX2.Q.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 7, 12, "Q =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 7, 13, gfDetailY.Q.ToString("0.00000"), red);
			WindLoadExcelExporter.AssignText(sheet, num + 8, 1, "- Hệ số phản ứng cộng hưởng:");
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 8, 9, "R =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 8, 10, gfDetailX2.R.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num + 8, 12, "R =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num + 8, 13, gfDetailY.R.ToString("0.00000"), red);
		}
		int num2 = num + 10;
		if (vm.AeroDetailX != null && vm.AeroDetailY != null)
		{
			AerodynamicCoefficientResult aeroDetailX = vm.AeroDetailX;
			AerodynamicCoefficientResult aeroDetailY = vm.AeroDetailY;
			WindLoadExcelExporter.AssignText(sheet, num2, 1, "- Hệ số khí động lấy theo phụ lục:");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2, 10, (!aeroDetailX.UseF16) ? "F.4.1.1" : "F.16.1", blue);
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2, 13, (!aeroDetailY.UseF16) ? "F.4.1.1" : "F.16.1", blue);
			WindLoadExcelExporter.AssignText(sheet, num2 + 1, 1, "- Hệ số d/b (hay h/d):");
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 1, 9, aeroDetailX.UseF16 ? "d/b =" : "h/d =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 1, 10, (!aeroDetailX.UseF16) ? aeroDetailX.HdRatio.ToString("0.00") : aeroDetailX.DbRatio.ToString("0.00"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 1, 12, aeroDetailY.UseF16 ? "d/b =" : "h/d =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 1, 13, aeroDetailY.UseF16 ? aeroDetailY.DbRatio.ToString("0.00") : aeroDetailY.HdRatio.ToString("0.00"), red);
			WindLoadExcelExporter.AssignText(sheet, num2 + 2, 1, "- Hệ số khí động cơ bản Cx_inf (hoặc Ce):");
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 2, 9, (!aeroDetailX.UseF16) ? "CeD =" : "Cx_inf =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 2, 10, (!aeroDetailX.UseF16) ? aeroDetailX.CeD.ToString("0.00") : aeroDetailX.CxInf.ToString("0.00"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 2, 12, (!aeroDetailY.UseF16) ? "CeD =" : "Cx_inf =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 2, 13, (!aeroDetailY.UseF16) ? aeroDetailY.CeD.ToString("0.00") : aeroDetailY.CxInf.ToString("0.00"), red);
			WindLoadExcelExporter.AssignText(sheet, num2 + 3, 1, "- Hệ số khí động cản chính diện C:");
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 3, 9, "C_x =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 3, 10, vm.CX.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 3, 12, "C_y =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 3, 13, vm.CY.ToString("0.000"), red);
			WindLoadExcelExporter.AssignText(sheet, num2 + 4, 1, "- Hệ số hiệu ứng giật G_f:");
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 4, 9, "G_f =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 4, 10, vm.GfX.ToString("0.000"), red);
			WindLoadExcelExporter.AssignLabelRight(sheet, num2 + 4, 12, "G_f =");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 4, 13, vm.GfY.ToString("0.000"), red);
			WindLoadExcelExporter.AssignText(sheet, num2 + 5, 1, "- Tải trọng gió tiêu chuẩn:");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 5, 6, "W_k = W3s,10 × k(ze) × c × Gf     (kN/m²)", red);
			dynamic val5 = sheet.Range[sheet.Cells[num2 + 5, 6], sheet.Cells[num2 + 5, 14]];
			val5.Merge();
			string value4 = vm.GammaNValue.ToString("0.00");
			string value5 = vm.PsiTValue.ToString("0.0");
			string text2 = $"W_tt = γf × γn × ψ × W_k = {2.1:0.0} × {value4} × {value5} × W_k     (kN/m²)";
			WindLoadExcelExporter.AssignText(sheet, num2 + 6, 1, "- Tải trọng gió tính toán:");
			WindLoadExcelExporter.AssignTextBoldColor(sheet, num2 + 6, 6, text2, red);
			dynamic val6 = sheet.Range[sheet.Cells[num2 + 6, 6], sheet.Cells[num2 + 6, 14]];
			val6.Merge();
			string value6 = vm.GammaNOptions[vm.SelectedGammaNIndex].Split('—')[1].Trim();
			string value7 = vm.PsiTOptions[vm.SelectedPsiTIndex].Split('—')[1].Trim();
			WindLoadExcelExporter.AssignText(sheet, num2 + 7, 6, $"  γf = {2.1:0.0} — Hệ số độ tin cậy về tải trọng gió (Mục 10.1.6 TCVN 2737:2023)");
			WindLoadExcelExporter.AssignText(sheet, num2 + 8, 6, $"  γn = {value4} — Hệ số tầm quan trọng của công trình ({value6})");
			WindLoadExcelExporter.AssignText(sheet, num2 + 9, 6, $"  ψ  = {value5} — Hệ số tổ hợp tải trọng ({value7})");
			int[] array = new int[3] { 7, 8, 9 };
			foreach (int num4 in array)
			{
				dynamic val7 = sheet.Range[sheet.Cells[num2 + num4, 6], sheet.Cells[num2 + num4, 14]];
				val7.Merge();
				val7.Font.Italic = true;
			}
		}
		int num5 = num2 + 11;
		sheet.Cells[num5, 1].Value2 = "2. Tính Toán";
		sheet.Cells[num5, 1].Font.Bold = true;
		int num6 = num5 + 1;
		List<WindStoryLoadResult> list = vm.ResultsX.ToList();
		if (list.Count > 0)
		{
			WindLoadExcelExporter.SetMergedHeader(sheet, num6, 1, 14, "Gió theo Phương X");
			string[] array2 = new string[14]
			{
				"Tầng", "H_i", "z", "z_e", "k(z_e)", "W_k", "B_y", "W_tt", "h_i", "F_k",
				"F_tt", "W dầm TC", "Đón gió TC", "Hút gió TC"
			};
			string[] array3 = new string[14]
			{
				"", "m", "m", "m", "", "kN/m²", "m", "kN/m²", "m", "kN",
				"kN", "kN/m", "kN/m", "kN/m"
			};
			for (int num7 = 0; num7 < 14; num7++)
			{
				WindLoadExcelExporter.SetSubHeader(sheet, num6 + 1, num7 + 1, array2[num7]);
			}
			for (int num8 = 0; num8 < 14; num8++)
			{
				WindLoadExcelExporter.SetUnitHeader(sheet, num6 + 2, num8 + 1, array3[num8]);
			}
			object[,] array4 = new object[list.Count, 14];
			for (int num9 = 0; num9 < list.Count; num9++)
			{
				WindStoryLoadResult windStoryLoadResult2 = list[num9];
				array4[num9, 0] = windStoryLoadResult2.StoryName;
				array4[num9, 1] = windStoryLoadResult2.Hi;
				array4[num9, 2] = windStoryLoadResult2.Z;
				array4[num9, 3] = windStoryLoadResult2.Ze;
				array4[num9, 4] = windStoryLoadResult2.Kze;
				array4[num9, 5] = Math.Round(windStoryLoadResult2.Wk, 3);
				array4[num9, 6] = windStoryLoadResult2.BWidth;
				array4[num9, 7] = Math.Round(windStoryLoadResult2.Wtt, 3);
				array4[num9, 8] = Math.Round(windStoryLoadResult2.TributaryH, 2);
				array4[num9, 9] = Math.Round(windStoryLoadResult2.Fk, 2);
				array4[num9, 10] = Math.Round(windStoryLoadResult2.Ftt, 2);
				array4[num9, 11] = Math.Round(windStoryLoadResult2.WBeamTc, 3);
				array4[num9, 12] = Math.Round(windStoryLoadResult2.WBeamWindward, 3);
				array4[num9, 13] = Math.Round(windStoryLoadResult2.WBeamLeeward, 3);
			}
			dynamic val8 = sheet.Range[sheet.Cells[num6 + 3, 1], sheet.Cells[num6 + 2 + list.Count, 14]];
			val8.Value2 = array4;
			dynamic val9 = sheet.Range[sheet.Cells[num6, 1], sheet.Cells[num6 + 2 + list.Count, 14]];
			val9.Borders.LineStyle = 1;
			val9.Borders.Weight = 1;
			val9.BorderAround(1, 2);
			val9.HorizontalAlignment = -4108;
			val9.VerticalAlignment = -4108;
			num6 += list.Count + 5;
		}
		List<WindStoryLoadResult> list2 = vm.ResultsY.ToList();
		if (list2.Count > 0)
		{
			WindLoadExcelExporter.SetMergedHeader(sheet, num6, 1, 14, "Gió theo Phương Y");
			string[] array5 = new string[14]
			{
				"Tầng", "H_i", "z", "z_e", "k(z_e)", "W_k", "B_x", "W_tt", "h_i", "F_k",
				"F_tt", "W dầm TC", "Đón gió TC", "Hút gió TC"
			};
			string[] array6 = new string[14]
			{
				"", "m", "m", "m", "", "kN/m²", "m", "kN/m²", "m", "kN",
				"kN", "kN/m", "kN/m", "kN/m"
			};
			for (int num10 = 0; num10 < 14; num10++)
			{
				WindLoadExcelExporter.SetSubHeader(sheet, num6 + 1, num10 + 1, array5[num10]);
			}
			for (int num11 = 0; num11 < 14; num11++)
			{
				WindLoadExcelExporter.SetUnitHeader(sheet, num6 + 2, num11 + 1, array6[num11]);
			}
			object[,] array7 = new object[list2.Count, 14];
			for (int num12 = 0; num12 < list2.Count; num12++)
			{
				WindStoryLoadResult windStoryLoadResult3 = list2[num12];
				array7[num12, 0] = windStoryLoadResult3.StoryName;
				array7[num12, 1] = windStoryLoadResult3.Hi;
				array7[num12, 2] = windStoryLoadResult3.Z;
				array7[num12, 3] = windStoryLoadResult3.Ze;
				array7[num12, 4] = windStoryLoadResult3.Kze;
				array7[num12, 5] = Math.Round(windStoryLoadResult3.Wk, 3);
				array7[num12, 6] = windStoryLoadResult3.BWidth;
				array7[num12, 7] = Math.Round(windStoryLoadResult3.Wtt, 3);
				array7[num12, 8] = Math.Round(windStoryLoadResult3.TributaryH, 2);
				array7[num12, 9] = Math.Round(windStoryLoadResult3.Fk, 2);
				array7[num12, 10] = Math.Round(windStoryLoadResult3.Ftt, 2);
				array7[num12, 11] = Math.Round(windStoryLoadResult3.WBeamTc, 3);
				array7[num12, 12] = Math.Round(windStoryLoadResult3.WBeamWindward, 3);
				array7[num12, 13] = Math.Round(windStoryLoadResult3.WBeamLeeward, 3);
			}
			dynamic val10 = sheet.Range[sheet.Cells[num6 + 3, 1], sheet.Cells[num6 + 2 + list2.Count, 14]];
			val10.Value2 = array7;
			dynamic val11 = sheet.Range[sheet.Cells[num6, 1], sheet.Cells[num6 + 2 + list2.Count, 14]];
			val11.Borders.LineStyle = 1;
			val11.Borders.Weight = 1;
			val11.BorderAround(1, 2);
			val11.HorizontalAlignment = -4108;
			val11.VerticalAlignment = -4108;
		}
		int num13 = num6 + 2 + list2.Count;
		if (list2.Count != 0 || list.Count <= 0)
		{
			if (list2.Count == 0 && list.Count == 0)
			{
				num13 = num5;
			}
		}
		else
		{
			num13 = num6 - list.Count - 5 + 2 + list.Count;
		}
		dynamic val12 = sheet.Range[sheet.Cells[1, 1], sheet.Cells[num13, 14]];
		val12.BorderAround(1, 2);
	}

	private static void SetMergedHeader(dynamic sheet, int row, int colStart, int colEnd, object text)
	{
		dynamic val = sheet.Range[sheet.Cells[row, colStart], sheet.Cells[row, colEnd]];
		val.Merge();
		val.Value2 = (string)text;
		val.HorizontalAlignment = -4108;
		val.Font.Bold = true;
		val.Font.Color = ColorTranslator.ToOle(Color.Blue);
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
	}

	private static void SetSubHeader(dynamic sheet, int row, int col, object text)
	{
		dynamic val = sheet.Cells[row, col];
		val.Value2 = (string)text;
		val.Font.Bold = true;
		val.WrapText = true;
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(255, 255, 230));
	}

	private static void SetUnitHeader(dynamic sheet, int row, int col, object text)
	{
		dynamic val = sheet.Cells[row, col];
		val.Value2 = (string)text;
		val.Font.Bold = true;
		val.Font.Italic = true;
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(255, 255, 230));
	}

	private static void CleanupExcel(dynamic excelApp, dynamic workbook)
	{
		try
		{
			if (workbook != null)
			{
				workbook.Close(false);
				Marshal.FinalReleaseComObject(workbook);
			}
			if (excelApp != null)
			{
				excelApp.Quit();
				Marshal.FinalReleaseComObject(excelApp);
			}
		}
		catch
		{
		}
		finally
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	internal static bool ACrryQ6EyXHTII7XVFR2()
	{
		return Ls9Tlu6EIs8Ocxu2fPUj == null;
	}
}
