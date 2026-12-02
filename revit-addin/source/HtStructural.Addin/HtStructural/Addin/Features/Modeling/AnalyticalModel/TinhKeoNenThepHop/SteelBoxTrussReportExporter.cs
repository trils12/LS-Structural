using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public static class SteelBoxTrussReportExporter
{
	private static object JQ5ELMQk1SkbNYXXp8oc;

	public static void bNq9U0EHM0d(SteelBoxTrussItem steelBoxTrussItem_0)
	{
		if (steelBoxTrussItem_0?.Result != null)
		{
			string contents = fQR9U229hm1(steelBoxTrussItem_0);
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_ThepHop_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			File.WriteAllText(text, contents, Encoding.UTF8);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	public static string fQR9U229hm1(SteelBoxTrussItem steelBoxTrussItem_0)
	{
		if (steelBoxTrussItem_0?.Input == null || steelBoxTrussItem_0.Result == null)
		{
			return string.Empty;
		}
		SteelBoxTrussInput input = steelBoxTrussItem_0.Input;
		SteelBoxTrussCheckResult result = steelBoxTrussItem_0.Result;
		SteelBoxTrussSectionProperties props = result.Props;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
		handler.AppendLiteral("<title>Thuyết minh Thép Hộp — ");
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
		stringBuilder.AppendLine(".step-card { background: #f8fafc; border: 1px solid #e2e8f0; border-left: 3px solid #0284c7; border-radius: 6px; padding: 14px 18px; margin-bottom: 14px; }");
		stringBuilder.AppendLine(".step-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px; }");
		stringBuilder.AppendLine(".step-title { font-weight: bold; font-size: 14px; color: #0f172a; }");
		stringBuilder.AppendLine(".step-clause { font-size: 12px; color: #64748b; }");
		stringBuilder.AppendLine(".step-formula { background: #f1f5f9; border: 1px solid #e2e8f0; border-radius: 4px; padding: 6px 12px; margin: 6px 0; font-family: Consolas, monospace; font-size: 13px; color: #b45309; }");
		stringBuilder.AppendLine(".step-sub { background: #ffffff; border: 1px solid #e2e8f0; border-radius: 4px; padding: 6px 12px; margin: 6px 0; font-family: Consolas, monospace; font-size: 12.5px; color: #334155; }");
		stringBuilder.AppendLine(".step-eval { font-weight: bold; font-size: 13px; margin-top: 6px; }");
		stringBuilder.AppendLine(".step-note { font-size: 12px; font-style: italic; color: #64748b; margin-top: 4px; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>THIẾT KẾ CẤU KIỆN CHỊU KÉO, NÉN ĐÚNG TÂM: THÉP HỘP THEO TCVN 5575:2024</h1>");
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
		string value = ((result.OverallState != SteelBoxTrussCheckState.Pass) ? "badge-fail" : "badge-pass");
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
		handler = new StringBuilder.AppendInterpolatedStringHandler(96, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Kích thước hình học</td><td>B × H × t</td><td>");
		handler.AppendFormatted(input.WidthBMm, "0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.HeightHMm, "0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(input.ThicknessTMm, "0.#");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(104, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều cao thông thủy bản vách</td><td>hef = H - 2·t</td><td>");
		handler.AppendFormatted(props.HefMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bề rộng thông thủy bản cánh</td><td>bef = B - 2·t</td><td>");
		handler.AppendFormatted(props.BefMm, "F1");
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
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men quán tính trục x</td><td>Ix</td><td>");
		handler.AppendFormatted(props.IxCm4, "F1");
		handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-men quán tính trục y</td><td>Iy</td><td>");
		handler.AppendFormatted(props.IyCm4, "F1");
		handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bán kính quán tính trục x</td><td>ix</td><td>");
		handler.AppendFormatted(props.RadiusIxCm, "F2");
		handler.AppendLiteral("</td><td class=\"center\">cm</td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bán kính quán tính trục y</td><td>iy</td><td>");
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
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Giới hạn chảy của thép</td><td>fy</td><td>");
		handler.AppendFormatted(input.FyMpa, "0");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Giới hạn bền của thép</td><td>fu</td><td>");
		handler.AppendFormatted(input.FuMpa, "0");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán kéo/nén</td><td>fyd = fy / γm</td><td>");
		handler.AppendFormatted(input.FydMpa, "F1");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(78, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mô-đun đàn hồi</td><td>E</td><td>");
		handler.AppendFormatted(input.ElasticModulusMpa, "N0");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Hệ số điều kiện làm việc</td><td>γc</td><td>");
		handler.AppendFormatted(input.GammaC, "F2");
		handler.AppendLiteral("</td><td class=\"center\">—</td></tr>");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(104, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán giới hạn</td><td>[f] = fyd · γc</td><td>");
		handler.AppendFormatted(result.StressLimitMpa, "F2");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>2. Nội lực tính toán</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>Lực dọc thiết kế N</th><th>Dạng chịu lực</th><th>Tổ hợp tải trọng</th><th>Độ mảnh [λu] Nén</th><th>Độ mảnh [λu] Kéo</th></tr>");
		string value2 = ((input.AxialForceNKn <= 0.0) ? "Nén đúng tâm" : "Kéo đúng tâm");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 5, stringBuilder2);
		handler.AppendLiteral("<tr class=\"center\"><td><strong>");
		handler.AppendFormatted(input.AxialForceNKn, "F2");
		handler.AppendLiteral(" kN</strong></td><td>");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("</td><td>");
		handler.AppendFormatted(input.ComboName);
		handler.AppendLiteral("</td><td>");
		handler.AppendFormatted(input.LamLimitComp, "0");
		handler.AppendLiteral("</td><td>");
		handler.AppendFormatted(input.LamLimitTens, "0");
		handler.AppendLiteral("</td></tr>");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>3. Kết quả kiểm toán các điều kiện (TCVN 5575:2024)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>STT</th><th>Đại lượng &amp; Ký hiệu</th><th>Công thức</th><th>Thế số tính toán</th><th>Kết quả &amp; So sánh</th><th>Tỷ số FS</th><th>Đánh giá</th><th>Tiêu chuẩn</th></tr>");
		if (result.Checks != null && result.Checks.Count > 0)
		{
			foreach (SteelBoxTrussCheckItem check in result.Checks)
			{
				string value3;
				if (check.State != SteelBoxTrussCheckState.Pass)
				{
					value3 = ((check.State != SteelBoxTrussCheckState.Fail) ? "" : "fail");
				}
				else
				{
					value3 = "pass";
				}
				stringBuilder.AppendLine("<tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(check.Index);
				handler.AppendLiteral("</td>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(check.Name);
				handler.AppendLiteral("</strong><br/><code>");
				handler.AppendFormatted(check.Symbol);
				handler.AppendLiteral("</code></td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
				handler.AppendLiteral("<td><code>");
				handler.AppendFormatted(check.Formula);
				handler.AppendLiteral("</code></td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(check.Substitution);
				handler.AppendLiteral("</td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(48, 3, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><strong>");
				handler.AppendFormatted(check.Demand);
				handler.AppendLiteral("</strong> &le; ");
				handler.AppendFormatted(check.Capacity);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(check.Unit);
				handler.AppendLiteral("</td>");
				stringBuilder27.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder28 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(check.RatioPercentText);
				handler.AppendLiteral("</td>");
				stringBuilder28.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder29 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><span class=\"");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(check.StatusText);
				handler.AppendLiteral("</span></td>");
				stringBuilder29.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(check.Clause);
				handler.AppendLiteral("</td>");
				stringBuilder30.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
		}
		stringBuilder.AppendLine("</table>");
		if (result.ExplanationSteps != null && result.ExplanationSteps.Count > 0)
		{
			stringBuilder.AppendLine("<h2>4. Diễn giải chi tiết từng bước kiểm toán</h2>");
			foreach (SteelBoxTrussCalcStep explanationStep in result.ExplanationSteps)
			{
				string value4;
				if (explanationStep.State != SteelBoxTrussCheckState.Pass)
				{
					value4 = ((explanationStep.State != SteelBoxTrussCheckState.Fail) ? "" : "fail");
				}
				else
				{
					value4 = "pass";
				}
				stringBuilder.AppendLine("<div class=\"step-card\">");
				stringBuilder.AppendLine("<div class=\"step-header\">");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder31 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder2);
				handler.AppendLiteral("<div class=\"step-title\">");
				handler.AppendFormatted(explanationStep.Index);
				handler.AppendLiteral(". ");
				handler.AppendFormatted(explanationStep.Title);
				handler.AppendLiteral("</div>");
				stringBuilder31.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder32 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
				handler.AppendLiteral("<div class=\"step-clause\">");
				handler.AppendFormatted(explanationStep.Clause);
				handler.AppendLiteral("</div>");
				stringBuilder32.AppendLine(ref handler);
				stringBuilder.AppendLine("</div>");
				if (!string.IsNullOrEmpty(explanationStep.Formula))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder33 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
					handler.AppendLiteral("<div class=\"step-formula\"><strong>Công thức:</strong> ");
					handler.AppendFormatted(explanationStep.Formula);
					handler.AppendLiteral("</div>");
					stringBuilder33.AppendLine(ref handler);
				}
				if (!string.IsNullOrEmpty(explanationStep.Substitution))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder34 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
					handler.AppendLiteral("<div class=\"step-sub\"><strong>Thế số:</strong> ");
					handler.AppendFormatted(explanationStep.Substitution);
					handler.AppendLiteral("</div>");
					stringBuilder34.AppendLine(ref handler);
				}
				if (!string.IsNullOrEmpty(explanationStep.Evaluation))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder35 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
					handler.AppendLiteral("<div class=\"step-eval\">Đánh giá: <span class=\"");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(explanationStep.Evaluation);
					handler.AppendLiteral("</span></div>");
					stringBuilder35.AppendLine(ref handler);
				}
				if (!string.IsNullOrEmpty(explanationStep.Note))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder36 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
					handler.AppendLiteral("<div class=\"step-note\">Ghi chú: ");
					handler.AppendFormatted(explanationStep.Note);
					handler.AppendLiteral("</div>");
					stringBuilder36.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</div>");
			}
		}
		stringBuilder.AppendLine("<div style=\"margin-top: 30px; font-size: 12px; color: #64748b; text-align: center; border-top: 1px solid #cbd5e1; padding-top: 15px;\">");
		stringBuilder.AppendLine("Xuất từ phần mềm HtStructural — Kết cấu thép theo TCVN 5575:2024</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	public static void GaQ9Ufr07CM(object object_1, List<SteelBoxTrussItem> list_0, string string_0 = "HỆ GIÀN THÉP HỘP")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html><html lang=\"vi\"><head><meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>BÁO CÁO THIẾT KẾ CẤU KIỆN CHỊU KÉO, NÉN ĐÚNG TÂM: THÉP HỘP</title>");
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 20px; background-color: #f4f6f8; color: #24292f; }");
		stringBuilder.AppendLine(".report-container { max-width: 1250px; margin: 0 auto; background: #ffffff; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.08); }");
		stringBuilder.AppendLine(".header-banner { background: #0284c7; color: #ffffff; padding: 16px 20px; border-radius: 6px; display: flex; justify-content: space-between; align-items: center; }");
		stringBuilder.AppendLine(".header-banner h1 { margin: 0; font-size: 20px; font-weight: bold; }");
		stringBuilder.AppendLine(".calc-table { width: 100%; border-collapse: collapse; font-size: 12px; margin-top: 15px; }");
		stringBuilder.AppendLine(".calc-table th, .calc-table td { border: 1px solid #d0d7de; padding: 7px 6px; text-align: center; }");
		stringBuilder.AppendLine(".calc-table th { background: #0f172a; color: #ffffff; font-weight: 600; }");
		stringBuilder.AppendLine(".calc-table tr:nth-child(even) { background: #f6f8fa; }");
		stringBuilder.AppendLine(".status-ok { color: #16a34a; font-weight: bold; background: #dafbe1; border-radius: 4px; padding: 2px 6px; }");
		stringBuilder.AppendLine(".status-fail { color: #dc2626; font-weight: bold; background: #ffebe9; border-radius: 4px; padding: 2px 6px; }");
		stringBuilder.AppendLine(".footer { margin-top: 30px; font-size: 12px; color: #57606a; text-align: right; border-top: 1px solid #d0d7de; padding-top: 10px; }");
		stringBuilder.AppendLine("</style></head><body>");
		stringBuilder.AppendLine("<div class=\"report-container\">");
		stringBuilder.AppendLine("<div class=\"header-banner\">");
		stringBuilder.AppendLine("<div><h1>THIẾT KẾ CẤU KIỆN CHỊU KÉO, NÉN ĐÚNG TÂM: THÉP HỘP</h1><div>TCVN 5575:2024 — Kết cấu thép</div></div>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("<div><strong>");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("</strong></div></div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("<table class=\"calc-table\">");
		stringBuilder.AppendLine("<thead><tr>");
		stringBuilder.AppendLine("<th>Tên</th><th>Phần tử</th><th>Vị trí (m)</th><th>L (m)</th>");
		stringBuilder.AppendLine("<th>B (mm)</th><th>H (mm)</th><th>t (mm)</th><th>A (cm²)</th>");
		stringBuilder.AppendLine("<th>Combo</th><th>N (kN)</th><th>μx</th><th>Lx (m)</th><th>μy</th><th>Ly (m)</th>");
		stringBuilder.AppendLine("<th>ix (cm)</th><th>iy (cm)</th><th>λx</th><th>λy</th><th>λmax</th><th>λu</th>");
		stringBuilder.AppendLine("<th>φ</th><th>FS</th><th>Kiểm tra</th></tr></thead><tbody>");
		if (list_0 != null)
		{
			foreach (SteelBoxTrussItem item in list_0)
			{
				string value = ((!item.IsCheckPassed) ? "status-fail" : "status-ok");
				stringBuilder.AppendLine("<tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("</strong></td>");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.ElementLabel);
				handler.AppendLiteral("</td>");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.StationM, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LengthM, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.WidthBMm, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.HeightHMm, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder9.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.ThicknessTMm, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder10.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.AreaCm2, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.ComboName);
				handler.AppendLiteral("</td>");
				stringBuilder12.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(item.AxialForceNKn, "F2");
				handler.AppendLiteral("</strong></td>");
				stringBuilder13.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.MuX, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LengthXM, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.MuY, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LengthYM, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.RadiusIxCm, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.RadiusIyCm, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LamX, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LamY, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(item.LamMax, "F1");
				handler.AppendLiteral("</strong></td>");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.LamLimit, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.Phi, "F3");
				handler.AppendLiteral("</td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.FsRatio * 100.0, "F1");
				handler.AppendLiteral("%</td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(31, 2, stringBuilder2);
				handler.AppendLiteral("<td><span class=\"");
				handler.AppendFormatted(value);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(item.CheckStatusText);
				handler.AppendLiteral("</span></td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
		}
		stringBuilder.AppendLine("</tbody></table>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder27 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder2);
		handler.AppendLiteral("<div class=\"footer\">Xuất ngày: ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy HH:mm:ss");
		handler.AppendLiteral(" — HtStructural Revit Addin</div>");
		stringBuilder27.AppendLine(ref handler);
		stringBuilder.AppendLine("</div></body></html>");
	}

	internal static bool KKJZDoQk7aoAXBWuDbvx()
	{
		return JQ5ELMQk1SkbNYXXp8oc == null;
	}
}
