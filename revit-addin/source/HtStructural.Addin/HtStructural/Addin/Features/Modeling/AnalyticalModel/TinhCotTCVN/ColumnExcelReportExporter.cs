using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class ColumnExcelReportExporter
{
	private static object hy37Y46DgrqOhqVEYAI7;

	public static void MZTm3E1uFbc(string string_0, List<ColumnCheckResult> list_0, RectColumnSection rectColumnSection_0, Action<string> action_0 = null)
	{
		if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
		{
			Exception rf8vHVtIwF1 = null;
			Thread thread = new Thread(() =>
			{
				try
				{
					epOm348Om4b(string_0, list_0, rectColumnSection_0, action_0);
				}
				catch (Exception ex)
				{
					rf8vHVtIwF1 = ex;
				}
			});
			thread.IsBackground = true;
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			thread.Join();
			if (rf8vHVtIwF1 != null)
			{
				ExceptionDispatchInfo.Capture(rf8vHVtIwF1).Throw();
			}
		}
		else
		{
			epOm348Om4b(string_0, list_0, rectColumnSection_0, action_0);
		}
	}

	private static void epOm348Om4b(string string_0, List<ColumnCheckResult> list_0, RectColumnSection rectColumnSection_0, Action<string> action_0)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (!(typeFromProgID == null))
		{
			dynamic val = null;
			try
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				List<IGrouping<string, ColumnCheckResult>> list = (from r in list_0
					group r by (!string.IsNullOrEmpty(r.Group)) ? r.Group : r.Label).OrderBy((IGrouping<string, ColumnCheckResult> g) => g.Key, new TinhCotTCVNNaturalStringComparer()).ToList();
				int count = list.Count;
				int num = 0;
				foreach (IGrouping<string, ColumnCheckResult> item in list)
				{
					num++;
					string key = item.Key;
					action_0?.Invoke($"Đang xuất cấu kiện {key} ({num}/{count})...");
					string text = string.Join("_", key.Split(Path.GetInvalidFileNameChars()));
					string text2 = Path.Combine(string_0, "BaoCaoCot_" + text + ".xlsx");
					dynamic val2 = val.Workbooks.Add();
					try
					{
						List<IGrouping<string, ColumnCheckResult>> list2 = (from r in item
							group r by r.Story into g
							orderby g.First().ZBase descending
							select g).ToList();
						List<ColumnCheckResult> list3 = list2.Select((IGrouping<string, ColumnCheckResult> g) => g.OrderBy((ColumnCheckResult r) => r.FS).First()).ToList();
						dynamic val3 = val2.Worksheets[1];
						val3.Name = "Tong Hop";
						ColumnExcelReportExporter.RenderSummarySheet(val3, list3, key);
						dynamic val4 = val3;
						for (int num2 = 0; num2 < list2.Count; num2++)
						{
							IGrouping<string, ColumnCheckResult> grouping = list2[num2];
							string key2 = grouping.Key;
							string text3 = "Móng";
							if (num2 + 1 < list2.Count)
							{
								text3 = list2[num2 + 1].Key;
							}
							string text4 = text3 + " lên " + key2;
							dynamic val5 = val2.Worksheets.Add(After: val4);
							val4 = val5;
							string text5 = ((key2.Length <= 30) ? key2 : key2.Substring(0, 30));
							char[] array = new char[6] { '\\', '/', '?', '*', '[', ']' };
							foreach (char oldChar in array)
							{
								text5 = text5.Replace(oldChar, '_');
							}
							val5.Name = text5;
							ColumnCheckResult columnCheckResult = grouping.OrderBy((ColumnCheckResult r) => r.FS).First();
							List<ColumnCheckResult> list4 = grouping.ToList();
							double result = 300.0;
							double result2 = 300.0;
							string[] array2 = (columnCheckResult.SectionDisplay ?? "").Split('x');
							if (array2.Length == 2)
							{
								double.TryParse(array2[0], NumberStyles.Any, CultureInfo.InvariantCulture, out result);
								double.TryParse(array2[1], NumberStyles.Any, CultureInfo.InvariantCulture, out result2);
							}
							RectColumnSection rectColumnSection2 = new RectColumnSection
							{
								Cx = result,
								Cy = result2,
								Cover = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.Cover : columnCheckResult.CalcCover),
								BarDiameter = columnCheckResult.BarDiameter,
								Nx = columnCheckResult.Nx,
								Ny = columnCheckResult.Ny,
								ColumnHeight = columnCheckResult.HeightDisplay,
								PsiX = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.PsiX : columnCheckResult.CalcPsiX),
								PsiY = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.PsiY : columnCheckResult.CalcPsiY),
								ConcreteGrade = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.ConcreteGrade : columnCheckResult.CalcConcreteGrade),
								RebarGrade = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.RebarGrade : columnCheckResult.CalcRebarGrade),
								StirrupGrade = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.StirrupGrade : columnCheckResult.CalcStirrupGrade),
								GammaB = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.GammaB : columnCheckResult.CalcGammaB),
								UseCustomPhiL = ((!columnCheckResult.HasCalcSnapshot) ? rectColumnSection_0.UseCustomPhiL : columnCheckResult.CalcUseCustomPhiL),
								CustomPhiLValue = rectColumnSection_0.CustomPhiLValue
							};
							List<InteractionCurvePoint> list_1 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
							List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
							List<InteractionCurvePoint> list5 = ColumnCapacityCalculator.fwOmjyPP9iy(list_1, list_2, columnCheckResult.Mx_star, columnCheckResult.My_star, columnCheckResult.Mxy_star);
							ColumnExcelReportExporter.RenderSingleSheet(val5, rectColumnSection2, columnCheckResult, list4, list5, text4);
							Marshal.FinalReleaseComObject(val5);
						}
						if (val3 != null)
						{
							Marshal.FinalReleaseComObject(val3);
						}
						int num4 = 51;
						val2.SaveAs(text2, num4);
					}
					finally
					{
						if (val2 != null)
						{
							try
							{
								val2.Close(false);
							}
							catch
							{
							}
							Marshal.FinalReleaseComObject(val2);
						}
					}
				}
				return;
			}
			finally
			{
				ColumnExcelReportExporter.CleanupExcel(val, null);
			}
		}
		throw new InvalidOperationException("Microsoft Excel is not installed tren may cua ban.");
	}

	private static void RenderSingleSheet(dynamic sheet, RectColumnSection section, ColumnCheckResult worstResult, List<ColumnCheckResult> allCombos, List<InteractionCurvePoint> diagramPoints, object storyDisplay)
	{
		sheet.Cells.Font.Name = "Arial";
		sheet.Cells.Font.Size = 10;
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(section.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(section.RebarGrade);
		ColumnExcelReportExporter.RenderInputParams(sheet, section, worstResult, concrete, b05F6bjIu0jYBC0XB7u3, (string)storyDisplay);
		ColumnExcelReportExporter.RenderInteractionCheck(sheet, worstResult);
		ColumnExcelReportExporter.RenderInteractionChart(sheet, worstResult, diagramPoints);
		ColumnExcelReportExporter.RenderSectionChart(sheet, section);
		string[] array = new string[5]
		{
			$"Rb tra bảng = {concrete.Rb:F3} MPa; γb = {section.GammaB:F3}; Rb dùng tính = {concrete.Rb * section.GammaB:F3} MPa.",
			$"Mép bê tông → ngoài thép dọc: c = {section.Cover:F1} mm; đến tim thép: a = c + Ø/2 = {section.Cover + section.BarDiameter / 2.0:F1} mm.",
			"Nếu lớp bảo vệ đo đến ngoài đai: nhập c = lớp bảo vệ ngoài đai + đường kính đai.",
			$"ML1/ML (x / y) = {worstResult.RatioML_x:F3} / {worstResult.RatioML_y:F3}; φL (x / y) = {((!worstResult.HasCalcSnapshot) ? Math.Min(2.0, 1.0 + worstResult.RatioML_x) : worstResult.CalcPhiL_X):F3} / {((!worstResult.HasCalcSnapshot) ? Math.Min(2.0, 1.0 + worstResult.RatioML_y) : worstResult.CalcPhiL_Y):F3}.",
			"Thiếu dữ liệu dài hạn: lấy bảo thủ ML1/ML = 1. Nz ≤ 0: không khuếch đại do lực nén."
		};
		for (int i = 0; i < array.Length; i++)
		{
			sheet.Cells[58 + i, 2].Value2 = array[i];
		}
		for (int j = 56; j <= 62; j++)
		{
			dynamic val = sheet.Range[sheet.Cells[j, 2], sheet.Cells[j, 13]];
			val.Merge();
			val.WrapText = true;
			val.RowHeight = 32;
		}
		int num = 64;
		ColumnExcelReportExporter.RenderDataTable(sheet, num, allCombos);
		sheet.Columns("A").ColumnWidth = 8;
		sheet.Columns("B").ColumnWidth = 28;
		sheet.Columns("C").ColumnWidth = 8;
		sheet.Columns("D").EntireColumn.AutoFit();
		sheet.Columns("E").ColumnWidth = 12;
		sheet.Columns("F").ColumnWidth = 8;
		sheet.Columns("G").ColumnWidth = 12;
		sheet.Columns("H").ColumnWidth = 12;
		sheet.Columns("I").ColumnWidth = 12;
		sheet.Columns("J").ColumnWidth = 12;
		sheet.Columns("K").ColumnWidth = 12;
		sheet.Columns("L").ColumnWidth = 12;
		sheet.Columns("M").ColumnWidth = 12;
		int num2 = num + allCombos.Count;
		if (allCombos.Count == 0)
		{
			num2 = num;
		}
		dynamic val2 = sheet.Range[sheet.Cells[1, 1], sheet.Cells[num2, 13]];
		val2.Borders[7].LineStyle = 1;
		val2.Borders[7].Weight = 2;
		val2.Borders[8].LineStyle = 1;
		val2.Borders[8].Weight = 2;
		val2.Borders[9].LineStyle = 1;
		val2.Borders[9].Weight = 2;
		val2.Borders[10].LineStyle = 1;
		val2.Borders[10].Weight = 2;
	}

	private static void RenderInputParams(dynamic sheet, RectColumnSection section, ColumnCheckResult worstResult, ConcreteProperties concrete, RebarProperties rebarMain, object storyDisplay)
	{
		sheet.Cells[1, 2].Value2 = "PHỤ LỤC TÍNH TOÁN KIỂM TRA CỘT (TCVN 5574 -2018)";
		sheet.Range["B1:J1"].Merge();
		sheet.Range["B1:J1"].Font.Bold = true;
		sheet.Range["B1:J1"].Font.Size = 14;
		sheet.Range["B1:J1"].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Range["B1:J1"].HorizontalAlignment = -4108;
		sheet.Range["B1:J1"].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		sheet.Cells[2, 1].Value2 = "I. Thông số đầu vào cột :";
		sheet.Cells[2, 1].Font.Bold = true;
		sheet.Cells[2, 3].Value2 = ((!string.IsNullOrEmpty(worstResult.Group)) ? worstResult.Group : worstResult.Label);
		sheet.Cells[2, 3].Font.Bold = true;
		sheet.Cells[2, 3].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[2, 4].Value2 = "Tầng :";
		sheet.Cells[2, 4].Font.Bold = true;
		sheet.Cells[2, 5].Value2 = (string)storyDisplay;
		sheet.Cells[2, 5].Font.Bold = true;
		sheet.Cells[2, 5].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[3, 1].Value2 = "1.1.Bê tông :";
		sheet.Cells[3, 1].Font.Bold = true;
		sheet.Cells[4, 2].Value2 = "- Cấp cường độ :";
		sheet.Cells[4, 4].Value2 = section.ConcreteGrade.ToString();
		sheet.Cells[4, 4].Font.Bold = true;
		sheet.Cells[4, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[5, 2].Value2 = "- Cường độ chịu nén của bê tông :";
		sheet.Cells[5, 4].Value2 = "Rb =";
		sheet.Cells[5, 5].Value2 = concrete.Rb;
		sheet.Cells[5, 6].Value2 = "MPa";
		sheet.Cells[6, 2].Value2 = "- Hệ số điều kiện làm việc :";
		sheet.Cells[6, 4].Value2 = "γb =";
		sheet.Cells[6, 5].Value2 = section.GammaB;
		sheet.Cells[7, 2].Value2 = "- Modun đàn hồi của bê tông :";
		sheet.Cells[7, 4].Value2 = "Eb =";
		sheet.Cells[7, 5].Value2 = concrete.Eb;
		sheet.Cells[7, 6].Value2 = "MPa";
		sheet.Cells[8, 1].Value2 = "1.2.Cốt thép :";
		sheet.Cells[8, 1].Font.Bold = true;
		sheet.Cells[9, 2].Value2 = "- Loại thép :";
		sheet.Cells[9, 4].Value2 = section.RebarGrade.ToString();
		sheet.Cells[9, 4].Font.Bold = true;
		sheet.Cells[9, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[10, 2].Value2 = "- Cường độ tính toán :";
		sheet.Cells[10, 4].Value2 = "Rs =";
		sheet.Cells[10, 5].Value2 = rebarMain.Rs;
		sheet.Cells[10, 6].Value2 = "MPa";
		sheet.Cells[11, 2].Value2 = "- Hệ số tin cậy :";
		sheet.Cells[11, 4].Value2 = "γs =";
		sheet.Cells[11, 5].Value2 = 1.15;
		sheet.Cells[12, 2].Value2 = "- Modun đàn hồi :";
		sheet.Cells[12, 4].Value2 = "Es =";
		sheet.Cells[12, 5].Value2 = rebarMain.Es;
		sheet.Cells[12, 6].Value2 = "MPa";
		sheet.Cells[13, 1].Value2 = "1.3.Tiết diện :";
		sheet.Cells[13, 1].Font.Bold = true;
		sheet.Cells[14, 2].Value2 = "- Loại cột :";
		sheet.Cells[14, 4].Value2 = "Rec";
		sheet.Cells[15, 2].Value2 = "- Chiều dài theo phương x (D) :";
		sheet.Cells[15, 4].Value2 = "Cx =";
		sheet.Cells[15, 5].Value2 = section.Cx;
		sheet.Cells[15, 6].Value2 = "mm";
		sheet.Cells[16, 2].Value2 = "- Chiều dài theo phương y :";
		sheet.Cells[16, 4].Value2 = "Cy =";
		sheet.Cells[16, 5].Value2 = section.Cy;
		sheet.Cells[16, 6].Value2 = "mm";
		sheet.Cells[17, 2].Value2 = "- Mép bê tông đến ngoài thép dọc :";
		sheet.Cells[17, 4].Value2 = "c =";
		sheet.Cells[17, 5].Value2 = section.Cover;
		sheet.Cells[17, 6].Value2 = "mm";
		sheet.Cells[18, 2].Value2 = "- Chiều cao cột :";
		sheet.Cells[18, 4].Value2 = "H =";
		sheet.Cells[18, 5].Value2 = section.ColumnHeight;
		sheet.Cells[18, 6].Value2 = "mm";
		sheet.Cells[19, 2].Value2 = "- Hệ số chiều dài theo phương x :";
		sheet.Cells[19, 4].Value2 = "ψx =";
		sheet.Cells[19, 5].Value2 = section.PsiX;
		sheet.Cells[20, 2].Value2 = "- Hệ số chiều dài theo phương y :";
		sheet.Cells[20, 4].Value2 = "ψy =";
		sheet.Cells[20, 5].Value2 = section.PsiY;
		sheet.Cells[21, 2].Value2 = "- Số cốt thép theo phương x (D) :";
		sheet.Cells[21, 4].Value2 = "nx =";
		sheet.Cells[21, 5].Value2 = section.Nx;
		sheet.Cells[21, 6].Value2 = "thanh";
		sheet.Cells[22, 2].Value2 = "- Số cốt thép theo phương y :";
		sheet.Cells[22, 4].Value2 = "ny =";
		sheet.Cells[22, 5].Value2 = section.Ny;
		sheet.Cells[22, 6].Value2 = "thanh";
		sheet.Cells[23, 2].Value2 = "- Đường kính thép :";
		sheet.Cells[23, 4].Value2 = "d =";
		sheet.Cells[23, 5].Value2 = section.BarDiameter;
		sheet.Cells[23, 6].Value2 = "mm";
		sheet.Cells[24, 2].Value2 = "- Tổng số cốt thép :";
		sheet.Cells[24, 4].Value2 = "n =";
		sheet.Cells[24, 5].Value2 = section.TotalBars;
		sheet.Cells[24, 6].Value2 = "thanh";
		sheet.Cells[25, 2].Value2 = "- Diện tích cốt thép :";
		sheet.Cells[25, 4].Value2 = "As =";
		sheet.Cells[25, 5].Value2 = Math.Round(section.TotalSteelArea, 0);
		sheet.Cells[25, 6].Value2 = "mm2";
		sheet.Cells[26, 2].Value2 = "- Hàm lượng cốt thép :";
		sheet.Cells[26, 4].Value2 = "μ =";
		sheet.Cells[26, 5].Value2 = Math.Round(section.SteelRatio, 2);
		sheet.Cells[26, 6].Value2 = "%";
		ColumnExcelReportExporter.FormatBoxes(sheet, new string[18]
		{
			"E5", "E6", "E7", "E10", "E11", "E12", "E15", "E16", "E17", "E18",
			"E19", "E20", "E21", "E22", "E23", "E24", "E25", "E26"
		});
	}

	private static void FormatBoxes(dynamic sheet, string[] cells)
	{
		foreach (string text in cells)
		{
			dynamic val = sheet.Range[text];
			val.Borders.LineStyle = -4115;
			val.Borders.Weight = 2;
			val.HorizontalAlignment = -4108;
		}
	}

	private static void RenderInteractionCheck(dynamic sheet, ColumnCheckResult worstResult)
	{
		sheet.Cells[27, 1].Value2 = "II. Kiểm tra biểu đồ tương tác :";
		sheet.Cells[27, 1].Font.Bold = true;
		sheet.Cells[28, 1].Value2 = "2.1. Nội lực :";
		sheet.Cells[28, 1].Font.Bold = true;
		sheet.Cells[29, 2].Value2 = "- Lực dọc :";
		sheet.Cells[29, 4].Value2 = "Nz =";
		sheet.Cells[29, 5].Value2 = Math.Round(worstResult.Nz, 1);
		sheet.Cells[29, 6].Value2 = "kN";
		sheet.Cells[30, 2].Value2 = "- Moment xoay quanh trục x :";
		sheet.Cells[30, 4].Value2 = "Mx =";
		sheet.Cells[30, 5].Value2 = Math.Round(worstResult.Mx_orig, 1);
		sheet.Cells[30, 6].Value2 = "kN.m";
		sheet.Cells[31, 2].Value2 = "- Moment xoay quanh trục y :";
		sheet.Cells[31, 4].Value2 = "My =";
		sheet.Cells[31, 5].Value2 = Math.Round(worstResult.My_orig, 1);
		sheet.Cells[31, 6].Value2 = "kN.m";
		ColumnExcelReportExporter.FormatBoxes(sheet, new string[3] { "E29", "E30", "E31" });
		sheet.Cells[32, 1].Value2 = "2.2. Tính toán :";
		sheet.Cells[32, 1].Font.Bold = true;
		sheet.Cells[33, 2].Value2 = "Uốn quanh trục y (My) :";
		sheet.Cells[33, 2].Font.Italic = true;
		sheet.Cells[34, 2].Value2 = "- Độ lệch tâm tĩnh học :";
		sheet.Cells[34, 4].Value2 = "e1y = My/Nz =";
		sheet.Cells[34, 5].Value2 = Math.Round(worstResult.E1y, 1);
		sheet.Cells[34, 6].Value2 = "mm";
		sheet.Cells[35, 2].Value2 = "- Độ lệch tâm ngẫu nhiên :";
		sheet.Cells[35, 4].Value2 = "exy =";
		sheet.Cells[35, 5].Value2 = Math.Round(worstResult.E0x_rand, 1);
		sheet.Cells[35, 6].Value2 = "mm";
		sheet.Cells[36, 2].Value2 = "- Độ lệch tâm ban đầu :";
		sheet.Cells[36, 4].Value2 = "e₀y= max(e1y, exy) =";
		sheet.Cells[36, 5].Value2 = Math.Round(worstResult.E0y, 1);
		sheet.Cells[36, 6].Value2 = "mm";
		bool flag = worstResult.Lambda_y <= 120.0001;
		sheet.Cells[37, 2].Value2 = "- Độ mảnh :";
		sheet.Cells[37, 4].Value2 = "λy = l₀y/iy =";
		sheet.Cells[37, 5].Value2 = Math.Round(worstResult.Lambda_y, 1);
		sheet.Cells[37, 6].Value2 = ((!flag) ? "NG" : "OK");
		sheet.Cells[37, 6].Font.Color = ColorTranslator.ToOle(flag ? Color.Blue : Color.Red);
		sheet.Cells[38, 2].Value2 = "- Hệ số uốn dọc :";
		sheet.Cells[38, 4].Value2 = "η(My) = 1/(1 - Nz/Ncr_y) =";
		sheet.Cells[38, 5].Value2 = ((!string.IsNullOrEmpty(worstResult.CalculationIssue)) ? "Không áp dụng" : ((object)Math.Round(worstResult.Eta_x, 4)));
		sheet.Cells[39, 2].Value2 = "- Lực dọc tới hạn :";
		sheet.Cells[39, 4].Value2 = "Ncr_y = π²Dy/l₀y² =";
		sheet.Cells[39, 5].Value2 = Math.Round(worstResult.Ncr_y, 0);
		sheet.Cells[39, 6].Value2 = "kN";
		sheet.Cells[40, 2].Value2 = "- Độ cứng cấu kiện BTCT :";
		sheet.Cells[40, 4].Value2 = "Dy = kb.Eb.I + ks.Es.Is =";
		sheet.Cells[40, 5].Value2 = Math.Round(worstResult.Dy_val, 0);
		sheet.Cells[40, 6].Value2 = "kN.m2";
		sheet.Cells[41, 2].Value2 = "- Moment quy đổi :";
		sheet.Cells[41, 4].Value2 = "My* = Nz.e₀y.η(My) =";
		sheet.Cells[41, 5].Value2 = Math.Round(worstResult.My_star, 2);
		sheet.Cells[41, 6].Value2 = "kN.m";
		ColumnExcelReportExporter.FormatBoxes(sheet, new string[8] { "E34", "E35", "E36", "E37", "E38", "E39", "E40", "E41" });
		sheet.Cells[42, 2].Value2 = "Uốn quanh trục x (Mx) :";
		sheet.Cells[42, 2].Font.Italic = true;
		sheet.Cells[43, 2].Value2 = "- Độ lệch tâm tĩnh học :";
		sheet.Cells[43, 4].Value2 = "e1x = Mx/Nz =";
		sheet.Cells[43, 5].Value2 = Math.Round(worstResult.E1x, 1);
		sheet.Cells[43, 6].Value2 = "mm";
		sheet.Cells[44, 2].Value2 = "- Độ lệch tâm ngẫu nhiên :";
		sheet.Cells[44, 4].Value2 = "eax =";
		sheet.Cells[44, 5].Value2 = Math.Round(worstResult.E0y_rand, 1);
		sheet.Cells[44, 6].Value2 = "mm";
		sheet.Cells[45, 2].Value2 = "- Độ lệch tâm ban đầu :";
		sheet.Cells[45, 4].Value2 = "e₀x = max(e1x, eax) =";
		sheet.Cells[45, 5].Value2 = Math.Round(worstResult.E0x, 1);
		sheet.Cells[45, 6].Value2 = "mm";
		bool flag2 = worstResult.Lambda_x <= 120.0001;
		sheet.Cells[46, 2].Value2 = "- Độ mảnh :";
		sheet.Cells[46, 4].Value2 = "λx = l₀x/ix =";
		sheet.Cells[46, 5].Value2 = Math.Round(worstResult.Lambda_x, 1);
		sheet.Cells[46, 6].Value2 = (flag2 ? "OK" : "NG");
		sheet.Cells[46, 6].Font.Color = ColorTranslator.ToOle((!flag2) ? Color.Red : Color.Blue);
		sheet.Cells[47, 2].Value2 = "- Hệ số uốn dọc :";
		sheet.Cells[47, 4].Value2 = "η(Mx) = 1/(1 - Nz/Ncr_x) =";
		sheet.Cells[47, 5].Value2 = ((!string.IsNullOrEmpty(worstResult.CalculationIssue)) ? "Không áp dụng" : ((object)Math.Round(worstResult.Eta_y, 4)));
		sheet.Cells[48, 2].Value2 = "- Lực dọc tới hạn :";
		sheet.Cells[48, 4].Value2 = "Ncr_x = π²Dx/l₀x² =";
		sheet.Cells[48, 5].Value2 = Math.Round(worstResult.Ncr_x, 0);
		sheet.Cells[48, 6].Value2 = "kN";
		sheet.Cells[49, 2].Value2 = "- Độ cứng cấu kiện BTCT :";
		sheet.Cells[49, 4].Value2 = "Dx = kb.Eb.Ib + ks.Es.Is =";
		sheet.Cells[49, 5].Value2 = Math.Round(worstResult.Dx_val, 0);
		sheet.Cells[49, 6].Value2 = "kN.m2";
		sheet.Cells[50, 2].Value2 = "- Moment quy đổi :";
		sheet.Cells[50, 4].Value2 = "Mx* = Nz.e₀x.η(Mx) =";
		sheet.Cells[50, 5].Value2 = Math.Round(worstResult.Mx_star, 2);
		sheet.Cells[50, 6].Value2 = "kN.m";
		ColumnExcelReportExporter.FormatBoxes(sheet, new string[8] { "E43", "E44", "E45", "E46", "E47", "E48", "E49", "E50" });
		sheet.Cells[52, 1].Value2 = "2.3. Kết quả :";
		sheet.Cells[52, 1].Font.Bold = true;
		sheet.Cells[53, 2].Value2 = "- Tổ hợp nguy hiểm nhất :";
		sheet.Cells[53, 4].Value2 = worstResult.Combo;
		sheet.Cells[53, 4].Font.Bold = true;
		sheet.Cells[53, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[54, 2].Value2 = "- Góc :";
		sheet.Cells[54, 4].Value2 = "θ =";
		sheet.Cells[54, 5].Value2 = Math.Round(worstResult.Theta, 2);
		sheet.Cells[54, 6].Value2 = "độ";
		sheet.Cells[55, 2].Value2 = "- Hệ số an toàn :";
		sheet.Cells[55, 4].Value2 = "FS =";
		sheet.Cells[55, 5].Value2 = Math.Round(worstResult.FS, 2);
		sheet.Cells[55, 6].Value2 = ((!worstResult.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT N–Mx–My");
		sheet.Cells[55, 6].Font.Bold = true;
		sheet.Cells[55, 6].Font.Color = ColorTranslator.ToOle(worstResult.IsPass ? Color.Green : Color.Red);
		sheet.Cells[56, 2].Value2 = "N–Mx–My: mô hình biến dạng phi tuyến (8.1.2.7). Nz: nén (+), kéo (−).";
		sheet.Cells[57, 2].Value2 = ((!string.IsNullOrEmpty(worstResult.CalculationIssue)) ? worstResult.CalculationIssue : "FS xét trước làm tròn; chưa kiểm tra cắt, nứt và toàn bộ cấu tạo.");
		if (!string.IsNullOrEmpty(worstResult.CalculationIssue))
		{
			sheet.Cells[57, 2].AddComment("Các mô men hiển thị không phải nghiệm khuếch đại hợp lệ khi kiểm tra ổn định không đạt.");
		}
		ColumnExcelReportExporter.FormatBoxes(sheet, new string[3] { "D53", "E54", "E55" });
	}

	private static void RenderInteractionChart(dynamic sheet, ColumnCheckResult worstResult, List<InteractionCurvePoint> points)
	{
		if (points != null && points.Count != 0)
		{
			int num = 1;
			int num2 = 35;
			int num3 = 36;
			sheet.Cells[num, num2].Value2 = "Biểu đồ tương tác";
			dynamic val = sheet.Range[sheet.Cells[num, num2], sheet.Cells[num, num3]];
			val.Merge();
			val.HorizontalAlignment = -4108;
			val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
			val.Borders.LineStyle = 1;
			dynamic val2 = sheet.Range[sheet.Cells[num + 1, num2], sheet.Cells[num + points.Count, num2]];
			dynamic val3 = sheet.Range[sheet.Cells[num + 1, num3], sheet.Cells[num + points.Count, num3]];
			object[,] array = new object[points.Count, 1];
			object[,] array2 = new object[points.Count, 1];
			for (int i = 0; i < points.Count; i++)
			{
				array[i, 0] = Math.Round(points[i].M_kNm, 2);
				array2[i, 0] = Math.Round(points[i].N_kN, 2);
			}
			val2.Value2 = array;
			val3.Value2 = array2;
			dynamic val4 = sheet.Range[sheet.Cells[num + 1, num2], sheet.Cells[num + points.Count, num3]];
			val4.Borders.LineStyle = 1;
			val4.HorizontalAlignment = -4108;
			val4.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
			int num4 = 38;
			int num5 = 39;
			sheet.Cells[num, num4].Value2 = "Tọa độ";
			dynamic val5 = sheet.Range[sheet.Cells[num, num4], sheet.Cells[num, num5]];
			val5.Merge();
			val5.HorizontalAlignment = -4108;
			val5.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
			val5.Borders.LineStyle = 1;
			sheet.Cells[num + 1, num4].Value2 = Math.Round(worstResult.Mxy_star, 2);
			sheet.Cells[num + 1, num5].Value2 = Math.Round(worstResult.Nz, 2);
			double value = worstResult.Mxy_star * worstResult.FS;
			double value2 = worstResult.Nz * worstResult.FS;
			sheet.Cells[num + 2, num4].Value2 = 0;
			sheet.Cells[num + 2, num5].Value2 = 0;
			sheet.Cells[num + 3, num4].Value2 = Math.Round(value, 2);
			sheet.Cells[num + 3, num5].Value2 = Math.Round(value2, 2);
			sheet.Cells[num + 4, num4].Value2 = 0;
			sheet.Cells[num + 4, num5].Value2 = Math.Round(worstResult.Nz, 2);
			sheet.Cells[num + 5, num4].Value2 = Math.Round(worstResult.Mxy_star, 2);
			sheet.Cells[num + 5, num5].Value2 = Math.Round(worstResult.Nz, 2);
			sheet.Cells[num + 6, num4].Value2 = Math.Round(worstResult.Mxy_star, 2);
			sheet.Cells[num + 6, num5].Value2 = 0;
			dynamic val6 = sheet.Range[sheet.Cells[num + 1, num4], sheet.Cells[num + 6, num5]];
			val6.Borders.LineStyle = 1;
			val6.HorizontalAlignment = -4108;
			val6.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
			sheet.Columns(num2).ColumnWidth = 10;
			sheet.Columns(num3).ColumnWidth = 10;
			sheet.Columns(num4).ColumnWidth = 10;
			sheet.Columns(num5).ColumnWidth = 10;
			double num6 = sheet.Cells[1, 7].Left;
			double num7 = sheet.Cells[1, 14].Left - num6;
			dynamic val7 = sheet.ChartObjects();
			dynamic val8 = val7.Add(num6, 370, num7, 350);
			dynamic val9 = val8.Chart;
			val9.ChartType = 75;
			while (val9.SeriesCollection().Count > 0)
			{
				val9.SeriesCollection(1).Delete();
			}
			dynamic val10 = val9.SeriesCollection();
			dynamic val11 = val10.NewSeries();
			val11.XValues = val2;
			val11.Values = val3;
			val11.Name = "Biểu đồ tương tác M-N";
			dynamic val12 = val10.NewSeries();
			dynamic val13 = sheet.Range[sheet.Cells[num + 1, num4], sheet.Cells[num + 1, num4]];
			dynamic val14 = sheet.Range[sheet.Cells[num + 1, num5], sheet.Cells[num + 1, num5]];
			val12.XValues = val13;
			val12.Values = val14;
			val12.Name = "Tính toán";
			val12.ChartType = -4169;
			val12.MarkerStyle = 8;
			val12.MarkerSize = 7;
			val12.MarkerForegroundColor = ColorTranslator.ToOle(Color.Red);
			val12.MarkerBackgroundColor = ColorTranslator.ToOle(Color.Red);
			dynamic val15 = val10.NewSeries();
			val15.XValues = sheet.Range[sheet.Cells[num + 2, num4], sheet.Cells[num + 3, num4]];
			val15.Values = sheet.Range[sheet.Cells[num + 2, num5], sheet.Cells[num + 3, num5]];
			val15.Name = "FS";
			val15.ChartType = 75;
			val15.Format.Line.DashStyle = 4;
			val15.Format.Line.Weight = 1.25f;
			val15.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Orange);
			dynamic val16 = val10.NewSeries();
			val16.XValues = sheet.Range[sheet.Cells[num + 4, num4], sheet.Cells[num + 6, num4]];
			val16.Values = sheet.Range[sheet.Cells[num + 4, num5], sheet.Cells[num + 6, num5]];
			val16.Name = "Đường gióng";
			val16.ChartType = 75;
			val16.Format.Line.DashStyle = 4;
			val16.Format.Line.Weight = 1f;
			val16.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Gray);
			val9.HasTitle = false;
			val9.Axes(1).HasTitle = true;
			val9.Axes(1).AxisTitle.Text = "Moment (kNm)";
			val9.Axes(2).HasTitle = true;
			val9.Axes(2).AxisTitle.Text = "Lực dọc Nz (kN)";
			val9.Axes(1).HasMajorGridlines = false;
			val9.Axes(2).HasMajorGridlines = false;
		}
	}

	private static void RenderDataTable(dynamic sheet, int startRow, List<ColumnCheckResult> combos)
	{
		string[] array = new string[12]
		{
			"Combo", "Label", "Name", "Station\n(m)", "P\n(kN)", "M22\n(kNm)", "M33\n(kNm)", "Mx*\n(kNm)", "My*\n(kNm)", "Mxy*\n(kNm)",
			"Góc θ\n(độ)", "FS"
		};
		dynamic val = sheet.Range[sheet.Cells[startRow, 1], sheet.Cells[startRow, array.Length]];
		val.Value2 = array;
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		val.Font.Bold = true;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		val.Borders.LineStyle = 1;
		val.RowHeight = 30;
		if (combos.Count == 0)
		{
			return;
		}
		int count = combos.Count;
		int num = array.Length;
		object[,] array2 = new object[count, num];
		for (int i = 0; i < count; i++)
		{
			ColumnCheckResult columnCheckResult = combos[i];
			array2[i, 0] = columnCheckResult.Combo;
			string text = columnCheckResult.Label;
			if (!string.IsNullOrEmpty(text) && text.Contains("(") && text.EndsWith(")"))
			{
				int num2 = text.IndexOf("(");
				text = text.Substring(num2 + 1, text.Length - num2 - 2);
			}
			array2[i, 1] = text;
			array2[i, 2] = columnCheckResult.Group;
			array2[i, 3] = Math.Round(columnCheckResult.Station, 2);
			array2[i, 4] = Math.Round(columnCheckResult.Nz, 2);
			array2[i, 5] = Math.Round(columnCheckResult.Mx_orig, 2);
			array2[i, 6] = Math.Round(columnCheckResult.My_orig, 2);
			array2[i, 7] = Math.Round(columnCheckResult.Mx_star, 2);
			array2[i, 8] = Math.Round(columnCheckResult.My_star, 2);
			array2[i, 9] = Math.Round(columnCheckResult.Mxy_star, 2);
			array2[i, 10] = Math.Round(columnCheckResult.Theta, 2);
			array2[i, 11] = Math.Round(columnCheckResult.FS, 2);
		}
		int num3 = startRow + 1;
		dynamic val2 = sheet.Range[sheet.Cells[num3, 1], sheet.Cells[num3 + count - 1, num]];
		val2.Value2 = array2;
		val2.Borders.LineStyle = 1;
		val2.HorizontalAlignment = -4108;
		val2.VerticalAlignment = -4108;
	}

	private static void RenderSectionChart(dynamic sheet, RectColumnSection section)
	{
		int num = 1;
		int num2 = 42;
		int num3 = 43;
		sheet.Cells[num, num2].Value2 = "Bê tông X";
		sheet.Cells[num, num3].Value2 = "Bê tông Y";
		sheet.Range[sheet.Cells[num, num2], sheet.Cells[num, num3]].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
		sheet.Range[sheet.Cells[num, num2], sheet.Cells[num, num3]].Borders.LineStyle = 1;
		double num4 = section.Cx / 2.0;
		double num5 = section.Cy / 2.0;
		object[,] array = new object[5, 2]
		{
			{
				0.0 - num4,
				0.0 - num5
			},
			{
				num4,
				0.0 - num5
			},
			{ num4, num5 },
			{
				0.0 - num4,
				num5
			},
			{
				0.0 - num4,
				0.0 - num5
			}
		};
		dynamic val = sheet.Range[sheet.Cells[num + 1, num2], sheet.Cells[num + 5, num2]];
		dynamic val2 = sheet.Range[sheet.Cells[num + 1, num3], sheet.Cells[num + 5, num3]];
		dynamic val3 = sheet.Range[sheet.Cells[num + 1, num2], sheet.Cells[num + 5, num3]];
		val3.Value2 = array;
		val3.Borders.LineStyle = 1;
		int num6 = 45;
		int num7 = 46;
		sheet.Cells[num, num6].Value2 = "Thép X";
		sheet.Cells[num, num7].Value2 = "Thép Y";
		sheet.Range[sheet.Cells[num, num6], sheet.Cells[num, num7]].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
		sheet.Range[sheet.Cells[num, num6], sheet.Cells[num, num7]].Borders.LineStyle = 1;
		List<(double, double)> list = new List<(double, double)>();
		foreach (RebarBarPoint item in ColumnCapacityCalculator.ImUmj0XqUO0(section, bool_0: true))
		{
			list.Add((item.Xi, item.Yi));
		}
		if (list.Count > 0)
		{
			object[,] array2 = new object[list.Count, 2];
			for (int i = 0; i < list.Count; i++)
			{
				array2[i, 0] = list[i].Item1;
				array2[i, 1] = list[i].Item2;
			}
			dynamic val4 = sheet.Range[sheet.Cells[num + 1, num6], sheet.Cells[num + list.Count, num6]];
			dynamic val5 = sheet.Range[sheet.Cells[num + 1, num7], sheet.Cells[num + list.Count, num7]];
			dynamic val6 = sheet.Range[sheet.Cells[num + 1, num6], sheet.Cells[num + list.Count, num7]];
			val6.Value2 = array2;
			val6.Borders.LineStyle = 1;
			double num8 = sheet.Cells[1, 7].Left;
			double num9 = sheet.Cells[1, 14].Left - num8;
			dynamic val7 = sheet.ChartObjects();
			dynamic val8 = val7.Add(num8, 20, num9, 340);
			dynamic val9 = val8.Chart;
			val9.ChartType = 75;
			while (val9.SeriesCollection().Count > 0)
			{
				val9.SeriesCollection(1).Delete();
			}
			dynamic val10 = val9.SeriesCollection();
			dynamic val11 = val10.NewSeries();
			val11.XValues = val;
			val11.Values = val2;
			val11.Name = "Tiết diện bê tông";
			val11.ChartType = 75;
			val11.Format.Line.Visible = -1;
			val11.Format.Line.Weight = 2.25;
			dynamic val12 = val10.NewSeries();
			val12.XValues = val4;
			val12.Values = val5;
			val12.Name = "Cốt thép bố trí";
			val12.ChartType = -4169;
			val12.MarkerStyle = 8;
			val12.MarkerSize = 8;
			val12.MarkerForegroundColor = ColorTranslator.ToOle(Color.Red);
			val12.MarkerBackgroundColor = ColorTranslator.ToOle(Color.Red);
			val9.HasTitle = true;
			val9.ChartTitle.Text = "Tiết diện cột " + section.Cx + "x" + section.Cy;
			val9.ChartTitle.Font.Size = 14;
			double num10 = Math.Max(section.Cx, section.Cy) / 2.0 * 1.15;
			val9.Axes(1).MinimumScale = 0.0 - num10;
			val9.Axes(1).MaximumScale = num10;
			val9.Axes(2).MinimumScale = 0.0 - num10;
			val9.Axes(2).MaximumScale = num10;
			val9.Axes(1).HasTitle = false;
			val9.Axes(2).HasTitle = false;
			val9.Axes(1).HasMajorGridlines = false;
			val9.Axes(2).HasMajorGridlines = false;
		}
	}

	private static void RenderSummarySheet(dynamic sheet, List<ColumnCheckResult> worstCases, string label)
	{
		sheet.Cells.Font.Name = "Arial";
		sheet.Cells.Font.Size = 10;
		sheet.Cells[1, 1].Value2 = "BẢNG TỔNG HỢP KẾT QUẢ KIỂM TRA CỘT " + label.ToUpper();
		sheet.Range["A1:P1"].Merge();
		sheet.Range["A1:P1"].Font.Bold = true;
		sheet.Range["A1:P1"].Font.Size = 14;
		sheet.Range["A1:P1"].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Range["A1:P1"].HorizontalAlignment = -4108;
		sheet.Range["A1:P1"].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		sheet.Range["A1:P1"].RowHeight = 35;
		sheet.Range["A1:P1"].VerticalAlignment = -4108;
		string[] array = new string[16]
		{
			"Cột", "Tầng", "Tiết diện", "H\n(mm)", "Thép", "μ\n(%)", "Combo\nnguy hiểm", "Nz\n(kN)", "Mx\n(kNm)", "My\n(kNm)",
			"Mx*\n(kNm)", "My*\n(kNm)", "Mxy*\n(kNm)", "θ\n(°)", "FS", "Kết quả"
		};
		dynamic val = sheet.Range["A3:P3"];
		val.Value2 = array;
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		val.Font.Bold = true;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		val.Borders.LineStyle = 1;
		val.RowHeight = 30;
		int count = worstCases.Count;
		if (count == 0)
		{
			return;
		}
		object[,] array2 = new object[count, 16];
		for (int i = 0; i < count; i++)
		{
			ColumnCheckResult columnCheckResult = worstCases[i];
			int value = 2 * (columnCheckResult.Nx + columnCheckResult.Ny - 2);
			array2[i, 0] = "";
			array2[i, 1] = columnCheckResult.Story;
			array2[i, 2] = columnCheckResult.SectionDisplay;
			array2[i, 3] = columnCheckResult.HeightDisplay;
			array2[i, 4] = $"{value}d{columnCheckResult.BarDiameter:F0}";
			array2[i, 5] = Math.Round(columnCheckResult.SteelRatio, 2);
			array2[i, 6] = columnCheckResult.Combo;
			array2[i, 7] = Math.Round(columnCheckResult.Nz, 1);
			array2[i, 8] = Math.Round(columnCheckResult.Mx_orig, 1);
			array2[i, 9] = Math.Round(columnCheckResult.My_orig, 1);
			array2[i, 10] = Math.Round(columnCheckResult.Mx_star, 1);
			array2[i, 11] = Math.Round(columnCheckResult.My_star, 1);
			array2[i, 12] = Math.Round(columnCheckResult.Mxy_star, 1);
			array2[i, 13] = Math.Round(columnCheckResult.Theta, 1);
			array2[i, 14] = Math.Round(columnCheckResult.FS, 2);
			array2[i, 15] = ((!columnCheckResult.IsPass) ? ("KHÔNG ĐẠT: " + columnCheckResult.NoteText) : "ĐẠT N–Mx–My");
		}
		dynamic val2 = sheet.Range[sheet.Cells[4, 1], sheet.Cells[4 + count - 1, 16]];
		val2.Value2 = array2;
		val2.Borders.LineStyle = 1;
		val2.HorizontalAlignment = -4108;
		val2.VerticalAlignment = -4108;
		dynamic val3 = sheet.Range[sheet.Cells[4, 1], sheet.Cells[4 + count - 1, 1]];
		val3.Merge();
		val3.Value2 = label;
		val3.Font.Bold = true;
		val3.WrapText = true;
		val3.HorizontalAlignment = -4108;
		val3.VerticalAlignment = -4108;
		for (int j = 0; j < count; j++)
		{
			ColumnCheckResult columnCheckResult2 = worstCases[j];
			dynamic val4 = sheet.Cells[4 + j, 15];
			dynamic val5 = sheet.Cells[4 + j, 16];
			val4.Font.Bold = true;
			val5.Font.Bold = true;
			if (!columnCheckResult2.IsPass)
			{
				val4.Font.Color = ColorTranslator.ToOle(Color.Red);
				val5.Font.Color = ColorTranslator.ToOle(Color.Red);
			}
			else
			{
				val4.Font.Color = ColorTranslator.ToOle(Color.Green);
				val5.Font.Color = ColorTranslator.ToOle(Color.Green);
			}
		}
		sheet.Columns("A").ColumnWidth = 28;
		sheet.Columns("B").ColumnWidth = 14;
		sheet.Columns("C").ColumnWidth = 12;
		sheet.Columns("D").ColumnWidth = 10;
		sheet.Columns("E").ColumnWidth = 10;
		sheet.Columns("F").ColumnWidth = 10;
		sheet.Columns("G").ColumnWidth = 18;
		for (char c = 'H'; c <= 'P'; c = (char)(c + 1))
		{
			sheet.Columns(c.ToString()).ColumnWidth = 10;
		}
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

	internal static bool niUXs66DahN4oOwVO0yv()
	{
		return hy37Y46DgrqOhqVEYAI7 == null;
	}
}
