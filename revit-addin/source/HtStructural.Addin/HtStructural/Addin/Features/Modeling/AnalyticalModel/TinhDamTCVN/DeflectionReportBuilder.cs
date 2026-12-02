using System;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal static class DeflectionReportBuilder
{
	private static object CJpS0j68Epn8oxDtAJIn;

	public static string GHIjIr6PoEP(string string_0, DeflectionInput xj5Xavjh2AvTFf4dyxY3_0, DeflectionResult deflectionResult_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html>");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>Báo cáo tính võng</title>");
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("\r\n                @page { size: A4 portrait; margin: 15mm; }\r\n                body { font-family: 'Arial', sans-serif; font-size: 11pt; color: #000; line-height: 1.3; }\r\n                table { width: 100%; border-collapse: collapse; margin-bottom: 12px; font-size: 10pt; }\r\n                th, td { border: 1px solid #000; padding: 4px; text-align: center; vertical-align: middle; }\r\n                th { background-color: #f2f2f2; font-weight: bold; }\r\n                .text-left { text-align: left; }\r\n                .text-right { text-align: right; }\r\n                .text-center { text-align: center; }\r\n                .no-border { border: none !important; }\r\n                .no-border td { border: none !important; }\r\n                .section-title { font-weight: bold; font-size: 11pt; margin-top: 15px; margin-bottom: 5px; text-transform: uppercase; }\r\n                h2 { text-align: center; font-size: 14pt; margin-bottom: 5px; }\r\n                .subtitle { text-align: center; font-style: italic; margin-bottom: 20px; font-size: 11pt; }\r\n            ");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<h2>TÍNH TOÁN ĐỘ VÕNG CHO DẦM</h2>");
		stringBuilder.AppendLine("<div class='subtitle'>(Theo TCVN 5574:2018)</div>");
		stringBuilder.AppendLine("<div class='section-title'>A. THÔNG SỐ ĐẦU VÀO</div>");
		stringBuilder.AppendLine("<table class='no-border' style='margin-bottom: 0px;'>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(125, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left' style='width: 60%;'><b>1. Cấp độ bền bê tông:</b></td><td class='text-left'><b>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rb);
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rbt_ser);
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Eb);
		handler.AppendLiteral("</b></td></tr>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(105, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'> - Cường độ chịu nén tính toán (Rb):</td><td class='text-left'>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rb, "F1");
		handler.AppendLiteral(" (MPa)</td></tr>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(111, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'> - Cường độ chịu kéo tiêu chuẩn (Rbt,ser):</td><td class='text-left'>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rbt_ser, "F2");
		handler.AppendLiteral(" (MPa)</td></tr>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'> - Mô đun đàn hồi ban đầu (Eb):</td><td class='text-left'>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Eb, "F0");
		handler.AppendLiteral(" (MPa)</td></tr>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'><b>2. Cốt thép dọc:</b></td><td class='text-left'><b>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Es, "F0");
		handler.AppendLiteral("</b></td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'> - Mô đun đàn hồi (Es):</td><td class='text-left'>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Es, "F0");
		handler.AppendLiteral(" (MPa)</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'><b>3. Tiết diện (Tên cấu kiện: ");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("):</b></td><td class='text-left'></td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'> - Kích thước dầm (bxh):</td><td class='text-left'><b>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.b, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.h, "F0");
		handler.AppendLiteral("</b> (mm)</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(96, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td class='text-left'> - Chiều dài nhịp (L):</td><td class='text-left'><b>");
		handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.L / 1000.0, "F2");
		handler.AppendLiteral("</b> (m)</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		DeflectionSectionResult[] MekBu9RADB5 = deflectionResult_0.Sections;
		if (MekBu9RADB5 != null && MekBu9RADB5.Length == 7)
		{
			string[] source = new string[7] { "Sup.L", "1-1", "2-2", "3-3", "4-4", "5-5", "Sup.R" };
			stringBuilder.AppendLine("<div class='section-title'>4. Nội lực</div>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Mô men</th>" + string.Join("", source.Select((string h) => "<th>" + h + "</th>")) + "</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>M_nh (kN.m)</td>");
			DeflectionSectionResult[] array = MekBu9RADB5;
			foreach (DeflectionSectionResult deflectionSectionResult2 in array)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(deflectionSectionResult2.M_nh, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder12.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>M_dh (kN.m)</td>");
			array = MekBu9RADB5;
			foreach (DeflectionSectionResult deflectionSectionResult3 in array)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(deflectionSectionResult3.M_dh, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder13.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<div class='section-title'>5. Cốt thép</div>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Thông số</th>" + string.Join("", source.Select((string h) => "<th>" + h + "</th>")) + "</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>As (mm2)</td>");
			for (int num2 = 0; num2 < 7; num2++)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rebar[num2].As_tension, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder14.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>As' (mm2)</td>");
			for (int num3 = 0; num3 < 7; num3++)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rebar[num3].As_compress, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder15.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>a (mm)</td>");
			for (int num4 = 0; num4 < 7; num4++)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rebar[num4].a, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder16.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>a' (mm)</td>");
			for (int num5 = 0; num5 < 7; num5++)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.Rebar[num5].a_prime, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder17.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr><td class='text-left'>h0 (mm)</td>");
			for (int num6 = 0; num6 < 7; num6++)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(xj5Xavjh2AvTFf4dyxY3_0.h - xj5Xavjh2AvTFf4dyxY3_0.Rebar[num6].a, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder18.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<div class='section-title'>B. TÍNH TOÁN</div>");
			stringBuilder.AppendLine("<div style='font-weight: bold; margin-bottom: 5px;'>1. Tính toán độ cong tại các mặt cắt</div>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Thông số</th>" + string.Join("", source.Select((string h) => "<th>" + h + "</th>")) + "</tr>");
			stringBuilder.AppendLine(JhAjIXwviwr("Alpha", (DeflectionSectionResult s) => s.Alpha.ToString("F2")));
			stringBuilder.AppendLine(JhAjIXwviwr("A_red (mm2)", (DeflectionSectionResult s) => s.A_red.ToString("F0")));
			stringBuilder.AppendLine(JhAjIXwviwr("S_t,red (mm3)", (DeflectionSectionResult s) => s.St_red.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("y_t (mm)", (DeflectionSectionResult s) => s.y_t.ToString("F0")));
			stringBuilder.AppendLine(JhAjIXwviwr("I_red (mm4)", (DeflectionSectionResult s) => s.I_red.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("W_red (mm3)", (DeflectionSectionResult s) => s.W_red.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("M_crc (kN.m)", (DeflectionSectionResult s) => s.Mcrc.ToString("F2")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>Trạng thái</b>", (DeflectionSectionResult s) => (!s.IsCracked) ? "<b>Không Nứt</b>" : "<b>Nứt</b>"));
			stringBuilder.AppendLine(JhAjIXwviwr("Eb1,red (MPa)", (DeflectionSectionResult s) => (!s.IsCracked) ? "-" : s.Eb1_red.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("Eb,red (MPa)", (DeflectionSectionResult s) => s.Eb_red_nxt.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("alpha_s", (DeflectionSectionResult s) => (!s.IsCracked) ? "-" : s.alpha_s_nxt.ToString("F2")));
			stringBuilder.AppendLine(JhAjIXwviwr("y_c (mm)", (DeflectionSectionResult s) => (!s.IsCracked) ? "-" : s.y_c.ToString("F0")));
			stringBuilder.AppendLine(JhAjIXwviwr("I_red,nxt (mm4)", (DeflectionSectionResult s) => s.I_red_nxt.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>D1 (N.mm2)</b>", (DeflectionSectionResult s) => s.D1.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>(1/r)1</b>", (DeflectionSectionResult s) => s.Curvature_1.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>D2 (N.mm2)</b>", (DeflectionSectionResult s) => s.D2.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>(1/r)2</b>", (DeflectionSectionResult s) => s.Curvature_2.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>D3 (N.mm2)</b>", (DeflectionSectionResult s) => s.IsCracked ? s.D3.ToString("0.00E+00") : "-"));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>(1/r)3</b>", (DeflectionSectionResult s) => (!s.IsCracked) ? "-" : s.Curvature_3.ToString("0.00E+00")));
			stringBuilder.AppendLine(JhAjIXwviwr("<b>(1/r) Tổng</b>", (DeflectionSectionResult s) => s.Curvature.ToString("0.00E+00")));
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<div style='font-weight: bold; margin-bottom: 5px; margin-top: 15px;'>2. Tính toán độ võng (Tích phân Mohr-Simpson)</div>");
			stringBuilder.AppendLine("<table class='no-border'>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(115, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td class='text-left' style='width: 30%;'>Độ võng của dầm (f):</td><td class='text-left'><b>");
			handler.AppendFormatted(deflectionResult_0.Deflection, "F2");
			handler.AppendLiteral("</b> (mm)</td></tr>");
			stringBuilder19.AppendLine(ref handler);
			double value = Math.Round(xj5Xavjh2AvTFf4dyxY3_0.L / ((deflectionResult_0.DeflectionLimit <= 0.0) ? 1.0 : deflectionResult_0.DeflectionLimit), 0);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(101, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td class='text-left'>Độ võng cho phép [f]:</td><td class='text-left'>L/");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" = <b>");
			handler.AppendFormatted(deflectionResult_0.DeflectionLimit, "F2");
			handler.AppendLiteral("</b> (mm)</td></tr>");
			stringBuilder20.AppendLine(ref handler);
			string value2 = (deflectionResult_0.IsOk ? "green" : "red");
			string value3 = ((!deflectionResult_0.IsOk) ? "KHÔNG thoả mãn điều kiện võng." : "Thoả mãn điều kiện võng.");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(103, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td class='text-left'><b>Kết luận:</b></td><td class='text-left'><b style='color: ");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(";'>");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("</b></td></tr>");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("</body>");
			stringBuilder.AppendLine("</html>");
			return stringBuilder.ToString();
		}
		stringBuilder.AppendLine("<p style='color:red;'>Lỗi: Dữ liệu mặt cắt không hợp lệ (không đủ 7 mặt cắt).</p>");
		stringBuilder.AppendLine("</body></html>");
		return stringBuilder.ToString();
		string JhAjIXwviwr(string value4, Func<DeflectionSectionResult, string> func_0)
		{
			StringBuilder stringBuilder22 = new StringBuilder();
			StringBuilder stringBuilder23 = stringBuilder22;
			StringBuilder stringBuilder24 = stringBuilder23;
			StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder23);
			handler2.AppendLiteral("<tr><td class='text-left'>");
			handler2.AppendFormatted(value4);
			handler2.AppendLiteral("</td>");
			stringBuilder24.Append(ref handler2);
			DeflectionSectionResult[] array2 = MekBu9RADB5;
			foreach (DeflectionSectionResult arg in array2)
			{
				stringBuilder23 = stringBuilder22;
				StringBuilder stringBuilder25 = stringBuilder23;
				handler2 = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder23);
				handler2.AppendLiteral("<td>");
				handler2.AppendFormatted(func_0(arg));
				handler2.AppendLiteral("</td>");
				stringBuilder25.Append(ref handler2);
			}
			stringBuilder22.Append("</tr>");
			return stringBuilder22.ToString();
		}
	}

	internal static bool XDN74n684Gd4TGTOnMeu()
	{
		return CJpS0j68Epn8oxDtAJIn == null;
	}
}
