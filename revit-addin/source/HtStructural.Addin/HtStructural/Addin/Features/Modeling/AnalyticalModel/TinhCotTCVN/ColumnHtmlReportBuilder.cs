using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class ColumnHtmlReportBuilder
{
	internal static object RYFBeS6DtmoBRFVFIjOK;

	private static string gkZmZCQ6I6c(double double_0)
	{
		return double_0.ToString("0.###", CultureInfo.InvariantCulture);
	}

	public static void w5WmZiCQov4(string string_0, string string_1, RectColumnSection rectColumnSection_0, List<ColumnCheckResult> list_0, bool bool_0 = true)
	{
		JudmZeLnTg9(string_0, string_1, rectColumnSection_0, list_0, bool_0, null);
	}

	public static void JudmZeLnTg9(string string_0, string string_1, RectColumnSection rectColumnSection_0, List<ColumnCheckResult> list_0, bool bool_0, Dictionary<string, string> dictionary_0)
	{
		List<IGrouping<string, ColumnCheckResult>> list = (from r in list_0
			group r by string.IsNullOrEmpty(r.Group) ? r.Label : r.Group).OrderBy((IGrouping<string, ColumnCheckResult> g) => g.Key, new TinhCotTCVNNaturalStringComparer()).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>Thuyết Minh Tính Toán Cột</title>");
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; font-size: 13.5px; color: #1e293b; line-height: 1.5; margin: 0; padding: 20px; background-color: #f8fafc; }");
		stringBuilder.AppendLine(".container { width: 96%; max-width: 1550px; margin: 0 auto; background: #fff; padding: 30px; box-shadow: 0 4px 12px rgba(0,0,0,0.06); border-radius: 8px; }");
		stringBuilder.AppendLine("h1 { text-align: center; color: #2c3e50; font-size: 24px; text-transform: uppercase; margin-bottom: 15px; }");
		stringBuilder.AppendLine("h2 { color: #00838f; font-size: 18px; border-bottom: 2px solid #0097a7; padding-bottom: 5px; margin-top: 30px; }");
		stringBuilder.AppendLine("h3 { color: #34495e; font-size: 16px; margin-top: 20px; margin-bottom: 10px; }");
		stringBuilder.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 10px; margin-bottom: 20px; font-size: 12.5px; table-layout: auto; }");
		stringBuilder.AppendLine("th, td { border: 1px solid #cbd5e1; padding: 8px 10px; text-align: center; }");
		stringBuilder.AppendLine("th { background-color: #e2e8f0; color: #1e293b; font-weight: bold; }");
		stringBuilder.AppendLine("tr:nth-child(even) { background-color: #f8fafc; }");
		stringBuilder.AppendLine(".info-table th { background-color: #ecf0f1; color: #333; text-align: left; width: 40%; }");
		stringBuilder.AppendLine(".info-table td { text-align: left; }");
		stringBuilder.AppendLine(".highlight { color: #e74c3c; font-weight: bold; }");
		stringBuilder.AppendLine(".pass { color: #27ae60; font-weight: bold; }");
		stringBuilder.AppendLine(".fail { color: #e74c3c; font-weight: bold; }");
		stringBuilder.AppendLine(".chart-container { display: flex; justify-content: space-between; gap: 20px; margin-bottom: 20px; }");
		stringBuilder.AppendLine(".chart-box { width: 48%; border: 1px solid #ecf0f1; padding: 10px; border-radius: 4px; text-align: center; }");
		stringBuilder.AppendLine(".chart-title { font-weight: bold; margin-bottom: 10px; color: #2c3e50; }");
		stringBuilder.AppendLine(".overview-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(460px, 1fr)); gap: 16px; margin: 15px 0 25px 0; }");
		stringBuilder.AppendLine(".overview-card { border: 1px solid #cbd5e1; border-radius: 6px; padding: 10px; background: #ffffff; text-align: center; }");
		stringBuilder.AppendLine(".overview-card img { max-width: 100%; height: auto; border: 1px solid #e2e8f0; border-radius: 4px; }");
		stringBuilder.AppendLine(".overview-cap { font-weight: 600; color: #334155; margin-top: 8px; font-size: 12.5px; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>PHỤ LỤC TÍNH TOÁN CỘT (TCVN 5574:2018)</h1>");
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
			handler.AppendLiteral("<p style=\"text-align:center;color:#64748b;margin-top:-6px;\">Mô hình: <strong>");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(string_1));
			handler.AppendLiteral("</strong></p>");
			stringBuilder3.AppendLine(ref handler);
		}
		if (dictionary_0 != null && dictionary_0.Count > 0)
		{
			stringBuilder.AppendLine("<h2>0. HÌNH ẢNH SƠ ĐỒ BỐ TRÍ &amp; MÔ HÌNH TỔNG THỂ</h2>");
			stringBuilder.AppendLine("<div class=\"overview-grid\">");
			foreach (KeyValuePair<string, string> item in dictionary_0)
			{
				if (!string.IsNullOrWhiteSpace(item.Value))
				{
					stringBuilder.AppendLine("<div class=\"overview-card\">");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
					handler.AppendLiteral("<img src=\"data:image/png;base64,");
					handler.AppendFormatted(item.Value);
					handler.AppendLiteral("\" alt=\"");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.Key));
					handler.AppendLiteral("\" />");
					stringBuilder4.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
					handler.AppendLiteral("<div class=\"overview-cap\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.Key));
					handler.AppendLiteral("</div>");
					stringBuilder5.AppendLine(ref handler);
					stringBuilder.AppendLine("</div>");
				}
			}
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("<h2>1. BẢNG TỔNG HỢP KẾT QUẢ KIỂM TRA</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Cột / Nhóm</th><th>Tầng</th><th>Tiết diện</th><th>H (mm)</th><th>Thép</th><th>μ (%)</th><th>Combo nguy hiểm</th><th>Nz (kN)</th><th>Mx (kNm)</th><th>My (kNm)</th><th>Mx* (kNm)</th><th>My* (kNm)</th><th>Mxy* (kNm)</th><th>θ (°)</th><th>FS</th><th>Kết quả<br/>N–Mx–My</th></tr>");
		List<ColumnCheckResult> list2 = new List<ColumnCheckResult>();
		foreach (IGrouping<string, ColumnCheckResult> item2 in list)
		{
			foreach (IGrouping<string, ColumnCheckResult> item3 in (from r in item2
				group r by r.Story into g
				orderby g.First().ZBase descending
				select g).ToList())
			{
				list2.Add(item3.OrderBy((ColumnCheckResult r) => r.FS).First());
			}
		}
		List<ColumnCheckResult> list3 = list2.OrderBy((ColumnCheckResult x) => string.IsNullOrEmpty(x.Group) ? x.Label : x.Group, new TinhCotTCVNNaturalStringComparer()).ThenByDescending((ColumnCheckResult x) => x.ZBase).ToList();
		int count = list3.Count;
		int[] array = new int[count];
		for (int num = 0; num < count; num++)
		{
			if (array[num] == 0)
			{
				string text = (string.IsNullOrEmpty(list3[num].Group) ? list3[num].Label : list3[num].Group);
				int num2 = 1;
				for (int num3 = num + 1; num3 < count && (string.IsNullOrEmpty(list3[num3].Group) ? list3[num3].Label : list3[num3].Group) == text; num3++)
				{
					num2++;
				}
				array[num] = num2;
				for (int num4 = num + 1; num4 < num + num2; num4++)
				{
					array[num4] = -1;
				}
			}
		}
		for (int num5 = 0; num5 < count; num5++)
		{
			ColumnCheckResult columnCheckResult = list3[num5];
			string text2 = ((!columnCheckResult.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT");
			if (!string.IsNullOrEmpty(columnCheckResult.CalculationIssue))
			{
				text2 += "<br/>(xem chi tiết)";
			}
			string value = ((!columnCheckResult.IsPass) ? "fail" : "pass");
			int value2 = 2 * (columnCheckResult.Nx + columnCheckResult.Ny - 2);
			stringBuilder.AppendLine("<tr>");
			StringBuilder stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler;
			if (array[num5] > 0)
			{
				string text3 = (string.IsNullOrEmpty(columnCheckResult.Group) ? columnCheckResult.Label : columnCheckResult.Group);
				string text4 = ReportHtmlHelper.VtCm6pDU8Db(text3);
				if (!string.IsNullOrEmpty(columnCheckResult.Label) && columnCheckResult.Label != text3)
				{
					text4 = text4 + "<br/><span style=\"font-size: 11px; font-weight: normal; color: #64748b;\">" + ReportHtmlHelper.VtCm6pDU8Db(columnCheckResult.Label) + "</span>";
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(96, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array[num5]);
				handler.AppendLiteral("\" style=\"vertical-align: middle; background-color: #ecf0f1;\"><strong>");
				handler.AppendFormatted(text4);
				handler.AppendLiteral("</strong></td>");
				stringBuilder6.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(columnCheckResult.Story));
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.SectionDisplay);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.HeightDisplay);
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 4, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("d");
			handler.AppendFormatted(columnCheckResult.BarDiameter);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.SteelRatio, "F2");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(columnCheckResult.Combo));
			handler.AppendLiteral("</td>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.Nz, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.Mx_orig, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.My_orig, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.Mx_star, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.My_star, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.Mxy_star, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 5, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.Theta, "F1");
			handler.AppendLiteral("</td><td class=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(columnCheckResult.FS, "F2");
			handler.AppendLiteral("</td><td class=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(text2);
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<div style=\"page-break-before: always;\"></div>");
		stringBuilder.AppendLine("<h2>2. CHI TIẾT TÍNH TOÁN TỪNG CẤU KIỆN</h2>");
		foreach (IGrouping<string, ColumnCheckResult> item4 in list)
		{
			string key = item4.Key;
			string value3 = ReportHtmlHelper.VtCm6pDU8Db(key);
			List<IGrouping<string, ColumnCheckResult>> list4 = (from r in item4
				group r by r.Story into g
				orderby g.First().ZBase descending
				select g).ToList();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(133, 2, stringBuilder2);
			handler.AppendLiteral("<h3 id=\"col_");
			handler.AppendFormatted(Uri.EscapeDataString(key ?? ""));
			handler.AppendLiteral("\" style=\"color: #e67e22; border-bottom: 1px solid #e67e22; padding-bottom: 5px; margin-top: 25px;\">CẤU KIỆN / NHÓM: ");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("</h3>");
			stringBuilder13.AppendLine(ref handler);
			foreach (IGrouping<string, ColumnCheckResult> item5 in list4)
			{
				string key2 = item5.Key;
				ColumnCheckResult columnCheckResult2 = item5.OrderBy((ColumnCheckResult r) => r.FS).First();
				List<ColumnCheckResult> list5 = item5.ToList();
				double result = 300.0;
				double result2 = 300.0;
				string[] array2 = (columnCheckResult2.SectionDisplay ?? "").Split('x');
				if (array2.Length == 2)
				{
					double.TryParse(array2[0], NumberStyles.Any, CultureInfo.InvariantCulture, out result);
					double.TryParse(array2[1], NumberStyles.Any, CultureInfo.InvariantCulture, out result2);
				}
				RectColumnSection rectColumnSection2 = new RectColumnSection
				{
					Cx = result,
					Cy = result2,
					Cover = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.Cover : columnCheckResult2.CalcCover),
					BarDiameter = columnCheckResult2.BarDiameter,
					Nx = columnCheckResult2.Nx,
					Ny = columnCheckResult2.Ny,
					ColumnHeight = columnCheckResult2.HeightDisplay,
					PsiX = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.PsiX : columnCheckResult2.CalcPsiX),
					PsiY = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.PsiY : columnCheckResult2.CalcPsiY),
					ConcreteGrade = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.ConcreteGrade : columnCheckResult2.CalcConcreteGrade),
					RebarGrade = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.RebarGrade : columnCheckResult2.CalcRebarGrade),
					StirrupGrade = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.StirrupGrade : columnCheckResult2.CalcStirrupGrade),
					GammaB = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.GammaB : columnCheckResult2.CalcGammaB),
					UseCustomPhiL = ((!columnCheckResult2.HasCalcSnapshot) ? rectColumnSection_0.UseCustomPhiL : columnCheckResult2.CalcUseCustomPhiL),
					CustomPhiLValue = rectColumnSection_0.CustomPhiLValue
				};
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(rectColumnSection2.ConcreteGrade);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rectColumnSection2.RebarGrade);
				List<InteractionCurvePoint> list_1 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
				List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
				List<InteractionCurvePoint> list_3 = ColumnCapacityCalculator.fwOmjyPP9iy(list_1, list_2, columnCheckResult2.Mx_star, columnCheckResult2.My_star, columnCheckResult2.Mxy_star);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
				handler.AppendLiteral("<h4>Tầng: ");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(key2));
				handler.AppendLiteral("</h4>");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder.AppendLine("<div style=\"display: flex; gap: 20px;\">");
				stringBuilder.AppendLine("<div style=\"width: 50%;\">");
				stringBuilder.AppendLine("<table class=\"info-table\">");
				stringBuilder.AppendLine("<tr><th colspan=\"2\">Thông số Đầu vào</th></tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Cấp độ bền Bê tông</th><td>");
				handler.AppendFormatted(rectColumnSection2.ConcreteGrade);
				handler.AppendLiteral(" (Rb = ");
				handler.AppendFormatted(concrete.Rb);
				handler.AppendLiteral(" MPa)</td></tr>");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Hệ số điều kiện làm việc γb</th><td>");
				handler.AppendFormatted(rectColumnSection2.GammaB, "F3");
				handler.AppendLiteral("</td></tr>");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Cường độ bê tông dùng tính</th><td>γb × Rb = ");
				handler.AppendFormatted(rectColumnSection2.GammaB * concrete.Rb, "F3");
				handler.AppendLiteral(" MPa</td></tr>");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Loại thép chủ</th><td>");
				handler.AppendFormatted(rectColumnSection2.RebarGrade);
				handler.AppendLiteral(" (Rs = ");
				handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs);
				handler.AppendLiteral(" MPa)</td></tr>");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Tiết diện (Cx × Cy)</th><td>");
				handler.AppendFormatted(rectColumnSection2.Cx);
				handler.AppendLiteral(" × ");
				handler.AppendFormatted(rectColumnSection2.Cy);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Mép bê tông → ngoài thép dọc (c)</th><td>");
				handler.AppendFormatted(rectColumnSection2.Cover);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Mép bê tông → tim thép dọc (a)</th><td>c + Ø/2 = ");
				handler.AppendFormatted(rectColumnSection2.Cover + rectColumnSection2.BarDiameter / 2.0);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 4, stringBuilder2);
				handler.AppendLiteral("<tr><th>Cốt thép bố trí</th><td>");
				handler.AppendFormatted(rectColumnSection2.TotalBars);
				handler.AppendLiteral("Ø");
				handler.AppendFormatted(rectColumnSection2.BarDiameter);
				handler.AppendLiteral(" (Nx=");
				handler.AppendFormatted(rectColumnSection2.Nx);
				handler.AppendLiteral(", Ny=");
				handler.AppendFormatted(rectColumnSection2.Ny);
				handler.AppendLiteral(")</td></tr>");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(73, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Diện tích/ Hàm lượng cốt thép</th><td>As = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.TotalSteelArea, 0));
				handler.AppendLiteral(" mm² (μ = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.SteelRatio, 2));
				handler.AppendLiteral("%)</td></tr>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(90, 6, stringBuilder2);
				handler.AppendLiteral("<tr><th>Chiều dài tính toán cột (L₀)</th><td>Lox = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.PsiX, 2));
				handler.AppendLiteral(" × ");
				handler.AppendFormatted(rectColumnSection2.ColumnHeight);
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.PsiX * rectColumnSection2.ColumnHeight, 0));
				handler.AppendLiteral(" mm<br/>Loy = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.PsiY, 2));
				handler.AppendLiteral(" × ");
				handler.AppendFormatted(rectColumnSection2.ColumnHeight);
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.PsiY * rectColumnSection2.ColumnHeight, 0));
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div style=\"width: 50%;\">");
				stringBuilder.AppendLine("<table class=\"info-table\">");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(97, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th colspan=\"2\">Kiểm tra Tổ hợp Nguy hiểm nhất: <span style=\"color:#2980b9\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(columnCheckResult2.Combo));
				handler.AppendLiteral("</span></th></tr>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Lực dọc (Nz)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Nz, 1));
				handler.AppendLiteral(" kN</td></tr>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment gốc (Mx / My)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Mx_orig, 1));
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(Math.Round(columnCheckResult2.My_orig, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder27.AppendLine(ref handler);
				if (columnCheckResult2.Nz <= 0.0)
				{
					stringBuilder.AppendLine("<tr><th>Uốn dọc</th><td>Không khuếch đại do lực nén: Nz ≤ 0.</td></tr>");
				}
				else
				{
					double value4 = ((!columnCheckResult2.HasCalcSnapshot) ? Math.Min(2.0, 1.0 + columnCheckResult2.RatioML_x) : columnCheckResult2.CalcPhiL_X);
					double value5 = ((!columnCheckResult2.HasCalcSnapshot) ? Math.Min(2.0, 1.0 + columnCheckResult2.RatioML_y) : columnCheckResult2.CalcPhiL_Y);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder28 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
					handler.AppendLiteral("<tr><th>Tỷ lệ dài hạn ML1/ML (x / y)</th><td>");
					handler.AppendFormatted(columnCheckResult2.RatioML_x, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(columnCheckResult2.RatioML_y, "F3");
					handler.AppendLiteral("</td></tr>");
					stringBuilder28.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder29 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
					handler.AppendLiteral("<tr><th>φL = min(2; 1 + ML1/ML) (x / y)</th><td>");
					handler.AppendFormatted(value4, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(value5, "F3");
					handler.AppendLiteral("</td></tr>");
					stringBuilder29.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder30 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
					handler.AppendLiteral("<tr><th>Lực tới hạn Ncr,x / Ncr,y</th><td>");
					handler.AppendFormatted(columnCheckResult2.Ncr_x, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(columnCheckResult2.Ncr_y, "F1");
					handler.AppendLiteral(" kN</td></tr>");
					stringBuilder30.AppendLine(ref handler);
					string value6 = ((!string.IsNullOrEmpty(columnCheckResult2.CalculationIssue)) ? "Không áp dụng — xem lý do không đạt" : $"{columnCheckResult2.Eta_y:F4} / {columnCheckResult2.Eta_x:F4}");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder31 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
					handler.AppendLiteral("<tr><th>η khuếch đại Mx / My</th><td>");
					handler.AppendFormatted(value6);
					handler.AppendLiteral("</td></tr>");
					stringBuilder31.AppendLine(ref handler);
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder32 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment quy đổi (Mx* / My*)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Mx_star, 1));
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(Math.Round(columnCheckResult2.My_star, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder32.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder33 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment tổng hợp (Mxy*)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Mxy_star, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder33.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder34 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Góc xoay (θ)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Theta, 1));
				handler.AppendLiteral("°</td></tr>");
				stringBuilder34.AppendLine(ref handler);
				string value7 = ((!columnCheckResult2.IsPass) ? "fail" : "pass");
				string value8 = ((!columnCheckResult2.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT kiểm tra N–Mx–My");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder35 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 3, stringBuilder2);
				handler.AppendLiteral("<tr><th>Hệ số An Toàn (FS)</th><td class=\"");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(Math.Round(columnCheckResult2.FS, 2));
				handler.AppendLiteral(" (");
				handler.AppendFormatted(value8);
				handler.AppendLiteral(")</td></tr>");
				stringBuilder35.AppendLine(ref handler);
				if (!string.IsNullOrEmpty(columnCheckResult2.CalculationIssue))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder36 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
					handler.AppendLiteral("<tr><th>Lý do không đạt</th><td>");
					handler.AppendFormatted(WebUtility.HtmlEncode(columnCheckResult2.CalculationIssue));
					handler.AppendLiteral("</td></tr>");
					stringBuilder36.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div class=\"chart-container\">");
				stringBuilder.AppendLine("<div class=\"chart-box\">");
				stringBuilder.AppendLine("<div class=\"chart-title\">Mặt cắt Tiết diện thép</div>");
				stringBuilder.AppendLine(o8pmZlyXubm(rectColumnSection2));
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div class=\"chart-box\">");
				stringBuilder.AppendLine("<div class=\"chart-title\">Biểu đồ Tương tác M-N</div>");
				stringBuilder.AppendLine(EQfmZMP8h1g(list_3, columnCheckResult2));
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<p><em>Bảng Chi tiết nội lực các Tổ hợp:</em></p>");
				stringBuilder.AppendLine("<table>");
				stringBuilder.AppendLine("<tr><th>Tổ hợp</th><th>Station(m)</th><th>Nz(kN)</th><th>M22(kNm)</th><th>M33(kNm)</th><th>Mx*(kNm)</th><th>My*(kNm)</th><th>Mxy*(kNm)</th><th>FS</th></tr>");
				foreach (ColumnCheckResult item6 in list5)
				{
					string value9 = ((!item6.IsPass) ? "fail" : "pass");
					stringBuilder.AppendLine("<tr>");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder37 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item6.Combo));
					handler.AppendLiteral("</td>");
					stringBuilder37.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder38 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.Station, 2).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder38.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder39 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.Nz, 1).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder39.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder40 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.Mx_orig, 1).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder40.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder41 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.My_orig, 1).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder41.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder42 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.Mx_star, 1).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder42.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder43 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.My_star, 1).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder43.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder44 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item6.Mxy_star, 1).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder44.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder45 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
					handler.AppendLiteral("<td class=\"");
					handler.AppendFormatted(value9);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(Math.Round(item6.FS, 2).ToString(CultureInfo.InvariantCulture));
					handler.AppendLiteral("</td>");
					stringBuilder45.AppendLine(ref handler);
					stringBuilder.AppendLine("</tr>");
				}
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("<br><hr><br>");
			}
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		File.WriteAllText(string_0, stringBuilder.ToString(), Encoding.UTF8);
		string directoryName = Path.GetDirectoryName(string_0);
		if (bool_0 && !string.IsNullOrEmpty(directoryName))
		{
			Process.Start("explorer.exe", directoryName);
		}
	}

	private static string o8pmZlyXubm(RectColumnSection rectColumnSection_0)
	{
		double double_ = 450.0;
		double double_2 = 300.0;
		double cx = rectColumnSection_0.Cx;
		double cy = rectColumnSection_0.Cy;
		double num = Math.Max(cx, cy) / 2.0 * 1.15;
		double MkQvD2Eu4q2 = 220.0 / (2.0 * num);
		double NWMvD0Yg9QD = 225.0;
		double EJkvDfXNpSg = 150.0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_));
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_2));
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num2 = E1DmZxAwuBi(0.0);
		double num3 = M3hmZ9ng9H2(0.0);
		double double_3 = M3hmZ9ng9H2(0.0 - num);
		double double_4 = M3hmZ9ng9H2(num);
		double double_5 = E1DmZxAwuBi(0.0 - num);
		double double_6 = E1DmZxAwuBi(num);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_3));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_4));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2));
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.2\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num3));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_5));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num3));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_6));
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.2\" />");
		stringBuilder5.AppendLine(ref handler);
		double num4 = 100.0;
		if (!(num <= 300.0))
		{
			num4 = 200.0;
		}
		if (!(num <= 600.0))
		{
			num4 = 500.0;
		}
		if (!(num <= 1500.0))
		{
			num4 = 1000.0;
		}
		for (double num5 = 0.0 - num; num5 <= num + 0.001; num5 += num4)
		{
			double double_7 = M3hmZ9ng9H2(num5);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_7));
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num2 - 3.0));
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_7));
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num2 + 3.0));
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder6.AppendLine(ref handler);
			if (!(Math.Abs(num5) <= 0.001))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(93, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(gkZmZCQ6I6c(double_7));
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(gkZmZCQ6I6c(num2 + 15.0));
				handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"middle\">");
				handler.AppendFormatted(Math.Round(num5, 0).ToString(CultureInfo.InvariantCulture));
				handler.AppendLiteral("</text>");
				stringBuilder7.AppendLine(ref handler);
			}
		}
		for (double num6 = 0.0 - num; num6 <= num + 0.001; num6 += num4)
		{
			double num7 = E1DmZxAwuBi(num6);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num3 - 3.0));
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num7));
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num3 + 3.0));
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num7));
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder8.AppendLine(ref handler);
			if (!(Math.Abs(num6) <= 0.001))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(90, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(gkZmZCQ6I6c(num3 - 8.0));
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(gkZmZCQ6I6c(num7 + 3.0));
				handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"end\">");
				handler.AppendFormatted(Math.Round(num6, 0).ToString(CultureInfo.InvariantCulture));
				handler.AppendLiteral("</text>");
				stringBuilder9.AppendLine(ref handler);
			}
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(91, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num3 - 6.0));
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2 + 12.0));
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"end\">0</text>");
		stringBuilder10.AppendLine(ref handler);
		double num8 = cx / 2.0;
		double num9 = cy / 2.0;
		double double_8 = M3hmZ9ng9H2(0.0 - num8);
		double double_9 = E1DmZxAwuBi(num9);
		double double_10 = cx * MkQvD2Eu4q2;
		double double_11 = cy * MkQvD2Eu4q2;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 4, stringBuilder2);
		handler.AppendLiteral("<rect x=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_8));
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_9));
		handler.AppendLiteral("\" width=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_10));
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_11));
		handler.AppendLiteral("\" fill=\"none\" stroke=\"#1f4e79\" stroke-width=\"2.5\"/>");
		stringBuilder11.AppendLine(ref handler);
		double num10 = Math.Max(10.0, Math.Min(rectColumnSection_0.Cover, Math.Min(num8, num9) * 0.5));
		double double_12 = M3hmZ9ng9H2(0.0 - num8 + num10);
		double double_13 = M3hmZ9ng9H2(num8 - num10);
		double double_14 = E1DmZxAwuBi(num9 - num10);
		double double_15 = E1DmZxAwuBi(0.0 - num9 + num10);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(77, 8, stringBuilder2);
		handler.AppendLiteral("<path d=\"M ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_12));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_14));
		handler.AppendLiteral(" L ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_13));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_14));
		handler.AppendLiteral(" L ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_13));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_15));
		handler.AppendLiteral(" L ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_12));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(gkZmZCQ6I6c(double_15));
		handler.AppendLiteral(" Z\" fill=\"none\" stroke=\"#0284c7\" stroke-width=\"1.4\"/>");
		stringBuilder12.AppendLine(ref handler);
		List<(double, double)> list = new List<(double, double)>();
		foreach (RebarBarPoint item in ColumnCapacityCalculator.ImUmj0XqUO0(rectColumnSection_0, bool_0: true))
		{
			list.Add((item.Xi, item.Yi));
		}
		foreach (var item2 in list)
		{
			double double_16 = M3hmZ9ng9H2(item2.Item1);
			double double_17 = E1DmZxAwuBi(item2.Item2);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
			handler.AppendLiteral("<circle cx=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_16));
			handler.AppendLiteral("\" cy=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_17));
			handler.AppendLiteral("\" r=\"4.0\" fill=\"red\" />");
			stringBuilder13.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double E1DmZxAwuBi(double num11)
		{
			return EJkvDfXNpSg - num11 * MkQvD2Eu4q2;
		}
		double M3hmZ9ng9H2(double num11)
		{
			return NWMvD0Yg9QD + num11 * MkQvD2Eu4q2;
		}
	}

	private static string EQfmZMP8h1g(List<InteractionCurvePoint> list_0, ColumnCheckResult columnCheckResult_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "<p>Không có dữ liệu biểu đồ</p>";
		}
		double J9SvDW4E0Ua = 450.0;
		double aGuvD8Pnafq = 300.0;
		double E5fvDIu1Vph = 50.0;
		double EThvD5GEK2j = 40.0;
		double val = ((!(columnCheckResult_0.FS <= 0.0) && !(columnCheckResult_0.FS > 5.0)) ? (columnCheckResult_0.Mxy_star * columnCheckResult_0.FS) : columnCheckResult_0.Mxy_star);
		double val2 = ((!(columnCheckResult_0.FS <= 0.0) && !(columnCheckResult_0.FS > 5.0)) ? (columnCheckResult_0.Nz * columnCheckResult_0.FS) : columnCheckResult_0.Nz);
		double aMCvDyxh800 = 0.0;
		double OYGvDSaI7fl = Math.Max(list_0.Max((InteractionCurvePoint p) => p.M_kNm) * 1.1, Math.Max(columnCheckResult_0.Mxy_star, val) * 1.15);
		double q7kvDuq9I59 = Math.Min(list_0.Min((InteractionCurvePoint p) => p.N_kN) * 1.1, Math.Min(0.0, Math.Min(columnCheckResult_0.Nz, val2) * 1.15));
		double Y5UvD10Tt7T = Math.Max(list_0.Max((InteractionCurvePoint p) => p.N_kN) * 1.1, Math.Max(columnCheckResult_0.Nz, val2) * 1.15);
		if (!(OYGvDSaI7fl > aMCvDyxh800))
		{
			OYGvDSaI7fl = 100.0;
		}
		if (!(Y5UvD10Tt7T > q7kvDuq9I59))
		{
			Y5UvD10Tt7T = 100.0;
			q7kvDuq9I59 = -100.0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(J9SvDW4E0Ua));
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(aGuvD8Pnafq));
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num = HRKmZjF0pYy(0.0);
		double num2 = PhumZmxljVA(0.0);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(EThvD5GEK2j));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(aGuvD8Pnafq - EThvD5GEK2j));
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(E5fvDIu1Vph));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(J9SvDW4E0Ua - E5fvDIu1Vph));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num));
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder5.AppendLine(ref handler);
		double num3 = OYGvDSaI7fl - aMCvDyxh800;
		double num4 = Math.Max(0.001, num3 / 5.0);
		double num5 = Math.Pow(10.0, Math.Floor(Math.Log10(num4)));
		if (num4 / num5 < 5.0)
		{
			if (!(num4 / num5 < 2.0))
			{
				num5 *= 2.0;
			}
		}
		else
		{
			num5 *= 5.0;
		}
		if (!(num5 >= 1.0))
		{
			num5 = 1.0;
		}
		for (double num6 = Math.Ceiling(aMCvDyxh800 / num5) * num5; num6 <= OYGvDSaI7fl + 0.001; num6 += num5)
		{
			double double_ = PhumZmxljVA(num6);
			double num7 = aGuvD8Pnafq - EThvD5GEK2j;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_));
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num7));
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_));
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num7 + 4.0));
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(double_));
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num7 + 16.0));
			handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"10\" fill=\"#7f8c8d\" text-anchor=\"middle\">");
			handler.AppendFormatted(Math.Round(num6, 0).ToString(CultureInfo.InvariantCulture));
			handler.AppendLiteral("</text>");
			stringBuilder7.AppendLine(ref handler);
		}
		double num8 = Y5UvD10Tt7T - q7kvDuq9I59;
		double num9 = Math.Max(0.001, num8 / 6.0);
		double num10 = Math.Pow(10.0, Math.Floor(Math.Log10(num9)));
		if (num9 / num10 < 5.0)
		{
			if (!(num9 / num10 < 2.0))
			{
				num10 *= 2.0;
			}
		}
		else
		{
			num10 *= 5.0;
		}
		if (!(num10 >= 1.0))
		{
			num10 = 1.0;
		}
		for (double num11 = Math.Ceiling(q7kvDuq9I59 / num10) * num10; num11 <= Y5UvD10Tt7T + 0.001; num11 += num10)
		{
			double num12 = HRKmZjF0pYy(num11);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num2 - 4.0));
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num12));
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num2));
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num12));
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(91, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num2 - 8.0));
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(gkZmZCQ6I6c(num12 + 4.0));
			handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"10\" fill=\"#7f8c8d\" text-anchor=\"end\">");
			handler.AppendFormatted(Math.Round(num11, 0).ToString(CultureInfo.InvariantCulture));
			handler.AppendLiteral("</text>");
			stringBuilder9.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2 - 5.0));
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(EThvD5GEK2j - 10.0));
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#7f8c8d\" text-anchor=\"end\">Nz (kN)</text>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(J9SvDW4E0Ua - E5fvDIu1Vph - 65.0));
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num + 15.0));
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#7f8c8d\">Mxy (kNm)</text>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
		handler.AppendLiteral("<path d=\"M ");
		handler.AppendFormatted(gkZmZCQ6I6c(PhumZmxljVA(list_0[0].M_kNm)));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(gkZmZCQ6I6c(HRKmZjF0pYy(list_0[0].N_kN)));
		handler.AppendLiteral(" ");
		stringBuilder12.Append(ref handler);
		for (int num13 = 1; num13 < list_0.Count; num13++)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
			handler.AppendLiteral("L ");
			handler.AppendFormatted(gkZmZCQ6I6c(PhumZmxljVA(list_0[num13].M_kNm)));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(gkZmZCQ6I6c(HRKmZjF0pYy(list_0[num13].N_kN)));
			handler.AppendLiteral(" ");
			stringBuilder13.Append(ref handler);
		}
		stringBuilder.AppendLine("\" fill=\"none\" stroke=\"#3498db\" stroke-width=\"2\" />");
		double num14 = PhumZmxljVA(columnCheckResult_0.Mxy_star);
		double num15 = HRKmZjF0pYy(columnCheckResult_0.Nz);
		double double_2 = columnCheckResult_0.Mxy_star * columnCheckResult_0.FS;
		double double_3 = columnCheckResult_0.Nz * columnCheckResult_0.FS;
		double double_4 = PhumZmxljVA(double_2);
		double double_5 = HRKmZjF0pYy(double_3);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_4));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_5));
		handler.AppendLiteral("\" stroke=\"#f39c12\" stroke-width=\"2\" stroke-dasharray=\"5,3\" />");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_4));
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(double_5));
		handler.AppendLiteral("\" r=\"4\" fill=\"#e67e22\" />");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num14));
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num15));
		handler.AppendLiteral("\" r=\"5\" fill=\"#e74c3c\" />");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num14 + 8.0));
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num15 - 8.0));
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"11\" fill=\"#c0392b\">Tải tính toán</text>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num2));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num15));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num14));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num15));
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num14));
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num));
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num14));
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(gkZmZCQ6I6c(num15));
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double HRKmZjF0pYy(double num16)
		{
			return aGuvD8Pnafq - EThvD5GEK2j - (num16 - q7kvDuq9I59) / (Y5UvD10Tt7T - q7kvDuq9I59) * (aGuvD8Pnafq - 2.0 * EThvD5GEK2j);
		}
		double PhumZmxljVA(double num16)
		{
			return E5fvDIu1Vph + (num16 - aMCvDyxh800) / (OYGvDSaI7fl - aMCvDyxh800) * (J9SvDW4E0Ua - 2.0 * E5fvDIu1Vph);
		}
	}

	internal static bool J6rONI6DzBDlsm0Nh7Zv()
	{
		return RYFBeS6DtmoBRFVFIjOK == null;
	}
}
