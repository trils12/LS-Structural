using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class CrackCheckExcelReport
{
	private class IVqrsdBXsr3sLAd8Qo1K
	{
		public double ibIBXHIiKMx;

		public double skgBXUU3pLM;

		public double CM0BXL1qlkP;

		public double eRgBXCw1X1f;

		public double CBeBXikZqJy;

		public double PkjBXep7gxq;

		public double MpTBXlLkX0i;

		public double acrc;

		private static object JhdyNfIvruRg0j39Jyvo;

		internal static bool AtnhJeIvX0fmjHImRQHs()
		{
			return JhdyNfIvruRg0j39Jyvo == null;
		}
	}

	private static object yaxe3p685tIanwiZcfMv;

	public static void Export(string filePath, BeamDesignInput input, object startItem, object midItem, object endItem)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (typeFromProgID == null)
		{
			throw new InvalidOperationException("Microsoft Excel is not installed on your system.");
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
			val3.Name = "Kiểm tra nứt";
			val3.Cells.Font.Name = "Arial";
			val3.Cells.Font.Size = 10;
			val3.Cells.VerticalAlignment = -4108;
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.LongitudinalRebarGrade);
			CrackCheckExcelReport.RenderTemplate(val3);
			CrackCheckExcelReport.FillData(val3, input, concrete, b05F6bjIu0jYBC0XB7u3, (BeamBatchItem)startItem, (BeamBatchItem)midItem, (BeamBatchItem)endItem);
			int num = ((!filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) ? 56 : 51);
			val2.SaveAs(filePath, num);
		}
		finally
		{
			CrackCheckExcelReport.CleanupExcel(val, val2);
		}
	}

	private static void RenderTemplate(dynamic sheet)
	{
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 1, 1, 1, 7, "PHỤ LỤC TÍNH TOÁN KIỂM TRA VẾT NỨT (TCVN 5574-2018)", true, 12, Color.Blue, Color.FromArgb(226, 239, 218));
		sheet.Columns[1].ColumnWidth = 2;
		sheet.Columns[2].ColumnWidth = 20;
		sheet.Columns[3].ColumnWidth = 35;
		sheet.Columns[4].ColumnWidth = 12;
		sheet.Columns[5].ColumnWidth = 15;
		sheet.Columns[6].ColumnWidth = 15;
		sheet.Columns[7].ColumnWidth = 15;
		sheet.Columns[8].ColumnWidth = 10;
		sheet.Columns[9].ColumnWidth = 15;
		sheet.Cells[2, 1].Value2 = "I.Thông số đầu vào của đoạn dầm :";
		sheet.Cells[2, 1].Font.Bold = true;
		sheet.Cells[2, 4].Value2 = "Default";
		sheet.Cells[3, 1].Value2 = "1.1. Bê tông :";
		sheet.Cells[3, 1].Font.Bold = true;
		sheet.Cells[4, 2].Value2 = "Rb =";
		sheet.Cells[4, 4].Value2 = "Mpa";
		sheet.Cells[4, 5].Value2 = "Rbt,ser =";
		sheet.Cells[4, 7].Value2 = "Mpa";
		sheet.Cells[4, 8].Value2 = "Eb =";
		sheet.Cells[5, 2].Value2 = "Rbt =";
		sheet.Cells[5, 4].Value2 = "Mpa";
		sheet.Cells[5, 5].Value2 = "Rb,ser =";
		sheet.Cells[5, 7].Value2 = "Mpa";
		sheet.Cells[5, 8].Value2 = "γb =";
		sheet.Cells[6, 1].Value2 = "1.2. Cốt thép :";
		sheet.Cells[6, 1].Font.Bold = true;
		sheet.Cells[7, 2].Value2 = "Rs =";
		sheet.Cells[7, 4].Value2 = "Mpa";
		sheet.Cells[7, 5].Value2 = "Rsc =";
		sheet.Cells[7, 7].Value2 = "Mpa";
		sheet.Cells[7, 8].Value2 = "Rsw =";
		sheet.Cells[8, 2].Value2 = "Es =";
		sheet.Cells[8, 4].Value2 = "Mpa";
		sheet.Cells[8, 5].Value2 = "γs =";
		sheet.Cells[8, 8].Value2 = "α = Es/Eb =";
		sheet.Cells[9, 1].Value2 = "1.3. Tiết diện :";
		sheet.Cells[9, 1].Font.Bold = true;
		sheet.Cells[10, 2].Value2 = "b =";
		sheet.Cells[10, 4].Value2 = "mm";
		sheet.Cells[10, 5].Value2 = "h =";
		sheet.Cells[10, 7].Value2 = "mm";
		sheet.Cells[10, 8].Value2 = "Ab = b*h =";
		sheet.Cells[11, 1].Value2 = "1.4. Bố trí cốt thép :";
		sheet.Cells[11, 1].Font.Bold = true;
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 12, 2, 12, 4, "Vị trí", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 12, 5, 12, 5, "Gối Trái", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 12, 6, 12, 6, "Nhịp", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 12, 7, 12, 7, "Gối Phải", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 13, 2, 13, 4, "Lớp trên", false, 10, Color.Blue, Color.White);
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 14, 2, 14, 4, "Lớp dưới", false, 10, Color.Blue, Color.White);
		sheet.Cells[15, 1].Value2 = "1.5. Nội lực :";
		sheet.Cells[15, 1].Font.Bold = true;
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 16, 2, 16, 4, "Moment (kN.m)", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 16, 5, 16, 5, "Gối Trái", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 16, 6, 16, 6, "Nhịp", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 16, 7, 16, 7, "Gối Phải", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 17, 2, 17, 4, "TT + HT", false, 10, Color.Blue, Color.White);
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 18, 2, 18, 4, "TT + HTDH", false, 10, Color.Blue, Color.White);
		sheet.Cells[19, 1].Value2 = "1.6. Đặc trưng của tiết diện :";
		sheet.Cells[19, 1].Font.Bold = true;
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 20, 2, 20, 4, "Đặc trưng tiết diện", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 20, 5, 20, 5, "Gối Trái", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 20, 6, 20, 6, "Nhịp", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 20, 7, 20, 7, "Gối Phải", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		string[] array = new string[7] { "Diện tích thép chịu kéo As (mm2)", "Diện tích thép chịu nén As' (mm2)", "Hàm lượng cốt thép chịu kéo µs (%)", "Hàm lượng cốt thép chịu nén µs' (%)", "Trọng tâm cốt thép chịu kéo a (mm)", "Trọng tâm cốt thép chịu nén a' (mm)", "Chiều cao làm việc ho (mm)" };
		for (int i = 0; i < array.Length; i++)
		{
			CrackCheckExcelReport.SetMergeAlignColor(sheet, 21 + i, 2, 21 + i, 4, array[i], false, 10, Color.Black, Color.White);
		}
		sheet.Cells[28, 1].Value2 = "II. Kiểm tra sự hình thành vết nứt và tính toán bề rộng vết nứt :";
		sheet.Cells[28, 1].Font.Bold = true;
		sheet.Cells[29, 1].Value2 = "2.1. Ký hiệu sử dụng :";
		sheet.Cells[29, 1].Font.Bold = true;
		sheet.Cells[30, 2].Value2 = "- Các công thức và ký hiệu tuân thủ hoàn toàn theo TCVN 5574-2018 (Điều 8.2.2).";
		sheet.Cells[32, 1].Value2 = "2.2. Kết quả tính toán :";
		sheet.Cells[32, 1].Font.Bold = true;
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 33, 2, 33, 4, "Thông số", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 33, 5, 33, 5, "Gối Trái", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 33, 6, 33, 6, "Nhịp", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 33, 7, 33, 7, "Gối Phải", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 33, 8, 33, 8, "Đơn vị", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 33, 9, 33, 9, "TCVN 5574:2018", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		string[] array2 = new string[19]
		{
			"Ared = Ab + αAs + αAs' =", "St,red = Ab*h/2 + αAs*a + αAs'*ho =", "yc = St,red / Ared =", "I = b*h^3/12 + Ab*(h/2 - yc)^2 =", "Is = As*(yc - a)^2 =", "Is' = As'*(ho - yc)^2 =", "Ired = I + Is + Is' =", "Wred = Ired / yc =", "Wpl = 1.3 * Wred =", "Mcrc = Wpl * Rbt,ser =",
			"M > Mcrc (CRACK/NO-CRACK)", "αs1 = Es/Eb,red = ", "yc1 (Neutral Axis) = ", "Is = As*(ho - yc1)^2 =", "Is' = As'*(yc1 - a')^2 =", "Ired1 = I + Is + Is' = ", "Abt = b * min(max(2a, yt), 0.5h) = ", "ds (Đường kính danh nghĩa) = ", "ls = 0.5 * (ds / μs) = "
		};
		for (int j = 0; j < array2.Length; j++)
		{
			int num = 34 + j;
			CrackCheckExcelReport.SetMergeAlignColor(sheet, num, 2, num, 4, array2[j], false, 10, Color.Black, Color.White);
		}
		string[] array3 = new string[19]
		{
			"", "", "", "", "", "", "", "", "", "(CT 158)",
			"Mục 8.2.2.1", "(CT 168)", "(CT 196)", "", "", "(CT 193)", "Mục 8.2.2.4", "", "(CT 174)"
		};
		for (int k = 0; k < array3.Length; k++)
		{
			if (!string.IsNullOrEmpty(array3[k]))
			{
				sheet.Cells[34 + k, 9].Value2 = array3[k];
			}
		}
		sheet.Cells[34, 8].Value2 = "mm2";
		sheet.Cells[35, 8].Value2 = "mm3";
		sheet.Cells[36, 8].Value2 = "mm";
		sheet.Cells[37, 8].Value2 = "mm4";
		sheet.Cells[38, 8].Value2 = "mm4";
		sheet.Cells[39, 8].Value2 = "mm4";
		sheet.Cells[40, 8].Value2 = "mm4";
		sheet.Cells[41, 8].Value2 = "mm3";
		sheet.Cells[42, 8].Value2 = "mm3";
		sheet.Cells[43, 8].Value2 = "kN.m";
		sheet.Cells[46, 8].Value2 = "mm";
		sheet.Cells[47, 8].Value2 = "mm4";
		sheet.Cells[48, 8].Value2 = "mm4";
		sheet.Cells[49, 8].Value2 = "mm4";
		sheet.Cells[50, 8].Value2 = "mm2";
		sheet.Cells[51, 8].Value2 = "mm";
		sheet.Cells[52, 8].Value2 = "mm";
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 53, 2, 53, 4, "Tính acrc1", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		string[] array4 = new string[6] { "σs = M*(ho - yc1)*αs1 / Ired1 = ", "ψs = 1 - 0.8 M_crc / M = ", "φ1 = ", "φ2 = ", "φ3 = ", "acrc_1 = φ1*φ2*φ3*ψs*(σs/Es)*ls = " };
		for (int l = 0; l < array4.Length; l++)
		{
			CrackCheckExcelReport.SetMergeAlignColor(sheet, 54 + l, 2, 54 + l, 4, array4[l], false, 10, Color.Black, Color.White);
		}
		sheet.Cells[54, 8].Value2 = "MPa";
		sheet.Cells[59, 8].Value2 = "mm";
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 60, 2, 60, 4, "Tính acrc2", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		string[] array5 = new string[6] { "σs = M*(ho - yc1)*αs1 / Ired1 = ", "ψs = 1 - 0.8 M_crc / M = ", "φ1 = ", "φ2 = ", "φ3 = ", "acrc_2 = φ1*φ2*φ3*ψs*(σs/Es)*ls = " };
		for (int m = 0; m < array5.Length; m++)
		{
			CrackCheckExcelReport.SetMergeAlignColor(sheet, 61 + m, 2, 61 + m, 4, array5[m], false, 10, Color.Black, Color.White);
		}
		sheet.Cells[61, 8].Value2 = "MPa";
		sheet.Cells[66, 8].Value2 = "mm";
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 67, 2, 67, 4, "Tính acrc3", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		string[] array6 = new string[6] { "σs = M*(ho - yc1)*αs1 / Ired1 = ", "ψs = 1 - 0.8 M_crc / M = ", "φ1 = ", "φ2 = ", "φ3 = ", "acrc_3 = φ1*φ2*φ3*ψs*(σs/Es)*ls = " };
		for (int n = 0; n < array6.Length; n++)
		{
			CrackCheckExcelReport.SetMergeAlignColor(sheet, 68 + n, 2, 68 + n, 4, array6[n], false, 10, Color.Black, Color.White);
		}
		sheet.Cells[68, 8].Value2 = "MPa";
		sheet.Cells[73, 8].Value2 = "mm";
		string[] array7 = new string[6] { "(CT 167)", "(CT 176)", "Mục 8.2.2.3.1", "Mục 8.2.2.3.1", "Mục 8.2.2.3.1", "(CT 166)" };
		for (int num2 = 0; num2 < array7.Length; num2++)
		{
			sheet.Cells[54 + num2, 9].Value2 = array7[num2];
			sheet.Cells[61 + num2, 9].Value2 = array7[num2];
			sheet.Cells[68 + num2, 9].Value2 = array7[num2];
		}
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 74, 2, 74, 4, "Chiều rộng vết nứt", true, 10, Color.Black, Color.FromArgb(226, 239, 218));
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 75, 2, 75, 4, "acrc_nh = acrc_1 + acrc_2 - acrc_3 = ", false, 10, Color.Black, Color.White);
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 76, 2, 76, 4, "acrc_dh = acrc_1 = ", false, 10, Color.Black, Color.White);
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 77, 2, 77, 4, "[acrc_nh] (giới hạn) = ", false, 10, Color.Black, Color.White);
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 78, 2, 78, 4, "[acrc_dh] (giới hạn) = ", false, 10, Color.Black, Color.White);
		CrackCheckExcelReport.SetMergeAlignColor(sheet, 79, 2, 79, 4, "Kết luận", true, 10, Color.Black, Color.White);
		sheet.Cells[75, 8].Value2 = "mm";
		sheet.Cells[76, 8].Value2 = "mm";
		sheet.Cells[77, 8].Value2 = "mm";
		sheet.Cells[78, 8].Value2 = "mm";
		CrackCheckExcelReport.FormatBorders(sheet);
	}

	private static void FormatBorders(dynamic sheet)
	{
		string[] array = new string[4] { "B12:G14", "B16:G18", "B20:G27", "B33:I79" };
		foreach (string text in array)
		{
			dynamic val = sheet.Range[text];
			val.Borders.LineStyle = 1;
			val.Borders.Weight = 2;
		}
	}

	private static void FillData(dynamic sheet, BeamDesignInput input, ConcreteProperties concrete, RebarProperties rebarMain, BeamBatchItem startItem, BeamBatchItem midItem, BeamBatchItem endItem)
	{
		sheet.Cells[3, 3].Value2 = input.ConcreteGrade.ToString().Replace("_", ".");
		sheet.Cells[4, 3].Value2 = concrete.Rb;
		sheet.Cells[4, 6].Value2 = concrete.RbtSer;
		sheet.Cells[4, 9].Value2 = concrete.Eb;
		sheet.Cells[5, 3].Value2 = concrete.Rbt;
		sheet.Cells[5, 6].Value2 = "-";
		sheet.Cells[5, 9].Value2 = concrete.GammaB2;
		sheet.Cells[6, 3].Value2 = input.LongitudinalRebarGrade.ToString();
		sheet.Cells[7, 3].Value2 = rebarMain.Rs;
		sheet.Cells[7, 6].Value2 = rebarMain.Rsc;
		sheet.Cells[7, 9].Value2 = rebarMain.Rsw;
		sheet.Cells[8, 3].Value2 = rebarMain.Es;
		sheet.Cells[8, 6].Value2 = 1.0;
		double value = rebarMain.Es / concrete.Eb;
		sheet.Cells[8, 9].Value2 = Math.Round(value, 2);
		sheet.Cells[10, 3].Value2 = startItem?.b ?? 0.0;
		sheet.Cells[10, 6].Value2 = startItem?.h ?? 0.0;
		sheet.Cells[10, 9].Value2 = (startItem?.b ?? 0.0) * (startItem?.h ?? 0.0);
		dynamic val = sheet.Cells[13, 5];
		object obj;
		if (startItem == null)
		{
			obj = null;
		}
		else
		{
			obj = startItem.RebarProvidedTop;
			if (obj != null)
			{
				goto IL_0dad;
			}
		}
		obj = "-";
		goto IL_0dad;
		IL_10ce:
		dynamic val2;
		object obj2;
		val2.Value2 = (string)obj2;
		dynamic val3 = sheet.Cells[14, 7];
		object obj3;
		if (endItem == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = endItem.RebarProvidedBot;
			if (obj3 != null)
			{
				goto IL_1173;
			}
		}
		obj3 = "-";
		goto IL_1173;
		IL_1020:
		dynamic val4;
		object obj4;
		val4.Value2 = (string)obj4;
		val2 = sheet.Cells[14, 6];
		if (midItem != null)
		{
			obj2 = midItem.RebarProvidedBot;
			if (obj2 != null)
			{
				goto IL_10ce;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "-";
		goto IL_10ce;
		IL_0f3b:
		dynamic val5;
		object obj5;
		val5.Value2 = (string)obj5;
		val4 = sheet.Cells[14, 5];
		if (startItem != null)
		{
			obj4 = startItem.RebarProvidedBot;
			if (obj4 != null)
			{
				goto IL_1020;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "-";
		goto IL_1020;
		IL_0e5b:
		dynamic val6;
		object obj6;
		val6.Value2 = (string)obj6;
		val5 = sheet.Cells[13, 7];
		if (endItem == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = endItem.RebarProvidedTop;
			if (obj5 != null)
			{
				goto IL_0f3b;
			}
		}
		obj5 = "-";
		goto IL_0f3b;
		IL_1173:
		val3.Value2 = (string)obj3;
		sheet.Cells[17, 5].Value2 = JPcjIDFtK8a(startItem, bool_0: true);
		sheet.Cells[17, 6].Value2 = JPcjIDFtK8a(midItem, bool_0: false);
		sheet.Cells[17, 7].Value2 = JPcjIDFtK8a(endItem, bool_0: true);
		sheet.Cells[18, 5].Value2 = teujIbALKSV(startItem, bool_0: true);
		sheet.Cells[18, 6].Value2 = teujIbALKSV(midItem, bool_0: false);
		sheet.Cells[18, 7].Value2 = teujIbALKSV(endItem, bool_0: true);
		CrackCheckExcelReport.ComputeSection(sheet, 5, input, concrete, rebarMain, startItem, true);
		CrackCheckExcelReport.ComputeSection(sheet, 6, input, concrete, rebarMain, midItem, false);
		CrackCheckExcelReport.ComputeSection(sheet, 7, input, concrete, rebarMain, endItem, true);
		return;
		IL_0dad:
		val.Value2 = (string)obj;
		val6 = sheet.Cells[13, 6];
		if (midItem != null)
		{
			obj6 = midItem.RebarProvidedTop;
			if (obj6 != null)
			{
				goto IL_0e5b;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "-";
		goto IL_0e5b;
	}

	private static void ComputeSection(dynamic sheet, int col, BeamDesignInput input, ConcreteProperties concrete, RebarProperties rebarMain, BeamBatchItem item, bool isSupport)
	{
		if (item == null)
		{
			return;
		}
		double b = item.b;
		double h = item.h;
		double num = b * h;
		double num2 = rebarMain.Es / concrete.Eb;
		double num3 = ((!isSupport) ? item.AsProvidedBotArea : item.AsProvidedTopArea) * 100.0;
		double num4 = ((!isSupport) ? item.AsProvidedTopArea : item.AsProvidedBotArea) * 100.0;
		double num5 = ((!isSupport) ? item.ACalcBot : item.ACalcTop);
		double num6 = (isSupport ? item.ACalcBot : item.ACalcTop);
		double num7 = h - num5;
		sheet.Cells[21, col].Value2 = Math.Round(num3, 0);
		sheet.Cells[22, col].Value2 = Math.Round(num4, 0);
		sheet.Cells[23, col].Value2 = Math.Round(num3 / (b * num7) * 100.0, 2);
		sheet.Cells[24, col].Value2 = Math.Round(num4 / (b * num7) * 100.0, 2);
		sheet.Cells[25, col].Value2 = Math.Round(num5, 0);
		sheet.Cells[26, col].Value2 = Math.Round(num6, 0);
		sheet.Cells[27, col].Value2 = Math.Round(num7, 0);
		double num8 = num + num2 * num3 + num2 * num4;
		double num9 = num * h / 2.0 + num2 * num3 * num5 + num2 * num4 * num7;
		double num10 = num9 / num8;
		double num11 = b * Math.Pow(h, 3.0) / 12.0 + num * Math.Pow(h / 2.0 - num10, 2.0);
		double num12 = num3 * Math.Pow(num10 - num5, 2.0);
		double num13 = num4 * Math.Pow(num7 - num10, 2.0);
		double num14 = num11 + num2 * num12 + num2 * num13;
		double num15 = num14 / num10;
		double num16 = 1.3 * num15;
		double num17 = num16 * concrete.RbtSer / 1000000.0;
		if (isSupport)
		{
			Math.Abs(item.MomentTop);
		}
		else
		{
			Math.Abs(item.MomentBot);
		}
		double num18 = ((!isSupport) ? Math.Abs(item.MomentServiceSBot) : Math.Abs(item.MomentServiceSTop));
		double double_ = ((!isSupport) ? Math.Abs(item.MomentServiceLBot) : Math.Abs(item.MomentServiceLTop));
		bool flag = num18 > num17;
		sheet.Cells[34, col].Value2 = Math.Round(num8, 0);
		sheet.Cells[35, col].Value2 = Math.Round(num9, 0);
		sheet.Cells[36, col].Value2 = Math.Round(num10, 0);
		sheet.Cells[37, col].Value2 = num11.ToString("E2");
		sheet.Cells[38, col].Value2 = num12.ToString("E2");
		sheet.Cells[39, col].Value2 = num13.ToString("E2");
		sheet.Cells[40, col].Value2 = num14.ToString("E2");
		sheet.Cells[41, col].Value2 = Math.Round(num15, 0);
		sheet.Cells[42, col].Value2 = Math.Round(num16, 0);
		sheet.Cells[43, col].Value2 = Math.Round(num17, 2);
		dynamic val = sheet.Cells[44, col];
		if (flag)
		{
			val.Value2 = "CRACK";
			val.Font.Color = ColorTranslator.ToOle(Color.Red);
			val.Font.Bold = true;
		}
		else
		{
			val.Value2 = "NO-CRACK";
			val.Font.Color = ColorTranslator.ToOle(Color.Green);
			val.Font.Bold = true;
		}
		double double_2 = concrete.Rbn / 0.0015;
		double double_3 = concrete.Rbn / 0.0015;
		double num19 = 22.0;
		string text = ((!isSupport) ? item.RebarProvidedBot : item.RebarProvidedTop);
		if (!string.IsNullOrEmpty(text) && text.Contains("d"))
		{
			string[] array = text.ToLower().Split('+');
			if (array.Length != 0 && array[0].Contains("d"))
			{
				int.TryParse(array[0].Split('d')[1], out var result);
				if (result > 0)
				{
					num19 = result;
				}
			}
		}
		double double_4 = ((input.LongitudinalRebarGrade == RebarGrade.CB240T) ? 0.8 : 0.5);
		double num20 = EAajIJsTLM3(b, h, num5, num3, num19);
		IVqrsdBXsr3sLAd8Qo1K vqrsdBXsr3sLAd8Qo1K = x38jIPOi50Y(double_, num17, rebarMain.Es, double_3, num3, num4, num5, num6, b, num7, 1.4, double_4, 1.0, num20);
		IVqrsdBXsr3sLAd8Qo1K vqrsdBXsr3sLAd8Qo1K2 = x38jIPOi50Y(num18, num17, rebarMain.Es, double_2, num3, num4, num5, num6, b, num7, 1.0, double_4, 1.0, num20);
		IVqrsdBXsr3sLAd8Qo1K vqrsdBXsr3sLAd8Qo1K3 = x38jIPOi50Y(double_, num17, rebarMain.Es, double_2, num3, num4, num5, num6, b, num7, 1.0, double_4, 1.0, num20);
		sheet.Cells[45, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K.ibIBXHIiKMx, 1);
		sheet.Cells[46, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K.skgBXUU3pLM, 0);
		sheet.Cells[47, col].Value2 = vqrsdBXsr3sLAd8Qo1K.CM0BXL1qlkP.ToString("E2");
		sheet.Cells[48, col].Value2 = vqrsdBXsr3sLAd8Qo1K.eRgBXCw1X1f.ToString("E2");
		sheet.Cells[49, col].Value2 = vqrsdBXsr3sLAd8Qo1K.CBeBXikZqJy.ToString("E2");
		double value = b * 0.5 * h;
		sheet.Cells[50, col].Value2 = Math.Round(value, 0);
		sheet.Cells[51, col].Value2 = Math.Round(num19, 0);
		sheet.Cells[52, col].Value2 = Math.Round(num20, 0);
		sheet.Cells[54, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K.PkjBXep7gxq, 0);
		sheet.Cells[55, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i, 2);
		sheet.Cells[56, col].Value2 = "1.4";
		sheet.Cells[57, col].Value2 = double_4.ToString("F1");
		sheet.Cells[58, col].Value2 = "1.0";
		sheet.Cells[59, col].Value2 = ((!flag) ? "-" : Math.Round(vqrsdBXsr3sLAd8Qo1K.acrc, 3).ToString());
		sheet.Cells[61, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K2.PkjBXep7gxq, 0);
		sheet.Cells[62, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K2.MpTBXlLkX0i, 2);
		sheet.Cells[63, col].Value2 = "1.0";
		sheet.Cells[64, col].Value2 = double_4.ToString("F1");
		sheet.Cells[65, col].Value2 = "1.0";
		sheet.Cells[66, col].Value2 = (flag ? Math.Round(vqrsdBXsr3sLAd8Qo1K2.acrc, 3).ToString() : "-");
		sheet.Cells[68, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K3.PkjBXep7gxq, 0);
		sheet.Cells[69, col].Value2 = Math.Round(vqrsdBXsr3sLAd8Qo1K3.MpTBXlLkX0i, 2);
		sheet.Cells[70, col].Value2 = "1.0";
		sheet.Cells[71, col].Value2 = double_4.ToString("F1");
		sheet.Cells[72, col].Value2 = "1.0";
		sheet.Cells[73, col].Value2 = (flag ? Math.Round(vqrsdBXsr3sLAd8Qo1K3.acrc, 3).ToString() : "-");
		double num21 = vqrsdBXsr3sLAd8Qo1K.acrc + vqrsdBXsr3sLAd8Qo1K2.acrc - vqrsdBXsr3sLAd8Qo1K3.acrc;
		double acrc = vqrsdBXsr3sLAd8Qo1K.acrc;
		sheet.Cells[75, col].Value2 = (flag ? Math.Round(num21, 3).ToString() : "-");
		sheet.Cells[76, col].Value2 = (flag ? Math.Round(acrc, 3).ToString() : "-");
		sheet.Cells[77, col].Value2 = input.CrackLimitShort;
		sheet.Cells[78, col].Value2 = input.CrackLimitLong;
		if (flag)
		{
			bool flag2 = !(num21 > input.CrackLimitShort) && acrc <= input.CrackLimitLong;
			sheet.Cells[79, col].Value2 = (flag2 ? "OK" : "NG");
			sheet.Cells[79, col].Font.Color = ((!flag2) ? ColorTranslator.ToOle(Color.Red) : ColorTranslator.ToOle(Color.Green));
			sheet.Cells[79, col].Font.Bold = true;
		}
		else
		{
			sheet.Cells[79, col].Value2 = "OK";
			sheet.Cells[79, col].Font.Color = ColorTranslator.ToOle(Color.Green);
			sheet.Cells[79, col].Font.Bold = true;
		}
	}

	private static IVqrsdBXsr3sLAd8Qo1K x38jIPOi50Y(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13)
	{
		IVqrsdBXsr3sLAd8Qo1K vqrsdBXsr3sLAd8Qo1K = new IVqrsdBXsr3sLAd8Qo1K();
		if (!(double_0 > double_1) || !(double_0 > 0.0))
		{
			return vqrsdBXsr3sLAd8Qo1K;
		}
		vqrsdBXsr3sLAd8Qo1K.ibIBXHIiKMx = double_2 / double_3;
		vqrsdBXsr3sLAd8Qo1K.skgBXUU3pLM = kNmjIR65xq8(double_8, vqrsdBXsr3sLAd8Qo1K.ibIBXHIiKMx, double_4, double_5, double_9, double_7);
		vqrsdBXsr3sLAd8Qo1K.CM0BXL1qlkP = double_4 * Math.Pow(double_9 - vqrsdBXsr3sLAd8Qo1K.skgBXUU3pLM, 2.0);
		vqrsdBXsr3sLAd8Qo1K.eRgBXCw1X1f = double_5 * Math.Pow(vqrsdBXsr3sLAd8Qo1K.skgBXUU3pLM - double_7, 2.0);
		double num = double_8 * Math.Pow(vqrsdBXsr3sLAd8Qo1K.skgBXUU3pLM, 3.0) / 3.0;
		vqrsdBXsr3sLAd8Qo1K.CBeBXikZqJy = num + vqrsdBXsr3sLAd8Qo1K.CM0BXL1qlkP * vqrsdBXsr3sLAd8Qo1K.ibIBXHIiKMx + vqrsdBXsr3sLAd8Qo1K.eRgBXCw1X1f * vqrsdBXsr3sLAd8Qo1K.ibIBXHIiKMx;
		vqrsdBXsr3sLAd8Qo1K.PkjBXep7gxq = double_0 * 1000000.0 * (double_9 - vqrsdBXsr3sLAd8Qo1K.skgBXUU3pLM) * vqrsdBXsr3sLAd8Qo1K.ibIBXHIiKMx / vqrsdBXsr3sLAd8Qo1K.CBeBXikZqJy;
		vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i = 1.0 - 0.8 * double_1 / double_0;
		if (vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i < 0.2)
		{
			vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i = 0.2;
		}
		if (vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i > 1.0)
		{
			vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i = 1.0;
		}
		vqrsdBXsr3sLAd8Qo1K.acrc = double_10 * double_11 * double_12 * vqrsdBXsr3sLAd8Qo1K.MpTBXlLkX0i * (vqrsdBXsr3sLAd8Qo1K.PkjBXep7gxq / double_2) * double_13;
		return vqrsdBXsr3sLAd8Qo1K;
	}

	private static double kNmjIR65xq8(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = 2.0 * double_1 * (double_2 + double_3) / double_0;
		double num2 = -2.0 * double_1 * (double_2 * double_4 + double_3 * double_5) / double_0;
		double num3 = num * num - 4.0 * num2;
		if (num3 >= 0.0)
		{
			double num4 = (0.0 - num + Math.Sqrt(num3)) / 2.0;
			if (!(num4 >= 0.0))
			{
				num4 = 0.0;
			}
			if (!(num4 <= double_4))
			{
				num4 = double_4;
			}
			return num4;
		}
		return 0.0;
	}

	private static double EAajIJsTLM3(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double num = double_0 * 0.5 * double_1;
		double val = 0.5 * num * double_4 / double_3;
		val = Math.Max(10.0 * double_4, Math.Min(val, 40.0 * double_4));
		return Math.Max(100.0, Math.Min(val, 400.0));
	}

	private static void SetMergeAlignColor(dynamic sheet, int r1, int c1, int r2, int c2, object text, bool bold, int fontSize, Color fontCol, Color bgCol)
	{
		dynamic val = sheet.Range[sheet.Cells[r1, c1], sheet.Cells[r2, c2]];
		val.Merge();
		val.Value2 = (string)text;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		val.Font.Bold = bold;
		val.Font.Size = fontSize;
		val.Font.Color = ColorTranslator.ToOle(fontCol);
		if (bgCol != Color.White)
		{
			val.Interior.Color = ColorTranslator.ToOle(bgCol);
		}
	}

	private static void CleanupExcel(dynamic excelApp, dynamic workbook)
	{
		if (workbook != null)
		{
			workbook.Close(false);
			Marshal.ReleaseComObject(workbook);
		}
		if (excelApp != null)
		{
			excelApp.Quit();
			Marshal.ReleaseComObject(excelApp);
		}
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	[CompilerGenerated]
	internal static double JPcjIDFtK8a(BeamBatchItem beamBatchItem_0, bool bool_0)
	{
		if (beamBatchItem_0 == null)
		{
			return 0.0;
		}
		return Math.Round((!bool_0) ? Math.Abs(beamBatchItem_0.MomentServiceSBot) : Math.Abs(beamBatchItem_0.MomentServiceSTop), 2);
	}

	[CompilerGenerated]
	internal static double teujIbALKSV(BeamBatchItem beamBatchItem_0, bool bool_0)
	{
		if (beamBatchItem_0 != null)
		{
			return Math.Round((!bool_0) ? Math.Abs(beamBatchItem_0.MomentServiceLBot) : Math.Abs(beamBatchItem_0.MomentServiceLTop), 2);
		}
		return 0.0;
	}

	internal static bool mOpUB268unqivvUcR5Mu()
	{
		return yaxe3p685tIanwiZcfMv == null;
	}
}
