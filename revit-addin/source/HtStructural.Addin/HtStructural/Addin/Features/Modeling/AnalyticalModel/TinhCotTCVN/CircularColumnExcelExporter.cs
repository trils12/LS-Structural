using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class CircularColumnExcelExporter
{
	private static object M6veG96R0xag77OBIJTm;

	public static void x92mCu8Zygv(string string_0, List<CircularColumnCheckItem> list_0, CircularColumnSection circularColumnSection_0, Action<string> action_0 = null)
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
				List<IGrouping<string, CircularColumnCheckItem>> list = (from r in list_0
					group r by r.Label).ToList();
				int count = list.Count;
				int num = 0;
				foreach (IGrouping<string, CircularColumnCheckItem> item in list)
				{
					num++;
					string key = item.Key;
					action_0?.Invoke($"Đang xuất cấu kiện {key} ({num}/{count})...");
					string text = string.Join("_", key.Split(Path.GetInvalidFileNameChars()));
					string text2 = Path.Combine(string_0, "BaoCaoCotTron_" + text + ".xlsx");
					dynamic val2 = val.Workbooks.Add();
					try
					{
						List<IGrouping<string, CircularColumnCheckItem>> list2 = (from r in item
							group r by r.Story into g
							orderby g.First().HeightDisplay descending
							select g).ToList();
						bool flag = true;
						dynamic val3 = val2.Worksheets[val2.Worksheets.Count];
						for (int num2 = 0; num2 < list2.Count; num2++)
						{
							IGrouping<string, CircularColumnCheckItem> grouping = list2[num2];
							string key2 = grouping.Key;
							string text3 = "Mái";
							if (num2 + 1 < list2.Count)
							{
								text3 = list2[num2 + 1].Key;
							}
							string text4 = key2 + " lên " + text3;
							dynamic val4;
							if (!flag)
							{
								val4 = val2.Worksheets.Add(After: val3);
								val3 = val4;
							}
							else
							{
								val4 = val2.Worksheets[1];
								flag = false;
							}
							string text5 = ((key2.Length <= 30) ? key2 : key2.Substring(0, 30));
							char[] array = new char[6] { '\\', '/', '?', '*', '[', ']' };
							foreach (char oldChar in array)
							{
								text5 = text5.Replace(oldChar, '_');
							}
							val4.Name = text5;
							CircularColumnCheckItem circularColumnCheckItem2 = grouping.OrderBy((CircularColumnCheckItem r) => r.FS).First();
							List<CircularColumnCheckItem> list3 = grouping.ToList();
							double result = 600.0;
							double.TryParse(circularColumnCheckItem2.SectionDisplay.ToUpper().Replace("D", ""), out result);
							CircularColumnSection circularColumnSection2 = new CircularColumnSection
							{
								D = result,
								Cover = circularColumnSection_0.Cover,
								BarDiameter = circularColumnCheckItem2.BarDiameter,
								BarCount = circularColumnCheckItem2.BarCount,
								ColumnHeight = circularColumnCheckItem2.HeightDisplay,
								Psi = circularColumnSection_0.Psi,
								ConcreteGrade = circularColumnSection_0.ConcreteGrade,
								RebarGrade = circularColumnSection_0.RebarGrade,
								GammaB = circularColumnSection_0.GammaB
							};
							List<InteractionCurvePoint> list4 = CircularColumnCalculator.GjymUfLLiu3(circularColumnSection2);
							CircularColumnExcelExporter.RenderSingleSheet(val4, circularColumnSection2, circularColumnCheckItem2, list3, list4, text4);
						}
						int num4 = 51;
						val2.SaveAs(text2, num4);
					}
					finally
					{
						if (val2 != null)
						{
							val2.Close(false);
							Marshal.FinalReleaseComObject(val2);
						}
					}
				}
				return;
			}
			finally
			{
				if (val != null)
				{
					val.Quit();
					Marshal.FinalReleaseComObject(val);
				}
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
		}
		throw new InvalidOperationException("Microsoft Excel is not installed tren may cua ban.");
	}

	private static void RenderSingleSheet(dynamic sheet, CircularColumnSection section, object worstResult, List<CircularColumnCheckItem> allCombos, List<InteractionCurvePoint> diagramPoints, object storyDisplay)
	{
		sheet.Cells.Font.Name = "Arial";
		sheet.Cells.Font.Size = 10;
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(section.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(section.RebarGrade);
		CircularColumnExcelExporter.RenderInputParams(sheet, section, (CircularColumnCheckItem)worstResult, concrete, b05F6bjIu0jYBC0XB7u3, (string)storyDisplay);
		CircularColumnExcelExporter.RenderInteractionCheck(sheet, (CircularColumnCheckItem)worstResult);
		CircularColumnExcelExporter.RenderInteractionChart(sheet, (CircularColumnCheckItem)worstResult, diagramPoints);
		CircularColumnExcelExporter.RenderSectionChart(sheet, section);
		int num = 48;
		CircularColumnExcelExporter.RenderDataTable(sheet, num, allCombos);
		sheet.Columns("A").ColumnWidth = 8;
		sheet.Columns("B").ColumnWidth = 28;
		sheet.Columns("C").ColumnWidth = 8;
		sheet.Columns("D").ColumnWidth = 14;
		sheet.Columns("E").ColumnWidth = 12;
		sheet.Columns("F").ColumnWidth = 8;
		sheet.Columns("G").ColumnWidth = 15.5;
		sheet.Columns("H").ColumnWidth = 15.5;
		sheet.Columns("I").ColumnWidth = 15.5;
		sheet.Columns("J").ColumnWidth = 15.5;
		int num2 = num + allCombos.Count;
		if (allCombos.Count == 0)
		{
			num2 = num;
		}
		dynamic val = sheet.Range[sheet.Cells[1, 1], sheet.Cells[num2, 10]];
		val.Borders[7].LineStyle = 1;
		val.Borders[7].Weight = 2;
		val.Borders[8].LineStyle = 1;
		val.Borders[8].Weight = 2;
		val.Borders[9].LineStyle = 1;
		val.Borders[9].Weight = 2;
		val.Borders[10].LineStyle = 1;
		val.Borders[10].Weight = 2;
	}

	private static void RenderInputParams(dynamic sheet, CircularColumnSection section, CircularColumnCheckItem worstResult, ConcreteProperties concrete, RebarProperties rebarMain, object storyDisplay)
	{
		sheet.Cells[1, 2].Value2 = "PHỤ LỤC TÍNH TOÁN KIỂM TRA CỘT TRÒN (TCVN 5574 -2018)";
		sheet.Range["B1:H1"].Merge();
		sheet.Range["B1:H1"].Font.Bold = true;
		sheet.Range["B1:H1"].Font.Size = 14;
		sheet.Range["B1:H1"].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Range["B1:H1"].HorizontalAlignment = -4108;
		sheet.Range["B1:H1"].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		sheet.Cells[2, 1].Value2 = "I. Thông số đầu vào cột :";
		sheet.Cells[2, 1].Font.Bold = true;
		sheet.Cells[2, 3].Value2 = worstResult.Label;
		sheet.Cells[2, 3].Font.Bold = true;
		sheet.Cells[2, 3].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[2, 4].Value2 = "Tầng :";
		sheet.Cells[2, 4].Font.Bold = true;
		sheet.Cells[2, 5].Value2 = (string)storyDisplay;
		sheet.Cells[2, 5].Font.Bold = true;
		sheet.Cells[2, 5].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[3, 1].Value2 = "1.1.Bê tông :";
		sheet.Cells[3, 1].Font.Bold = true;
		sheet.Cells[4, 2].Value2 = "- Cấp độ bền :";
		sheet.Cells[4, 4].Value2 = section.ConcreteGrade.ToString();
		sheet.Cells[4, 4].Font.Bold = true;
		sheet.Cells[4, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[5, 2].Value2 = "- Cường độ chịu nén :";
		sheet.Cells[5, 4].Value2 = "Rb =";
		sheet.Cells[5, 5].Value2 = concrete.Rb;
		sheet.Cells[5, 6].Value2 = "MPa";
		sheet.Cells[6, 2].Value2 = "- Hệ số đk làm việc :";
		sheet.Cells[6, 4].Value2 = "γb =";
		sheet.Cells[6, 5].Value2 = section.GammaB;
		sheet.Cells[7, 2].Value2 = "- Modun đàn hồi :";
		sheet.Cells[7, 4].Value2 = "Eb =";
		sheet.Cells[7, 5].Value2 = concrete.Eb;
		sheet.Cells[7, 6].Value2 = "MPa";
		sheet.Cells[8, 1].Value2 = "1.2.Cốt thép :";
		sheet.Cells[8, 1].Font.Bold = true;
		sheet.Cells[9, 2].Value2 = "- Loại thép :";
		sheet.Cells[9, 4].Value2 = section.RebarGrade.ToString();
		sheet.Cells[9, 4].Font.Bold = true;
		sheet.Cells[9, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[10, 2].Value2 = "- Giới hạn chảy (nén/kéo) :";
		sheet.Cells[10, 4].Value2 = "Rsc =";
		sheet.Cells[10, 5].Value2 = rebarMain.Rsc;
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
		sheet.Cells[14, 4].Value2 = "Circular";
		sheet.Cells[15, 2].Value2 = "- Đường kính (D) :";
		sheet.Cells[15, 4].Value2 = "D =";
		sheet.Cells[15, 5].Value2 = section.D;
		sheet.Cells[15, 6].Value2 = "mm";
		sheet.Cells[16, 2].Value2 = "- Lớp bê tông bảo vệ :";
		sheet.Cells[16, 4].Value2 = "a =";
		sheet.Cells[16, 5].Value2 = section.Cover;
		sheet.Cells[16, 6].Value2 = "mm";
		sheet.Cells[17, 2].Value2 = "- Chiều cao cột :";
		sheet.Cells[17, 4].Value2 = "H =";
		sheet.Cells[17, 5].Value2 = Math.Round(section.ColumnHeight, 0);
		sheet.Cells[17, 6].Value2 = "mm";
		sheet.Cells[18, 2].Value2 = "- Hệ số chiều dài :";
		sheet.Cells[18, 4].Value2 = "ψ =";
		sheet.Cells[18, 5].Value2 = section.Psi;
		sheet.Cells[19, 2].Value2 = "- Số thanh thép dọc :";
		sheet.Cells[19, 4].Value2 = "n =";
		sheet.Cells[19, 5].Value2 = section.BarCount;
		sheet.Cells[19, 6].Value2 = "thanh";
		sheet.Cells[20, 2].Value2 = "- Đường kính thép :";
		sheet.Cells[20, 4].Value2 = "d =";
		sheet.Cells[20, 5].Value2 = section.BarDiameter;
		sheet.Cells[20, 6].Value2 = "mm";
		sheet.Cells[21, 2].Value2 = "- Diện tích cốt thép :";
		sheet.Cells[21, 4].Value2 = "As =";
		sheet.Cells[21, 5].Value2 = Math.Round(section.TotalSteelArea, 0);
		sheet.Cells[21, 6].Value2 = "mm2";
		sheet.Cells[22, 2].Value2 = "- Hàm lượng cốt thép :";
		sheet.Cells[22, 4].Value2 = "μ =";
		sheet.Cells[22, 5].Value2 = Math.Round(section.SteelRatio, 2);
		sheet.Cells[22, 6].Value2 = "%";
		CircularColumnExcelExporter.FormatBoxes(sheet, new string[14]
		{
			"E5", "E6", "E7", "E10", "E11", "E12", "E15", "E16", "E17", "E18",
			"E19", "E20", "E21", "E22"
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

	private static void RenderInteractionCheck(dynamic sheet, CircularColumnCheckItem worstResult)
	{
		sheet.Cells[23, 1].Value2 = "II. Kiểm tra biểu đồ tương tác :";
		sheet.Cells[23, 1].Font.Bold = true;
		sheet.Cells[24, 1].Value2 = "2.1. Nội lực :";
		sheet.Cells[24, 1].Font.Bold = true;
		sheet.Cells[25, 2].Value2 = "- Lực dọc :";
		sheet.Cells[25, 4].Value2 = "Nz =";
		sheet.Cells[25, 5].Value2 = Math.Round(worstResult.Nz, 1);
		sheet.Cells[25, 6].Value2 = "kN";
		sheet.Cells[26, 2].Value2 = "- Moment M22 :";
		sheet.Cells[26, 4].Value2 = "M22 =";
		sheet.Cells[26, 5].Value2 = Math.Round(worstResult.Mx_orig, 1);
		sheet.Cells[26, 6].Value2 = "kN.m";
		sheet.Cells[27, 2].Value2 = "- Moment M33 :";
		sheet.Cells[27, 4].Value2 = "M33 =";
		sheet.Cells[27, 5].Value2 = Math.Round(worstResult.My_orig, 1);
		sheet.Cells[27, 6].Value2 = "kN.m";
		sheet.Cells[28, 2].Value2 = "- Moment tổng hợp :";
		sheet.Cells[28, 4].Value2 = "M =";
		sheet.Cells[28, 5].Value2 = Math.Round(worstResult.M_total, 1);
		sheet.Cells[28, 6].Value2 = "kN.m";
		CircularColumnExcelExporter.FormatBoxes(sheet, new string[4] { "E25", "E26", "E27", "E28" });
		sheet.Cells[29, 1].Value2 = "2.2. Tính toán :";
		sheet.Cells[29, 1].Font.Bold = true;
		sheet.Cells[30, 2].Value2 = "Tính toán phương X (Quay quanh trục Y) :";
		sheet.Cells[30, 2].Font.Bold = true;
		sheet.Cells[30, 2].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[31, 2].Value2 = "- Độ lệch tâm tĩnh học :";
		sheet.Cells[31, 4].Value2 = "e1y = Mx/Nz =";
		sheet.Cells[31, 5].Value2 = Math.Round(worstResult.E1y, 1);
		sheet.Cells[31, 6].Value2 = "mm";
		sheet.Cells[32, 2].Value2 = "- Độ lệch tâm ngẫu nhiên :";
		sheet.Cells[32, 4].Value2 = "ea =";
		sheet.Cells[32, 5].Value2 = Math.Round(worstResult.Eay, 1);
		sheet.Cells[32, 6].Value2 = "mm";
		sheet.Cells[33, 2].Value2 = "- Độ lệch tâm ban đầu :";
		sheet.Cells[33, 4].Value2 = "e₀y = max(e1y, eay) =";
		sheet.Cells[33, 5].Value2 = Math.Round(worstResult.E0y, 1);
		sheet.Cells[33, 6].Value2 = "mm";
		sheet.Cells[34, 2].Value2 = "- Độ mảnh :";
		sheet.Cells[34, 4].Value2 = "λx = L₀x/ix =";
		sheet.Cells[34, 5].Value2 = Math.Round(worstResult.LambdaX, 1);
		sheet.Cells[34, 6].Value2 = "OK";
		sheet.Cells[35, 2].Value2 = "- Lực dọc tới hạn :";
		sheet.Cells[35, 4].Value2 = "Ncrx = π²Dx/L₀² =";
		sheet.Cells[35, 5].Value2 = Math.Round(worstResult.NcrX, 0);
		sheet.Cells[35, 6].Value2 = "kN";
		sheet.Cells[36, 2].Value2 = "- Độ cứng cấu kiện BTCT :";
		sheet.Cells[36, 4].Value2 = "Dx =";
		sheet.Cells[36, 5].Value2 = Math.Round(worstResult.D_stiffness_X, 0);
		sheet.Cells[36, 6].Value2 = "kNm2";
		sheet.Cells[37, 2].Value2 = "- Hệ số uốn dọc :";
		sheet.Cells[37, 4].Value2 = "ηy = 1/(1 - N/Ncrx) =";
		sheet.Cells[37, 5].Value2 = Math.Round(worstResult.EtaY, 3);
		sheet.Cells[38, 2].Value2 = "- Moment quy đổi :";
		sheet.Cells[38, 4].Value2 = "Mx* = N.e₀y.ηy =";
		sheet.Cells[38, 5].Value2 = Math.Round(worstResult.Mx_star, 2);
		sheet.Cells[38, 6].Value2 = "kN.m";
		sheet.Cells[39, 2].Value2 = "Tính toán phương Y (Quay quanh trục X) :";
		sheet.Cells[39, 2].Font.Bold = true;
		sheet.Cells[39, 2].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[40, 2].Value2 = "- Độ lệch tâm tĩnh học :";
		sheet.Cells[40, 4].Value2 = "e1x = My/Nz =";
		sheet.Cells[40, 5].Value2 = Math.Round(worstResult.E1x, 1);
		sheet.Cells[40, 6].Value2 = "mm";
		sheet.Cells[41, 2].Value2 = "- Độ lệch tâm ngẫu nhiên :";
		sheet.Cells[41, 4].Value2 = "ea =";
		sheet.Cells[41, 5].Value2 = Math.Round(worstResult.Eax, 1);
		sheet.Cells[41, 6].Value2 = "mm";
		sheet.Cells[42, 2].Value2 = "- Độ lệch tâm ban đầu :";
		sheet.Cells[42, 4].Value2 = "e₀x = max(e1x, eax) =";
		sheet.Cells[42, 5].Value2 = Math.Round(worstResult.E0x, 1);
		sheet.Cells[42, 6].Value2 = "mm";
		sheet.Cells[43, 2].Value2 = "- Độ mảnh :";
		sheet.Cells[43, 4].Value2 = "λy = L₀y/iy =";
		sheet.Cells[43, 5].Value2 = Math.Round(worstResult.LambdaY, 1);
		sheet.Cells[43, 6].Value2 = "OK";
		sheet.Cells[44, 2].Value2 = "- Lực dọc tới hạn :";
		sheet.Cells[44, 4].Value2 = "Ncry = π²Dy/L₀² =";
		sheet.Cells[44, 5].Value2 = Math.Round(worstResult.NcrY, 0);
		sheet.Cells[44, 6].Value2 = "kN";
		sheet.Cells[45, 2].Value2 = "- Độ cứng cấu kiện BTCT :";
		sheet.Cells[45, 4].Value2 = "Dy =";
		sheet.Cells[45, 5].Value2 = Math.Round(worstResult.D_stiffness_Y, 0);
		sheet.Cells[45, 6].Value2 = "kNm2";
		sheet.Cells[46, 2].Value2 = "- Hệ số uốn dọc :";
		sheet.Cells[46, 4].Value2 = "ηx = 1/(1 - N/Ncry) =";
		sheet.Cells[46, 5].Value2 = Math.Round(worstResult.EtaX, 3);
		sheet.Cells[47, 2].Value2 = "- Moment quy đổi :";
		sheet.Cells[47, 4].Value2 = "My* = N.e₀x.ηx =";
		sheet.Cells[47, 5].Value2 = Math.Round(worstResult.My_star, 2);
		sheet.Cells[47, 6].Value2 = "kN.m";
		sheet.Cells[48, 2].Value2 = "- Moment tổng hợp :";
		sheet.Cells[48, 4].Value2 = "Mxy* =";
		sheet.Cells[48, 5].Value2 = Math.Round(worstResult.Mxy_star, 2);
		sheet.Cells[48, 6].Value2 = "kN.m";
		CircularColumnExcelExporter.FormatBoxes(sheet, new string[17]
		{
			"E31", "E32", "E33", "E34", "E35", "E36", "E37", "E38", "E40", "E41",
			"E42", "E43", "E44", "E45", "E46", "E47", "E48"
		});
		sheet.Cells[50, 1].Value2 = "2.3. Kết quả (Ray-casting) :";
		sheet.Cells[50, 1].Font.Bold = true;
		sheet.Cells[51, 2].Value2 = "- Tổ hợp nguy hiểm nhất :";
		sheet.Cells[51, 4].Value2 = worstResult.Combo;
		sheet.Cells[51, 4].Font.Bold = true;
		sheet.Cells[51, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[52, 2].Value2 = "- Hệ số an toàn :";
		sheet.Cells[52, 4].Value2 = "FS =";
		sheet.Cells[52, 5].Value2 = Math.Round(worstResult.FS, 2);
		sheet.Cells[52, 6].Value2 = ((worstResult.FS < 1.0) ? "Fail" : "OK");
		sheet.Cells[52, 6].Font.Bold = true;
		sheet.Cells[52, 6].Font.Color = ColorTranslator.ToOle((worstResult.FS < 1.0) ? Color.Red : Color.Green);
		CircularColumnExcelExporter.FormatBoxes(sheet, new string[2] { "D51", "E52" });
	}

	private static void RenderInteractionChart(dynamic sheet, CircularColumnCheckItem worstResult, List<InteractionCurvePoint> points)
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
			sheet.Cells[num + 6, num5].Value2 = Math.Round(worstResult.Nz, 2);
			sheet.Cells[num + 7, num4].Value2 = Math.Round(worstResult.Mxy_star, 2);
			sheet.Cells[num + 6, num5].Value2 = 0;
			dynamic val6 = sheet.Range[sheet.Cells[num + 1, num4], sheet.Cells[num + 6, num5]];
			val6.Borders.LineStyle = 1;
			val6.HorizontalAlignment = -4108;
			val6.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
			sheet.Columns(num2).ColumnWidth = 10;
			sheet.Columns(num3).ColumnWidth = 10;
			sheet.Columns(num4).ColumnWidth = 10;
			sheet.Columns(num5).ColumnWidth = 10;
			double num6 = sheet.Cells[24, 7].Left;
			double num7 = sheet.Cells[24, 7].Top;
			double num8 = sheet.Cells[24, 11].Left - num6;
			double num9 = sheet.Cells[48, 7].Top - num7;
			dynamic val7 = sheet.ChartObjects();
			dynamic val8 = val7.Add(num6, num7, num8, num9);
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
			val11.Name = "Biểu đồ M-N";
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
			val9.Axes(1).AxisTitle.Text = "Moment M* (kNm)";
			val9.Axes(2).HasTitle = true;
			val9.Axes(2).AxisTitle.Text = "Lực dọc Nz (kN)";
			val9.Axes(1).HasMajorGridlines = false;
			val9.Axes(2).HasMajorGridlines = false;
		}
	}

	private static void RenderDataTable(dynamic sheet, int startRow, List<CircularColumnCheckItem> combos)
	{
		string[] array = new string[10] { "Combo", "Station\n(m)", "Nz\n(kN)", "M22\n(kNm)", "M33\n(kNm)", "M_tổng\n(kNm)", "e₀\n(mm)", "η", "M*\n(kNm)", "FS" };
		dynamic val = sheet.Range[sheet.Cells[startRow, 1], sheet.Cells[startRow, array.Length]];
		val.Value2 = array;
		val.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		val.Font.Bold = true;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		val.Borders.LineStyle = 1;
		val.RowHeight = 30;
		if (combos.Count != 0)
		{
			int count = combos.Count;
			int num = array.Length;
			object[,] array2 = new object[count, num];
			for (int i = 0; i < count; i++)
			{
				CircularColumnCheckItem circularColumnCheckItem2 = combos[i];
				array2[i, 0] = circularColumnCheckItem2.Combo;
				array2[i, 1] = Math.Round(circularColumnCheckItem2.Station, 2);
				array2[i, 2] = Math.Round(circularColumnCheckItem2.Nz, 2);
				array2[i, 3] = Math.Round(circularColumnCheckItem2.Mx_orig, 2);
				array2[i, 4] = Math.Round(circularColumnCheckItem2.My_orig, 2);
				array2[i, 5] = Math.Round(circularColumnCheckItem2.M_total, 2);
				array2[i, 6] = Math.Round(Math.Max(circularColumnCheckItem2.E0x, circularColumnCheckItem2.E0y), 1);
				array2[i, 7] = Math.Round(Math.Max(circularColumnCheckItem2.EtaX, circularColumnCheckItem2.EtaY), 3);
				array2[i, 8] = Math.Round(circularColumnCheckItem2.Mxy_star, 2);
				array2[i, 9] = Math.Round(circularColumnCheckItem2.FS, 2);
			}
			int num2 = startRow + 1;
			dynamic val2 = sheet.Range[sheet.Cells[num2, 1], sheet.Cells[num2 + count - 1, num]];
			val2.Value2 = array2;
			val2.Borders.LineStyle = 1;
			val2.HorizontalAlignment = -4108;
			val2.VerticalAlignment = -4108;
		}
	}

	private static void RenderSectionChart(dynamic sheet, CircularColumnSection section)
	{
		int num = 1;
		int num2 = 42;
		int num3 = 43;
		sheet.Cells[num, num2].Value2 = "Bê tông X";
		sheet.Cells[num, num3].Value2 = "Bê tông Y";
		sheet.Range[sheet.Cells[num, num2], sheet.Cells[num, num3]].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
		sheet.Range[sheet.Cells[num, num2], sheet.Cells[num, num3]].Borders.LineStyle = 1;
		int num4 = 72;
		double r = section.R;
		object[,] array = new object[73, 2];
		for (int i = 0; i <= num4; i++)
		{
			double num5 = (double)(i * 2) * Math.PI / (double)num4;
			array[i, 0] = r * Math.Cos(num5);
			array[i, 1] = r * Math.Sin(num5);
		}
		dynamic val = sheet.Range[sheet.Cells[num + 1, num2], sheet.Cells[num + num4 + 1, num2]];
		dynamic val2 = sheet.Range[sheet.Cells[num + 1, num3], sheet.Cells[num + num4 + 1, num3]];
		dynamic val3 = sheet.Range[sheet.Cells[num + 1, num2], sheet.Cells[num + num4 + 1, num3]];
		val3.Value2 = array;
		val3.Borders.LineStyle = 1;
		int num6 = 45;
		int num7 = 46;
		sheet.Cells[num, num6].Value2 = "Thép X";
		sheet.Cells[num, num7].Value2 = "Thép Y";
		sheet.Range[sheet.Cells[num, num6], sheet.Cells[num, num7]].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(191, 191, 191));
		sheet.Range[sheet.Cells[num, num6], sheet.Cells[num, num7]].Borders.LineStyle = 1;
		int barCount = section.BarCount;
		double rs_circle = section.Rs_circle;
		object[,] array2 = new object[barCount, 2];
		for (int j = 0; j < barCount; j++)
		{
			double num8 = (double)(j * 2) * Math.PI / (double)barCount;
			array2[j, 0] = rs_circle * Math.Cos(num8);
			array2[j, 1] = rs_circle * Math.Sin(num8);
		}
		dynamic val4 = sheet.Range[sheet.Cells[num + 1, num6], sheet.Cells[num + barCount, num6]];
		dynamic val5 = sheet.Range[sheet.Cells[num + 1, num7], sheet.Cells[num + barCount, num7]];
		dynamic val6 = sheet.Range[sheet.Cells[num + 1, num6], sheet.Cells[num + barCount, num7]];
		val6.Value2 = array2;
		val6.Borders.LineStyle = 1;
		double num9 = sheet.Cells[2, 7].Left;
		double num10 = sheet.Cells[2, 7].Top;
		double num11 = sheet.Cells[2, 11].Left - num9;
		double num12 = sheet.Cells[24, 7].Top - num10;
		dynamic val7 = sheet.ChartObjects();
		dynamic val8 = val7.Add(num9, num10, num11, num12);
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
		val12.MarkerSize = 10;
		val12.MarkerForegroundColor = ColorTranslator.ToOle(Color.Red);
		val12.MarkerBackgroundColor = ColorTranslator.ToOle(Color.Red);
		val9.HasTitle = true;
		val9.ChartTitle.Text = "Tiết diện cột D" + section.D;
		val9.ChartTitle.Font.Size = 14;
		double num13 = section.D / 2.0 * 1.3;
		val9.Axes(1).MinimumScale = 0.0 - num13;
		val9.Axes(1).MaximumScale = num13;
		val9.Axes(2).MinimumScale = 0.0 - num13;
		val9.Axes(2).MaximumScale = num13;
		val9.Axes(1).HasTitle = false;
		val9.Axes(2).HasTitle = false;
		val9.Axes(1).HasMajorGridlines = false;
		val9.Axes(2).HasMajorGridlines = false;
	}

	internal static bool UiTSZN6R2H0URCnqTQbn()
	{
		return M6veG96R0xag77OBIJTm == null;
	}
}
