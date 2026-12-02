using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public static class SteelChannelBeamReportExporter
{
	internal static object MDM0XP6TxdaESPHQcmxj;

	public static void uTKxglwhSFm(SteelChannelBeamItem steelChannelBeamItem_0)
	{
		if (steelChannelBeamItem_0?.Result != null)
		{
			string contents = AaCxgMPDIxN(steelChannelBeamItem_0);
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_DamThepC_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			File.WriteAllText(text, contents, Encoding.UTF8);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	public static string AaCxgMPDIxN(SteelChannelBeamItem steelChannelBeamItem_0)
	{
		if (steelChannelBeamItem_0?.Result != null)
		{
			SteelChannelBeamInput input = steelChannelBeamItem_0.Input;
			SteelChannelBeamCheckResult result = steelChannelBeamItem_0.Result;
			ChannelSectionProperties section = result.Section;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<!DOCTYPE html>");
			stringBuilder.AppendLine("<html lang=\"vi\">");
			stringBuilder.AppendLine("<head>");
			stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
			handler.AppendLiteral("<title>Thuyết minh Dầm thép Chữ C — ");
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
			stringBuilder.AppendLine("<h1>THIẾT KẾ DẦM THÉP CHỮ C (CHANNEL BEAM) THEO TCVN 5575:2024</h1>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(157, 4, stringBuilder2);
			handler.AppendLiteral("<p><strong>Cấu kiện:</strong> ");
			handler.AppendFormatted(input.BeamName);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Phần tử:</strong> ");
			handler.AppendFormatted(input.FrameLabel);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Vị trí:</strong> ");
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
				value = ((!(result.OverallText == "KHÔNG ĐẠT")) ? "badge-review" : "badge-fail");
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(123, 3, stringBuilder2);
			handler.AppendLiteral("<p><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(result.OverallText);
			handler.AppendLiteral("</span> &nbsp; (Tỷ số ứng suất lớn nhất: <strong>");
			handler.AppendFormatted(result.MaxRatioCheckName);
			handler.AppendLiteral("</strong>)</p>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder.AppendLine("<h2>1. Thông số tiết diện & Vật liệu</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Đại lượng</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th></tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(106, 4, stringBuilder2);
			handler.AppendLiteral("<tr><td>Kích thước hình học</td><td>h × bf × tw × tf</td><td>");
			handler.AppendFormatted(input.HeightMm, "0.#");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(input.FlangeWidthMm, "0.#");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(input.WebThicknessMm, "0.#");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(input.FlangeThicknessMm, "0.#");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Khoảng cách mép đến trọng tâm</td><td>Cy</td><td>");
			handler.AppendFormatted(section.XcMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(83, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Diện tích tiết diện</td><td>A</td><td>");
			handler.AppendFormatted(section.GrossAreaMm2 * 0.01, "F1");
			handler.AppendLiteral("</td><td class=\"center\">cm²</td></tr>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính trục chính</td><td>Ix</td><td>");
			handler.AppendFormatted(section.IxMm4 * 0.0001, "F0");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men kháng uốn trục chính</td><td>Wx</td><td>");
			handler.AppendFormatted(section.WxMm3 * 0.001, "F1");
			handler.AppendLiteral("</td><td class=\"center\">cm³</td></tr>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính trục phụ</td><td>Iy</td><td>");
			handler.AppendFormatted(section.IyMm4 * 0.0001, "F0");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men kháng uốn trục phụ</td><td>Wy</td><td>");
			handler.AppendFormatted(section.WyMm3 * 0.001, "F1");
			handler.AppendLiteral("</td><td class=\"center\">cm³</td></tr>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính xoắn tự do</td><td>It</td><td>");
			handler.AppendFormatted(section.TorsionConstantItMm4 * 0.0001, "F2");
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
			stringBuilder.AppendLine("<tr><th>Mô-men uốn Mx</th><th>Lực cắt Vy</th><th>Lực dọc N</th><th>Mô-men My</th><th>Bimoment B</th></tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(105, 5, stringBuilder2);
			handler.AppendLiteral("<tr class=\"center\"><td><strong>");
			handler.AppendFormatted(input.MajorMomentKnm, "F2");
			handler.AppendLiteral(" kNm</strong></td><td>");
			handler.AppendFormatted(input.ShearForceKn, "F2");
			handler.AppendLiteral(" kN</td><td>");
			handler.AppendFormatted(input.AxialForceKn, "F2");
			handler.AppendLiteral(" kN</td><td>");
			handler.AppendFormatted(input.MinorMomentKnm, "F2");
			handler.AppendLiteral(" kNm</td><td>");
			handler.AppendFormatted(input.BimomentKnm2, "F2");
			handler.AppendLiteral(" kNm²</td></tr>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<h2>3. Kết quả kiểm toán các điều kiện (TCVN 5575:2024)</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>STT</th><th>Đại lượng &amp; Ký hiệu</th><th>Công thức</th><th>Thế số tính toán</th><th>Kết quả &amp; So sánh</th><th>Tỷ số FS</th><th>Đánh giá</th><th>Tiêu chuẩn</th></tr>");
			if (result.Checks != null && result.Checks.Count > 0)
			{
				foreach (SteelChannelBeamCheckItem check in result.Checks)
				{
					string value2;
					if (check.State != SteelChannelBeamCheckState.Pass)
					{
						value2 = ((check.State != SteelChannelBeamCheckState.Fail) ? "" : "fail");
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
					handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
					handler.AppendLiteral("<td><strong>");
					handler.AppendFormatted(check.Name);
					handler.AppendLiteral("</strong><br/><code>");
					handler.AppendFormatted(check.Symbol);
					handler.AppendLiteral("</code></td>");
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
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(check.Substitution);
					handler.AppendLiteral("</td>");
					stringBuilder21.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder22 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(48, 3, stringBuilder2);
					handler.AppendLiteral("<td class=\"center\"><strong>");
					handler.AppendFormatted(check.Demand);
					handler.AppendLiteral("</strong> &le; ");
					handler.AppendFormatted(check.Capacity);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(check.Unit);
					handler.AppendLiteral("</td>");
					stringBuilder22.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
					handler.AppendLiteral("<td class=\"center\">");
					handler.AppendFormatted(check.RatioPercentText);
					handler.AppendLiteral("</td>");
					stringBuilder23.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder24 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(46, 2, stringBuilder2);
					handler.AppendLiteral("<td class=\"center\"><span class=\"");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(check.StatusText);
					handler.AppendLiteral("</span></td>");
					stringBuilder24.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder25 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(check.Clause);
					handler.AppendLiteral("</td>");
					stringBuilder25.AppendLine(ref handler);
					stringBuilder.AppendLine("</tr>");
				}
			}
			stringBuilder.AppendLine("</table>");
			if (result.ExplanationSteps != null && result.ExplanationSteps.Count > 0)
			{
				stringBuilder.AppendLine("<h2>4. Diễn giải chi tiết từng bước kiểm toán</h2>");
				foreach (SteelChannelBeamCalcStep explanationStep in result.ExplanationSteps)
				{
					string value3;
					if (explanationStep.State != SteelChannelBeamCheckState.Pass)
					{
						value3 = ((explanationStep.State != SteelChannelBeamCheckState.Fail) ? "" : "fail");
					}
					else
					{
						value3 = "pass";
					}
					stringBuilder.AppendLine("<div class=\"step-card\">");
					stringBuilder.AppendLine("<div class=\"step-header\">");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder26 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder2);
					handler.AppendLiteral("<div class=\"step-title\">");
					handler.AppendFormatted(explanationStep.Index);
					handler.AppendLiteral(". ");
					handler.AppendFormatted(explanationStep.Title);
					handler.AppendLiteral("</div>");
					stringBuilder26.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder27 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
					handler.AppendLiteral("<div class=\"step-clause\">");
					handler.AppendFormatted(explanationStep.Clause);
					handler.AppendLiteral("</div>");
					stringBuilder27.AppendLine(ref handler);
					stringBuilder.AppendLine("</div>");
					if (!string.IsNullOrEmpty(explanationStep.Formula))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder28 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
						handler.AppendLiteral("<div class=\"step-formula\"><strong>Công thức:</strong> ");
						handler.AppendFormatted(explanationStep.Formula);
						handler.AppendLiteral("</div>");
						stringBuilder28.AppendLine(ref handler);
					}
					if (!string.IsNullOrEmpty(explanationStep.Substitution))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder29 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
						handler.AppendLiteral("<div class=\"step-sub\"><strong>Thế số:</strong> ");
						handler.AppendFormatted(explanationStep.Substitution);
						handler.AppendLiteral("</div>");
						stringBuilder29.AppendLine(ref handler);
					}
					if (!string.IsNullOrEmpty(explanationStep.Evaluation))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder30 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
						handler.AppendLiteral("<div class=\"step-eval\">Đánh giá: <span class=\"");
						handler.AppendFormatted(value3);
						handler.AppendLiteral("\">");
						handler.AppendFormatted(explanationStep.Evaluation);
						handler.AppendLiteral("</span></div>");
						stringBuilder30.AppendLine(ref handler);
					}
					if (!string.IsNullOrEmpty(explanationStep.Note))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder31 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
						handler.AppendLiteral("<div class=\"step-note\">Ghi chú: ");
						handler.AppendFormatted(explanationStep.Note);
						handler.AppendLiteral("</div>");
						stringBuilder31.AppendLine(ref handler);
					}
					stringBuilder.AppendLine("</div>");
				}
			}
			if (result.Warnings != null && result.Warnings.Count > 0)
			{
				stringBuilder.AppendLine("<h2>5. Cảnh báo và phạm vi áp dụng</h2><ul>");
				foreach (string warning in result.Warnings)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder32 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<li>");
					handler.AppendFormatted(warning);
					handler.AppendLiteral("</li>");
					stringBuilder32.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</ul>");
			}
			stringBuilder.AppendLine("<div style=\"margin-top: 30px; font-size: 12px; color: #64748b; text-align: center; border-top: 1px solid #cbd5e1; padding-top: 15px;\">");
			stringBuilder.AppendLine("Xuất từ phần mềm HtStructural — Kết cấu thép theo TCVN 5575:2024</div>");
			stringBuilder.AppendLine("</div>");
			stringBuilder.AppendLine("</body>");
			stringBuilder.AppendLine("</html>");
			return stringBuilder.ToString();
		}
		throw new ArgumentException("Chưa có kết quả tính toán.", "item");
	}

	internal static bool O9AfI56TmmyKHmtnO0a1()
	{
		return MDM0XP6TxdaESPHQcmxj == null;
	}
}
