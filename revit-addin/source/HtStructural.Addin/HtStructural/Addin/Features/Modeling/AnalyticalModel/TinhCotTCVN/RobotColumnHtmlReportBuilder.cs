using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public static class RobotColumnHtmlReportBuilder
{
	private static object T00RSF6bOXpnrEorthhX;

	public static void kDSmGI3QJbg(string string_0, object object_1, RectColumnSection rectColumnSection_0, List<ColumnCheckResult> list_0, bool bool_0 = true)
	{
		List<IGrouping<string, ColumnCheckResult>> list = (from r in list_0
			group r by r.Label).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>Thuyết Minh Tính Toán Cột</title>");
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Arial', sans-serif; font-size: 14px; color: #333; line-height: 1.5; margin: 0; padding: 20px; background-color: #f7f9fc; }");
		stringBuilder.AppendLine(".container { max-width: 1000px; margin: 0 auto; background: #fff; padding: 30px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); border-radius: 8px; }");
		stringBuilder.AppendLine("h1 { text-align: center; color: #2c3e50; font-size: 24px; text-transform: uppercase; margin-bottom: 5px; }");
		stringBuilder.AppendLine("h2 { color: #2980b9; font-size: 18px; border-bottom: 2px solid #3498db; padding-bottom: 5px; margin-top: 30px; }");
		stringBuilder.AppendLine("h3 { color: #34495e; font-size: 16px; margin-top: 20px; margin-bottom: 10px; }");
		stringBuilder.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 10px; margin-bottom: 20px; font-size: 13px; }");
		stringBuilder.AppendLine("th, td { border: 1px solid #bdc3c7; padding: 8px 12px; text-align: center; }");
		stringBuilder.AppendLine("th { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
		stringBuilder.AppendLine("tr:nth-child(even) { background-color: #f8f9f9; }");
		stringBuilder.AppendLine(".info-table th { background-color: #ecf0f1; color: #333; text-align: left; width: 40%; }");
		stringBuilder.AppendLine(".info-table td { text-align: left; }");
		stringBuilder.AppendLine(".highlight { color: #e74c3c; font-weight: bold; }");
		stringBuilder.AppendLine(".pass { color: #27ae60; font-weight: bold; }");
		stringBuilder.AppendLine(".fail { color: #e74c3c; font-weight: bold; }");
		stringBuilder.AppendLine(".chart-container { display: flex; justify-content: space-between; gap: 20px; margin-bottom: 20px; }");
		stringBuilder.AppendLine(".chart-box { width: 48%; border: 1px solid #ecf0f1; padding: 10px; border-radius: 4px; text-align: center; }");
		stringBuilder.AppendLine(".chart-title { font-weight: bold; margin-bottom: 10px; color: #2c3e50; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>PHỤ LỤC TÍNH TOÁN CỘT (TCVN 5574:2018)</h1>");
		stringBuilder.AppendLine("<p>Phạm vi: kiểm tra sức chịu lực tiết diện N–Mx–My theo mô hình biến dạng phi tuyến (8.1.2.7) và xét uốn dọc khi chịu nén. Nz dương: nén; Nz âm: kéo. FS xét trước làm tròn. Kiểm tra cắt, nứt và cấu tạo được thực hiện riêng.</p>");
		stringBuilder.AppendLine("<p>Quy ước c: khoảng cách từ mép bê tông đến ngoài thép dọc. Nếu lớp bảo vệ đo đến ngoài đai, nhập c = lớp bảo vệ ngoài đai + đường kính đai. Tim thép cách mép a = c + Ødọc/2. Tỷ lệ tải dài hạn bằng 1 được dùng bảo thủ khi chưa có dữ liệu dài hạn.</p>");
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(rectColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rectColumnSection_0.RebarGrade);
		stringBuilder.AppendLine("<h2>1. BẢNG TỔNG HỢP KẾT QUẢ KIỂM TRA</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Cột</th><th>Tầng</th><th>Tiết diện</th><th>H (mm)</th><th>Thép</th><th>μ (%)</th><th>Combo nguy hiểm</th><th>Nz (kN)</th><th>Mx (kNm)</th><th>My (kNm)</th><th>Mx* (kNm)</th><th>My* (kNm)</th><th>Mxy* (kNm)</th><th>θ (°)</th><th>FS</th><th>Kết quả<br/>N–Mx–My</th></tr>");
		List<ColumnCheckResult> list2 = new List<ColumnCheckResult>();
		foreach (IGrouping<string, ColumnCheckResult> item in list)
		{
			foreach (IGrouping<string, ColumnCheckResult> item2 in (from r in item
				group r by r.Story into g
				orderby g.First().HeightDisplay descending
				select g).ToList())
			{
				list2.Add(item2.OrderBy((ColumnCheckResult r) => r.FS).First());
			}
		}
		List<ColumnCheckResult> list3 = (from x in list2
			orderby x.Label, x.HeightDisplay descending
			select x).ToList();
		int count = list3.Count;
		int[] array = new int[count];
		for (int num = 0; num < count; num++)
		{
			if (array[num] == 0)
			{
				string label = list3[num].Label;
				int num2 = 1;
				for (int num3 = num + 1; num3 < count && list3[num3].Label == label; num3++)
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
			string text = ((!columnCheckResult.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT");
			if (!string.IsNullOrEmpty(columnCheckResult.CalculationIssue))
			{
				text += "<br/>(xem chi tiết)";
			}
			string value = ((!columnCheckResult.IsPass) ? "fail" : "pass");
			int value2 = 2 * (columnCheckResult.Nx + columnCheckResult.Ny - 2);
			stringBuilder.AppendLine("<tr>");
			StringBuilder stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler;
			if (array[num5] > 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(96, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array[num5]);
				handler.AppendLiteral("\" style=\"vertical-align: middle; background-color: #ecf0f1;\"><strong>");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(columnCheckResult.Label));
				handler.AppendLiteral("</strong></td>");
				stringBuilder3.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(columnCheckResult.Story));
			handler.AppendLiteral("</td>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.SectionDisplay);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.HeightDisplay);
			handler.AppendLiteral("</td>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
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
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.Nz, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.Mx_orig, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.My_orig, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(columnCheckResult.Mx_star, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.My_star, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(columnCheckResult.Mxy_star, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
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
			handler.AppendFormatted(text);
			handler.AppendLiteral("</td>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<div style=\"page-break-before: always;\"></div>");
		stringBuilder.AppendLine("<h2>2. CHI TIẾT TÍNH TOÁN TỪNG CẤU KIỆN</h2>");
		foreach (IGrouping<string, ColumnCheckResult> item3 in list)
		{
			string key = item3.Key;
			List<IGrouping<string, ColumnCheckResult>> list4 = (from r in item3
				group r by r.Story into g
				orderby g.First().HeightDisplay descending
				select g).ToList();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(126, 2, stringBuilder2);
			handler.AppendLiteral("<h3 id=\"col_");
			handler.AppendFormatted(key);
			handler.AppendLiteral("\" style=\"color: #e67e22; border-bottom: 1px solid #e67e22; padding-bottom: 5px; margin-top: 25px;\">CẤU KIỆN: ");
			handler.AppendFormatted(key);
			handler.AppendLiteral("</h3>");
			stringBuilder10.AppendLine(ref handler);
			foreach (IGrouping<string, ColumnCheckResult> item4 in list4)
			{
				string key2 = item4.Key;
				ColumnCheckResult columnCheckResult2 = item4.OrderBy((ColumnCheckResult r) => r.FS).First();
				List<ColumnCheckResult> list5 = item4.ToList();
				double result = 300.0;
				double result2 = 300.0;
				string[] array2 = columnCheckResult2.SectionDisplay.Split('x');
				if (array2.Length == 2)
				{
					double.TryParse(array2[0], out result);
					double.TryParse(array2[1], out result2);
				}
				RectColumnSection rectColumnSection2 = new RectColumnSection
				{
					Cx = result,
					Cy = result2,
					Cover = rectColumnSection_0.Cover,
					BarDiameter = columnCheckResult2.BarDiameter,
					Nx = columnCheckResult2.Nx,
					Ny = columnCheckResult2.Ny,
					ColumnHeight = columnCheckResult2.HeightDisplay,
					PsiX = rectColumnSection_0.PsiX,
					PsiY = rectColumnSection_0.PsiY,
					ConcreteGrade = rectColumnSection_0.ConcreteGrade,
					RebarGrade = rectColumnSection_0.RebarGrade,
					GammaB = rectColumnSection_0.GammaB
				};
				List<InteractionCurvePoint> list_1 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
				List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
				List<InteractionCurvePoint> list_3 = ColumnCapacityCalculator.fwOmjyPP9iy(list_1, list_2, columnCheckResult2.Mx_star, columnCheckResult2.My_star, columnCheckResult2.Mxy_star);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
				handler.AppendLiteral("<h4>Tầng: ");
				handler.AppendFormatted(key2);
				handler.AppendLiteral("</h4>");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder.AppendLine("<div style=\"display: flex; gap: 20px;\">");
				stringBuilder.AppendLine("<div style=\"width: 50%;\">");
				stringBuilder.AppendLine("<table class=\"info-table\">");
				stringBuilder.AppendLine("<tr><th colspan=\"2\">Thông số Đầu vào</th></tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Cấp độ bền Bê tông</th><td>");
				handler.AppendFormatted(rectColumnSection2.ConcreteGrade);
				handler.AppendLiteral(" (Rb = ");
				handler.AppendFormatted(concrete.Rb);
				handler.AppendLiteral(" MPa)</td></tr>");
				stringBuilder12.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Hệ số điều kiện làm việc γb</th><td>");
				handler.AppendFormatted(rectColumnSection2.GammaB, "F3");
				handler.AppendLiteral("</td></tr>");
				stringBuilder13.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Cường độ bê tông dùng tính</th><td>γb × Rb = ");
				handler.AppendFormatted(rectColumnSection2.GammaB * concrete.Rb, "F3");
				handler.AppendLiteral(" MPa</td></tr>");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Loại thép chủ</th><td>");
				handler.AppendFormatted(rectColumnSection2.RebarGrade);
				handler.AppendLiteral(" (Rs = ");
				handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs);
				handler.AppendLiteral(" MPa)</td></tr>");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Tiết diện (Cx × Cy)</th><td>");
				handler.AppendFormatted(rectColumnSection2.Cx);
				handler.AppendLiteral(" × ");
				handler.AppendFormatted(rectColumnSection2.Cy);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Mép bê tông → ngoài thép dọc (c)</th><td>");
				handler.AppendFormatted(rectColumnSection2.Cover);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Mép bê tông → tim thép dọc (a)</th><td>c + Ø/2 = ");
				handler.AppendFormatted(rectColumnSection2.Cover + rectColumnSection2.BarDiameter / 2.0);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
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
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(73, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Diện tích/ Hàm lượng cốt thép</th><td>As = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.TotalSteelArea, 0));
				handler.AppendLiteral(" mm² (μ = ");
				handler.AppendFormatted(Math.Round(rectColumnSection2.SteelRatio, 2));
				handler.AppendLiteral("%)</td></tr>");
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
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
				stringBuilder21.AppendLine(ref handler);
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div style=\"width: 50%;\">");
				stringBuilder.AppendLine("<table class=\"info-table\">");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(97, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th colspan=\"2\">Kiểm tra Tổ hợp Nguy hiểm nhất: <span style=\"color:#2980b9\">");
				handler.AppendFormatted(columnCheckResult2.Combo);
				handler.AppendLiteral("</span></th></tr>");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Lực dọc (Nz)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Nz, 1));
				handler.AppendLiteral(" kN</td></tr>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment gốc (Mx / My)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Mx_orig, 1));
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(Math.Round(columnCheckResult2.My_orig, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder24.AppendLine(ref handler);
				if (columnCheckResult2.Nz <= 0.0)
				{
					stringBuilder.AppendLine("<tr><th>Uốn dọc</th><td>Không khuếch đại do lực nén: Nz ≤ 0.</td></tr>");
				}
				else
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder25 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
					handler.AppendLiteral("<tr><th>Tỷ lệ dài hạn ML1/ML (x / y)</th><td>");
					handler.AppendFormatted(columnCheckResult2.RatioML_x, "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(columnCheckResult2.RatioML_y, "F3");
					handler.AppendLiteral("</td></tr>");
					stringBuilder25.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder26 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
					handler.AppendLiteral("<tr><th>φL = min(2; 1 + ML1/ML) (x / y)</th><td>");
					handler.AppendFormatted(Math.Min(2.0, 1.0 + columnCheckResult2.RatioML_x), "F3");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(Math.Min(2.0, 1.0 + columnCheckResult2.RatioML_y), "F3");
					handler.AppendLiteral("</td></tr>");
					stringBuilder26.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder27 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
					handler.AppendLiteral("<tr><th>Lực tới hạn Ncr,x / Ncr,y</th><td>");
					handler.AppendFormatted(columnCheckResult2.Ncr_x, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(columnCheckResult2.Ncr_y, "F1");
					handler.AppendLiteral(" kN</td></tr>");
					stringBuilder27.AppendLine(ref handler);
					string value3 = ((!string.IsNullOrEmpty(columnCheckResult2.CalculationIssue)) ? "Không áp dụng — xem lý do không đạt" : $"{columnCheckResult2.Eta_y:F4} / {columnCheckResult2.Eta_x:F4}");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder28 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
					handler.AppendLiteral("<tr><th>η khuếch đại Mx / My</th><td>");
					handler.AppendFormatted(value3);
					handler.AppendLiteral("</td></tr>");
					stringBuilder28.AppendLine(ref handler);
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder29 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment quy đổi (Mx* / My*)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Mx_star, 1));
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(Math.Round(columnCheckResult2.My_star, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder29.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment tổng hợp (Mxy*)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Mxy_star, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder30.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder31 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Góc xoay (θ)</th><td>");
				handler.AppendFormatted(Math.Round(columnCheckResult2.Theta, 1));
				handler.AppendLiteral("°</td></tr>");
				stringBuilder31.AppendLine(ref handler);
				string value4 = ((!columnCheckResult2.IsPass) ? "fail" : "pass");
				string value5 = ((!columnCheckResult2.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT kiểm tra N–Mx–My");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder32 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 3, stringBuilder2);
				handler.AppendLiteral("<tr><th>Hệ số An Toàn (FS)</th><td class=\"");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(Math.Round(columnCheckResult2.FS, 2));
				handler.AppendLiteral(" (");
				handler.AppendFormatted(value5);
				handler.AppendLiteral(")</td></tr>");
				stringBuilder32.AppendLine(ref handler);
				if (!string.IsNullOrEmpty(columnCheckResult2.CalculationIssue))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder33 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
					handler.AppendLiteral("<tr><th>Lý do không đạt</th><td>");
					handler.AppendFormatted(WebUtility.HtmlEncode(columnCheckResult2.CalculationIssue));
					handler.AppendLiteral("</td></tr>");
					stringBuilder33.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div class=\"chart-container\">");
				stringBuilder.AppendLine("<div class=\"chart-box\">");
				stringBuilder.AppendLine("<div class=\"chart-title\">Mặt cắt Tiết diện thép</div>");
				stringBuilder.AppendLine(OSTmGyGpQYj(rectColumnSection2));
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div class=\"chart-box\">");
				stringBuilder.AppendLine("<div class=\"chart-title\">Biểu đồ Tương tác M-N</div>");
				stringBuilder.AppendLine(piUmGSDGZmI(list_3, columnCheckResult2));
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<p><em>Bảng Chi tiết nội lực các Tổ hợp:</em></p>");
				stringBuilder.AppendLine("<table>");
				stringBuilder.AppendLine("<tr><th>Tổ hợp</th><th>Station(m)</th><th>Nz(kN)</th><th>M22(kNm)</th><th>M33(kNm)</th><th>Mx*(kNm)</th><th>My*(kNm)</th><th>Mxy*(kNm)</th><th>FS</th></tr>");
				foreach (ColumnCheckResult item5 in list5)
				{
					string value6 = ((item5.FS < 1.0) ? "fail" : "pass");
					stringBuilder.AppendLine("<tr>");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder34 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(item5.Combo);
					handler.AppendLiteral("</td>");
					stringBuilder34.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder35 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Station, 2));
					handler.AppendLiteral("</td>");
					stringBuilder35.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder36 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Nz, 1));
					handler.AppendLiteral("</td>");
					stringBuilder36.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder37 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Mx_orig, 1));
					handler.AppendLiteral("</td>");
					stringBuilder37.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder38 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.My_orig, 1));
					handler.AppendLiteral("</td>");
					stringBuilder38.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder39 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Mx_star, 1));
					handler.AppendLiteral("</td>");
					stringBuilder39.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder40 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.My_star, 1));
					handler.AppendLiteral("</td>");
					stringBuilder40.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder41 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Mxy_star, 1));
					handler.AppendLiteral("</td>");
					stringBuilder41.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder42 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
					handler.AppendLiteral("<td class=\"");
					handler.AppendFormatted(value6);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(Math.Round(item5.FS, 2));
					handler.AppendLiteral("</td>");
					stringBuilder42.AppendLine(ref handler);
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

	private static string OSTmGyGpQYj(RectColumnSection rectColumnSection_0)
	{
		double value = 450.0;
		double value2 = 300.0;
		double cx = rectColumnSection_0.Cx;
		double cy = rectColumnSection_0.Cy;
		double num = Math.Max(cx, cy) / 2.0 * 1.15;
		double l3avgvBemrc = 220.0 / (2.0 * num);
		double rAFvgbnYmjq = 225.0;
		double oscvgBitbUo = 150.0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num2 = E74mG8g4FD8(0.0);
		double num3 = QsVmGW7C40l(0.0);
		double value3 = QsVmGW7C40l(0.0 - num);
		double value4 = QsVmGW7C40l(num);
		double value5 = E74mG8g4FD8(0.0 - num);
		double value6 = E74mG8g4FD8(num);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(value4);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.2\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(value5);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(value6);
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
			double value7 = QsVmGW7C40l(num5);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num2 - 3.0);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num2 + 3.0);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder6.AppendLine(ref handler);
			if (!(Math.Abs(num5) <= 0.001))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(93, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(num2 + 15.0);
				handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"middle\">");
				handler.AppendFormatted(Math.Round(num5, 0));
				handler.AppendLiteral("</text>");
				stringBuilder7.AppendLine(ref handler);
			}
		}
		for (double num6 = 0.0 - num; num6 <= num + 0.001; num6 += num4)
		{
			double num7 = E74mG8g4FD8(num6);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(num3 - 3.0);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num7);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(num3 + 3.0);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num7);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder8.AppendLine(ref handler);
			if (Math.Abs(num6) > 0.001)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(90, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(num3 - 8.0);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(num7 + 3.0);
				handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"end\">");
				handler.AppendFormatted(Math.Round(num6, 0));
				handler.AppendLiteral("</text>");
				stringBuilder9.AppendLine(ref handler);
			}
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(91, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num3 - 6.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num2 + 12.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"end\">0</text>");
		stringBuilder10.AppendLine(ref handler);
		double num8 = cx / 2.0;
		double double_ = cy / 2.0;
		double value8 = QsVmGW7C40l(0.0 - num8);
		double value9 = E74mG8g4FD8(double_);
		double value10 = cx * l3avgvBemrc;
		double value11 = cy * l3avgvBemrc;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 4, stringBuilder2);
		handler.AppendLiteral("<rect x=\"");
		handler.AppendFormatted(value8);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(value9);
		handler.AppendLiteral("\" width=\"");
		handler.AppendFormatted(value10);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(value11);
		handler.AppendLiteral("\" fill=\"none\" stroke=\"#1f4e79\" stroke-width=\"2.5\"/>");
		stringBuilder11.AppendLine(ref handler);
		List<(double, double)> list = new List<(double, double)>();
		foreach (RebarBarPoint item in ColumnCapacityCalculator.ImUmj0XqUO0(rectColumnSection_0, bool_0: true))
		{
			list.Add((item.Xi, item.Yi));
		}
		foreach (var item2 in list)
		{
			double value12 = QsVmGW7C40l(item2.Item1);
			double value13 = E74mG8g4FD8(item2.Item2);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
			handler.AppendLiteral("<circle cx=\"");
			handler.AppendFormatted(value12);
			handler.AppendLiteral("\" cy=\"");
			handler.AppendFormatted(value13);
			handler.AppendLiteral("\" r=\"4.0\" fill=\"red\" />");
			stringBuilder12.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double E74mG8g4FD8(double num9)
		{
			return oscvgBitbUo - num9 * l3avgvBemrc;
		}
		double QsVmGW7C40l(double num9)
		{
			return rAFvgbnYmjq + num9 * l3avgvBemrc;
		}
	}

	private static string piUmGSDGZmI(List<InteractionCurvePoint> list_0, ColumnCheckResult columnCheckResult_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "<p>Không có dữ liệu biểu đồ</p>";
		}
		double Q2LvgQTCtxg = 450.0;
		double XXZvg65tD7V = 300.0;
		double KcIvgGVdDIg = 50.0;
		double wmovgrxNQBn = 40.0;
		double eV8vgh1kOGt = 0.0;
		double DoUvgwxgoiK = Math.Max(list_0.Max((InteractionCurvePoint p) => p.M_kNm) * 1.1, columnCheckResult_0.Mxy_star * 1.2);
		double Gm7vgX942Kg = Math.Min(list_0.Min((InteractionCurvePoint p) => p.N_kN) * 1.1, Math.Min(0.0, columnCheckResult_0.Nz * 1.2));
		double OQ4vg0qTJsi = Math.Max(list_0.Max((InteractionCurvePoint p) => p.N_kN) * 1.1, columnCheckResult_0.Nz * 1.2);
		if (!(DoUvgwxgoiK > eV8vgh1kOGt))
		{
			DoUvgwxgoiK = 100.0;
		}
		if (!(OQ4vg0qTJsi > Gm7vgX942Kg))
		{
			OQ4vg0qTJsi = 100.0;
			Gm7vgX942Kg = -100.0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(Q2LvgQTCtxg);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(XXZvg65tD7V);
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num = ALOmGuajeIs(0.0);
		double num2 = EkUmG5Al2vW(0.0);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(wmovgrxNQBn);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(XXZvg65tD7V - wmovgrxNQBn);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(KcIvgGVdDIg);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(Q2LvgQTCtxg - KcIvgGVdDIg);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder5.AppendLine(ref handler);
		double num3 = (DoUvgwxgoiK - eV8vgh1kOGt) / 5.0;
		double num4 = Math.Pow(10.0, Math.Floor(Math.Log10(num3)));
		if (num3 / num4 < 5.0)
		{
			if (!(num3 / num4 < 2.0))
			{
				num4 *= 2.0;
			}
		}
		else
		{
			num4 *= 5.0;
		}
		if (!(num4 >= 1.0))
		{
			num4 = 1.0;
		}
		for (double num5 = Math.Ceiling(eV8vgh1kOGt / num4) * num4; num5 <= DoUvgwxgoiK + 0.001; num5 += num4)
		{
			double value = EkUmG5Al2vW(num5);
			double num6 = XXZvg65tD7V - wmovgrxNQBn;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num6);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num6 + 4.0);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num6 + 16.0);
			handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"10\" fill=\"#7f8c8d\" text-anchor=\"middle\">");
			handler.AppendFormatted(Math.Round(num5, 0));
			handler.AppendLiteral("</text>");
			stringBuilder7.AppendLine(ref handler);
		}
		double num7 = (OQ4vg0qTJsi - Gm7vgX942Kg) / 6.0;
		double num8 = Math.Pow(10.0, Math.Floor(Math.Log10(num7)));
		if (num7 / num8 < 5.0)
		{
			if (!(num7 / num8 < 2.0))
			{
				num8 *= 2.0;
			}
		}
		else
		{
			num8 *= 5.0;
		}
		if (!(num8 >= 1.0))
		{
			num8 = 1.0;
		}
		for (double num9 = Math.Ceiling(Gm7vgX942Kg / num8) * num8; num9 <= OQ4vg0qTJsi + 0.001; num9 += num8)
		{
			double num10 = ALOmGuajeIs(num9);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(num2 - 4.0);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num10);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(num2);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num10);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(91, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num2 - 8.0);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num10 + 4.0);
			handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"10\" fill=\"#7f8c8d\" text-anchor=\"end\">");
			handler.AppendFormatted(Math.Round(num9, 0));
			handler.AppendLiteral("</text>");
			stringBuilder9.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num2 - 5.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(wmovgrxNQBn - 10.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#7f8c8d\" text-anchor=\"end\">Nz (kN)</text>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(Q2LvgQTCtxg - KcIvgGVdDIg - 65.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num + 15.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#7f8c8d\">Mxy (kNm)</text>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
		handler.AppendLiteral("<path d=\"M ");
		handler.AppendFormatted(EkUmG5Al2vW(list_0[0].M_kNm));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(ALOmGuajeIs(list_0[0].N_kN));
		handler.AppendLiteral(" ");
		stringBuilder12.Append(ref handler);
		for (int num11 = 1; num11 < list_0.Count; num11++)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
			handler.AppendLiteral("L ");
			handler.AppendFormatted(EkUmG5Al2vW(list_0[num11].M_kNm));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(ALOmGuajeIs(list_0[num11].N_kN));
			handler.AppendLiteral(" ");
			stringBuilder13.Append(ref handler);
		}
		stringBuilder.AppendLine("\" fill=\"none\" stroke=\"#3498db\" stroke-width=\"2\" />");
		double num12 = EkUmG5Al2vW(columnCheckResult_0.Mxy_star);
		double num13 = ALOmGuajeIs(columnCheckResult_0.Nz);
		double double_ = columnCheckResult_0.Mxy_star * columnCheckResult_0.FS;
		double double_2 = columnCheckResult_0.Nz * columnCheckResult_0.FS;
		double value2 = EkUmG5Al2vW(double_);
		double value3 = ALOmGuajeIs(double_2);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\" stroke=\"#f39c12\" stroke-width=\"2\" stroke-dasharray=\"5,3\" />");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\" r=\"4\" fill=\"#e67e22\" />");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(num12);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(num13);
		handler.AppendLiteral("\" r=\"5\" fill=\"#e74c3c\" />");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num12 + 8.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num13 - 8.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"11\" fill=\"#c0392b\">Tải tính toán</text>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num13);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num12);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num13);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num12);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num12);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num13);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double ALOmGuajeIs(double num14)
		{
			return XXZvg65tD7V - wmovgrxNQBn - (num14 - Gm7vgX942Kg) / (OQ4vg0qTJsi - Gm7vgX942Kg) * (XXZvg65tD7V - 2.0 * wmovgrxNQBn);
		}
		double EkUmG5Al2vW(double num14)
		{
			return KcIvgGVdDIg + (num14 - eV8vgh1kOGt) / (DoUvgwxgoiK - eV8vgh1kOGt) * (Q2LvgQTCtxg - 2.0 * KcIvgGVdDIg);
		}
	}

	internal static bool IoePiV6bq8Kj5PbLx2y6()
	{
		return T00RSF6bOXpnrEorthhX == null;
	}
}
