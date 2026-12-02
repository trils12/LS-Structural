using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public static class SteelITrussReportExporter
{
	private static object HieneDQELKBoSsbftBJo;

	public static void NvaM4WK2g8b(SteelITrussItem steelITrussItem_0)
	{
		if (steelITrussItem_0?.Result != null)
		{
			string contents = RjYM48kkgmr(steelITrussItem_0);
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_ThepChuI_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			File.WriteAllText(text, contents, Encoding.UTF8);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	public static string RjYM48kkgmr(SteelITrussItem steelITrussItem_0)
	{
		if (steelITrussItem_0?.Input == null || steelITrussItem_0.Result == null)
		{
			return string.Empty;
		}
		SteelITrussInput input = steelITrussItem_0.Input;
		SteelITrussCheckResult result = steelITrussItem_0.Result;
		SteelITrussSectionProperties props = result.Props;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
		handler.AppendLiteral("<title>Thuyết minh Thép Chữ I — ");
		handler.AppendFormatted(input.SectionName);
		handler.AppendLiteral("</title>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 30px; background: #f8fafc; color: #1e293b; line-height: 1.6; }");
		stringBuilder.AppendLine(".container { max-width: 900px; margin: 0 auto; background: #ffffff; padding: 40px; border-radius: 8px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); }");
		stringBuilder.AppendLine("h1 { font-size: 22px; color: #0f172a; border-bottom: 2px solid #0284c7; padding-bottom: 8px; margin-bottom: 20px; }");
		stringBuilder.AppendLine("h2 { font-size: 16px; color: #0369a1; margin-top: 25px; margin-bottom: 10px; border-left: 4px solid #0284c7; padding-left: 10px; }");
		stringBuilder.AppendLine("table { width: 100%; border-collapse: collapse; margin: 15px 0; font-size: 13.5px; }");
		stringBuilder.AppendLine("th, td { border: 1px solid #cbd5e1; padding: 8px 12px; text-align: left; }");
		stringBuilder.AppendLine("th { background: #f1f5f9; color: #334155; font-weight: 600; text-align: center; }");
		stringBuilder.AppendLine(".center { text-align: center; }");
		stringBuilder.AppendLine(".pass { color: #16a34a; font-weight: bold; }");
		stringBuilder.AppendLine(".fail { color: #dc2626; font-weight: bold; }");
		stringBuilder.AppendLine(".badge { display: inline-block; padding: 4px 12px; border-radius: 4px; font-weight: bold; color: #ffffff; }");
		stringBuilder.AppendLine(".badge-pass { background: #16a34a; }");
		stringBuilder.AppendLine(".badge-fail { background: #dc2626; }");
		stringBuilder.AppendLine(".badge-review { background: #d97706; }");
		stringBuilder.AppendLine("code { font-family: Consolas, monospace; background: #f1f5f9; padding: 2px 5px; border-radius: 3px; font-size: 13px; color: #b45309; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>THIẾT KẾ CẤU KIỆN CHỊU KÉO, NÉN ĐÚNG TÂM: THÉP CHỮ I THEO TCVN 5575:2024</h1>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(169, 4, stringBuilder2);
		handler.AppendLiteral("<p><strong>Cấu kiện:</strong> ");
		handler.AppendFormatted(input.SectionName);
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Số hiệu:</strong> Thanh #");
		handler.AppendFormatted(input.MemberLabel);
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Chiều dài L:</strong> ");
		handler.AppendFormatted(input.LengthM, "F2");
		handler.AppendLiteral(" m &nbsp;|&nbsp; <strong>Tổ hợp:</strong> ");
		handler.AppendFormatted(input.ComboName);
		handler.AppendLiteral("</p>");
		stringBuilder4.AppendLine(ref handler);
		string value = ((result.OverallState == SteelITrussCheckState.Pass) ? "badge-pass" : "badge-fail");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(123, 4, stringBuilder2);
		handler.AppendLiteral("<p><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\">");
		handler.AppendFormatted(result.OverallText);
		handler.AppendLiteral("</span> &nbsp; (Tỷ số nguy hiểm nhất: <strong>");
		handler.AppendFormatted(result.MaxRatioCheckName);
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(result.MaxRatio, "P1");
		handler.AppendLiteral("</strong>)</p>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("<h2>1. Thông số tiết diện & Vật liệu</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Đại lượng</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(105, 4, stringBuilder2);
		handler.AppendLiteral("<tr><td>Kích thước hình học</td><td>H × B × tw × tf</td><td>");
		handler.AppendFormatted(input.HeightHMm, "0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.FlangeWidthBMm, "0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.WebThicknessTwMm, "0.#");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.FlangeThicknessTfMm, "0.#");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder6.AppendLine(ref handler);
		double value2 = input.HeightHMm - 2.0 * input.FlangeThicknessTfMm;
		double value3 = (input.FlangeWidthBMm - input.WebThicknessTwMm) / 2.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(103, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều cao tính toán bản bụng</td><td>hw = H - 2·tf</td><td>");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bề rộng cánh vươn tự do</td><td>bef = (B - tw)/2</td><td>");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Diện tích tiết diện nguyên</td><td>A</td><td>");
		handler.AppendFormatted(props.GrossAreaCm2, "F2");
		handler.AppendLiteral("</td><td class=\"center\">cm²</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men quán tính trục chính</td><td>Ix</td><td>");
		handler.AppendFormatted(props.IxCm4, "F1");
		handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men quán tính trục phụ</td><td>Iy</td><td>");
		handler.AppendFormatted(props.IyCm4, "F1");
		handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bán kính quán tính trục chính</td><td>ix</td><td>");
		handler.AppendFormatted(props.RadiusIxCm, "F2");
		handler.AppendLiteral("</td><td class=\"center\">cm</td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(91, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bán kính quán tính trục phụ</td><td>iy</td><td>");
		handler.AppendFormatted(props.RadiusIyCm, "F2");
		handler.AppendLiteral("</td><td class=\"center\">cm</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(107, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều dài tính toán phương x</td><td>L0x = μx·L</td><td>");
		handler.AppendFormatted(result.LengthXM, "F2");
		handler.AppendLiteral(" (μx = ");
		handler.AppendFormatted(input.MuX, "F2");
		handler.AppendLiteral(")</td><td class=\"center\">m</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(107, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều dài tính toán phương y</td><td>L0y = μy·L</td><td>");
		handler.AppendFormatted(result.LengthYM, "F2");
		handler.AppendLiteral(" (μy = ");
		handler.AppendFormatted(input.MuY, "F2");
		handler.AppendLiteral(")</td><td class=\"center\">m</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(114, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tiêu chuẩn thép</td><td>fy / fu</td><td>fy = ");
		handler.AppendFormatted(input.FyMpa, "0");
		handler.AppendLiteral(" MPa, fu = ");
		handler.AppendFormatted(input.FuMpa, "0");
		handler.AppendLiteral(" MPa</td><td class=\"center\">MPa</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán kéo/nén</td><td>fyd = fy / γm</td><td>");
		handler.AppendFormatted(input.FydMpa, "F1");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(78, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-đun đàn hồi</td><td>E</td><td>");
		handler.AppendFormatted(input.ElasticModulusMpa, "N0");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Hệ số điều kiện làm việc</td><td>γc</td><td>");
		handler.AppendFormatted(input.GammaC, "F2");
		handler.AppendLiteral("</td><td class=\"center\">—</td></tr>");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(104, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán giới hạn</td><td>[f] = fyd · γc</td><td>");
		handler.AppendFormatted(result.StressLimitMpa, "F2");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>2. Nội lực tính toán</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Lực dọc thiết kế N</th><th>Dạng chịu lực</th><th>Tổ hợp tải trọng</th><th>Độ mảnh [λu] Nén</th><th>Độ mảnh [λu] Kéo</th></tr>");
		string value4 = ((input.AxialForceNKn <= 0.0) ? "Nén đúng tâm" : "Kéo đúng tâm");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 5, stringBuilder2);
		handler.AppendLiteral("<tr class=\"center\"><td><strong>");
		handler.AppendFormatted(input.AxialForceNKn, "F2");
		handler.AppendLiteral(" kN</strong></td><td>");
		handler.AppendFormatted(value4);
		handler.AppendLiteral("</td><td>");
		handler.AppendFormatted(input.ComboName);
		handler.AppendLiteral("</td><td>");
		handler.AppendFormatted(input.LamLimitComp, "0");
		handler.AppendLiteral("</td><td>");
		handler.AppendFormatted(input.LamLimitTens, "0");
		handler.AppendLiteral("</td></tr>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>3. Kết quả kiểm toán các điều kiện (TCVN 5575:2024)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>STT</th><th>Đại lượng &amp; Ký hiệu</th><th>Công thức</th><th>Thế số tính toán</th><th>Kết quả &amp; So sánh</th><th>Tỷ số FS</th><th>Đánh giá</th><th>Tiêu chuẩn</th></tr>");
		foreach (SteelITrussCheckItem check in result.Checks)
		{
			string value5;
			if (check.State != SteelITrussCheckState.Pass)
			{
				value5 = ((check.State != SteelITrussCheckState.Fail) ? "" : "fail");
			}
			else
			{
				value5 = "pass";
			}
			stringBuilder.AppendLine("<tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\">");
			handler.AppendFormatted(check.Index);
			handler.AppendLiteral("</td>");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
			handler.AppendLiteral("<td><strong>");
			handler.AppendFormatted(check.Name);
			handler.AppendLiteral("</strong><br/><small style=\"color:#0284c7;\">");
			handler.AppendFormatted(check.Symbol);
			handler.AppendLiteral("</small></td>");
			stringBuilder23.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
			handler.AppendLiteral("<td><code>");
			handler.AppendFormatted(check.Formula);
			handler.AppendLiteral("</code></td>");
			stringBuilder24.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("<td><small>");
			handler.AppendFormatted(check.Substitution);
			handler.AppendLiteral("</small></td>");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 3, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\">");
			handler.AppendFormatted(check.Demand);
			handler.AppendLiteral(" ≤ ");
			handler.AppendFormatted(check.Capacity);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(check.Unit);
			handler.AppendLiteral("</td>");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\"><strong>");
			handler.AppendFormatted(check.RatioPercentText);
			handler.AppendLiteral("</strong></td>");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"center ");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(check.StatusText);
			handler.AppendLiteral("</td>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\"><small>");
			handler.AppendFormatted(check.Clause);
			handler.AppendLiteral("</small></td>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>4. Thuyết minh diễn giải các bước kiểm toán</h2>");
		foreach (SteelITrussCalcStep explanationStep in result.ExplanationSteps)
		{
			string value6;
			if (explanationStep.State != SteelITrussCheckState.Pass)
			{
				value6 = ((explanationStep.State != SteelITrussCheckState.Fail) ? "<span style=\"color:#64748b;\">[MIỄN KIỂM TRA]</span>" : "<span class=\"fail\">[KHÔNG ĐẠT]</span>");
			}
			else
			{
				value6 = "<span class=\"pass\">[ĐẠT]</span>";
			}
			stringBuilder.AppendLine("<div style=\"margin-bottom: 12px; padding: 10px 14px; background: #f8fafc; border-left: 3px solid #0284c7;\">");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(36, 4, stringBuilder2);
			handler.AppendLiteral("<strong>[");
			handler.AppendFormatted(explanationStep.Index);
			handler.AppendLiteral("] ");
			handler.AppendFormatted(explanationStep.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(explanationStep.Clause);
			handler.AppendLiteral(")</strong> &nbsp; ");
			handler.AppendFormatted(value6);
			handler.AppendLiteral("<br/>");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
			handler.AppendLiteral("&bull; Công thức: <code>");
			handler.AppendFormatted(explanationStep.Formula);
			handler.AppendLiteral("</code><br/>");
			stringBuilder31.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder32 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
			handler.AppendLiteral("&bull; Thế số: ");
			handler.AppendFormatted(explanationStep.Substitution.Replace("\n", "<br/>&nbsp;&nbsp;&nbsp;&nbsp;"));
			handler.AppendLiteral("<br/>");
			stringBuilder32.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder33 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
			handler.AppendLiteral("&bull; Đánh giá: <strong>");
			handler.AppendFormatted(explanationStep.Evaluation);
			handler.AppendLiteral("</strong><br/>");
			stringBuilder33.AppendLine(ref handler);
			if (!string.IsNullOrWhiteSpace(explanationStep.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder34 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
				handler.AppendLiteral("&bull; Ghi chú: <em>");
				handler.AppendFormatted(explanationStep.Note);
				handler.AppendLiteral("</em>");
				stringBuilder34.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	public static void jKMM45pUvt6(string string_0, List<SteelITrussItem> list_0, string string_1 = "HỆ KẾT CẤU THÉP CHỮ I")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html><html lang=\"vi\"><head><meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>BÁO CÁO THIẾT KẾ CẤU KIỆN CHỊU KÉO, NÉN ĐÚNG TÂM: THÉP CHỮ I</title>");
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 20px; background-color: #f4f6f8; color: #24292f; }");
		stringBuilder.AppendLine(".report-container { max-width: 1400px; margin: 0 auto; background: #ffffff; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.08); }");
		stringBuilder.AppendLine(".header-banner { background: #0284c7; color: #ffffff; padding: 16px 20px; border-radius: 6px; display: flex; justify-content: space-between; align-items: center; }");
		stringBuilder.AppendLine(".header-banner h1 { margin: 0; font-size: 20px; font-weight: bold; }");
		stringBuilder.AppendLine(".calc-table { width: 100%; border-collapse: collapse; font-size: 12px; margin-top: 15px; }");
		stringBuilder.AppendLine(".calc-table th, .calc-table td { border: 1px solid #cbd5e1; padding: 7px 6px; text-align: center; }");
		stringBuilder.AppendLine(".calc-table th { background: #0f172a; color: #ffffff; font-weight: 600; }");
		stringBuilder.AppendLine(".calc-table tr:nth-child(even) { background: #f8fafc; }");
		stringBuilder.AppendLine(".status-ok { color: #16a34a; font-weight: bold; background: #dcfce7; border-radius: 4px; padding: 2px 6px; }");
		stringBuilder.AppendLine(".status-fail { color: #dc2626; font-weight: bold; background: #fee2e2; border-radius: 4px; padding: 2px 6px; }");
		stringBuilder.AppendLine(".footer { margin-top: 30px; font-size: 12px; color: #64748b; text-align: right; border-top: 1px solid #cbd5e1; padding-top: 10px; }");
		stringBuilder.AppendLine("</style></head><body>");
		stringBuilder.AppendLine("<div class=\"report-container\">");
		stringBuilder.AppendLine("<div class=\"header-banner\">");
		stringBuilder.AppendLine("<div><h1>THIẾT KẾ CẤU KIỆN CHỊU KÉO, NÉN ĐÚNG TÂM: THÉP CHỮ I</h1><div>TCVN 5575:2024 — Kết cấu thép</div></div>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("<div><strong>");
		handler.AppendFormatted(string_1);
		handler.AppendLiteral("</strong></div></div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("<table class=\"calc-table\">");
		stringBuilder.AppendLine("<thead><tr>");
		stringBuilder.AppendLine("<th>Tên</th><th>Phần tử</th><th>Vị trí (m)</th><th>L (m)</th>");
		stringBuilder.AppendLine("<th>H (mm)</th><th>B (mm)</th><th>tw (mm)</th><th>tf (mm)</th><th>A (cm²)</th>");
		stringBuilder.AppendLine("<th>Tổ hợp</th><th>N (kN)</th><th>L0x (m)</th><th>L0y (m)</th><th>ix (cm)</th><th>iy (cm)</th>");
		stringBuilder.AppendLine("<th>λx</th><th>λy</th><th>λmax</th><th>[λu]</th><th>φmin</th><th>FS (%)</th><th>Trạng thái</th>");
		stringBuilder.AppendLine("</tr></thead><tbody>");
		if (list_0 != null)
		{
			foreach (SteelITrussItem item in list_0)
			{
				string value = ((!item.IsCheckPassed) ? "status-fail" : "status-ok");
				stringBuilder.AppendLine("<tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(53, 4, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("</strong></td><td>");
				handler.AppendFormatted(item.ElementLabel);
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.StationM, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.LengthM, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 5, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.HeightHMm, "F0");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.FlangeWidthBMm, "F0");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.WebThicknessTwMm, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.FlangeThicknessTfMm, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.AreaCm2, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(71, 6, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.ComboName);
				handler.AppendLiteral("</td><td><strong>");
				handler.AppendFormatted(item.AxialForceNKn, "F2");
				handler.AppendLiteral("</strong></td><td>");
				handler.AppendFormatted(item.LengthXM, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.LengthYM, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.RadiusIxCm, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.RadiusIyCm, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(89, 6, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LamX, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.LamY, "F1");
				handler.AppendLiteral("</td><td><strong>");
				handler.AppendFormatted(item.LamMax, "F1");
				handler.AppendLiteral("</strong></td><td>");
				handler.AppendFormatted(item.LamLimit, "F0");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.PhiMin, "F3");
				handler.AppendLiteral("</td><td><strong>");
				handler.AppendFormatted(item.FsRatio * 100.0, "F1");
				handler.AppendLiteral("%</strong></td>");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(31, 2, stringBuilder2);
				handler.AppendLiteral("<td><span class=\"");
				handler.AppendFormatted(value);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(item.CheckStatusText);
				handler.AppendLiteral("</span></td>");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
		}
		stringBuilder.AppendLine("</tbody></table>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 1, stringBuilder2);
		handler.AppendLiteral("<div class=\"footer\">Xuất tự động từ HtStructural Revit Addin | ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy HH:mm:ss");
		handler.AppendLiteral("</div>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine("</div></body></html>");
		File.WriteAllText(string_0, stringBuilder.ToString(), Encoding.UTF8);
	}

	internal static bool zP4k7vQECImcVAt9OyP9()
	{
		return HieneDQELKBoSsbftBJo == null;
	}
}
