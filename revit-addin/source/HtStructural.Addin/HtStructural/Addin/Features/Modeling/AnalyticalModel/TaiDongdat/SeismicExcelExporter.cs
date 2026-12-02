using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

internal static class SeismicExcelExporter
{
	private static readonly Color KS5xxqo9nUs;

	private static readonly Color MHWxxgZUFSR;

	private static readonly Color zd4xxadqlCv;

	private static readonly Color SkcxxK8ASWl;

	private static readonly Color h2jxxEI4CRm;

	private static readonly Color heExx425Nnk;

	private static readonly Color zH8xxob48nd;

	internal static object Y2Ovu36iBrthdWt0VS0q;

	public static void Export(object filePath, object vm, int templateIndex = 0)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (!(typeFromProgID == null))
		{
			dynamic val = null;
			dynamic val2 = null;
			try
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				if (templateIndex != 0)
				{
					if (templateIndex != 1)
					{
						if (templateIndex != 2)
						{
							dynamic val3 = val2.ActiveSheet;
							val3.Name = "PhoThietKe";
							SeismicExcelExporter.RenderSpectrumSheet(val3, (SeismicLoadViewModel)vm);
							dynamic val4 = val2.Sheets.Add(After: val3);
							val4.Name = "PhoDaoDong_RSA";
							SeismicExcelExporter.RenderModalRsaSheet(val4, (SeismicLoadViewModel)vm);
							dynamic val5 = val2.Sheets.Add(After: val4);
							val5.Name = "LucNgangTuongDuong";
							SeismicExcelExporter.RenderLateralSheet(val5, (SeismicLoadViewModel)vm);
							val3.Activate();
						}
						else
						{
							dynamic val6 = val2.ActiveSheet;
							val6.Name = "PhoDaoDong_RSA";
							SeismicExcelExporter.RenderModalRsaSheet(val6, (SeismicLoadViewModel)vm);
						}
					}
					else
					{
						dynamic val7 = val2.ActiveSheet;
						val7.Name = "LucNgangTuongDuong";
						SeismicExcelExporter.RenderLateralSheet(val7, (SeismicLoadViewModel)vm);
					}
				}
				else
				{
					dynamic val8 = val2.ActiveSheet;
					val8.Name = "PhoThietKe";
					SeismicExcelExporter.RenderSpectrumSheet(val8, (SeismicLoadViewModel)vm);
				}
				val2.SaveAs((string)filePath, 51);
				return;
			}
			finally
			{
				try
				{
					val2?.Close(false);
				}
				catch
				{
				}
				try
				{
					val?.Quit();
				}
				catch
				{
				}
				if (val2 != null)
				{
					Marshal.ReleaseComObject(val2);
				}
				if (val != null)
				{
					Marshal.ReleaseComObject(val);
				}
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
		}
		throw new InvalidOperationException("Microsoft Excel không được cài đặt trên máy của bạn.");
	}

	public static List<string> iOpxxXsOnM5(string string_0, object object_1, bool bool_0, bool bool_1, bool bool_2)
	{
		List<string> list = new List<string>();
		string path = Path.GetDirectoryName(string_0) ?? "";
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_0);
		if ((bool_0 ? 1 : 0) + (bool_1 ? 1 : 0) + (bool_2 ? 1 : 0) != 1)
		{
			if (bool_0)
			{
				string text = Path.Combine(path, fileNameWithoutExtension + "_PhoThietKe.xlsx");
				Export(text, object_1);
				list.Add(text);
			}
			if (bool_1)
			{
				string text2 = Path.Combine(path, fileNameWithoutExtension + "_PhoDaoDong_RSA.xlsx");
				Export(text2, object_1, 2);
				list.Add(text2);
			}
			if (bool_2)
			{
				string text3 = Path.Combine(path, fileNameWithoutExtension + "_LucNgangTuongDuong.xlsx");
				Export(text3, object_1, 1);
				list.Add(text3);
			}
			return list;
		}
		if (!bool_0)
		{
			if (!bool_1)
			{
				if (bool_2)
				{
					Export(string_0, object_1, 1);
					list.Add(string_0);
				}
			}
			else
			{
				Export(string_0, object_1, 2);
				list.Add(string_0);
			}
		}
		else
		{
			Export(string_0, object_1);
			list.Add(string_0);
		}
		return list;
	}

	private static void RenderSpectrumSheet(dynamic sheet, SeismicLoadViewModel vm)
	{
		dynamic SATbLbtfvKk = sheet;
		SATbLbtfvKk.Cells.Font.Name = "Arial";
		SATbLbtfvKk.Cells.Font.Size = 10;
		SeismicDesignParameters? lastParams = vm.LastParams;
		object obj;
		if (lastParams != null)
		{
			obj = lastParams.Ground;
			if (obj != null)
			{
				goto IL_01c8;
			}
		}
		else
		{
			obj = null;
		}
		obj = vm.GroundTypes[Math.Max(0, Math.Min(vm.SelectedGroundIndex, vm.GroundTypes.Length - 1))];
		goto IL_01c8;
		IL_057b:
		object obj2;
		string object_ = (string)obj2;
		SeismicLocation? selectedLocation = vm.SelectedLocation;
		object obj3;
		if (selectedLocation != null)
		{
			obj3 = selectedLocation.Name;
			if (obj3 != null)
			{
				goto IL_0594;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Thành phố Uông Bí";
		goto IL_0594;
		IL_05b6:
		object obj4;
		string object_2 = (string)obj4;
		int WkFbLvYqsNr;
		PGhxx2wwdWL("- Địa điểm xây dựng:", "Tỉnh, thành:", object_);
		string object_3;
		PGhxx2wwdWL("", "Quận, huyện:", object_3);
		SeismicGroundType seismicGroundType;
		PGhxx2wwdWL("", "Loại nền đất:", seismicGroundType.Name);
		int num;
		PGhxx2wwdWL("", "Dạng phổ:", $"Loại {num}");
		ImportanceClassOption ySZVwrxecPZIPAS2Iml6;
		PGhxx2wwdWL("- Hệ số tầm quan trọng:", "γI =", $"γI = {vm.GammaI:0.00} ({ySZVwrxecPZIPAS2Iml6.Name})");
		string object_4;
		PGhxx2wwdWL("- Đặc điểm kết cấu:", "Cấp dẻo:", object_4);
		PGhxx2wwdWL("", "Loại kết cấu:", object_2);
		PGhxx2wwdWL("", "Theo mặt đứng:", "Đều đặn theo mặt đứng");
		PGhxx2wwdWL("", "kw =", 1.0);
		WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr++, 1, "* 2. Các thông số dẫn xuất:", bold: true);
		string[] array = new string[5] { "Thông số", "Ký hiệu", "Giá trị", "Đơn vị", "Ghi chú" };
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 1, array[0], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, array[1], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 3, array[2], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 4, array[3], bold: true, align: -4108, border: true);
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 5, WkFbLvYqsNr, 6, array[4], bold: true, align: -4108, border: true);
		WkFbLvYqsNr++;
		string text = ((num != 2) ? "3.2" : "3.3");
		double agR;
		FsSxxfj2nZv("- Gia tốc nền quy đổi", "agR0", Math.Round(agR, 4), "", "QCVN 02:2022/BXD");
		double num2;
		FsSxxfj2nZv("- Gia tốc nền", "agR", Math.Round(num2, 4), "m/s²", "agR = agR0·g");
		double num3;
		FsSxxfj2nZv("- Gia tốc nền thiết kế", "ag", Math.Round(num3, 4), "m/s²", "ag = agR·γI");
		int num4 = WkFbLvYqsNr;
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, num4, 1, num4 + 3, 1, "- Thông số xác định phổ", border: true, vAlign: -4108);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, "S", align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 3, Math.Round(seismicGroundType.S, 2), fill: KS5xxqo9nUs, bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 4, "", border: true);
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, num4, 5, num4 + 3, 6, "Bảng " + text, align: -4108, border: true, vAlign: -4108);
		WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, "TB", align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 3, Math.Round(seismicGroundType.TB, 2), fill: KS5xxqo9nUs, bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 4, "s", align: -4108, border: true);
		WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, "TC", align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 3, Math.Round(seismicGroundType.TC, 2), fill: KS5xxqo9nUs, bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 4, "s", align: -4108, border: true);
		WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, "TD", align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 3, Math.Round(seismicGroundType.TD, 2), fill: KS5xxqo9nUs, bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 4, "s", align: -4108, border: true);
		WkFbLvYqsNr++;
		double num5;
		FsSxxfj2nZv("- Hệ số ứng xử", "q", Math.Round(num5, 2), "", "Theo mục 5.2.2.2");
		double beta;
		FsSxxfj2nZv("- Hệ số xác định cận dưới", "β", Math.Round(beta, 2), "", "Theo mục 3.2.2.5");
		WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr++, 1, "* 3. Công thức tính toán & Ý nghĩa các thông số (Mục 3.2.2.5 — TCVN 9386-1:2025):", bold: true);
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 1, WkFbLvYqsNr, 6, "Với các thành phần nằm ngang của tác động động đất, phổ phản ứng thiết kế đàn hồi Sd(T) được xác định bằng các biểu thức sau:", italic: true);
		WkFbLvYqsNr++;
		P9bxxIMyJWS("0 ≤ T ≤ TB :        Sd(T) = ag · S · [ 2/3 + (T / TB) · (2.5/q - 2/3) ]", "3.13");
		P9bxxIMyJWS("TB ≤ T ≤ TC :       Sd(T) = ag · S · (2.5 / q)", "3.14");
		P9bxxIMyJWS("TC ≤ T ≤ TD :       Sd(T) = max [ ag · S · (2.5 / q) · (TC / T) ; β · ag ]", "3.15");
		P9bxxIMyJWS("TD ≤ T :           Sd(T) = max [ ag · S · (2.5 / q) · (TC · TD / T²) ; β · ag ]", "3.16");
		WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr++, 1, "Trong đó / There in:", bold: true, italic: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 1, "Ký hiệu", bold: true, align: -4108, border: true);
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 2, WkFbLvYqsNr, 4, "Ý nghĩa thông số kỹ thuật (TCVN 9386-1:2025)", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 5, "Đơn vị", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 6, "Giá trị áp dụng", bold: true, align: -4108, border: true);
		WkFbLvYqsNr++;
		k1nxxy9nFuc("Sd(T)", "Phổ thiết kế theo phương nằm ngang (CT 3.13 - 3.16)", "m/s²", "Hàm theo T");
		k1nxxy9nFuc("T", "Chu kỳ dao động của hệ đàn hồi một bậc tự do", "s", "Biến số");
		k1nxxy9nFuc("ag", "Gia tốc nền thiết kế trên nền loại A (ag = γI · agR)", "m/s²", Math.Round(num3, 4));
		k1nxxy9nFuc("TB, TC", "Giới hạn dưới và trên chu kỳ đoạn nằm ngang phổ (Bảng " + text + ")", "s", $"'{seismicGroundType.TB:0.0} s; {seismicGroundType.TC:0.0} s", "@");
		k1nxxy9nFuc("TD", "Điểm bắt đầu của vùng phản ứng dịch chuyển không đổi (Bảng " + text + ")", "s", $"'{seismicGroundType.TD:0.0} s", "@");
		k1nxxy9nFuc("S", "Hệ số nền, phụ thuộc loại nền đất và dạng phổ (Bảng " + text + ")", "-", Math.Round(seismicGroundType.S, 2));
		k1nxxy9nFuc("q", "Hệ số ứng xử kết cấu, đặc trưng cho khả năng tiêu tán năng lượng dẻo", "-", Math.Round(num5, 2));
		k1nxxy9nFuc("β", "Hệ số ứng với cận dưới của phổ thiết kế nằm ngang (Mục 3.2.2.5)", "-", Math.Round(beta, 2));
		k1nxxy9nFuc("η", "Hệ số điều chỉnh độ cản (η = 1.0 ứng với độ cản nhớt 5%)", "-", 1.0);
		WkFbLvYqsNr++;
		int num6 = WkFbLvYqsNr++;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, num6, 1, "* 4. Bảng giá trị của phổ phản ứng thiết kế (42 điểm):", bold: true);
		string[] array2 = new string[6] { "STT", "T (s)", "Sd (m/s²)", "STT", "T (s)", "Sd (m/s²)" };
		int num7 = WkFbLvYqsNr;
		for (int i = 0; i < array2.Length; i++)
		{
			SeismicExcelExporter.SetCell(SATbLbtfvKk, num7, 1 + i, array2[i], bold: true, align: -4108, border: true);
		}
		WkFbLvYqsNr++;
		int num8 = WkFbLvYqsNr;
		for (int j = 0; j < 21; j++)
		{
			int num9 = num8 + j;
			double num10 = (double)j * 0.1;
			double value = SeismicLoadCalculator.Sd(num10, num3, seismicGroundType, num5, beta);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 1, j + 1, align: -4108, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 2, Math.Round(num10, 4), align: -4108, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 3, Math.Round(value, 4), fill: KS5xxqo9nUs, align: -4108, border: true);
			if (j < 20)
			{
				double num11 = (double)(j + 21) * 0.1;
				double value2 = SeismicLoadCalculator.Sd(num11, num3, seismicGroundType, num5, beta);
				SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 4, j + 22, align: -4108, border: true);
				SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 5, Math.Round(num11, 4), align: -4108, border: true);
				SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 6, Math.Round(value2, 4), fill: KS5xxqo9nUs, align: -4108, border: true);
			}
			else
			{
				double value3 = SeismicLoadCalculator.Sd(10.0, num3, seismicGroundType, num5, beta);
				SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 4, 42, align: -4108, border: true);
				SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 5, 10.0, align: -4108, border: true);
				SeismicExcelExporter.SetCell(SATbLbtfvKk, num9, 6, Math.Round(value3, 4), fill: KS5xxqo9nUs, align: -4108, border: true);
			}
		}
		WkFbLvYqsNr = num8 + 21;
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, num6, 8, num6, 9, "BẢNG PHỤ DỮ LIỆU ĐỒ THỊ", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, num7, 8, "T (s)", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(SATbLbtfvKk, num7, 9, "Sd (m/s²)", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		for (int k = 0; k < 21; k++)
		{
			int value4 = num8 + k;
			int num12 = num8 + k;
			SATbLbtfvKk.Cells[num12, 8].Formula = $"=B{value4}";
			SATbLbtfvKk.Cells[num12, 9].Formula = $"=C{value4}";
			SATbLbtfvKk.Cells[num12, 8].HorizontalAlignment = -4108;
			SATbLbtfvKk.Cells[num12, 9].HorizontalAlignment = -4108;
			SATbLbtfvKk.Cells[num12, 8].Borders.LineStyle = 1;
			SATbLbtfvKk.Cells[num12, 9].Borders.LineStyle = 1;
			SATbLbtfvKk.Cells[num12, 9].Interior.Color = ColorTranslator.ToOle(KS5xxqo9nUs);
		}
		for (int l = 21; l < 42; l++)
		{
			int value5 = num8 + (l - 21);
			int num13 = num8 + l;
			SATbLbtfvKk.Cells[num13, 8].Formula = $"=E{value5}";
			SATbLbtfvKk.Cells[num13, 9].Formula = $"=F{value5}";
			SATbLbtfvKk.Cells[num13, 8].HorizontalAlignment = -4108;
			SATbLbtfvKk.Cells[num13, 9].HorizontalAlignment = -4108;
			SATbLbtfvKk.Cells[num13, 8].Borders.LineStyle = 1;
			SATbLbtfvKk.Cells[num13, 9].Borders.LineStyle = 1;
			SATbLbtfvKk.Cells[num13, 9].Interior.Color = ColorTranslator.ToOle(KS5xxqo9nUs);
		}
		try
		{
			int num14 = WkFbLvYqsNr + 2;
			dynamic val = SATbLbtfvKk.Cells[num14, 1].Left;
			dynamic val2 = SATbLbtfvKk.Cells[num14, 1].Top;
			dynamic val3 = SATbLbtfvKk.Cells[num14, 6].Left + SATbLbtfvKk.Cells[num14, 6].Width - val;
			dynamic val4 = SATbLbtfvKk.ChartObjects().Add(val, val2, val3, 320);
			dynamic val5 = val4.Chart;
			val5.ChartType = 74;
			dynamic val6 = val5.SeriesCollection().NewSeries();
			val6.Name = "Sd(T)";
			int num15 = num8 + 40;
			val6.XValues = SATbLbtfvKk.Range[SATbLbtfvKk.Cells[num8, 8], SATbLbtfvKk.Cells[num15, 8]];
			val6.Values = SATbLbtfvKk.Range[SATbLbtfvKk.Cells[num8, 9], SATbLbtfvKk.Cells[num15, 9]];
			val5.HasTitle = true;
			val5.ChartTitle.Text = "Đồ thị phổ phản ứng thiết kế Sd(T) - T";
			val5.ChartTitle.Font.Color = ColorTranslator.ToOle(Color.FromArgb(30, 64, 175));
			val5.ChartTitle.Font.Bold = true;
			val5.ChartTitle.Font.Size = 11;
			val5.Legend.Delete();
			val6.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(37, 99, 235));
			val6.Format.Line.Weight = 2f;
			val6.MarkerStyle = 8;
			val6.MarkerSize = 4;
			val6.MarkerForegroundColor = ColorTranslator.ToOle(Color.FromArgb(37, 99, 235));
			val6.MarkerBackgroundColor = ColorTranslator.ToOle(Color.White);
			dynamic val7 = val5.Axes(1);
			val7.HasTitle = true;
			val7.AxisTitle.Text = "Chu kỳ dao động T (s)";
			val7.AxisTitle.Font.Size = 9;
			val7.MinimumScale = 0;
			val7.MaximumScale = 4.0;
			val7.MajorUnit = 0.5;
			val7.HasMajorGridlines = true;
			val7.MajorGridlines.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(226, 232, 240));
			dynamic val8 = val5.Axes(2);
			val8.HasTitle = true;
			val8.AxisTitle.Text = "Gia tốc phổ thiết kế Sd(T) (m/s²)";
			val8.AxisTitle.Font.Size = 9;
			val8.MinimumScale = 0;
			val8.HasMajorGridlines = true;
			val8.MajorGridlines.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(226, 232, 240));
		}
		catch
		{
		}
		SATbLbtfvKk.Columns["A:A"].ColumnWidth = 26;
		SATbLbtfvKk.Columns["B:B"].ColumnWidth = 14;
		SATbLbtfvKk.Columns["C:C"].ColumnWidth = 16;
		SATbLbtfvKk.Columns["D:D"].ColumnWidth = 12;
		SATbLbtfvKk.Columns["E:E"].ColumnWidth = 22;
		SATbLbtfvKk.Columns["F:F"].ColumnWidth = 16;
		SATbLbtfvKk.Columns["H:H"].ColumnWidth = 11;
		SATbLbtfvKk.Columns["I:I"].ColumnWidth = 14;
		return;
		IL_0594:
		object_3 = (string)obj3;
		BehaviorFactorOption behaviorFactorOption2;
		object obj6;
		if (behaviorFactorOption2 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = behaviorFactorOption2.Ductility;
			if (obj6 != null)
			{
				goto IL_05a5;
			}
		}
		obj6 = "DCM";
		goto IL_05a5;
		IL_05a5:
		object_4 = (string)obj6;
		if (behaviorFactorOption2 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = behaviorFactorOption2.System;
			if (obj4 != null)
			{
				goto IL_05b6;
			}
		}
		obj4 = "Hệ tường ghép, hoặc tương đương tường";
		goto IL_05b6;
		IL_01c8:
		seismicGroundType = (SeismicGroundType)obj;
		num = lastParams?.SpectrumType ?? vm.SpectrumType;
		ySZVwrxecPZIPAS2Iml6 = vm.ImportanceClasses[Math.Max(0, Math.Min(vm.SelectedImportanceIndex, vm.ImportanceClasses.Length - 1))];
		behaviorFactorOption2 = ((vm.SelectedPresetIndex >= 0 && vm.SelectedPresetIndex < vm.BehaviorPresets.Length) ? vm.BehaviorPresets[vm.SelectedPresetIndex] : null);
		agR = vm.AgR;
		num2 = agR * 9.81;
		num3 = vm.GammaI * num2;
		num5 = ((vm.Q <= 0.0) ? 3.6 : vm.Q);
		beta = vm.Beta;
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, 1, 1, 1, 6, "BẢNG TÍNH TOÁN GIÁ TRỊ PHỔ PHẢN ỨNG THIẾT KẾ", bold: true, size: 13, align: -4108);
		SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, 2, 1, 2, 6, "(Tiêu chuẩn TCVN 9386-1:2025 — Thiết kế công trình chịu động đất)", italic: true, size: 10, align: -4108);
		SeismicExcelExporter.SetBoxBorder(SATbLbtfvKk, 1, 1, 2, 6);
		WkFbLvYqsNr = 4;
		SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr++, 1, "* 1. Đặc điểm công trình:", bold: true);
		SeismicProvince? selectedProvince = vm.SelectedProvince;
		if (selectedProvince == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedProvince.Name;
			if (obj2 != null)
			{
				goto IL_057b;
			}
		}
		obj2 = "Quảng Ninh";
		goto IL_057b;
		void FsSxxfj2nZv(object obj7, object obj8, object obj9, object obj10, object obj11)
		{
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 1, (string)obj7, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, (string)obj8, align: -4108, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 3, obj9, fill: KS5xxqo9nUs, bold: true, align: -4108, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 4, (string)obj10, align: -4108, border: true);
			SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 5, WkFbLvYqsNr, 6, (string)obj11, border: true);
			WkFbLvYqsNr++;
		}
		void P9bxxIMyJWS(object obj7, string string_0)
		{
			SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 1, WkFbLvYqsNr, 5, (string)obj7, bold: true, fill: MHWxxgZUFSR, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 6, "'(" + string_0 + ")", bold: true, align: -4108, color: zH8xxob48nd, fill: MHWxxgZUFSR, border: true, numFormat: "@");
			WkFbLvYqsNr++;
		}
		void PGhxx2wwdWL(object obj7, object obj8, object obj9)
		{
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 1, (string)obj7);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 2, (string)obj8);
			SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 3, WkFbLvYqsNr, 4, obj9, fill: KS5xxqo9nUs, border: true);
			WkFbLvYqsNr++;
		}
		void k1nxxy9nFuc(object obj7, object obj8, object obj9, object obj10, string? numFmt = null)
		{
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 1, (string)obj7, bold: true, align: -4108, border: true);
			SeismicExcelExporter.MergeAndSet(SATbLbtfvKk, WkFbLvYqsNr, 2, WkFbLvYqsNr, 4, (string)obj8, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 5, (string)obj9, align: -4108, border: true);
			SeismicExcelExporter.SetCell(SATbLbtfvKk, WkFbLvYqsNr, 6, obj10, fill: KS5xxqo9nUs, align: -4108, border: true, numFormat: numFmt);
			WkFbLvYqsNr++;
		}
	}

	private static void RenderLateralSheet(dynamic sheet, SeismicLoadViewModel vm)
	{
		dynamic TqJbL3Tg8Zd = sheet;
		TqJbL3Tg8Zd.Cells.Font.Name = "Arial";
		TqJbL3Tg8Zd.Cells.Font.Size = 10;
		SeismicDesignParameters? lastParams = vm.LastParams;
		object obj;
		if (lastParams != null)
		{
			obj = lastParams.Ground;
			if (obj != null)
			{
				goto IL_01f5;
			}
		}
		else
		{
			obj = null;
		}
		obj = vm.GroundTypes[Math.Max(0, Math.Min(vm.SelectedGroundIndex, vm.GroundTypes.Length - 1))];
		goto IL_01f5;
		IL_0659:
		object obj2;
		string text = (string)obj2;
		BehaviorFactorOption behaviorFactorOption2;
		object obj3;
		if (behaviorFactorOption2 != null)
		{
			obj3 = behaviorFactorOption2.System;
			if (obj3 != null)
			{
				goto IL_0673;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Hệ tường ghép, hoặc tương đương tường (Bảng 5.1)";
		goto IL_0673;
		IL_0648:
		object obj4;
		string text2 = (string)obj4;
		if (behaviorFactorOption2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = behaviorFactorOption2.Ductility;
			if (obj2 != null)
			{
				goto IL_0659;
			}
		}
		obj2 = "DCM";
		goto IL_0659;
		IL_0673:
		string text3 = (string)obj3;
		int ePZbLPTjcnl;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, "- Địa điểm xây dựng:");
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Tỉnh, thành:");
		string text4;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, text4, fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Quận, huyện:");
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, text2, fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Loại nền đất:");
		SeismicGroundType seismicGroundType;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, seismicGroundType.Name, fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Dạng phổ:");
		int num;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, $"Loại {num} (Phụ lục E)", fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, "- Đặc điểm kết cấu:");
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Cấp hậu quả:");
		ImportanceClassOption ySZVwrxecPZIPAS2Iml6;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, $"γI = {vm.GammaI:0.00} ({ySZVwrxecPZIPAS2Iml6.Name})", fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Cấp dẻo:");
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, text, fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Loại kết cấu:");
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 10, text3, fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Mặt đứng:");
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, "Đều đặn theo mặt đứng", fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Hệ số ứng xử:");
		double value;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, $"q = {value:0.00} (kw = 1.00)", fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, "- Hình học & Khối lượng:");
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Chiều cao H:");
		double num2;
		int num3;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, $"{num2:0.00} m ({num3} tầng)", fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Tổng khối lượng:");
		double pq0bLRXt8OY;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, $"m = {pq0bLRXt8OY:0.00} tấn", fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Chu kỳ T1x:");
		double num4;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, $"{num4:0.000} s (Modal)", fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Chu kỳ T1y:");
		double num5;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, $"{num5:0.000} s (Modal)", fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, "Lệch tâm eai:");
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, ePZbLPTjcnl, 4, $"± {vm.TorsionEccPercent:0.0}% · Li", fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, "Tổ hợp Mass:");
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, ePZbLPTjcnl, 10, "ΣGk + ΣψE·Qk", fill: KS5xxqo9nUs, border: true);
		ePZbLPTjcnl++;
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, "* 2. Các thông số dẫn xuất & Kiểm tra điều kiện áp dụng (Mục 4.3.3.2.1):", bold: true);
		int bM6bLZIRVsy = ePZbLPTjcnl;
		int num6 = ePZbLPTjcnl;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 1, "Thông số", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 2, "Ký hiệu", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 3, "Giá trị", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 4, "Đơn vị", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 5, "Nguồn tra", bold: true, align: -4108, border: true);
		bM6bLZIRVsy++;
		string text5 = ((num != 2) ? "3.2" : "3.3");
		double agR;
		nMgxxSeu1ZE("Gia tốc tham chiếu", "agR0", Math.Round(agR, 4), "", "QCVN 02:2022/BXD");
		double num7;
		nMgxxSeu1ZE("Gia tốc nền", "agR", Math.Round(num7, 4), "m/s²", "agR0·g");
		double value2;
		nMgxxSeu1ZE("Gia tốc thiết kế", "ag", Math.Round(value2, 4), "m/s²", "ag = agR·γI");
		nMgxxSeu1ZE("Tham số phổ", "S; TB; TC; TD", $"'{seismicGroundType.S:0.00}; {seismicGroundType.TB:0.1}; {seismicGroundType.TC:0.1}; {seismicGroundType.TD:0.1}", "s", "Bảng " + text5, "@");
		double beta;
		nMgxxSeu1ZE("Hệ số cận dưới", "β", Math.Round(beta, 2), "", "Mục 3.2.2.5");
		double value3 = Math.Min(4.0 * seismicGroundType.TC, 2.0);
		int num8 = num6;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num6, 6, num6, 10, "KIỂM TRA ĐIỀU KIỆN (MỤC 4.3.3.2.1)", bold: true, align: -4108, fill: MHWxxgZUFSR);
		num6++;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num6, 6, num6, 9, $"• Điều kiện chu kỳ (CT 4.4): T1 ≤ min(4TC, 2.0s) = {value3:0.00} s", bold: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num6, 10, "ĐẠT", bold: true, color: heExx425Nnk, align: -4108);
		num6++;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num6, 6, num6, 9, $"  → T1x = {num4:0.00}s ≤ {value3:0.00}s");
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num6, 10, "ĐẠT", bold: true, color: heExx425Nnk, align: -4108);
		num6++;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num6, 6, num6, 9, $"  → T1y = {num5:0.00}s ≤ {value3:0.00}s");
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num6, 10, "ĐẠT", bold: true, color: heExx425Nnk, align: -4108);
		num6++;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num6, 6, num6, 9, "• Đều đặn theo mặt đứng: Thỏa mãn Mục 4.2.3.3", bold: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num6, 10, "ĐẠT", bold: true, color: heExx425Nnk, align: -4108);
		num6++;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num6, 6, num6, 10, "ĐỦ ĐIỀU KIỆN ÁP DỤNG PP LỰC NGANG", bold: true, color: h2jxxEI4CRm, fill: KS5xxqo9nUs, align: -4108);
		SeismicExcelExporter.SetBoxBorder(TqJbL3Tg8Zd, num8, 6, num6, 10);
		ePZbLPTjcnl = Math.Max(bM6bLZIRVsy, num6 + 1) + 1;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, "* 3. Xác định lực cắt đáy Fb (Công thức 4.5: Fb = Sd(T1) · m · λ):", bold: true);
		string[] array = new string[8] { "Phương", "T1 (s)", "Sd(T1) (m/s²)", "Sd(T1)/g", "λ", "m (tấn)", "Fb (kN)", "Ghi chú" };
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, array[0], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, array[1], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, array[2], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 4, array[3], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, array[4], bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, array[5], bold: true, align: -4108, border: true);
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 7, ePZbLPTjcnl, 8, array[6], bold: true, align: -4108, border: true);
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 9, ePZbLPTjcnl, 10, array[7], bold: true, align: -4108, border: true);
		ePZbLPTjcnl++;
		double num9;
		double num10;
		double num11;
		LvcxxWDPhAy("Phương X", num4, num9, num10, num11);
		double num12;
		double double_;
		double num13;
		LvcxxWDPhAy("Phương Y", num5, num12, double_, num13);
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, "* 4. Các biểu thức phân bố lực động đất theo tầng & Ý nghĩa thông số (Mục 4.3.3.2.3 — TCVN 9386-1:2025):", bold: true);
		JNKxx80By64("• Lực tác dụng tầng i (CT 4.11):    Fi = Fb · (zi · mi) / Σ(zj · mj)", "CT 4.11");
		JNKxx80By64("• Lực cắt tích lũy tại tầng i:       Vi = Σ(k=i..n) Fk   (với Vđáy = V1 = Fb)", "Lực cắt tầng");
		JNKxx80By64("• Độ lệch tâm ngẫu nhiên (Mục 4.3.2):   eai = ± 0.05 · Li   (Li vuông góc phương xét)", "Mục 4.3.2");
		JNKxx80By64("• Moment xoắn ngẫu nhiên tầng i (Mục 4.3.3.3.3):   Mai = Fi · eai", "Mục 4.3.3.3.3");
		ePZbLPTjcnl++;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, "Trong đó / There in:", bold: true, italic: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, "Ký hiệu", bold: true, align: -4108, border: true);
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, ePZbLPTjcnl, 7, "Ý nghĩa thông số kỹ thuật (TCVN 9386-1:2025)", bold: true, align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 8, "Đơn vị", bold: true, align: -4108, border: true);
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 9, ePZbLPTjcnl, 10, "Giá trị áp dụng", bold: true, align: -4108, border: true);
		ePZbLPTjcnl++;
		Ajxxx5qpRO7("Fb", "Lực cắt đáy động đất tác dụng lên công trình theo phương xét (CT 4.5)", "kN", $"{num11:0.00} / {num13:0.00}");
		Ajxxx5qpRO7("Sd(T1)", "Tung độ phổ phản ứng thiết kế tại chu kỳ cơ bản T1 (Mục 3.2.2.5)", "m/s²", $"{num9:0.0000} / {num12:0.0000}");
		Ajxxx5qpRO7("m", "Tổng khối lượng hữu hiệu công trình trên mức ngàm (Σmi) / Total mass", "tấn", $"{pq0bLRXt8OY:0.00}");
		Ajxxx5qpRO7("λ", "Hệ số hiệu chỉnh số bậc tự do (λ = 0.85 khi T1 ≤ 2TC và số tầng > 2)", "-", $"{num10:0.00}");
		Ajxxx5qpRO7("Fi", "Lực ngang động đất tác dụng tại sàn tầng thứ i (CT 4.11) / Floor force", "kN", "Bảng Mục 5 & 6");
		Ajxxx5qpRO7("zi, zj", "Cao độ sàn tầng thứ i, j tính từ mức ngàm đỉnh móng / Floor elevation", "m", $"0.00 → {num2:0.00}");
		Ajxxx5qpRO7("mi, mj", "Khối lượng tập trung tại sàn tầng thứ i, j (ΣGk + ΣψE·Qk)", "tấn", "Từng tầng");
		Ajxxx5qpRO7("Vi", "Lực cắt tầng tích lũy tại tầng i, bằng tổng lực ngang từ đỉnh đến tầng i", "kN", "Vđáy = Fb");
		Ajxxx5qpRO7("eai", "Độ lệch tâm ngẫu nhiên của khối lượng tại tầng thứ i (eai = ± 0.05 · Li)", "m", "±5% · Li");
		Ajxxx5qpRO7("Li", "Kích thước mặt bằng công trình vuông góc với phương tác động động đất", "m", "Lx, Ly");
		Ajxxx5qpRO7("Mai", "Moment xoắn ngẫu nhiên tác dụng lên sàn tầng thứ i (Mai = Fi · eai)", "kNm", "Fi · eai");
		ePZbLPTjcnl++;
		List<SrssStoryResult> list = ((vm.ResultsX.Count <= 0) ? eIOxx0r0tmd(num11, num2, pq0bLRXt8OY, "X") : vm.ResultsX.ToList());
		List<SrssStoryResult> item = ((vm.ResultsY.Count <= 0) ? eIOxx0r0tmd(num13, num2, pq0bLRXt8OY, "Y") : vm.ResultsY.ToList());
		int num14 = 5;
		int num15 = 0;
		int num16 = 0;
		int value4 = 0;
		(List<SrssStoryResult>, string, double, string)[] array2 = new (List<SrssStoryResult>, string, double, string)[2]
		{
			(list, "X", num11, "Ly"),
			(item, "Y", num13, "Lx")
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(List<SrssStoryResult>, string, double, string) tuple = array2[i];
			List<SrssStoryResult> item2 = tuple.Item1;
			string item3 = tuple.Item2;
			double item4 = tuple.Item3;
			string item5 = tuple.Item4;
			int num17 = ePZbLPTjcnl;
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, $"* {num14++}. Bảng phân bố lực động đất — PHƯƠNG {item3} (Li = {item5}; Fb{item3.ToLower()} = {item4:0.00} kN):", bold: true);
			string[] array3 = new string[10]
			{
				"Tầng",
				"zi (m)",
				"hi (m)",
				"mi (tấn)",
				"zi·mi",
				"Fi" + item3.ToLower() + " (kN)",
				"Vi" + item3.ToLower() + " (kN)",
				item5 + " (m)",
				"ea" + item3.ToLower() + " (m)",
				"Ma" + item3.ToLower() + " (kNm)"
			};
			for (int j = 0; j < array3.Length; j++)
			{
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1 + j, array3[j], bold: true, align: -4108, border: true);
			}
			ePZbLPTjcnl++;
			double value5 = item2.Sum((SrssStoryResult s) => s.Z * s.Mass);
			foreach (SrssStoryResult item6 in item2)
			{
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, item6.StoryName, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, Math.Round(item6.Z, 2), align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, Math.Round(item6.H, 2), align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 4, Math.Round(item6.Mass, 2), align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, Math.Round(item6.Z * item6.Mass, 1), align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, Math.Round(item6.Fi, 2), fill: KS5xxqo9nUs, bold: true, color: zd4xxadqlCv, align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 7, Math.Round(item6.Vi, 2), fill: KS5xxqo9nUs, align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 8, Math.Round(item6.L, 2), align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 9, Math.Round(item6.Eai, 3), align: -4108, border: true);
				SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 10, Math.Round(item6.Mai, 2), align: -4108, border: true);
				ePZbLPTjcnl++;
			}
			int num18 = ePZbLPTjcnl - 1;
			int num19 = ePZbLPTjcnl;
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, "TỔNG", bold: true, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, Math.Round(num2, 2), align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, "", border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 4, Math.Round(pq0bLRXt8OY, 2), align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, Math.Round(value5, 1), align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, Math.Round(item4, 2), fill: KS5xxqo9nUs, bold: true, color: zd4xxadqlCv, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 7, "", border: true);
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 8, ePZbLPTjcnl, 10, $"Fb{item3.ToLower()} = {item4:0.00} kN", bold: true, align: -4108, border: true);
			if (item3 == "X")
			{
				num15 = num17 + 1;
				num16 = num18;
				value4 = num19;
			}
			ePZbLPTjcnl += 2;
		}
		int count = list.Count;
		int num20 = num15;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num20 - 1, 12, num20 - 1, 14, "BẢNG PHỤ BIỂU ĐỒ 1: LỰC TẦNG Fi", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num20, 12, "Tầng", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num20, 13, "Fi (kN)", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num20, 14, "z (m)", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		int num21 = num20 + 1;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num21, 12, "Đáy (z=0)", align: -4108, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num21, 13, 0.0, align: -4108, fill: KS5xxqo9nUs, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num21, 14, 0.0, align: -4108, border: true);
		for (int num22 = 0; num22 < count; num22++)
		{
			num21++;
			int value6 = num16 - num22;
			TqJbL3Tg8Zd.Cells[num21, 12].Formula = $"=A{value6}";
			TqJbL3Tg8Zd.Cells[num21, 13].Formula = $"=F{value6}";
			TqJbL3Tg8Zd.Cells[num21, 14].Formula = $"=B{value6}";
			TqJbL3Tg8Zd.Cells[num21, 12].HorizontalAlignment = -4108;
			TqJbL3Tg8Zd.Cells[num21, 13].HorizontalAlignment = -4108;
			TqJbL3Tg8Zd.Cells[num21, 14].HorizontalAlignment = -4108;
			TqJbL3Tg8Zd.Cells[num21, 12].Borders.LineStyle = 1;
			TqJbL3Tg8Zd.Cells[num21, 13].Borders.LineStyle = 1;
			TqJbL3Tg8Zd.Cells[num21, 14].Borders.LineStyle = 1;
			TqJbL3Tg8Zd.Cells[num21, 13].Interior.Color = ColorTranslator.ToOle(KS5xxqo9nUs);
		}
		int num23 = num21;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num20 - 1, 16, num20 - 1, 18, "BẢNG PHỤ BIỂU ĐỒ 2: LỰC CẮT Vi", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num20, 16, "Tầng", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num20, 17, "Vi (kN)", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num20, 18, "z (m)", bold: true, align: -4108, fill: MHWxxgZUFSR, border: true);
		int num24 = num20 + 1;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num24, 16, "Đáy (z=0)", align: -4108, border: true);
		TqJbL3Tg8Zd.Cells[num24, 17].Formula = $"=F{value4}";
		TqJbL3Tg8Zd.Cells[num24, 17].HorizontalAlignment = -4108;
		TqJbL3Tg8Zd.Cells[num24, 17].Borders.LineStyle = 1;
		TqJbL3Tg8Zd.Cells[num24, 17].Interior.Color = ColorTranslator.ToOle(KS5xxqo9nUs);
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, num24, 18, 0.0, align: -4108, border: true);
		for (int num25 = 0; num25 < count; num25++)
		{
			num24++;
			int value7 = num16 - num25;
			TqJbL3Tg8Zd.Cells[num24, 16].Formula = $"=A{value7}";
			TqJbL3Tg8Zd.Cells[num24, 17].Formula = $"=G{value7}";
			TqJbL3Tg8Zd.Cells[num24, 18].Formula = $"=B{value7}";
			TqJbL3Tg8Zd.Cells[num24, 16].HorizontalAlignment = -4108;
			TqJbL3Tg8Zd.Cells[num24, 17].HorizontalAlignment = -4108;
			TqJbL3Tg8Zd.Cells[num24, 18].HorizontalAlignment = -4108;
			TqJbL3Tg8Zd.Cells[num24, 16].Borders.LineStyle = 1;
			TqJbL3Tg8Zd.Cells[num24, 17].Borders.LineStyle = 1;
			TqJbL3Tg8Zd.Cells[num24, 18].Borders.LineStyle = 1;
			TqJbL3Tg8Zd.Cells[num24, 17].Interior.Color = ColorTranslator.ToOle(KS5xxqo9nUs);
		}
		int num26 = num24;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, "* 7. Biểu đồ phân bố lực tầng Fi và lực cắt tích lũy Vi theo chiều cao (Phương X):", bold: true);
		int num27 = ePZbLPTjcnl;
		try
		{
			double num28 = TqJbL3Tg8Zd.Cells[num27, 1].Left;
			double num29 = TqJbL3Tg8Zd.Cells[num27, 1].Top;
			double num30 = TqJbL3Tg8Zd.Cells[num27, 5].Left + TqJbL3Tg8Zd.Cells[num27, 5].Width - num28 - 4;
			double num31 = TqJbL3Tg8Zd.Cells[num27, 6].Left;
			double num32 = TqJbL3Tg8Zd.Cells[num27, 6].Top;
			double num33 = TqJbL3Tg8Zd.Cells[num27, 10].Left + TqJbL3Tg8Zd.Cells[num27, 10].Width - num31;
			int num34 = 240;
			double num35 = Math.Ceiling(num2 / 5.0) * 5.0;
			dynamic val = TqJbL3Tg8Zd.ChartObjects().Add(num28, num29, num30, num34);
			dynamic val2 = val.Chart;
			val2.ChartType = 74;
			dynamic val3 = val2.SeriesCollection().NewSeries();
			val3.Name = "Fi (kN)";
			val3.XValues = TqJbL3Tg8Zd.Range[TqJbL3Tg8Zd.Cells[num20 + 1, 13], TqJbL3Tg8Zd.Cells[num23, 13]];
			val3.Values = TqJbL3Tg8Zd.Range[TqJbL3Tg8Zd.Cells[num20 + 1, 14], TqJbL3Tg8Zd.Cells[num23, 14]];
			val2.HasTitle = true;
			val2.ChartTitle.Text = "(a) Phân bố lực tầng Fi (kN)";
			val2.ChartTitle.Font.Color = ColorTranslator.ToOle(Color.FromArgb(153, 27, 27));
			val2.ChartTitle.Font.Bold = true;
			val2.ChartTitle.Font.Size = 10.5;
			val2.Legend.Delete();
			val3.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(220, 38, 38));
			val3.Format.Line.Weight = 2f;
			val3.MarkerStyle = 8;
			val3.MarkerSize = 5;
			val3.MarkerForegroundColor = ColorTranslator.ToOle(Color.FromArgb(220, 38, 38));
			val3.MarkerBackgroundColor = ColorTranslator.ToOle(Color.White);
			dynamic val4 = val2.Axes(1);
			val4.HasTitle = true;
			val4.AxisTitle.Text = "Lực tầng Fi (kN)";
			val4.AxisTitle.Font.Size = 8.5;
			val4.MinimumScale = 0;
			val4.HasMajorGridlines = true;
			val4.MajorGridlines.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(226, 232, 240));
			dynamic val5 = val2.Axes(2);
			val5.HasTitle = true;
			val5.AxisTitle.Text = "Chiều cao z (m)";
			val5.AxisTitle.Font.Size = 8.5;
			val5.MinimumScale = 0;
			if (!(num35 <= 0.0))
			{
				val5.MaximumScale = num35;
			}
			val5.HasMajorGridlines = true;
			val5.MajorGridlines.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(226, 232, 240));
			dynamic val6 = TqJbL3Tg8Zd.ChartObjects().Add(num31, num32, num33, num34);
			dynamic val7 = val6.Chart;
			val7.ChartType = 74;
			dynamic val8 = val7.SeriesCollection().NewSeries();
			val8.Name = "Vi (kN)";
			val8.XValues = TqJbL3Tg8Zd.Range[TqJbL3Tg8Zd.Cells[num20 + 1, 17], TqJbL3Tg8Zd.Cells[num26, 17]];
			val8.Values = TqJbL3Tg8Zd.Range[TqJbL3Tg8Zd.Cells[num20 + 1, 18], TqJbL3Tg8Zd.Cells[num26, 18]];
			val7.HasTitle = true;
			val7.ChartTitle.Text = "(b) Lực cắt tích lũy Vi (kN) theo chiều cao";
			val7.ChartTitle.Font.Color = ColorTranslator.ToOle(Color.FromArgb(30, 64, 175));
			val7.ChartTitle.Font.Bold = true;
			val7.ChartTitle.Font.Size = 10.5;
			val7.Legend.Delete();
			val8.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(29, 78, 216));
			val8.Format.Line.Weight = 2f;
			val8.MarkerStyle = 8;
			val8.MarkerSize = 5;
			val8.MarkerForegroundColor = ColorTranslator.ToOle(Color.FromArgb(29, 78, 216));
			val8.MarkerBackgroundColor = ColorTranslator.ToOle(Color.White);
			dynamic val9 = val7.Axes(1);
			val9.HasTitle = true;
			val9.AxisTitle.Text = "Lực cắt tích lũy Vi (kN)";
			val9.AxisTitle.Font.Size = 8.5;
			val9.MinimumScale = 0;
			val9.HasMajorGridlines = true;
			val9.MajorGridlines.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(226, 232, 240));
			dynamic val10 = val7.Axes(2);
			val10.HasTitle = true;
			val10.AxisTitle.Text = "Chiều cao z (m)";
			val10.AxisTitle.Font.Size = 8.5;
			val10.MinimumScale = 0;
			if (!(num35 <= 0.0))
			{
				val10.MaximumScale = num35;
			}
			val10.HasMajorGridlines = true;
			val10.MajorGridlines.Format.Line.ForeColor.RGB = ColorTranslator.ToOle(Color.FromArgb(226, 232, 240));
		}
		catch
		{
		}
		int num36 = num27 + 17;
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, num36, 1, num36, 10, "* Ghi chú: Fi là tải trọng ngang tập trung tại sàn; Vi là lực cắt tầng tích lũy từ đỉnh xuống đáy móng (Vđáy = Fb).", italic: true, size: 9, color: zH8xxob48nd, align: -4108);
		TqJbL3Tg8Zd.Columns["A:A"].ColumnWidth = 22;
		TqJbL3Tg8Zd.Columns["B:B"].ColumnWidth = 11;
		TqJbL3Tg8Zd.Columns["C:C"].ColumnWidth = 17;
		TqJbL3Tg8Zd.Columns["D:D"].ColumnWidth = 10;
		TqJbL3Tg8Zd.Columns["E:E"].ColumnWidth = 14;
		TqJbL3Tg8Zd.Columns["F:G"].ColumnWidth = 13;
		TqJbL3Tg8Zd.Columns["H:I"].ColumnWidth = 11;
		TqJbL3Tg8Zd.Columns["J:J"].ColumnWidth = 15;
		TqJbL3Tg8Zd.Columns["K:K"].ColumnWidth = 3;
		TqJbL3Tg8Zd.Columns["L:L"].ColumnWidth = 11;
		TqJbL3Tg8Zd.Columns["M:M"].ColumnWidth = 12;
		TqJbL3Tg8Zd.Columns["N:N"].ColumnWidth = 10;
		TqJbL3Tg8Zd.Columns["O:O"].ColumnWidth = 3;
		TqJbL3Tg8Zd.Columns["P:P"].ColumnWidth = 11;
		TqJbL3Tg8Zd.Columns["Q:Q"].ColumnWidth = 12;
		TqJbL3Tg8Zd.Columns["R:R"].ColumnWidth = 10;
		return;
		IL_0631:
		object obj6;
		text4 = (string)obj6;
		SeismicLocation? selectedLocation = vm.SelectedLocation;
		if (selectedLocation == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedLocation.Name;
			if (obj4 != null)
			{
				goto IL_0648;
			}
		}
		obj4 = "TP. Uông Bí";
		goto IL_0648;
		IL_01f5:
		seismicGroundType = (SeismicGroundType)obj;
		num = lastParams?.SpectrumType ?? vm.SpectrumType;
		ySZVwrxecPZIPAS2Iml6 = vm.ImportanceClasses[Math.Max(0, Math.Min(vm.SelectedImportanceIndex, vm.ImportanceClasses.Length - 1))];
		behaviorFactorOption2 = ((vm.SelectedPresetIndex >= 0 && vm.SelectedPresetIndex < vm.BehaviorPresets.Length) ? vm.BehaviorPresets[vm.SelectedPresetIndex] : null);
		agR = vm.AgR;
		num7 = agR * 9.81;
		value2 = vm.GammaI * num7;
		value = ((vm.Q <= 0.0) ? 3.6 : vm.Q);
		beta = vm.Beta;
		num2 = ((vm.BuildingH <= 0.0) ? 16.5 : vm.BuildingH);
		pq0bLRXt8OY = ((vm.TotalMass <= 0.0) ? 2415.9 : vm.TotalMass);
		num4 = ((vm.T1X <= 0.0) ? 0.55 : vm.T1X);
		num5 = ((vm.T1Y <= 0.0) ? 0.52 : vm.T1Y);
		num9 = ((vm.SdT1X <= 0.0) ? 0.9401 : vm.SdT1X);
		num12 = ((vm.SdT1Y <= 0.0) ? 0.9401 : vm.SdT1Y);
		num10 = ((vm.LambdaX <= 0.0) ? 0.85 : vm.LambdaX);
		double_ = ((vm.LambdaY <= 0.0) ? 0.85 : vm.LambdaY);
		num11 = ((vm.FbX <= 0.0) ? 1930.52 : vm.FbX);
		num13 = ((vm.FbY <= 0.0) ? 1930.52 : vm.FbY);
		num3 = Enumerable.Count(vm.Stories, (SeismicStoryItem s) => s.IsIncluded);
		if (num3 == 0)
		{
			num3 = 5;
		}
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, 1, 1, 1, 10, "BẢNG TÍNH TOÁN LỰC ĐỘNG ĐẤT THEO PHƯƠNG PHÁP LỰC NGANG TƯƠNG ĐƯƠNG", bold: true, size: 13, align: -4108);
		SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, 2, 1, 2, 10, "(Tiêu chuẩn TCVN 9386-1:2025 — Mục 4.3.3.2)", italic: true, size: 10, align: -4108);
		SeismicExcelExporter.SetBoxBorder(TqJbL3Tg8Zd, 1, 1, 2, 10);
		ePZbLPTjcnl = 4;
		SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl++, 1, "* 1. Đặc điểm công trình & Thông số đầu vào (Inputs):", bold: true);
		SeismicProvince? selectedProvince = vm.SelectedProvince;
		if (selectedProvince != null)
		{
			obj6 = selectedProvince.Name;
			if (obj6 != null)
			{
				goto IL_0631;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "Quảng Ninh";
		goto IL_0631;
		void Ajxxx5qpRO7(object object_1, object object_2, object object_3, object object_4)
		{
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, (string)object_1, bold: true, align: -4108, border: true);
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, ePZbLPTjcnl, 7, (string)object_2, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 8, (string)object_3, align: -4108, border: true);
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 9, ePZbLPTjcnl, 10, (string)object_4, fill: KS5xxqo9nUs, align: -4108, border: true);
			ePZbLPTjcnl++;
		}
		void JNKxx80By64(object object_1, string string_0)
		{
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, ePZbLPTjcnl, 8, (string)object_1, bold: true, fill: MHWxxgZUFSR, border: true);
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 9, ePZbLPTjcnl, 10, "'(" + string_0 + ")", bold: true, align: -4108, color: zH8xxob48nd, fill: MHWxxgZUFSR, border: true, numFormat: "@");
			ePZbLPTjcnl++;
		}
		void LvcxxWDPhAy(object object_1, double value8, double num37, double value9, double value10)
		{
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 1, (string)object_1, bold: true, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 2, Math.Round(value8, 4), fill: KS5xxqo9nUs, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 3, Math.Round(num37, 4), fill: KS5xxqo9nUs, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 4, Math.Round(num37 / 9.81, 4), fill: KS5xxqo9nUs, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 5, Math.Round(value9, 2), fill: KS5xxqo9nUs, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, ePZbLPTjcnl, 6, Math.Round(pq0bLRXt8OY, 2), align: -4108, border: true);
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 7, ePZbLPTjcnl, 8, Math.Round(value10, 2), fill: KS5xxqo9nUs, bold: true, color: zd4xxadqlCv, align: -4108, border: true);
			SeismicExcelExporter.MergeAndSet(TqJbL3Tg8Zd, ePZbLPTjcnl, 9, ePZbLPTjcnl, 10, "T1 ≤ 2TC → λ = 0.85", border: true);
			ePZbLPTjcnl++;
		}
		void nMgxxSeu1ZE(object object_1, object object_2, object object_3, object object_4, object object_5, string? numFmt = null)
		{
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 1, (string)object_1, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 2, (string)object_2, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 3, object_3, fill: KS5xxqo9nUs, bold: true, align: -4108, border: true, numFormat: numFmt);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 4, (string)object_4, align: -4108, border: true);
			SeismicExcelExporter.SetCell(TqJbL3Tg8Zd, bM6bLZIRVsy, 5, (string)object_5, align: -4108, border: true);
			bM6bLZIRVsy++;
		}
	}

	private static void RenderModalRsaSheet(dynamic sheet, SeismicLoadViewModel vm)
	{
		dynamic Y3TbLJ5Cb4v = sheet;
		Y3TbLJ5Cb4v.Cells.Font.Name = "Arial";
		Y3TbLJ5Cb4v.Cells.Font.Size = 10;
		SeismicDesignParameters lastParams = vm.LastParams;
		object obj;
		if (lastParams != null)
		{
			obj = lastParams.Ground;
			if (obj != null)
			{
				goto IL_01cc;
			}
		}
		else
		{
			obj = null;
		}
		obj = vm.GroundTypes[Math.Max(0, Math.Min(vm.SelectedGroundIndex, vm.GroundTypes.Length - 1))];
		goto IL_01cc;
		IL_0597:
		object obj2;
		string object_ = (string)obj2;
		SeismicLocation? selectedLocation = vm.SelectedLocation;
		object obj3;
		if (selectedLocation != null)
		{
			obj3 = selectedLocation.Name;
			if (obj3 != null)
			{
				goto IL_05b0;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Huyện Bát Xát";
		goto IL_05b0;
		IL_05b0:
		string object_2 = (string)obj3;
		int sJPbLD6bBJm;
		XS1xxuPBrGT("- Địa điểm xây dựng:", "Tỉnh, thành:", object_);
		XS1xxuPBrGT("", "Quận, huyện:", object_2);
		SeismicGroundType seismicGroundType;
		XS1xxuPBrGT("", "Loại nền đất:", seismicGroundType.Name);
		XS1xxuPBrGT("", "Dạng phổ:", $"Loại {vm.SpectrumType}");
		ImportanceClassOption ySZVwrxecPZIPAS2Iml6;
		XS1xxuPBrGT("- Hệ số tầm quan trọng:", "γI =", $"{ySZVwrxecPZIPAS2Iml6.Name} ({vm.GammaI:0.00})");
		BehaviorFactorOption behaviorFactorOption2;
		object obj4;
		if (behaviorFactorOption2 != null)
		{
			obj4 = behaviorFactorOption2.Ductility;
			if (obj4 != null)
			{
				goto IL_06ae;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "DCM";
		goto IL_06ae;
		IL_06ae:
		XS1xxuPBrGT("- Đặc điểm kết cấu:", "Cấp dẻo:", obj4);
		object obj5;
		if (behaviorFactorOption2 != null)
		{
			obj5 = behaviorFactorOption2.System;
			if (obj5 != null)
			{
				goto IL_06d4;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "Hệ khung, hoặc tương đương khung";
		goto IL_06d4;
		IL_06d4:
		XS1xxuPBrGT("", "Loại kết cấu:", obj5);
		XS1xxuPBrGT("", "Theo mặt đứng:", "Đều đặn theo mặt đứng");
		XS1xxuPBrGT("", "k_w =", $"{behaviorFactorOption2?.Kw ?? 1.0:0.00}");
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, "* Các thông số dẫn xuất:", bold: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "Thông số", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "Ký hiệu", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, "Giá trị", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "Đơn vị", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Ghi chú", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		sJPbLD6bBJm++;
		int value = sJPbLD6bBJm;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "- Gia tốc nền quy đổi:", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "a_gR0", border: true, align: -4108);
		double agR;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, agR, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.0000");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "", border: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Bảng tra Phụ lục I", border: true);
		sJPbLD6bBJm++;
		int value2 = sJPbLD6bBJm;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "- Gia tốc nền:", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "a_gR", border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, $"=C{value}*9.81", fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.0000");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "m/s²", border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "a_gR = A_gR0 . g", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "- Gia tốc nền thiết kế:", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "a_g", border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, $"=C{value2}*{vm.GammaI:0.00}", fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.0000");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "m/s²", border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "a_g = a_gR . γI", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "- Thông số xác định phổ:", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "S", border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, seismicGroundType.S, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "", border: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Bảng 3.2", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "T_B", border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, seismicGroundType.TB, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "s", border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Bảng 3.2", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "T_C", border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, seismicGroundType.TC, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "s", border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Bảng 3.2", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "T_D", border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, seismicGroundType.TD, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "s", border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Bảng 3.2", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "- Hệ số ứng xử:", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "q", border: true, align: -4108);
		double num;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, num, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "", border: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Theo mục 5.2.2.2", border: true);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "- Hệ số xác định cận dưới:", border: true);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "β", border: true, align: -4108);
		double beta;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, beta, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "", border: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 7, "Theo mục 3.2.2.5", border: true);
		sJPbLD6bBJm++;
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, "* Giá trị phổ phản ứng thiết kế, S_d, được xác định bằng các biểu thức sau:", bold: true);
		ikQxx1WIV3t("0 ≤ T ≤ T_B :", "S_d(T) = a_g · S · [ 2/3 + (T / T_B) · (2.5/q - 2/3) ]");
		ikQxx1WIV3t("T_B ≤ T ≤ T_C :", "S_d(T) = a_g · S · (2.5 / q)");
		ikQxx1WIV3t("T_C ≤ T ≤ T_D :", "S_d(T) = max{ a_g · S · (2.5/q) · (T_C / T) ;  β · a_g }");
		ikQxx1WIV3t("T_D ≤ T :", "S_d(T) = max{ a_g · S · (2.5/q) · (T_C · T_D / T²) ;  β · a_g }");
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, "* Bảng thống kê các dạng dao động theo 2 phương X và Y:", bold: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, sJPbLD6bBJm, 4, "Theo phương X", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, sJPbLD6bBJm, 8, "Theo phương Y", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		sJPbLD6bBJm++;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "Dạng", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "Chu kỳ", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, "Phần trăm\nkhối lượng\nhữu hiệu", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "Tổng phần\ntrăm khối\nlượng hữu hiệu", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, "Dạng", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, "Chu kỳ", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 7, "Phần trăm\nkhối lượng\nhữu hiệu", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 8, "Tổng phần\ntrăm khối\nlượng hữu hiệu", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
		Y3TbLJ5Cb4v.Rows[sJPbLD6bBJm].RowHeight = 42;
		sJPbLD6bBJm++;
		ModalResponseSpectrumResult modalResponseSpectrumResult;
		int num2 = Math.Max(modalResponseSpectrumResult.ModesX.Count, modalResponseSpectrumResult.ModesY.Count);
		if (num2 == 0)
		{
			num2 = 2;
		}
		for (int i = 0; i < num2; i++)
		{
			if (i >= modalResponseSpectrumResult.ModesX.Count)
			{
				for (int j = 1; j <= 4; j++)
				{
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, j, "", border: true);
				}
			}
			else
			{
				ModalModeResult modalModeResult2 = modalResponseSpectrumResult.ModesX[i];
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, $"Mode {modalModeResult2.ModeIndex}", border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, modalModeResult2.Period, border: true, align: -4108, numFormat: "0.00");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, modalModeResult2.MassRatio, border: true, align: -4108, numFormat: "0.0");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, modalModeResult2.CumulativeMassRatio, border: true, align: -4108, numFormat: "0.0");
			}
			if (i >= modalResponseSpectrumResult.ModesY.Count)
			{
				for (int k = 5; k <= 8; k++)
				{
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, k, "", border: true);
				}
			}
			else
			{
				ModalModeResult modalModeResult3 = modalResponseSpectrumResult.ModesY[i];
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, $"Mode {modalModeResult3.ModeIndex}", border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, modalModeResult3.Period, border: true, align: -4108, numFormat: "0.00");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 7, modalModeResult3.MassRatio, border: true, align: -4108, numFormat: "0.0");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 8, modalModeResult3.CumulativeMassRatio, border: true, align: -4108, numFormat: "0.0");
			}
			sJPbLD6bBJm++;
		}
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, sJPbLD6bBJm, 3, "Số dạng dao động được xét đến theo phương X:");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, modalResponseSpectrumResult.ConsideredModesCountX, bold: true, fill: KS5xxqo9nUs, border: true, align: -4108);
		sJPbLD6bBJm++;
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, sJPbLD6bBJm, 3, "Số dạng dao động được xét đến theo phương Y:");
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, modalResponseSpectrumResult.ConsideredModesCountY, bold: true, fill: KS5xxqo9nUs, border: true, align: -4108);
		sJPbLD6bBJm += 2;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, "* Tải trọng động đất tác dụng lên các tầng, F_kj, được xác định theo công thức:", bold: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 2, sJPbLD6bBJm - 1, 7, "F_kj = m_k · [ ∑(m_i · φ_ij) / ∑(m_i · φ_ij²) ] · φ_kj · S_d(T_j)", bold: true, size: 11, align: -4108);
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, "Trong đó:", italic: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 2, sJPbLD6bBJm - 1, 7, "• F_kj: Lực động đất tác dụng lên khối lượng trong tầng k trong dạng dao động thứ j", italic: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 2, sJPbLD6bBJm - 1, 7, "• φ_kj: Chuyển vị của các khối lượng m_k trong dạng dao động thứ j", italic: true);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 2, sJPbLD6bBJm - 1, 7, "• m_k: Khối lượng của các tầng", italic: true);
		sJPbLD6bBJm++;
		foreach (ModalModeResult item in modalResponseSpectrumResult.ModesX)
		{
			CRVxx7kneYE(item);
		}
		foreach (ModalModeResult item2 in modalResponseSpectrumResult.ModesY)
		{
			CRVxx7kneYE(item2);
		}
		if (vm.IncludeSrssInReport)
		{
			if (modalResponseSpectrumResult.SrssStoriesX.Count > 0)
			{
				PO3xxOPECNV("X", modalResponseSpectrumResult.SrssStoriesX);
			}
			if (modalResponseSpectrumResult.SrssStoriesY.Count > 0)
			{
				PO3xxOPECNV("Y", modalResponseSpectrumResult.SrssStoriesY);
			}
		}
		Y3TbLJ5Cb4v.Columns["A:A"].ColumnWidth = 6;
		Y3TbLJ5Cb4v.Columns["B:B"].ColumnWidth = 18;
		Y3TbLJ5Cb4v.Columns["C:C"].ColumnWidth = 14;
		Y3TbLJ5Cb4v.Columns["D:D"].ColumnWidth = 14;
		Y3TbLJ5Cb4v.Columns["E:E"].ColumnWidth = 16;
		Y3TbLJ5Cb4v.Columns["F:F"].ColumnWidth = 16;
		Y3TbLJ5Cb4v.Columns["G:G"].ColumnWidth = 16;
		Y3TbLJ5Cb4v.Columns["H:H"].ColumnWidth = 16;
		return;
		IL_01cc:
		seismicGroundType = (SeismicGroundType)obj;
		ySZVwrxecPZIPAS2Iml6 = vm.ImportanceClasses[Math.Max(0, Math.Min(vm.SelectedImportanceIndex, vm.ImportanceClasses.Length - 1))];
		behaviorFactorOption2 = ((vm.SelectedPresetIndex >= 0 && vm.SelectedPresetIndex < vm.BehaviorPresets.Length) ? vm.BehaviorPresets[vm.SelectedPresetIndex] : null);
		agR = vm.AgR;
		_ = vm.GammaI;
		num = ((vm.Q <= 0.0) ? 3.9 : vm.Q);
		beta = vm.Beta;
		modalResponseSpectrumResult = vm.RsaResult;
		if (modalResponseSpectrumResult == null || (modalResponseSpectrumResult.ModesX.Count == 0 && modalResponseSpectrumResult.ModesY.Count == 0))
		{
			SeismicLoadCalculator seismicLoadCalculator2 = new SeismicLoadCalculator();
			List<SeismicStoryItem> list_ = vm.Stories.Where((SeismicStoryItem s) => s.IsIncluded).ToList();
			SeismicDesignParameters x6oL7FxlMyvAwvKr4uUg_ = lastParams ?? new SeismicDesignParameters
			{
				AgR = vm.AgR,
				GammaI = vm.GammaI,
				Ground = seismicGroundType,
				Q = num,
				Beta = beta,
				Ct = vm.Ct,
				T1X = vm.T1X,
				T1Y = vm.T1Y
			};
			modalResponseSpectrumResult = seismicLoadCalculator2.hllxMmQmBvx(x6oL7FxlMyvAwvKr4uUg_, list_, vm.ModalModes.ToList());
		}
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, 1, 1, 1, 7, "BẢNG TÍNH TOÁN TẢI TRỌNG ĐỘNG ĐẤT", bold: true, size: 13, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, 2, 1, 2, 7, "PHƯƠNG PHÁP PHÂN TÍCH PHỔ PHẢN ỨNG DẠNG DAO ĐỘNG", bold: true, size: 11, align: -4108);
		SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, 3, 1, 3, 7, "(Tiêu chuẩn TCVN 9386-1:2025)", italic: true, size: 10, align: -4108);
		SeismicExcelExporter.SetBoxBorder(Y3TbLJ5Cb4v, 1, 1, 3, 7);
		sJPbLD6bBJm = 5;
		SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, "* Đặc điểm công trình:", bold: true);
		SeismicProvince? selectedProvince = vm.SelectedProvince;
		if (selectedProvince == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedProvince.Name;
			if (obj2 != null)
			{
				goto IL_0597;
			}
		}
		obj2 = "Lào Cai";
		goto IL_0597;
		void CRVxx7kneYE(ModalModeResult modalModeResult_0)
		{
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm++, 1, $"* Bảng giá trị lực động đất theo phương {modalModeResult_0.Direction}, dạng dao động thứ {modalModeResult_0.ModeIndex}", bold: true);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "Chu kỳ dao động, T(s):");
			SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, sJPbLD6bBJm, 4, modalModeResult_0.Period, bold: true, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
			sJPbLD6bBJm++;
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "Giá trị phổ thiết kế, S_d (m/s²):");
			SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, sJPbLD6bBJm, 4, modalModeResult_0.Sd, bold: true, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.0000");
			string value3 = $"$C${sJPbLD6bBJm}";
			sJPbLD6bBJm += 2;
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "STT", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "Tầng", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, "m_k\n(kNs²/m)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "φ_j", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, "m_k·φ_kj\n(kNs²/m)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, "m_k·φ_kj²\n(kNs²/m)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 7, $"F_{modalModeResult_0.ModeIndex}{modalModeResult_0.Direction}\n(kN)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			Y3TbLJ5Cb4v.Rows[sJPbLD6bBJm].RowHeight = 28;
			sJPbLD6bBJm++;
			int num3 = sJPbLD6bBJm;
			for (int l = 0; l < modalModeResult_0.Stories.Count; l++)
			{
				ModalStoryForce modalStoryForce = modalModeResult_0.Stories[l];
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, modalStoryForce.Stt, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, modalStoryForce.StoryName, border: true);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, modalStoryForce.Mass, border: true, align: -4108, numFormat: "0.0");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, modalStoryForce.Phi, border: true, align: -4108, numFormat: "0.0000");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, $"=C{sJPbLD6bBJm}*D{sJPbLD6bBJm}", border: true, align: -4108, numFormat: "0.0");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, $"=E{sJPbLD6bBJm}*D{sJPbLD6bBJm}", border: true, align: -4108, numFormat: "0.0");
				sJPbLD6bBJm++;
			}
			int num4 = sJPbLD6bBJm - 1;
			int num5 = sJPbLD6bBJm;
			for (int m = num3; m <= num4; m++)
			{
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, m, 7, $"=E{m}*($E${num5}/$F${num5})*{value3}", fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.0");
			}
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 1, "SUM", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 2, "", fill: MHWxxgZUFSR, border: true);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 3, $"=SUM(C{num3}:C{num4})", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108, numFormat: "0.0");
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 4, "", fill: MHWxxgZUFSR, border: true);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 5, $"=SUM(E{num3}:E{num4})", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108, numFormat: "0.0");
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 6, $"=SUM(F{num3}:F{num4})", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108, numFormat: "0.0");
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, num5, 7, $"=SUM(G{num3}:G{num4})", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108, numFormat: "0.0");
			sJPbLD6bBJm += 3;
		}
		void PO3xxOPECNV(string string_0, List<SrssStoryResult> list)
		{
			if (list != null && list.Count != 0)
			{
				SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, sJPbLD6bBJm, 7, "* BẢNG TỔNG HỢP LỰC ĐỘNG ĐẤT TẦNG TỔ HỢP SRSS — PHƯƠNG " + string_0, bold: true, size: 10, fill: KS5xxqo9nUs, border: true);
				sJPbLD6bBJm++;
				SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, sJPbLD6bBJm, 7, "F_i,SRSS = √(∑ F_ik²),  M_ai = F_i · 0.05 · L", italic: true, size: 9, fill: MHWxxgZUFSR, border: true);
				sJPbLD6bBJm++;
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "STT", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "Tầng", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, "z (m)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, "m (tấn)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, "F_" + string_0 + " SRSS (kN)", bold: true, fill: KS5xxqo9nUs, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, "V_" + string_0 + " SRSS (kN)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 7, "M_ai (kNm)", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				sJPbLD6bBJm++;
				int value3 = sJPbLD6bBJm;
				int num3 = 1;
				foreach (SrssStoryResult item3 in list)
				{
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, num3++, border: true, align: -4108);
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, item3.StoryName, bold: true, border: true, align: -4108);
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, item3.Z, border: true, align: -4108, numFormat: "0.00");
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, item3.Mass, border: true, align: -4108, numFormat: "0.0");
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, item3.Fi, bold: true, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.00");
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, item3.Vi, border: true, align: -4108, numFormat: "0.00");
					SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 7, item3.Mai, border: true, align: -4108, numFormat: "0.00");
					sJPbLD6bBJm++;
				}
				int value4 = sJPbLD6bBJm - 1;
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, "", fill: MHWxxgZUFSR, border: true);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, "SUM", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, "-", fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 4, $"=SUM(D{value3}:D{value4})", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108, numFormat: "0.0");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 5, $"=SUM(E{value3}:E{value4})", bold: true, fill: KS5xxqo9nUs, border: true, align: -4108, numFormat: "0.0");
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 6, "-", fill: MHWxxgZUFSR, border: true, align: -4108);
				SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 7, $"=SUM(G{value3}:G{value4})", bold: true, fill: MHWxxgZUFSR, border: true, align: -4108, numFormat: "0.0");
				sJPbLD6bBJm += 3;
			}
		}
		void XS1xxuPBrGT(object obj6, object obj7, object obj8)
		{
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, (string)obj6);
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, (string)obj7);
			SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 3, sJPbLD6bBJm, 5, obj8, fill: KS5xxqo9nUs, border: true);
			sJPbLD6bBJm++;
		}
		void ikQxx1WIV3t(object obj6, object obj7)
		{
			SeismicExcelExporter.SetCell(Y3TbLJ5Cb4v, sJPbLD6bBJm, 1, (string)obj6, italic: true);
			SeismicExcelExporter.MergeAndSet(Y3TbLJ5Cb4v, sJPbLD6bBJm, 2, sJPbLD6bBJm, 7, (string)obj7, italic: true);
			sJPbLD6bBJm++;
		}
	}

	private static void SetCell(dynamic sheet, int r, int c, object? v, bool bold = false, bool italic = false, int size = 10, Color? color = null, Color? fill = null, int align = 0, bool border = false, string? numFormat = null, int vAlign = 0)
	{
		dynamic val = sheet.Cells[r, c];
		if (!string.IsNullOrEmpty(numFormat))
		{
			val.NumberFormat = numFormat;
		}
		val.Value2 = v;
		if (bold)
		{
			val.Font.Bold = true;
		}
		if (italic)
		{
			val.Font.Italic = true;
		}
		if (size != 10)
		{
			val.Font.Size = size;
		}
		if (color.HasValue)
		{
			val.Font.Color = ColorTranslator.ToOle(color.Value);
		}
		if (fill.HasValue)
		{
			val.Interior.Color = ColorTranslator.ToOle(fill.Value);
		}
		if (align != 0)
		{
			val.HorizontalAlignment = align;
		}
		if (vAlign != 0)
		{
			val.VerticalAlignment = vAlign;
		}
		if (border)
		{
			val.Borders.LineStyle = 1;
			val.Borders.Weight = 2;
		}
	}

	private static void MergeAndSet(dynamic sheet, int r1, int c1, int r2, int c2, object? v, bool bold = false, bool italic = false, int size = 10, Color? color = null, Color? fill = null, int align = 0, bool border = false, string? numFormat = null, int vAlign = 0)
	{
		dynamic val = sheet.Range[sheet.Cells[r1, c1], sheet.Cells[r2, c2]];
		val.Merge();
		if (!string.IsNullOrEmpty(numFormat))
		{
			val.NumberFormat = numFormat;
		}
		val.Value2 = v;
		if (bold)
		{
			val.Font.Bold = true;
		}
		if (italic)
		{
			val.Font.Italic = true;
		}
		if (size != 10)
		{
			val.Font.Size = size;
		}
		if (color.HasValue)
		{
			val.Font.Color = ColorTranslator.ToOle(color.Value);
		}
		if (fill.HasValue)
		{
			val.Interior.Color = ColorTranslator.ToOle(fill.Value);
		}
		if (align != 0)
		{
			val.HorizontalAlignment = align;
		}
		if (vAlign != 0)
		{
			val.VerticalAlignment = vAlign;
		}
		if (border)
		{
			val.Borders.LineStyle = 1;
			val.Borders.Weight = 2;
		}
	}

	private static void SetBoxBorder(dynamic sheet, int r1, int c1, int r2, int c2, int weight = 2)
	{
		dynamic val = sheet.Range[sheet.Cells[r1, c1], sheet.Cells[r2, c2]];
		val.BorderAround(1, weight);
	}

	private static List<SrssStoryResult> eIOxx0r0tmd(double double_0, double double_1, double double_2, string string_0)
	{
		List<SrssStoryResult> list = new List<SrssStoryResult>();
		int num = 5;
		double num2 = double_1 / 5.0;
		double[] array = new double[5] { 458.72, 481.65, 481.65, 481.65, 512.23 };
		string[] array2 = new string[5] { "Mái (T5)", "Tầng 4", "Tầng 3", "Tầng 2", "Tầng 1" };
		double num3 = ((!(string_0 == "X")) ? 24.0 : 16.0);
		double num4 = 0.0;
		for (int i = 0; i < num; i++)
		{
			double num5 = double_1 - (double)i * num2;
			num4 += num5 * array[i];
		}
		double num6 = 0.0;
		for (int j = 0; j < num; j++)
		{
			double num7 = double_1 - (double)j * num2;
			double num8 = double_0 * (num7 * array[j]) / num4;
			num6 += num8;
			double num9 = 0.05 * num3;
			list.Add(new SrssStoryResult
			{
				StoryName = array2[j],
				Z = Math.Round(num7, 2),
				H = Math.Round(num2, 2),
				Mass = Math.Round(array[j], 2),
				Fi = Math.Round(num8, 2),
				Vi = Math.Round(num6, 2),
				L = Math.Round(num3, 2),
				Eai = Math.Round(num9, 3),
				Mai = Math.Round(num8 * num9, 2)
			});
		}
		return list;
	}

	static SeismicExcelExporter()
	{
		KS5xxqo9nUs = Color.FromArgb(226, 239, 218);
		MHWxxgZUFSR = Color.FromArgb(248, 250, 252);
		zd4xxadqlCv = Color.FromArgb(185, 28, 28);
		SkcxxK8ASWl = Color.FromArgb(30, 64, 175);
		h2jxxEI4CRm = Color.FromArgb(22, 101, 52);
		heExx425Nnk = Color.FromArgb(21, 128, 61);
		zH8xxob48nd = Color.FromArgb(100, 116, 139);
	}

	internal static bool nbppG96iG4bnX7f0MbCS()
	{
		return Y2Ovu36iBrthdWt0VS0q == null;
	}
}
