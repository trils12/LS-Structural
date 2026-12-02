using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public static class DisplacementExcelExporter
{
	private static object Aru2xy6XvQi3oOIopGGp;

	public static void Export(string filePath, object vm)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (typeFromProgID == null)
		{
			throw new InvalidOperationException("Microsoft Excel is not installed tren may cua ban.");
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
			int num = 1;
			num = DisplacementExcelExporter.RenderMainTitle(val3, num);
			num += 2;
			num = DisplacementExcelExporter.RenderTopDispSection(val3, (ChuyenViKetCauViewModel)vm, num);
			num += 2;
			num = DisplacementExcelExporter.RenderDriftSection(val3, (ChuyenViKetCauViewModel)vm, num);
			for (int i = 3; i <= 7; i++)
			{
				val3.Columns[i].AutoFit();
			}
			for (int j = 11; j <= 15; j++)
			{
				val3.Columns[j].AutoFit();
			}
			val3.Columns[1].ColumnWidth = 14;
			val3.Columns[2].ColumnWidth = 16;
			val3.Columns[9].ColumnWidth = 4.2;
			val3.Columns[10].ColumnWidth = 65;
			int num2 = ((!filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) ? 56 : 51);
			val2.SaveAs(filePath, num2);
		}
		finally
		{
			DisplacementExcelExporter.CleanupExcel(val, val2);
		}
	}

	private static int RenderMainTitle(dynamic sheet, int row)
	{
		dynamic val = sheet.Range[sheet.Cells[row, 1], sheet.Cells[row, 7]];
		val.Merge();
		val.Value2 = "BẢNG TÍNH TOÁN KIỂM TRA CHUYỂN VỊ";
		val.Font.Bold = true;
		val.Font.Size = 14;
		val.HorizontalAlignment = -4108;
		row++;
		dynamic val2 = sheet.Range[sheet.Cells[row, 1], sheet.Cells[row, 7]];
		val2.Merge();
		val2.Value2 = "(Chuyển vị do tải trọng gió và động đất)";
		val2.Font.Italic = true;
		val2.Font.Size = 11;
		val2.HorizontalAlignment = -4108;
		return row;
	}

	private static int RenderTopDispSection(dynamic sheet, ChuyenViKetCauViewModel vm, int row)
	{
		sheet.Cells[row, 1].Value2 = "1. Kiểm tra chuyển vị đỉnh công trình";
		sheet.Cells[row, 1].Font.Bold = true;
		int num = row;
		sheet.Cells[row, 10].Value2 = "Thuyết minh công thức & Tiêu chuẩn:";
		sheet.Cells[row, 10].Font.Bold = true;
		sheet.Cells[row, 10].Font.Italic = true;
		sheet.Cells[row + 1, 10].Value2 = "• Giá trị tính toán (Ui): Chuyển vị đỉnh ngang tuyệt đối lớn nhất do tổ hợp tải trọng gây ra (chiết xuất từ ETABS).";
		sheet.Cells[row + 2, 10].Value2 = "• Giá trị cho phép [U]: H/500 (Theo bảng M.1, Phụ lục M - TCVN 2737:2023 - Giới hạn độ võng và chuyển vị). H là chiều cao của đỉnh lấy tính toán.";
		sheet.Range[sheet.Cells[row + 1, 10], sheet.Cells[row + 2, 10]].Font.Italic = true;
		sheet.Range[sheet.Cells[row + 1, 10], sheet.Cells[row + 2, 10]].Font.Color = ColorTranslator.ToOle(Color.DimGray);
		row++;
		if (!string.IsNullOrEmpty(vm.TopDispSummaryInfo))
		{
			string[] array = vm.TopDispSummaryInfo.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				sheet.Cells[row, 1].Value2 = text.Trim();
				row++;
			}
		}
		sheet.Cells[row, 1].Value2 = "Kết luận: ";
		sheet.Cells[row, 1].Font.Bold = true;
		sheet.Cells[row, 2].Value2 = vm.TopDispStatusText;
		sheet.Cells[row, 2].Font.Bold = true;
		sheet.Cells[row, 2].Font.Color = ((!vm.IsTopDispOk) ? ColorTranslator.ToOle(Color.Red) : ColorTranslator.ToOle(Color.Green));
		row++;
		row++;
		int num2 = row;
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 1], "TẦNG");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 2], "TỔ HỢP");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 3], "UX (mm)");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 4], "UY (mm)");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 5], "Hi (m)");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 6], "Uxi/Hi");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 7], "Uyi/Hi");
		row++;
		ObservableCollection<TopDisplacementResult> topDispResults = vm.TopDispResults;
		int count = topDispResults.Count;
		if (count > 0)
		{
			object[,] array2 = new object[count, 7];
			for (int j = 0; j < count; j++)
			{
				array2[j, 0] = topDispResults[j].Story;
				array2[j, 1] = topDispResults[j].LoadCase;
				array2[j, 2] = Math.Round(topDispResults[j].UX, 1);
				array2[j, 3] = Math.Round(topDispResults[j].UY, 1);
				array2[j, 4] = Math.Round(topDispResults[j].H, 1);
				array2[j, 5] = Math.Round(topDispResults[j].UxRatio, 4);
				array2[j, 6] = Math.Round(topDispResults[j].UyRatio, 4);
			}
			dynamic val = sheet.Range[sheet.Cells[row, 1], sheet.Cells[row + count - 1, 7]];
			val.Value2 = array2;
			dynamic val2 = sheet.Range[sheet.Cells[num2, 1], sheet.Cells[row + count - 1, 7]];
			val2.Borders.LineStyle = 1;
			val2.HorizontalAlignment = -4108;
			row += count;
		}
		DisplacementExcelExporter.RenderTopDispChart(sheet, vm, num2, num);
		return row;
	}

	private static int RenderDriftSection(dynamic sheet, ChuyenViKetCauViewModel vm, int row)
	{
		sheet.Cells[row, 1].Value2 = "2. Kiểm tra chuyển vị lệch tầng";
		sheet.Cells[row, 1].Font.Bold = true;
		int num = row;
		sheet.Cells[row, 10].Value2 = "Thuyết minh công thức & Tiêu chuẩn:";
		sheet.Cells[row, 10].Font.Bold = true;
		sheet.Cells[row, 10].Font.Italic = true;
		sheet.Cells[row + 1, 10].Value2 = "• Lệch tầng tính toán (di/hi): tỷ số của chênh lệch chuyển vị ngang tuyệt đối giữa 2 sàn chia cho chiều cao tầng h.";
		sheet.Cells[row + 2, 10].Value2 = "• Lệch tầng Gió cho phép: Giới hạn thường áp dụng là 1/500 (Theo Phụ lục M - TCVN 2737:2023).";
		sheet.Cells[row + 3, 10].Value2 = "• Lệch tầng Động đất cho phép: 0.005h đối với cấu kiện phi giòn, hoặc 0.004h đối với cấu kiện gắn liền khung (Theo 4.3.4, TCVN 9386:2012).";
		sheet.Range[sheet.Cells[row + 1, 10], sheet.Cells[row + 3, 10]].Font.Italic = true;
		sheet.Range[sheet.Cells[row + 1, 10], sheet.Cells[row + 3, 10]].Font.Color = ColorTranslator.ToOle(Color.DimGray);
		row++;
		if (!string.IsNullOrEmpty(vm.DriftSummaryInfo))
		{
			string[] array = vm.DriftSummaryInfo.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				sheet.Cells[row, 1].Value2 = text.Trim();
				row++;
			}
		}
		sheet.Cells[row, 1].Value2 = "Kết luận: ";
		sheet.Cells[row, 1].Font.Bold = true;
		sheet.Cells[row, 2].Value2 = vm.DriftStatusText;
		sheet.Cells[row, 2].Font.Bold = true;
		sheet.Cells[row, 2].Font.Color = ((!vm.IsDriftOk) ? ColorTranslator.ToOle(Color.Red) : ColorTranslator.ToOle(Color.Green));
		row++;
		row++;
		int num2 = row;
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 1], "TẦNG");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 2], "TỔ HỢP");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 3], "DriftX");
		DisplacementExcelExporter.SetHeader(sheet.Cells[row, 4], "DriftY");
		row++;
		ObservableCollection<StoryDriftRow> driftTableResults = vm.DriftTableResults;
		int count = driftTableResults.Count;
		if (count > 0)
		{
			object[,] array2 = new object[count, 4];
			for (int j = 0; j < count; j++)
			{
				array2[j, 0] = driftTableResults[j].Story;
				array2[j, 1] = driftTableResults[j].LoadCase;
				array2[j, 2] = ((!driftTableResults[j].DriftX.HasValue) ? "" : ((object)Math.Round(driftTableResults[j].DriftX.Value, 4)));
				array2[j, 3] = (driftTableResults[j].DriftY.HasValue ? ((object)Math.Round(driftTableResults[j].DriftY.Value, 4)) : "");
			}
			dynamic val = sheet.Range[sheet.Cells[row, 1], sheet.Cells[row + count - 1, 4]];
			val.Value2 = array2;
			dynamic val2 = sheet.Range[sheet.Cells[num2, 1], sheet.Cells[row + count - 1, 4]];
			val2.Borders.LineStyle = 1;
			val2.HorizontalAlignment = -4108;
			row += count;
		}
		DisplacementExcelExporter.RenderDriftChart(sheet, vm, num2, num);
		return row;
	}

	private static void RenderTopDispChart(dynamic sheet, ChuyenViKetCauViewModel vm, int titleRow, int thuyetMinhRow)
	{
		ObservableCollection<TopDisplacementResult> topDispResults = vm.TopDispResults;
		if (topDispResults == null || topDispResults.Count == 0)
		{
			return;
		}
		var list = (from x in topDispResults
			group x by new { x.Story, x.H } into g
			orderby g.Key.H
			select g).ToList();
		int num = 11;
		sheet.Cells[titleRow, num].Value2 = "Tầng";
		sheet.Cells[titleRow, num + 1].Value2 = "H (m)";
		sheet.Cells[titleRow, num + 2].Value2 = "Max UX";
		sheet.Cells[titleRow, num + 3].Value2 = "Max UY";
		sheet.Cells[titleRow, num + 4].Value2 = "Limit";
		dynamic val = sheet.Range[sheet.Cells[titleRow, num], sheet.Cells[titleRow, num + 4]];
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		val.Font.Bold = true;
		val.HorizontalAlignment = -4108;
		val.Borders.LineStyle = 1;
		int num2 = list.Count + 1;
		object[,] array = new object[num2, 5];
		array[0, 0] = "Base";
		array[0, 1] = 0;
		array[0, 2] = 0;
		array[0, 3] = 0;
		array[0, 4] = 0;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			var grouping = list[num3];
			double h = grouping.Key.H;
			double value = grouping.Max((TopDisplacementResult x) => x.UX);
			double value2 = grouping.Max((TopDisplacementResult x) => x.UY);
			double num4 = Math.Round(h * 1000.0 / (double)vm.TopDispDenominator, 1);
			array[num3 + 1, 0] = grouping.Key.Story;
			array[num3 + 1, 1] = Math.Round(h, 2);
			array[num3 + 1, 2] = Math.Round(value, 1);
			array[num3 + 1, 3] = Math.Round(value2, 1);
			array[num3 + 1, 4] = num4;
		}
		int num5 = titleRow + 1;
		dynamic val2 = sheet.Range[sheet.Cells[num5, num], sheet.Cells[num5 + num2 - 1, num + 4]];
		val2.Value2 = array;
		val2.Borders.LineStyle = 1;
		val2.HorizontalAlignment = -4108;
		sheet.Columns(num).ColumnWidth = 10;
		sheet.Columns(num + 1).ColumnWidth = 10;
		sheet.Columns(num + 2).ColumnWidth = 10;
		sheet.Columns(num + 3).ColumnWidth = 10;
		sheet.Columns(num + 4).ColumnWidth = 10;
		dynamic val3 = sheet.Range[sheet.Cells[num5, num + 1], sheet.Cells[num5 + num2 - 1, num + 1]];
		dynamic val4 = sheet.Range[sheet.Cells[num5, num + 2], sheet.Cells[num5 + num2 - 1, num + 2]];
		dynamic val5 = sheet.Range[sheet.Cells[num5, num + 3], sheet.Cells[num5 + num2 - 1, num + 3]];
		dynamic val6 = sheet.Range[sheet.Cells[num5, num + 4], sheet.Cells[num5 + num2 - 1, num + 4]];
		double num6 = sheet.Cells[titleRow, 10].Left;
		double num7 = sheet.Cells[titleRow, 10].Top;
		double num8 = sheet.Cells[1, 10].Width;
		double num9 = 350.0;
		dynamic val7 = sheet.ChartObjects();
		dynamic val8 = val7.Add(num6, num7, num8, num9);
		dynamic val9 = val8.Chart;
		val9.ChartType = 74;
		while (val9.SeriesCollection().Count > 0)
		{
			val9.SeriesCollection(1).Delete();
		}
		dynamic val10 = val9.SeriesCollection();
		dynamic val11 = val10.NewSeries();
		val11.XValues = val4;
		val11.Values = val3;
		val11.Name = "Ux";
		val11.MarkerStyle = 8;
		val11.MarkerSize = 5;
		val11.Format.Line.Visible = -1;
		val11.Format.Line.Weight = 2.25;
		val11.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Turquoise);
		dynamic val12 = val10.NewSeries();
		val12.XValues = val5;
		val12.Values = val3;
		val12.Name = "Uy";
		val12.MarkerStyle = 8;
		val12.MarkerSize = 5;
		val12.Format.Line.Visible = -1;
		val12.Format.Line.Weight = 2.25;
		val12.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Orange);
		dynamic val13 = val10.NewSeries();
		val13.XValues = val6;
		val13.Values = val3;
		val13.Name = "Limit";
		val13.MarkerStyle = -4142;
		val13.Format.Line.Visible = -1;
		val13.Format.Line.Weight = 2.0;
		val13.Format.Line.DashStyle = 4;
		val13.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Red);
		val9.HasTitle = true;
		val9.ChartTitle.Text = "Chuyển vị đỉnh tuyệt đối";
		val9.ChartTitle.Font.Size = 12;
		val9.ChartTitle.Font.Bold = true;
		val9.Axes(1).HasTitle = true;
		val9.Axes(1).AxisTitle.Text = "Chuyển vị (mm)";
		val9.Axes(1).AxisTitle.Font.Bold = true;
		val9.Axes(2).HasTitle = true;
		val9.Axes(2).AxisTitle.Text = "Cao độ H (m)";
		val9.Axes(2).AxisTitle.Font.Bold = true;
		val9.Axes(1).HasMajorGridlines = false;
		val9.Axes(2).HasMajorGridlines = false;
		val9.ChartArea.Format.Line.Visible = 0;
		val9.Legend.Position = -4152;
	}

	private static void RenderDriftChart(dynamic sheet, ChuyenViKetCauViewModel vm, int titleRow, int thuyetMinhRow)
	{
		ObservableCollection<DriftCheckResult> driftResults = vm.DriftResults;
		if (driftResults == null || driftResults.Count == 0)
		{
			return;
		}
		var list = (from x in driftResults
			group x by new { x.Story, x.Elevation_m } into g
			orderby g.Key.Elevation_m
			select g).ToList();
		int num = 11;
		sheet.Cells[titleRow, num].Value2 = "Tầng";
		sheet.Cells[titleRow, num + 1].Value2 = "H (m)";
		sheet.Cells[titleRow, num + 2].Value2 = "Max dx/h";
		sheet.Cells[titleRow, num + 3].Value2 = "Max dy/h";
		sheet.Cells[titleRow, num + 4].Value2 = "Limit Wind";
		sheet.Cells[titleRow, num + 5].Value2 = "Limit EQ";
		dynamic val = sheet.Range[sheet.Cells[titleRow, num], sheet.Cells[titleRow, num + 5]];
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		val.Font.Bold = true;
		val.HorizontalAlignment = -4108;
		val.Borders.LineStyle = 1;
		int count = list.Count;
		object[,] array = new object[count, 6];
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			var grouping = list[num2];
			double elevation_m = grouping.Key.Elevation_m;
			double value = 0.0;
			double value2 = 0.0;
			IEnumerable<DriftCheckResult> source = grouping.Where((DriftCheckResult x) => x.Direction == "X");
			if (source.Any())
			{
				value = source.Max((DriftCheckResult x) => x.Actual);
			}
			IEnumerable<DriftCheckResult> source2 = grouping.Where((DriftCheckResult x) => x.Direction == "Y");
			if (source2.Any())
			{
				value2 = source2.Max((DriftCheckResult x) => x.Actual);
			}
			double value3 = 1.0 / (double)vm.DriftWindDenominator;
			double driftSeismicLimit = vm.DriftSeismicLimit;
			array[num2, 0] = grouping.Key.Story;
			array[num2, 1] = Math.Round(elevation_m, 2);
			array[num2, 2] = Math.Round(value, 5);
			array[num2, 3] = Math.Round(value2, 5);
			array[num2, 4] = Math.Round(value3, 5);
			array[num2, 5] = Math.Round(driftSeismicLimit, 5);
		}
		int num3 = titleRow + 1;
		dynamic val2 = sheet.Range[sheet.Cells[num3, num], sheet.Cells[num3 + count - 1, num + 5]];
		val2.Value2 = array;
		val2.Borders.LineStyle = 1;
		val2.HorizontalAlignment = -4108;
		for (int num4 = 0; num4 <= 5; num4++)
		{
			sheet.Columns(num + num4).ColumnWidth = 10;
		}
		dynamic val3 = sheet.Range[sheet.Cells[num3, num + 1], sheet.Cells[num3 + count - 1, num + 1]];
		dynamic val4 = sheet.Range[sheet.Cells[num3, num + 2], sheet.Cells[num3 + count - 1, num + 2]];
		dynamic val5 = sheet.Range[sheet.Cells[num3, num + 3], sheet.Cells[num3 + count - 1, num + 3]];
		dynamic val6 = sheet.Range[sheet.Cells[num3, num + 4], sheet.Cells[num3 + count - 1, num + 4]];
		dynamic val7 = sheet.Range[sheet.Cells[num3, num + 5], sheet.Cells[num3 + count - 1, num + 5]];
		double num5 = sheet.Cells[titleRow, 10].Left;
		double num6 = sheet.Cells[titleRow, 10].Top;
		double num7 = sheet.Cells[1, 10].Width;
		double num8 = 350.0;
		dynamic val8 = sheet.ChartObjects();
		dynamic val9 = val8.Add(num5, num6, num7, num8);
		dynamic val10 = val9.Chart;
		val10.ChartType = 74;
		while (val10.SeriesCollection().Count > 0)
		{
			val10.SeriesCollection(1).Delete();
		}
		dynamic val11 = val10.SeriesCollection();
		dynamic val12 = val11.NewSeries();
		val12.XValues = val4;
		val12.Values = val3;
		val12.Name = "Drift X";
		val12.MarkerStyle = 8;
		val12.MarkerSize = 5;
		val12.Format.Line.Visible = -1;
		val12.Format.Line.Weight = 2.25;
		val12.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Turquoise);
		dynamic val13 = val11.NewSeries();
		val13.XValues = val5;
		val13.Values = val3;
		val13.Name = "Drift Y";
		val13.MarkerStyle = 8;
		val13.MarkerSize = 5;
		val13.Format.Line.Visible = -1;
		val13.Format.Line.Weight = 2.25;
		val13.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Orange);
		dynamic val14 = val11.NewSeries();
		val14.XValues = val6;
		val14.Values = val3;
		val14.Name = "Limit Gió";
		val14.MarkerStyle = -4142;
		val14.Format.Line.Visible = -1;
		val14.Format.Line.Weight = 2.0;
		val14.Format.Line.DashStyle = 4;
		val14.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Blue);
		dynamic val15 = val11.NewSeries();
		val15.XValues = val7;
		val15.Values = val3;
		val15.Name = "Limit ĐĐ";
		val15.MarkerStyle = -4142;
		val15.Format.Line.Visible = -1;
		val15.Format.Line.Weight = 2.0;
		val15.Format.Line.DashStyle = 4;
		val15.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.Red);
		val10.HasTitle = true;
		val10.ChartTitle.Text = "Chuyển vị lệch tầng";
		val10.ChartTitle.Font.Size = 12;
		val10.ChartTitle.Font.Bold = true;
		val10.Axes(1).HasTitle = true;
		val10.Axes(1).AxisTitle.Text = "Tỉ số lệch tầng (di/hi)";
		val10.Axes(1).AxisTitle.Font.Bold = true;
		val10.Axes(2).HasTitle = true;
		val10.Axes(2).AxisTitle.Text = "Cao độ H (m)";
		val10.Axes(2).AxisTitle.Font.Bold = true;
		val10.Axes(1).HasMajorGridlines = false;
		val10.Axes(2).HasMajorGridlines = false;
		val10.ChartArea.Format.Line.Visible = 0;
		val10.Legend.Position = -4152;
	}

	private static void SetHeader(dynamic cell, object text)
	{
		cell.Value2 = (string)text;
		cell.Font.Bold = true;
		cell.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		cell.HorizontalAlignment = -4108;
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

	internal static bool YbYEEh6XBgZBE5PyHlrO()
	{
		return Aru2xy6XvQi3oOIopGGp == null;
	}
}
