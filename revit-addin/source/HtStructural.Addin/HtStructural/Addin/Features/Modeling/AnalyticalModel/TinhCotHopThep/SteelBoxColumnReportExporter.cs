using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public static class SteelBoxColumnReportExporter
{
	private static object uY0dvEQF0gforxrEq2YF;

	public static void ucm99Wbpcwa(SteelBoxColumnItem steelBoxColumnItem_0, string string_0)
	{
		string contents = iUM995A5XL9(steelBoxColumnItem_0);
		File.WriteAllText(string_0, contents, Encoding.UTF8);
	}

	public static void jAV998XF2OR(SteelBoxColumnItem steelBoxColumnItem_0)
	{
		if (steelBoxColumnItem_0?.Result != null)
		{
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_CotHop_{steelBoxColumnItem_0.Input.ColumnName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			ucm99Wbpcwa(steelBoxColumnItem_0, text);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	public static string iUM995A5XL9(SteelBoxColumnItem steelBoxColumnItem_0)
	{
		if (steelBoxColumnItem_0?.Result != null)
		{
			SteelBoxColumnInput input = steelBoxColumnItem_0.Input;
			SteelBoxColumnCheckResult result = steelBoxColumnItem_0.Result;
			BoxSectionProperties sectionProperties = result.SectionProperties;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<!DOCTYPE html>");
			stringBuilder.AppendLine("<html lang=\"vi\">");
			stringBuilder.AppendLine("<head>");
			stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
			handler.AppendLiteral("<title>Thuyết minh Kiểm toán Cột Thép Hộp — ");
			handler.AppendFormatted(input.ColumnName);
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
			stringBuilder.AppendLine("@media print { body { background: #fff; margin: 0; } .container { box-shadow: none; padding: 0; max-width: 100%; } .step-card { break-inside: avoid; } }");
			stringBuilder.AppendLine("</style>");
			stringBuilder.AppendLine("</head>");
			stringBuilder.AppendLine("<body>");
			stringBuilder.AppendLine("<div class=\"container\">");
			stringBuilder.AppendLine("<h1>THIẾT KẾ CỘT THÉP HỘP CẤP 2 THEO TCVN 5575:2024</h1>");
			string value = $"Box {sectionProperties.HeightMm:0}x{sectionProperties.WidthMm:0}x{sectionProperties.WebThicknessMm:0.##}x{sectionProperties.FlangeThicknessMm:0.##}";
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(150, 4, stringBuilder2);
			handler.AppendLiteral("<p><strong>Cột:</strong> ");
			handler.AppendFormatted(input.ColumnName);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tầng:</strong> ");
			handler.AppendFormatted(input.Story);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tiết diện:</strong> ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tổ hợp:</strong> ");
			handler.AppendFormatted(input.ComboName);
			handler.AppendLiteral("</p>");
			stringBuilder4.AppendLine(ref handler);
			string value2 = (result.IsPassed ? "badge-pass" : "badge-fail");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(126, 3, stringBuilder2);
			handler.AppendLiteral("<p><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(result.OverallText);
			handler.AppendLiteral("</span> &nbsp;&nbsp; (Tỷ số nguy hiểm nhất: <strong>");
			handler.AppendFormatted(result.MaxRatioCheckName);
			handler.AppendLiteral("</strong>)</p>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder.AppendLine("<h2>1. Thông số tiết diện &amp; Vật liệu</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Đại lượng</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th></tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(86, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều cao tiết diện hộp</td><td>H</td><td>");
			handler.AppendFormatted(sectionProperties.HeightMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Bề rộng tiết diện hộp</td><td>B</td><td>");
			handler.AppendFormatted(sectionProperties.WidthMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều dày 2 bản bụng</td><td>tw</td><td>");
			handler.AppendFormatted(sectionProperties.WebThicknessMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều dày 2 bản cánh</td><td>tf</td><td>");
			handler.AppendFormatted(sectionProperties.FlangeThicknessMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều cao thông thủy bản bụng</td><td>hw</td><td>");
			handler.AppendFormatted(sectionProperties.HwMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(95, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều rộng thông thủy bản cánh</td><td>bef</td><td>");
			handler.AppendFormatted(sectionProperties.BefMm, "F1");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Diện tích tiết diện thực</td><td>Agross</td><td>");
			handler.AppendFormatted(sectionProperties.GrossAreaCm2, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm²</td></tr>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(100, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính trục X (trục mạnh)</td><td>Ix</td><td>");
			handler.AppendFormatted(sectionProperties.IxCm4, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(99, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính trục Y (trục yếu)</td><td>Iy</td><td>");
			handler.AppendFormatted(sectionProperties.IyCm4, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Bán kính quán tính</td><td>ix / iy</td><td>");
			handler.AppendFormatted(sectionProperties.RadiusX_Cm, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(sectionProperties.RadiusY_Cm, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm</td></tr>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(89, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men kháng uốn</td><td>Wx / Wy</td><td>");
			handler.AppendFormatted(sectionProperties.WxCm3, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(sectionProperties.WyCm3, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm³</td></tr>");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính xoắn tự do</td><td>It</td><td>");
			handler.AppendFormatted(sectionProperties.ItCm4, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder.AppendLine("<tr><td>Hằng số xoắn vênh hộp kín</td><td>Iω</td><td>0.00</td><td class=\"center\">cm⁶</td></tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(98, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mác thép / Giới hạn chảy</td><td>Mác / fy</td><td>");
			handler.AppendFormatted(input.MaterialPresetName);
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(input.FyMpa, "F0");
			handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Cường độ chịu nén tính toán</td><td>fyd</td><td>");
			handler.AppendFormatted(input.FyMpa / input.GammaM, "F2");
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
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều dài tính toán</td><td>L0x / L0y</td><td>");
			handler.AppendFormatted(input.EffectiveLengthX_M, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(input.EffectiveLengthY_M, "F2");
			handler.AppendLiteral("</td><td class=\"center\">m</td></tr>");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(111, 3, stringBuilder2);
			handler.AppendLiteral("<tr><td>Nội lực thiết kế (ULS)</td><td>N / Mx / My</td><td>");
			handler.AppendFormatted(input.AxialForceKn, "F1");
			handler.AppendLiteral(" kN / ");
			handler.AppendFormatted(input.MajorMomentKnm, "F2");
			handler.AppendLiteral(" kNm / ");
			handler.AppendFormatted(input.MinorMomentKnm, "F2");
			handler.AppendLiteral(" kNm</td><td class=\"center\">—</td></tr>");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<h2>2. Bảng kết quả kiểm toán tổng hợp (TCVN 5575:2024)</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>STT</th><th>Hạng mục kiểm tra</th><th>Giá trị</th><th>Giới hạn</th><th>Tỷ số huy động</th><th>Đánh giá</th><th>Tiêu chuẩn</th><th>Ghi chú</th></tr>");
			foreach (SteelBoxCheckItem check in result.Checks)
			{
				string value3 = ((check.State != SteelBoxColumnCheckState.Pass) ? "fail" : "pass");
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
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(check.Name);
				handler.AppendLiteral("</strong></td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(check.ValueText);
				handler.AppendLiteral("</td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(check.LimitText);
				handler.AppendLiteral("</td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><strong>");
				handler.AppendFormatted(check.RatioPercent);
				handler.AppendLiteral("</strong></td>");
				stringBuilder27.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder28 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"center ");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(check.StateBadgeText);
				handler.AppendLiteral("</td>");
				stringBuilder28.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder29 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><small>");
				handler.AppendFormatted(check.Clause);
				handler.AppendLiteral("</small></td>");
				stringBuilder29.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td><small>");
				handler.AppendFormatted(check.Note);
				handler.AppendLiteral("</small></td>");
				stringBuilder30.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<h2>3. Thuyết minh diễn giải chi tiết từng bước tính</h2>");
			foreach (SteelBoxCalcStep step in result.Steps)
			{
				string value4 = (step.IsPassed ? "pass" : "fail");
				stringBuilder.AppendLine("<div class=\"step-card\">");
				stringBuilder.AppendLine("  <div class=\"step-header\">");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder31 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
				handler.AppendLiteral("    <div class=\"step-title\">[");
				handler.AppendFormatted(step.Index);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(step.Title);
				handler.AppendLiteral("</div>");
				stringBuilder31.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder32 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
				handler.AppendLiteral("    <div class=\"step-clause\">");
				handler.AppendFormatted(step.Clause);
				handler.AppendLiteral("</div>");
				stringBuilder32.AppendLine(ref handler);
				stringBuilder.AppendLine("  </div>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder33 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-formula\"><strong>Công thức:</strong> ");
				handler.AppendFormatted(step.Formula);
				handler.AppendLiteral("</div>");
				stringBuilder33.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder34 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-sub\"><strong>Thay số:</strong> ");
				handler.AppendFormatted(step.Substitution);
				handler.AppendLiteral("</div>");
				stringBuilder34.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder35 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-eval ");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("\"><strong>Đánh giá:</strong> ");
				handler.AppendFormatted(step.Evaluation);
				handler.AppendLiteral(" &nbsp; (");
				handler.AppendFormatted(step.StateBadgeText);
				handler.AppendLiteral(")</div>");
				stringBuilder35.AppendLine(ref handler);
				if (!string.IsNullOrWhiteSpace(step.Note))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder36 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("  <div class=\"step-note\">* ");
					handler.AppendFormatted(step.Note);
					handler.AppendLiteral("</div>");
					stringBuilder36.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</div>");
			}
			if (result.Warnings.Count > 0)
			{
				stringBuilder.AppendLine("<h2>4. Cảnh báo kỹ thuật &amp; Khuyến nghị</h2>");
				stringBuilder.AppendLine("<div style=\"padding:12px 16px; background:#fffbeb; border:1px solid #fde68a; border-radius:6px; color:#92400e;\">");
				foreach (string warning in result.Warnings)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder37 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
					handler.AppendLiteral("<p style=\"margin:4px 0;\">&bull; ");
					handler.AppendFormatted(warning);
					handler.AppendLiteral("</p>");
					stringBuilder37.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("</div>");
			}
			stringBuilder.AppendLine("</div>");
			stringBuilder.AppendLine("</body>");
			stringBuilder.AppendLine("</html>");
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	internal static bool R5YTk6QF2r4fTw1rkQHn()
	{
		return uY0dvEQF0gforxrEq2YF == null;
	}
}
