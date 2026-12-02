using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public static class SteelColumnReportExporter
{
	private static object XsZHtX6eEROA0XUKMcLX;

	public static void OUHx3qmTUAl(SteelColumnItem steelColumnItem_0, string string_0)
	{
		string contents = ktyx3a6supH(steelColumnItem_0);
		File.WriteAllText(string_0, contents, Encoding.UTF8);
	}

	public static void yOsx3go7elc(SteelColumnItem steelColumnItem_0)
	{
		if (steelColumnItem_0?.Result != null)
		{
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_CotThep_{steelColumnItem_0.Input.ColumnName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			OUHx3qmTUAl(steelColumnItem_0, text);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	public static string ktyx3a6supH(SteelColumnItem steelColumnItem_0)
	{
		if (steelColumnItem_0?.Result != null)
		{
			SteelColumnInput input = steelColumnItem_0.Input;
			SteelColumnCheckResult result = steelColumnItem_0.Result;
			SteelColumnSectionProperties properties = result.Properties;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<!DOCTYPE html>");
			stringBuilder.AppendLine("<html lang=\"vi\">");
			stringBuilder.AppendLine("<head>");
			stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
			handler.AppendLiteral("<title>Thuyết minh Kiểm toán Cột Thép — ");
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
			string value;
			if (input.ShapeType == SteelColumnShapeType.PipeShape)
			{
				value = "CỘT THÉP ỐNG TRÒN (CHS)";
			}
			else
			{
				value = ((input.ShapeType == SteelColumnShapeType.BoxShape) ? "CỘT THÉP HỘP (RHS/SHS)" : "CỘT THÉP CHỮ I/H");
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
			handler.AppendLiteral("<h1>THIẾT KẾ ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" THEO TCVN 5575:2024</h1>");
			stringBuilder4.AppendLine(ref handler);
			string sectionText = input.SectionText;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(150, 4, stringBuilder2);
			handler.AppendLiteral("<p><strong>Cột:</strong> ");
			handler.AppendFormatted(input.ColumnName);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tầng:</strong> ");
			handler.AppendFormatted(input.Story);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tiết diện:</strong> ");
			handler.AppendFormatted(sectionText);
			handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tổ hợp:</strong> ");
			handler.AppendFormatted(input.ComboName);
			handler.AppendLiteral("</p>");
			stringBuilder5.AppendLine(ref handler);
			string value2;
			if (result.OverallText == "ĐẠT")
			{
				value2 = "badge-pass";
			}
			else
			{
				value2 = ((result.OverallText == "KHÔNG ĐẠT") ? "badge-fail" : "badge-review");
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(126, 3, stringBuilder2);
			handler.AppendLiteral("<p><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(result.OverallText);
			handler.AppendLiteral("</span> &nbsp;&nbsp; (Tỷ số nguy hiểm nhất: <strong>");
			handler.AppendFormatted(result.MaxRatioCheckName);
			handler.AppendLiteral("</strong>)</p>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder.AppendLine("<h2>1. Thông số tiết diện &amp; Vật liệu</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Đại lượng</th><th>Ký hiệu</th><th>Giá trị</th><th>Đơn vị</th></tr>");
			if (input.ShapeType != SteelColumnShapeType.PipeShape)
			{
				if (input.ShapeType != SteelColumnShapeType.BoxShape)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Chiều cao tại mặt cắt kiểm tra</td><td>h</td><td>");
					handler.AppendFormatted(properties.H, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder7.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Bề rộng bản cánh</td><td>bf</td><td>");
					handler.AppendFormatted(properties.Bf, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(82, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Chiều dày bản bụng</td><td>tw</td><td>");
					handler.AppendFormatted(properties.Tw, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder9.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(82, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Chiều dày bản cánh</td><td>tf</td><td>");
					handler.AppendFormatted(properties.Tf, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder10.AppendLine(ref handler);
				}
				else
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(82, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Chiều cao tiết diện</td><td>H</td><td>");
					handler.AppendFormatted(input.BoxHeightMm, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Bề rộng tiết diện</td><td>B</td><td>");
					handler.AppendFormatted(input.BoxWidthMm, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(83, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Chiều dày thành bên</td><td>tw</td><td>");
					handler.AppendFormatted(properties.Tw, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(81, 1, stringBuilder2);
					handler.AppendLiteral("<tr><td>Chiều dày bản nắp</td><td>tf</td><td>");
					handler.AppendFormatted(properties.Tf, "F1");
					handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
					stringBuilder14.AppendLine(ref handler);
				}
			}
			else
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(83, 1, stringBuilder2);
				handler.AppendLiteral("<tr><td>Đường kính ngoài ống</td><td>D</td><td>");
				handler.AppendFormatted(input.PipeDiameterMm, "F1");
				handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(82, 1, stringBuilder2);
				handler.AppendLiteral("<tr><td>Chiều dày thành ống</td><td>t</td><td>");
				handler.AppendFormatted(input.PipeThicknessMm, "F1");
				handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
				stringBuilder16.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(95, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Diện tích tiết diện nguyên</td><td>Agross</td><td>");
			handler.AppendFormatted(properties.AgrossMm2 / 100.0, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm²</td></tr>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(91, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính trục mạnh</td><td>Ix</td><td>");
			handler.AppendFormatted(properties.IxMm4 / 10000.0, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính trục yếu</td><td>Iy</td><td>");
			handler.AppendFormatted(properties.IyMm4 / 10000.0, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Bán kính quán tính</td><td>ix / iy</td><td>");
			handler.AppendFormatted(properties.IxCm, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(properties.IyCm, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm</td></tr>");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(89, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men kháng uốn</td><td>Wx / Wy</td><td>");
			handler.AppendFormatted(properties.WxMm3 / 1000.0, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(properties.WyMm3 / 1000.0, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm³</td></tr>");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men tĩnh nửa tiết diện</td><td>Sx</td><td>");
			handler.AppendFormatted(properties.SxMm3 / 1000.0, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm³</td></tr>");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mô-men quán tính xoắn tự do</td><td>It</td><td>");
			handler.AppendFormatted(properties.ItMm4 / 10000.0, "F2");
			handler.AppendLiteral("</td><td class=\"center\">cm⁴</td></tr>");
			stringBuilder23.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(98, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Mác thép / Giới hạn chảy</td><td>Mác / fy</td><td>");
			handler.AppendFormatted(input.MaterialPresetName);
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(input.FyMpa, "F0");
			handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
			stringBuilder24.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(97, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Cường độ chịu uốn-nén tính toán</td><td>fyd</td><td>");
			handler.AppendFormatted(result.FydMpa, "F2");
			handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Cường độ chịu cắt tính toán</td><td>fvd</td><td>");
			handler.AppendFormatted(result.FvdMpa, "F2");
			handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td>Hệ số điều kiện làm việc</td><td>γc</td><td>");
			handler.AppendFormatted(input.GammaC, "F2");
			handler.AppendLiteral("</td><td class=\"center\">—</td></tr>");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Chiều dài tính toán</td><td>Lx / Ly</td><td>");
			handler.AppendFormatted(input.EffectiveLengthInPlaneM, "F2");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(input.EffectiveLengthOutOfPlaneM, "F2");
			handler.AppendLiteral("</td><td class=\"center\">m</td></tr>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(110, 3, stringBuilder2);
			handler.AppendLiteral("<tr><td>Nội lực thiết kế (ULS)</td><td>N / Vx / Mx</td><td>");
			handler.AppendFormatted(input.AxialForceKn, "F1");
			handler.AppendLiteral(" kN / ");
			handler.AppendFormatted(input.ShearForceKn, "F1");
			handler.AppendLiteral(" kN / ");
			handler.AppendFormatted(input.MajorMomentKnm, "F1");
			handler.AppendLiteral(" kNm</td><td class=\"center\">—</td></tr>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<h2>2. Bảng kết quả kiểm toán tổng hợp (TCVN 5575:2024)</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>STT</th><th>Hạng mục kiểm tra &amp; Ký hiệu</th><th>Công thức</th><th>Diễn giải thế số</th><th>Kết quả &amp; So sánh</th><th>Tỷ số huy động</th><th>Đánh giá</th><th>Tiêu chuẩn</th></tr>");
			foreach (SteelColumnCheckItem check in result.Checks)
			{
				string value3;
				if (check.State != SteelColumnCheckState.Pass)
				{
					value3 = ((check.State != SteelColumnCheckState.Fail) ? "" : "fail");
				}
				else
				{
					value3 = "pass";
				}
				stringBuilder.AppendLine("<tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(check.Index);
				handler.AppendLiteral("</td>");
				stringBuilder30.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder31 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
				handler.AppendLiteral("<td><strong>");
				handler.AppendFormatted(check.Name);
				handler.AppendLiteral("</strong><br/><small style=\"color:#0284c7;\">");
				handler.AppendFormatted(check.Symbol);
				handler.AppendLiteral("</small></td>");
				stringBuilder31.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder32 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
				handler.AppendLiteral("<td><code>");
				handler.AppendFormatted(check.Formula);
				handler.AppendLiteral("</code></td>");
				stringBuilder32.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder33 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td><small>");
				handler.AppendFormatted(check.Substitution);
				handler.AppendLiteral("</small></td>");
				stringBuilder33.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder34 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(28, 3, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(check.Demand);
				handler.AppendLiteral(" ≤ ");
				handler.AppendFormatted(check.Capacity);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(check.Unit);
				handler.AppendLiteral("</td>");
				stringBuilder34.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder35 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><strong>");
				handler.AppendFormatted(check.RatioPercentText);
				handler.AppendLiteral("</strong></td>");
				stringBuilder35.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder36 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"center ");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(check.StatusText);
				handler.AppendLiteral("</td>");
				stringBuilder36.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder37 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><small>");
				handler.AppendFormatted(check.Clause);
				handler.AppendLiteral("</small></td>");
				stringBuilder37.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<h2>3. Thuyết minh diễn giải chi tiết từng bước tính</h2>");
			foreach (SteelColumnCalcStep explanationStep in result.ExplanationSteps)
			{
				string value4;
				if (explanationStep.State != SteelColumnCheckState.Pass)
				{
					value4 = ((explanationStep.State != SteelColumnCheckState.Fail) ? "" : "fail");
				}
				else
				{
					value4 = "pass";
				}
				stringBuilder.AppendLine("<div class=\"step-card\">");
				stringBuilder.AppendLine("  <div class=\"step-header\">");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder38 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
				handler.AppendLiteral("    <div class=\"step-title\">[");
				handler.AppendFormatted(explanationStep.Index);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(explanationStep.Title);
				handler.AppendLiteral("</div>");
				stringBuilder38.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder39 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
				handler.AppendLiteral("    <div class=\"step-clause\">");
				handler.AppendFormatted(explanationStep.Clause);
				handler.AppendLiteral("</div>");
				stringBuilder39.AppendLine(ref handler);
				stringBuilder.AppendLine("  </div>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder40 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-formula\"><strong>Công thức:</strong> ");
				handler.AppendFormatted(explanationStep.Formula);
				handler.AppendLiteral("</div>");
				stringBuilder40.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder41 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-sub\"><strong>Thay số:</strong> ");
				handler.AppendFormatted(explanationStep.Substitution);
				handler.AppendLiteral("</div>");
				stringBuilder41.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder42 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-eval ");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("\"><strong>Đánh giá:</strong> ");
				handler.AppendFormatted(explanationStep.Evaluation);
				handler.AppendLiteral(" &nbsp; (");
				handler.AppendFormatted(explanationStep.StateBadgeText);
				handler.AppendLiteral(")</div>");
				stringBuilder42.AppendLine(ref handler);
				if (!string.IsNullOrWhiteSpace(explanationStep.Note))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder43 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("  <div class=\"step-note\">* ");
					handler.AppendFormatted(explanationStep.Note);
					handler.AppendLiteral("</div>");
					stringBuilder43.AppendLine(ref handler);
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
					StringBuilder stringBuilder44 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
					handler.AppendLiteral("<p style=\"margin:4px 0;\">&bull; ");
					handler.AppendFormatted(warning);
					handler.AppendLiteral("</p>");
					stringBuilder44.AppendLine(ref handler);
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

	internal static bool kcFTpL6e4VcQKwZeQOoo()
	{
		return XsZHtX6eEROA0XUKMcLX == null;
	}
}
