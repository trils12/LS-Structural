using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class CircularColumnHtmlReportBuilder
{
	private static object YkLJNu6RMNegEVC2t94R;

	public static void carmU76qPRq(string string_0, object object_1, CircularColumnSection circularColumnSection_0, List<CircularColumnCheckItem> list_0)
	{
		List<IGrouping<string, CircularColumnCheckItem>> list = (from r in list_0
			group r by r.Label).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>Thuyết Minh Tính Toán Cột Tròn</title>");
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
		stringBuilder.AppendLine("<h1>PHỤ LỤC TÍNH TOÁN CỘT TRON (TCVN 5574:2018)</h1>");
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(circularColumnSection_0.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(circularColumnSection_0.RebarGrade);
		stringBuilder.AppendLine("<h2>1. BẢNG TỔNG HỢP KẾT QUẢ KIỂM TRA</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Cột</th><th>Tầng</th><th>Tiết diện</th><th>H (mm)</th><th>Thép</th><th>μ (%)</th><th>Combo nguy hiểm</th><th>Nz (kN)</th><th>M22 (kNm)</th><th>M33 (kNm)</th><th>M (kNm)</th><th>M* (kNm)</th><th>FS</th><th>Kết quả</th></tr>");
		List<CircularColumnCheckItem> list2 = new List<CircularColumnCheckItem>();
		foreach (IGrouping<string, CircularColumnCheckItem> item in list)
		{
			foreach (IGrouping<string, CircularColumnCheckItem> item2 in (from r in item
				group r by r.Story into g
				orderby g.First().HeightDisplay descending
				select g).ToList())
			{
				list2.Add(item2.OrderBy((CircularColumnCheckItem r) => r.FS).First());
			}
		}
		List<CircularColumnCheckItem> list3 = list2.OrderBy((CircularColumnCheckItem x) => x.LabelSortValue).ToList();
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
			CircularColumnCheckItem circularColumnCheckItem2 = list3[num5];
			string value = ((circularColumnCheckItem2.FS < 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
			string value2 = ((circularColumnCheckItem2.FS < 1.0) ? "fail" : "pass");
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
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(circularColumnCheckItem2.Label));
				handler.AppendLiteral("</strong></td>");
				stringBuilder3.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(circularColumnCheckItem2.Story));
			handler.AppendLiteral("</td>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(circularColumnCheckItem2.SectionDisplay);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(circularColumnCheckItem2.HeightDisplay, "F0");
			handler.AppendLiteral("</td>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(circularColumnCheckItem2.RebarDisplay);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(circularColumnCheckItem2.SteelRatio, "F2");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(circularColumnCheckItem2.Combo));
			handler.AppendLiteral("</td>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 3, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(circularColumnCheckItem2.Nz, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(circularColumnCheckItem2.Mx_orig, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(circularColumnCheckItem2.My_orig, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(circularColumnCheckItem2.M_total, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(circularColumnCheckItem2.Mxy_star, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(36, 4, stringBuilder2);
			handler.AppendLiteral("<td class=\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(circularColumnCheckItem2.FS, "F2");
			handler.AppendLiteral("</td><td class=\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</td>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<div style=\"page-break-before: always;\"></div>");
		stringBuilder.AppendLine("<h2>2. CHI TIẾT TÍNH TOÁN TỪNG CẤU KIỆN</h2>");
		foreach (IGrouping<string, CircularColumnCheckItem> item3 in list.OrderBy((IGrouping<string, CircularColumnCheckItem> g) => g.First().LabelSortValue))
		{
			string key = item3.Key;
			List<IGrouping<string, CircularColumnCheckItem>> list4 = (from r in item3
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
			foreach (IGrouping<string, CircularColumnCheckItem> item4 in list4)
			{
				string key2 = item4.Key;
				CircularColumnCheckItem circularColumnCheckItem3 = item4.OrderBy((CircularColumnCheckItem r) => r.FS).First();
				List<CircularColumnCheckItem> list5 = item4.ToList();
				double result = 600.0;
				double.TryParse(circularColumnCheckItem3.SectionDisplay.ToUpper().Replace("D", ""), out result);
				CircularColumnSection circularColumnSection2 = new CircularColumnSection
				{
					D = result,
					Cover = circularColumnSection_0.Cover,
					BarDiameter = circularColumnCheckItem3.BarDiameter,
					BarCount = circularColumnCheckItem3.BarCount,
					ColumnHeight = circularColumnCheckItem3.HeightDisplay,
					Psi = circularColumnSection_0.Psi,
					ConcreteGrade = circularColumnSection_0.ConcreteGrade,
					RebarGrade = circularColumnSection_0.RebarGrade,
					GammaB = circularColumnSection_0.GammaB
				};
				List<InteractionCurvePoint> list_1 = CircularColumnCalculator.GjymUfLLiu3(circularColumnSection2);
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
				handler.AppendFormatted(circularColumnSection2.ConcreteGrade);
				handler.AppendLiteral(" (Rb = ");
				handler.AppendFormatted(concrete.Rb);
				handler.AppendLiteral(" MPa)</td></tr>");
				stringBuilder12.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Loại thép chủ</th><td>");
				handler.AppendFormatted(circularColumnSection2.RebarGrade);
				handler.AppendLiteral(" (Rs = ");
				handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs);
				handler.AppendLiteral(" MPa)</td></tr>");
				stringBuilder13.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Tiết diện (D)</th><td>D");
				handler.AppendFormatted(circularColumnSection2.D);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Lớp bảo vệ (a)</th><td>");
				handler.AppendFormatted(circularColumnSection2.Cover);
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Cốt thép bố trí</th><td>");
				handler.AppendFormatted(circularColumnSection2.BarCount);
				handler.AppendLiteral("Ø");
				handler.AppendFormatted(circularColumnSection2.BarDiameter);
				handler.AppendLiteral("</td></tr>");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Diện tích/ Hàm lượng thép</th><td>As = ");
				handler.AppendFormatted(Math.Round(circularColumnSection2.TotalSteelArea, 0));
				handler.AppendLiteral(" mm² (μ = ");
				handler.AppendFormatted(Math.Round(circularColumnSection2.SteelRatio, 2));
				handler.AppendLiteral("%)</td></tr>");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(65, 3, stringBuilder2);
				handler.AppendLiteral("<tr><th>Chiều dài tính toán (L₀)</th><td>L₀ = ");
				handler.AppendFormatted(Math.Round(circularColumnSection2.Psi, 2));
				handler.AppendLiteral(" × ");
				handler.AppendFormatted(circularColumnSection2.ColumnHeight);
				handler.AppendLiteral(" = ");
				handler.AppendFormatted(Math.Round(circularColumnSection2.Psi * circularColumnSection2.ColumnHeight, 0));
				handler.AppendLiteral(" mm</td></tr>");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div style=\"width: 50%;\">");
				stringBuilder.AppendLine("<table class=\"info-table\">");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(97, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th colspan=\"2\">Kiểm tra Tổ hợp Nguy hiểm nhất: <span style=\"color:#2980b9\">");
				handler.AppendFormatted(circularColumnCheckItem3.Combo);
				handler.AppendLiteral("</span></th></tr>");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Lực dọc (Nz)</th><td>");
				handler.AppendFormatted(Math.Round(circularColumnCheckItem3.Nz, 1));
				handler.AppendLiteral(" kN</td></tr>");
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(56, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment gốc (M22 / M33)</th><td>");
				handler.AppendFormatted(Math.Round(circularColumnCheckItem3.Mx_orig, 1));
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(Math.Round(circularColumnCheckItem3.My_orig, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment tổng hợp (M)</th><td>");
				handler.AppendFormatted(Math.Round(circularColumnCheckItem3.M_total, 1));
				handler.AppendLiteral(" kNm</td></tr>");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(65, 2, stringBuilder2);
				handler.AppendLiteral("<tr><th>Moment khuyếch đại (M*)</th><td>");
				handler.AppendFormatted(Math.Round(circularColumnCheckItem3.Mxy_star, 1));
				handler.AppendLiteral(" kNm (η_max = ");
				handler.AppendFormatted(Math.Round(Math.Max(circularColumnCheckItem3.EtaX, circularColumnCheckItem3.EtaY), 2));
				handler.AppendLiteral(")</td></tr>");
				stringBuilder23.AppendLine(ref handler);
				string value3 = ((circularColumnCheckItem3.FS < 1.0) ? "fail" : "pass");
				string value4 = ((circularColumnCheckItem3.FS < 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 3, stringBuilder2);
				handler.AppendLiteral("<tr><th>Hệ số An Toàn (FS)</th><td class=\"");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(Math.Round(circularColumnCheckItem3.FS, 2));
				handler.AppendLiteral(" (");
				handler.AppendFormatted(value4);
				handler.AppendLiteral(")</td></tr>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div class=\"chart-container\">");
				stringBuilder.AppendLine("<div class=\"chart-box\">");
				stringBuilder.AppendLine("<div class=\"chart-title\">Mặt cắt Tiết diện thép</div>");
				stringBuilder.AppendLine(cgQmUOSKxMF(circularColumnSection2));
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<div class=\"chart-box\">");
				stringBuilder.AppendLine("<div class=\"chart-title\">Biểu đồ Tương tác N-M</div>");
				stringBuilder.AppendLine(HIQmUqYk5ll(list_1, circularColumnCheckItem3));
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("</div>");
				stringBuilder.AppendLine("<p><em>Bảng Chi tiết nội lực các Tổ hợp:</em></p>");
				stringBuilder.AppendLine("<table>");
				stringBuilder.AppendLine("<tr><th>Tổ hợp</th><th>Station(m)</th><th>Nz(kN)</th><th>M22(kNm)</th><th>M33(kNm)</th><th>M(kNm)</th><th>η</th><th>M*(kNm)</th><th>FS</th></tr>");
				foreach (CircularColumnCheckItem item5 in list5)
				{
					string value5 = ((item5.FS < 1.0) ? "fail" : "pass");
					stringBuilder.AppendLine("<tr>");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder25 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(item5.Combo);
					handler.AppendLiteral("</td>");
					stringBuilder25.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder26 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Station, 2));
					handler.AppendLiteral("</td>");
					stringBuilder26.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder27 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Nz, 1));
					handler.AppendLiteral("</td>");
					stringBuilder27.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder28 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Mx_orig, 1));
					handler.AppendLiteral("</td>");
					stringBuilder28.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder29 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.My_orig, 1));
					handler.AppendLiteral("</td>");
					stringBuilder29.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder30 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.M_total, 1));
					handler.AppendLiteral("</td>");
					stringBuilder30.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder31 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(Math.Max(item5.EtaX, item5.EtaY), 3));
					handler.AppendLiteral("</td>");
					stringBuilder31.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder32 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(Math.Round(item5.Mxy_star, 1));
					handler.AppendLiteral("</td>");
					stringBuilder32.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder33 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
					handler.AppendLiteral("<td class=\"");
					handler.AppendFormatted(value5);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(Math.Round(item5.FS, 2));
					handler.AppendLiteral("</td>");
					stringBuilder33.AppendLine(ref handler);
					stringBuilder.AppendLine("</tr>");
				}
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("<br><hr><br>");
			}
		}
		stringBuilder.AppendLine("<h2>3. LÝ THUYẾT VÀ QUY TRÌNH TÍNH TOÁN (TCVN 5574:2018)</h2>");
		stringBuilder.AppendLine("<h3>3.1 Phương trình cân bằng cơ bản</h3>");
		stringBuilder.AppendLine("<p>Biểu đồ tương tác được xây dựng dựa trên phương trình cân bằng tổng hệ lực trên mặt cắt ngang ranh giới vùng nén:</p>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li><b>N(x)</b> = N<sub>b</sub>(x) + N<sub>s</sub>(x) = &Sigma; R<sub>b</sub> &middot; A<sub>ci</sub> + &Sigma; &sigma;<sub>sj</sub> &middot; A<sub>sj</sub></li>");
		stringBuilder.AppendLine("<li><b>M(x)</b> = M<sub>b</sub>(x) + M<sub>s</sub>(x) = &Sigma; R<sub>b</sub> &middot; A<sub>ci</sub> &middot; y<sub>i</sub> + &Sigma; &sigma;<sub>sj</sub> &middot; A<sub>sj</sub> &middot; y<sub>j</sub></li>");
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("<h3>3.2 Mô hình ứng suất biến dạng tiết diện phẳng</h3>");
		stringBuilder.AppendLine("<p>Bê tông vùng nén (chiều sâu x): Giả thiết phân bố ứng suất đều với cường độ tính toán <b>R<sub>b</sub></b> (không có hệ số bớt &beta;<sub>1</sub> như quy phạm ACI). Biến dạng mép nén bê tông luôn lấy cực đại &epsilon;<sub>b2</sub> = 0.0035.</p>");
		stringBuilder.AppendLine("<p>Cốt thép: Biến dạng thanh thép j được nội suy theo biểu thức tiết diện phẳng: <code>&epsilon;<sub>sj</sub> = &epsilon;<sub>b2</sub> &times; (x - R + d<sub>j</sub>) / x</code>. Phân bổ điểm ứng suất <code>&sigma;<sub>sj</sub> = E<sub>s</sub> &times; &epsilon;<sub>sj</sub></code> bị giới hạn bởi: <code>-R<sub>sc</sub> &le; &sigma;<sub>sj</sub> &le; R<sub>s</sub></code> (Âm là nén, Dương là kéo).</p>");
		stringBuilder.AppendLine("<h3>3.3 Tích phân số 600 dải (Numerical Integration)</h3>");
		stringBuilder.AppendLine("<p>Để đảm bảo độ chính xác vượt trội đối với hình tròn, thay vì dùng biểu thức giải tích Arccos, tiết diện tròn được chia nhỏ thành <b>600 dải ngang</b> (&Delta;y = 2R/600).</p>");
		stringBuilder.AppendLine("<p>Diện tích từng phần tử bê tông: <code>A<sub>i</sub> = 2 &times; &radic;(R<sup>2</sup> - y<sub>i</sub><sup>2</sup>) &times; &Delta;y</code>. Chương trình tích phân toàn bộ các dải rơi vào vùng nén (y<sub>i</sub> &le; y_n).</p>");
		stringBuilder.AppendLine("<h3>3.4 Quét phổ đường bao & Thuật toán Ray-Casting</h3>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li><b>Xây dựng phổ liên tục:</b> Hệ thống quét 301 cực trị chiều sâu trục trung hòa <i>x</i> trên thang đo logarit (từ 0.001D đến 500D) để vét đủ các miền: Kéo thuần tuý &rarr; Cân bằng (Balanced) &rarr; Nén lệch tâm &rarr; Nén đúng tâm.</li>");
		stringBuilder.AppendLine("<li><b>Khép kín:</b> Điểm (N<sub>t</sub>, 0) và (N<sub>0</sub>, 0) được bổ sung để khoá miền Polygon.</li>");
		stringBuilder.AppendLine("<li><b>Hệ số an toàn (FS):</b> Toạ độ (N&ast;, M&ast;) của Combo được kiểm tra với tư thế Ray-casting để tính khoảng cách Euclid đồng tâm so với đường bao. <code>FS = D<sub>capacity</sub> / D<sub>load</sub></code>. FS &ge; 1 đạt, &lt; 1 phá hoại.</li>");
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		string path = "ThuyetMinh_TinhCotTron.html";
		File.WriteAllText(Path.Combine(string_0, path), stringBuilder.ToString(), Encoding.UTF8);
		Process.Start("explorer.exe", string_0);
	}

	private static string cgQmUOSKxMF(CircularColumnSection circularColumnSection_0)
	{
		double value = 450.0;
		double value2 = 300.0;
		double d = circularColumnSection_0.D;
		double num = Math.Min(370.0 / d, 220.0 / d);
		double num2 = circularColumnSection_0.R * num;
		double num3 = 225.0;
		double num4 = 150.0;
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
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(72, 3, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" r=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" fill=\"none\" stroke=\"#7f8c8d\" stroke-width=\"3\"/>");
		stringBuilder4.AppendLine(ref handler);
		double num5 = circularColumnSection_0.Rs_circle * num;
		double value3 = 4.0;
		int barCount = circularColumnSection_0.BarCount;
		for (int i = 0; i < barCount; i++)
		{
			double num6 = (double)(i * 2) * Math.PI / (double)barCount;
			double value4 = num3 + num5 * Math.Cos(num6);
			double value5 = num4 + num5 * Math.Sin(num6);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
			handler.AppendLiteral("<circle cx=\"");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("\" cy=\"");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\" r=\"");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("\" fill=\"red\" />");
			stringBuilder5.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(65, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num3 - num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num4 - num2 - 15.0);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num3 + num2);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num4 - num2 - 15.0);
		handler.AppendLiteral("\" stroke=\"#95a5a6\" stroke-width=\"1\"/>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 3, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num4 - num2 - 20.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#34495e\" text-anchor=\"middle\">");
		handler.AppendFormatted(circularColumnSection_0.D);
		handler.AppendLiteral("</text>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
	}

	private static string HIQmUqYk5ll(List<InteractionCurvePoint> list_0, CircularColumnCheckItem circularColumnCheckItem_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "<p>Không có dữ liệu biểu đồ</p>";
		}
		double TgKb14crwhy = 450.0;
		double dM7b1oWnSLw = 300.0;
		double WIsb1a1qEXe = 50.0;
		double Udpb1kBSFeh = 40.0;
		double qlkb1KVYIIc = 0.0;
		double Brnb1AWA5kY = Math.Min(list_0.Min((InteractionCurvePoint p) => p.N_kN) * 1.1, Math.Min(0.0, circularColumnCheckItem_0.Nz * 1.2));
		double uCdb1FSa3eY = Math.Max(list_0.Max((InteractionCurvePoint p) => p.N_kN) * 1.1, circularColumnCheckItem_0.Nz * 1.2);
		double wcab1E4eaCF = Math.Max(list_0.Max((InteractionCurvePoint p) => p.M_kNm) * 1.1, circularColumnCheckItem_0.Mxy_star * 1.2);
		if (!(wcab1E4eaCF > qlkb1KVYIIc))
		{
			wcab1E4eaCF = 100.0;
		}
		if (!(uCdb1FSa3eY > Brnb1AWA5kY))
		{
			uCdb1FSa3eY = 100.0;
			Brnb1AWA5kY = -100.0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(TgKb14crwhy);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(dM7b1oWnSLw);
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num = hS3mUayn9U6(0.0);
		double num2 = IgFmUgljvKs(0.0);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(Udpb1kBSFeh);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(dM7b1oWnSLw - Udpb1kBSFeh);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(WIsb1a1qEXe);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(TgKb14crwhy - WIsb1a1qEXe);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num2 - 5.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(Udpb1kBSFeh - 10.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#7f8c8d\" text-anchor=\"end\">Nz (kN)</text>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(TgKb14crwhy - WIsb1a1qEXe + 10.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num + 15.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"12\" fill=\"#7f8c8d\">M* (kNm)</text>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
		handler.AppendLiteral("<path d=\"M ");
		handler.AppendFormatted(IgFmUgljvKs(list_0[0].M_kNm));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(hS3mUayn9U6(list_0[0].N_kN));
		handler.AppendLiteral(" ");
		stringBuilder8.Append(ref handler);
		for (int num3 = 1; num3 < list_0.Count; num3++)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
			handler.AppendLiteral("L ");
			handler.AppendFormatted(IgFmUgljvKs(list_0[num3].M_kNm));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(hS3mUayn9U6(list_0[num3].N_kN));
			handler.AppendLiteral(" ");
			stringBuilder9.Append(ref handler);
		}
		stringBuilder.AppendLine("\" fill=\"none\" stroke=\"#3498db\" stroke-width=\"2\" />");
		double num4 = IgFmUgljvKs(circularColumnCheckItem_0.Mxy_star);
		double num5 = hS3mUayn9U6(circularColumnCheckItem_0.Nz);
		double double_ = circularColumnCheckItem_0.Mxy_star * circularColumnCheckItem_0.FS;
		double double_2 = circularColumnCheckItem_0.Nz * circularColumnCheckItem_0.FS;
		double value = IgFmUgljvKs(double_);
		double value2 = hS3mUayn9U6(double_2);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" stroke=\"#f39c12\" stroke-width=\"2\" stroke-dasharray=\"5,3\" />");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" r=\"4\" fill=\"#e67e22\" />");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(num5);
		handler.AppendLiteral("\" r=\"5\" fill=\"#e74c3c\" />");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num4 + 8.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num5 - 8.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"11\" fill=\"#c0392b\">Tải tính toán</text>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num5);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num5);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num5);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double IgFmUgljvKs(double num6)
		{
			return WIsb1a1qEXe + (num6 - qlkb1KVYIIc) / (wcab1E4eaCF - qlkb1KVYIIc) * (TgKb14crwhy - 2.0 * WIsb1a1qEXe);
		}
		double hS3mUayn9U6(double num6)
		{
			return dM7b1oWnSLw - Udpb1kBSFeh - (num6 - Brnb1AWA5kY) / (uCdb1FSa3eY - Brnb1AWA5kY) * (dM7b1oWnSLw - 2.0 * Udpb1kBSFeh);
		}
	}

	internal static bool efZClf6R9xKGLiDYxQbM()
	{
		return YkLJNu6RMNegEVC2t94R == null;
	}
}
