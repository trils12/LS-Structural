using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public static class SteelBeamClass2ReportExporter
{
	internal static object eaPgyC63dp7Q6MoGk45w;

	public static void zboxAVxQAB9(SteelBeamClass2Item steelBeamClass2Item_0)
	{
		if (steelBeamClass2Item_0?.Result == null)
		{
			return;
		}
		SteelBeamClass2Input input = steelBeamClass2Item_0.Input;
		SteelBeamClass2CheckResult result = steelBeamClass2Item_0.Result;
		SteelBeamClass2SectionProperties section = result.Section;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
		handler.AppendLiteral("<title>Thuyết minh Dầm thép Cấp 2 — ");
		handler.AppendFormatted(input.BeamName);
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
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>THIẾT KẾ DẦM THÉP CHỮ I CẤP 2 THEO TCVN 5575:2024</h1>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(159, 4, stringBuilder2);
		handler.AppendLiteral("<p><strong>Cấu kiện:</strong> ");
		handler.AppendFormatted(input.BeamName);
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Phần tử:</strong> ");
		handler.AppendFormatted(input.FrameLabel);
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Vị trí x:</strong> ");
		handler.AppendFormatted(input.StationM, "F2");
		handler.AppendLiteral(" m &nbsp;|&nbsp; <strong>Tổ hợp:</strong> ");
		handler.AppendFormatted(input.ComboName);
		handler.AppendLiteral("</p>");
		stringBuilder4.AppendLine(ref handler);
		string value;
		if (result.OverallText == "ĐẠT")
		{
			value = "badge-pass";
		}
		else
		{
			value = ((result.OverallText == "KHÔNG ĐẠT") ? "badge-fail" : "badge-review");
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 2, stringBuilder2);
		handler.AppendLiteral("<p><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\">");
		handler.AppendFormatted(result.OverallText);
		handler.AppendLiteral("</span></p>");
		stringBuilder5.AppendLine(ref handler);
		foreach (string warning in result.Warnings)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("<p style=\"color:#b45309\">");
			handler.AppendFormatted(WebUtility.HtmlEncode(warning));
			handler.AppendLiteral("</p>");
			stringBuilder6.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("<h2>1. Thông số tiết diện & Vật liệu</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Đại lượng</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(106, 4, stringBuilder2);
		handler.AppendLiteral("<tr><td>Kích thước hình học</td><td>h × bf × tw × tf</td><td>");
		handler.AppendFormatted(input.HeightMm, "0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.FlangeWidthMm, "0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.WebThicknessMm, "0.#");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.FlangeThicknessMm, "0.#");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều cao tính toán bụng dầm</td><td>hef</td><td>");
		handler.AppendFormatted(section.HefMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Khoảng cách trục hai cánh dầm</td><td>hm</td><td>");
		handler.AppendFormatted(section.HmMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Diện tích tiết diện</td><td>A</td><td>");
		handler.AppendFormatted(section.AreaMm2 * 0.01, "F1");
		handler.AppendLiteral("</td><td class=\"center\">cm²</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men quán tính trục chính</td><td>Ix</td><td>");
		handler.AppendFormatted(section.IxMm4 * 0.0001, "F0");
		handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men kháng uốn trục chính</td><td>Wx</td><td>");
		handler.AppendFormatted(section.WxMm3 * 0.001, "F1");
		handler.AppendLiteral("</td><td class=\"center\">cm³</td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men quán tính xoắn tự do</td><td>It</td><td>");
		handler.AppendFormatted(section.TorsionConstantMm4 * 0.0001, "F2");
		handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mác thép</td><td>—</td><td>");
		handler.AppendFormatted(input.MaterialPresetName);
		handler.AppendLiteral(" (fy = ");
		handler.AppendFormatted(input.FyMpa);
		handler.AppendLiteral(" MPa)</td><td class=\"center\">—</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán uốn</td><td>fyd = fy / γm</td><td>");
		handler.AppendFormatted(result.FydMpa, "F1");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(99, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán cắt</td><td>fvd = 0.58·fyd</td><td>");
		handler.AppendFormatted(result.FvdMpa, "F1");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>2. Nội lực tính toán</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Mx</th><th>Vx</th><th>N</th><th>My</th><th>B</th><th>Vy</th><th>T</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(113, 7, stringBuilder2);
		handler.AppendLiteral("<tr class=\"center\"><td>");
		handler.AppendFormatted(input.MajorMomentKnm, "F2");
		handler.AppendLiteral(" kNm</td><td>");
		handler.AppendFormatted(input.ShearForceKn, "F2");
		handler.AppendLiteral(" kN</td><td>");
		handler.AppendFormatted(input.AxialForceKn, "F2");
		handler.AppendLiteral(" kN</td><td>");
		handler.AppendFormatted(input.MinorMomentKnm, "F2");
		handler.AppendLiteral(" kNm</td><td>");
		handler.AppendFormatted(input.BimomentKnm2, "F2");
		handler.AppendLiteral(" kNm²</td><td>");
		handler.AppendFormatted(input.MinorShearForceKn, "F2");
		handler.AppendLiteral(" kN</td><td>");
		handler.AppendFormatted(input.TorsionKnm, "F2");
		handler.AppendLiteral(" kNm</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>3. Kết quả kiểm toán các điều kiện (TCVN 5575:2024)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>STT</th><th>Đại lượng &amp; Ký hiệu</th><th>Công thức</th><th>Thế số tính toán</th><th>Kết quả &amp; So sánh</th><th>Tỷ số FS</th><th>Đánh giá</th><th>Tiêu chuẩn</th></tr>");
		foreach (SteelBeamClass2CheckItem check in result.Checks)
		{
			string value2;
			if (check.State != SteelBeamCheckState.Pass)
			{
				value2 = ((check.State != SteelBeamCheckState.Fail) ? "" : "fail");
			}
			else
			{
				value2 = "pass";
			}
			stringBuilder.AppendLine("<tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\">");
			handler.AppendFormatted(check.Index);
			handler.AppendLiteral("</td>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
			handler.AppendLiteral("<td><strong>");
			handler.AppendFormatted(check.Name);
			handler.AppendLiteral("</strong><br/><small style=\"color:#0284c7;\">");
			handler.AppendFormatted(check.Symbol);
			handler.AppendLiteral("</small></td>");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
			handler.AppendLiteral("<td><code>");
			handler.AppendFormatted(check.Formula);
			handler.AppendLiteral("</code></td>");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("<td><small>");
			handler.AppendFormatted(check.Substitution);
			handler.AppendLiteral("</small></td>");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\">");
			handler.AppendFormatted(WebUtility.HtmlEncode(check.CompareText));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(check.Unit);
			handler.AppendLiteral("</td>");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\"><strong>");
			handler.AppendFormatted(check.RatioPercentText);
			handler.AppendLiteral("</strong></td>");
			stringBuilder23.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"center ");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(check.StatusText);
			handler.AppendLiteral("</td>");
			stringBuilder24.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\"><small>");
			handler.AppendFormatted(check.Clause);
			handler.AppendLiteral("</small></td>");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>4. Thuyết minh diễn giải các bước dẻo</h2>");
		foreach (SteelBeamClass2CalcStep explanationStep in result.ExplanationSteps)
		{
			stringBuilder.AppendLine("<div style=\"margin-bottom: 12px; padding: 10px 14px; background: #f8fafc; border-left: 3px solid #0284c7;\">");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 3, stringBuilder2);
			handler.AppendLiteral("<strong>[");
			handler.AppendFormatted(explanationStep.Index);
			handler.AppendLiteral("] ");
			handler.AppendFormatted(explanationStep.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(explanationStep.Clause);
			handler.AppendLiteral(")</strong><br/>");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
			handler.AppendLiteral("&bull; Công thức: <code>");
			handler.AppendFormatted(explanationStep.Formula);
			handler.AppendLiteral("</code><br/>");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
			handler.AppendLiteral("&bull; Thế số: ");
			handler.AppendFormatted(explanationStep.Substitution);
			handler.AppendLiteral("<br/>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
			handler.AppendLiteral("&bull; Đánh giá: <strong>");
			handler.AppendFormatted(explanationStep.Evaluation);
			handler.AppendLiteral("</strong><br/>");
			stringBuilder29.AppendLine(ref handler);
			if (!string.IsNullOrWhiteSpace(explanationStep.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
				handler.AppendLiteral("&bull; Ghi chú: <em>");
				handler.AppendFormatted(explanationStep.Note);
				handler.AppendLiteral("</em>");
				stringBuilder30.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_DamThepCap2_{DateTime.Now:yyyyMMdd_HHmmss}.html");
		File.WriteAllText(text, stringBuilder.ToString(), Encoding.UTF8);
		Process.Start(new ProcessStartInfo(text)
		{
			UseShellExecute = true
		});
	}

	internal static bool lFHTSx63pSlpRRxWHLMU()
	{
		return eaPgyC63dp7Q6MoGk45w == null;
	}
}
