using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public static class BeamColumnMomentReportBuilder
{
	private static object xVFp4j6xOS3X70Wjwm9i;

	public static string cWPxrmakfKM(BeamColumnMomentConnectionItem beamColumnMomentConnectionItem_0, FrameworkElement frameworkElement_0 = null)
	{
		if (beamColumnMomentConnectionItem_0?.Input == null)
		{
			return null;
		}
		if (beamColumnMomentConnectionItem_0.Result == null)
		{
			beamColumnMomentConnectionItem_0.Result = BeamColumnMomentCalculator.Calculate(beamColumnMomentConnectionItem_0.Input);
		}
		string string_ = null;
		if (frameworkElement_0 != null && !(frameworkElement_0.ActualWidth <= 10.0) && frameworkElement_0.ActualHeight > 10.0)
		{
			try
			{
				string_ = KwUxrcksvA6(frameworkElement_0);
			}
			catch
			{
				string_ = null;
			}
		}
		string contents = z7NxrjJ2M5K(beamColumnMomentConnectionItem_0, string_);
		string tempPath = Path.GetTempPath();
		string path = $"ThuyetMinh_Moment_{beamColumnMomentConnectionItem_0.ConnectionId}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
		string text = Path.Combine(tempPath, path);
		File.WriteAllText(text, contents, Encoding.UTF8);
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true
			});
		}
		catch
		{
		}
		return text;
	}

	public static string z7NxrjJ2M5K(BeamColumnMomentConnectionItem beamColumnMomentConnectionItem_0, string string_0)
	{
		BeamColumnMomentDesignInput input = beamColumnMomentConnectionItem_0.Input;
		BeamColumnMomentDesignResult result = beamColumnMomentConnectionItem_0.Result;
		bool flag = result.OverallState == MomentCheckState.Pass;
		string value = (flag ? "#2EA043" : "#F85149");
		string value2 = ((!flag) ? "KHÔNG ĐẠT YÊU CẦU CHỊU LỰC" : "ĐẠT YÊU CẦU CHỊU LỰC");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("  <meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("  <title>Thuyết Minh Liên Kết Moment Cột - Dầm TCVN 5575:2024</title>");
		stringBuilder.AppendLine("  <style>");
		stringBuilder.AppendLine("    @page { size: A4 portrait; margin: 15mm 12mm 15mm 12mm; }");
		stringBuilder.AppendLine("    body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; color: #24292F; line-height: 1.45; margin: 0; padding: 0; font-size: 11pt; }");
		stringBuilder.AppendLine("    .container { max-width: 900px; margin: 0 auto; }");
		stringBuilder.AppendLine("    .header { border-bottom: 2px solid #0969DA; padding-bottom: 8px; margin-bottom: 16px; }");
		stringBuilder.AppendLine("    .header h1 { font-size: 16pt; margin: 0 0 4px 0; color: #0969DA; text-transform: uppercase; }");
		stringBuilder.AppendLine("    .header .sub { font-size: 10pt; color: #57606A; font-weight: 500; }");
		stringBuilder.AppendLine("    .status-badge { display: inline-block; padding: 6px 14px; font-weight: bold; border-radius: 6px; font-size: 11pt; color: white; margin-bottom: 14px; }");
		stringBuilder.AppendLine("    h2 { font-size: 12pt; color: #1F2328; border-left: 4px solid #0969DA; padding-left: 8px; margin-top: 18px; margin-bottom: 8px; text-transform: uppercase; }");
		stringBuilder.AppendLine("    table { width: 100%; border-collapse: collapse; margin-bottom: 14px; font-size: 9.5pt; }");
		stringBuilder.AppendLine("    th, td { border: 1px solid #D0D7DE; padding: 5px 7px; }");
		stringBuilder.AppendLine("    th { background-color: #F6F8FA; color: #1F2328; font-weight: 600; text-align: center; }");
		stringBuilder.AppendLine("    .center { text-align: center; }");
		stringBuilder.AppendLine("    .right { text-align: right; }");
		stringBuilder.AppendLine("    .bold { font-weight: bold; }");
		stringBuilder.AppendLine("    .img-box { text-align: center; margin: 12px 0; }");
		stringBuilder.AppendLine("    .img-box img { max-width: 95%; max-height: 280px; border: 1px solid #D0D7DE; border-radius: 6px; }");
		stringBuilder.AppendLine("    .tag-pass { background-color: #DAFBE1; color: #1A7F37; padding: 2px 6px; border-radius: 4px; font-weight: bold; }");
		stringBuilder.AppendLine("    .tag-fail { background-color: #FFEBE9; color: #CF222E; padding: 2px 6px; border-radius: 4px; font-weight: bold; }");
		stringBuilder.AppendLine("    .tag-info { background-color: #DDF4FF; color: #0969DA; padding: 2px 6px; border-radius: 4px; font-weight: bold; }");
		stringBuilder.AppendLine("    .page-break { page-break-after: always; }");
		stringBuilder.AppendLine("  </style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<div class=\"header\">");
		stringBuilder.AppendLine("  <h1>THIẾT KẾ LIÊN KẾT MOMENT CỘT - DẦM (MẶT BÍCH)</h1>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(100, 3, stringBuilder2);
		handler.AppendLiteral("  <div class=\"sub\">Tiêu chuẩn: TCVN 5575:2024 & TCVN 2737:2023 | Nút: <b>");
		handler.AppendFormatted(input.ConnectionId);
		handler.AppendLiteral("</b> (");
		handler.AppendFormatted(input.Story);
		handler.AppendLiteral(") | Ngày xuất: ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy HH:mm");
		handler.AppendLiteral("</div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("</div>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder2);
		handler.AppendLiteral("<div class=\"status-badge\" style=\"background-color: ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(";\">");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
		handler.AppendLiteral("  KẾT LUẬN: ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral(" — TỶ SỐ KHỐNG CHẾ MAX FS = ");
		handler.AppendFormatted(result.MaxRatio * 100.0, "F1");
		handler.AppendLiteral("% (Tổ hợp: ");
		handler.AppendFormatted(result.GovCombo);
		handler.AppendLiteral(")");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("</div>");
		if (!string.IsNullOrEmpty(string_0))
		{
			stringBuilder.AppendLine("<div class=\"img-box\">");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(71, 1, stringBuilder2);
			handler.AppendLiteral("  <img src=\"data:image/png;base64,");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("\" alt=\"Mô hình 3D Liên kết Moment\" />");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder.AppendLine("  <div style=\"font-size: 8.5pt; color: #57606A; margin-top: 4px;\">Hình: Mô hình không gian 3D liên kết dầm-mặt bích-cột</div>");
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("<h2>1. THÔNG SỐ HÌNH HỌC VÀ VẬT LIỆU</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("  <tr><th>Cấu kiện</th><th>Kích thước (mm)</th><th>Vật liệu</th><th>Cường độ tính toán</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 6, stringBuilder2);
		handler.AppendLiteral("  <tr><td><b>Dầm I</b></td><td>");
		handler.AppendFormatted(input.BeamHeightMm);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.BeamFlangeWidthMm);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.BeamWebThicknessMm);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.BeamFlangeThicknessMm);
		handler.AppendLiteral("</td><td>Thép ");
		handler.AppendFormatted(input.SteelGrade);
		handler.AppendLiteral("</td><td>fyd = ");
		handler.AppendFormatted(input.SteelFyMpa / input.GammaM, "F1");
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 6, stringBuilder2);
		handler.AppendLiteral("  <tr><td><b>Cột H</b></td><td>");
		handler.AppendFormatted(input.ColHeightMm);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.ColFlangeWidthMm);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.ColWebThicknessMm);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.ColFlangeThicknessMm);
		handler.AppendLiteral("</td><td>Thép ");
		handler.AppendFormatted(input.SteelGrade);
		handler.AppendLiteral("</td><td>fyd = ");
		handler.AppendFormatted(input.SteelFyMpa / input.GammaM, "F1");
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(91, 5, stringBuilder2);
		handler.AppendLiteral("  <tr><td><b>Mặt bích</b></td><td>H=");
		handler.AppendFormatted(input.PlateHeightMm);
		handler.AppendLiteral(", B=");
		handler.AppendFormatted(input.PlateWidthMm);
		handler.AppendLiteral(", t=");
		handler.AppendFormatted(input.PlateThicknessMm);
		handler.AppendLiteral(" mm</td><td>Thép ");
		handler.AppendFormatted(input.SteelGrade);
		handler.AppendLiteral("</td><td>f_yd = ");
		handler.AppendFormatted(input.SteelFyMpa / input.GammaM, "F1");
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(105, 7, stringBuilder2);
		handler.AppendLiteral("  <tr><td><b>Bu lông</b></td><td>");
		handler.AppendFormatted(input.BoltRowCount * 2);
		handler.AppendLiteral(" bu lông ");
		handler.AppendFormatted(input.BoltGrade);
		handler.AppendLiteral(" M");
		handler.AppendFormatted(input.BoltDiameterMm, "F0");
		handler.AppendLiteral(" (G=");
		handler.AppendFormatted(input.BoltGaugeGMm);
		handler.AppendLiteral("mm)</td><td>Cấp ");
		handler.AppendFormatted(input.BoltGrade);
		handler.AppendLiteral("</td><td>fvb = ");
		handler.AppendFormatted(input.BoltFvbMpa);
		handler.AppendLiteral(" MPa, ftb = ");
		handler.AppendFormatted(input.BoltFtbMpa);
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(109, 4, stringBuilder2);
		handler.AppendLiteral("  <tr><td><b>Đường hàn</b></td><td>hwf = ");
		handler.AppendFormatted(input.WeldFlangeLegHwfMm);
		handler.AppendLiteral(" mm, hww = ");
		handler.AppendFormatted(input.WeldWebLegHwwMm);
		handler.AppendLiteral(" mm</td><td>Que hàn ");
		handler.AppendFormatted(input.WeldElectrode);
		handler.AppendLiteral("</td><td>(βfw)min.γc = ");
		handler.AppendFormatted(result.WeldLimitStressMpa, "F1");
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>2. BẢNG KIỂM TOÁN CÁC ĐIỀU KIỆN KHỐNG CHẾ (TCVN 5575:2024)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("  <tr><th>STT</th><th>Hạng mục kiểm tra</th><th>Tiêu chuẩn</th><th>Công thức</th><th>Diễn giải thế số</th><th>Kết quả so sánh</th><th>Tỷ số</th><th>Đánh giá</th></tr>");
		foreach (BeamColumnMomentCheckItem checkItem in result.CheckItems)
		{
			string value3;
			if (checkItem.State != MomentCheckState.Pass)
			{
				value3 = ((checkItem.State == MomentCheckState.Fail) ? "tag-fail" : "tag-info");
			}
			else
			{
				value3 = "tag-pass";
			}
			stringBuilder.AppendLine("  <tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\">");
			handler.AppendFormatted(checkItem.Stt);
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
			handler.AppendLiteral("    <td><b>");
			handler.AppendFormatted(checkItem.Title);
			handler.AppendLiteral("</b></td>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("    <td>");
			handler.AppendFormatted(checkItem.StandardClause);
			handler.AppendLiteral("</td>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
			handler.AppendLiteral("    <td><code>");
			handler.AppendFormatted(checkItem.Formula);
			handler.AppendLiteral("</code></td>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("    <td>");
			handler.AppendFormatted(checkItem.Substitution);
			handler.AppendLiteral("</td>");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center bold\">");
			handler.AppendFormatted(checkItem.ResultComparison);
			handler.AppendLiteral("</td>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center bold\">");
			handler.AppendFormatted(checkItem.RatioText);
			handler.AppendLiteral("</td>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\"><span class=\"");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(checkItem.StateText);
			handler.AppendLiteral("</span></td>");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder.AppendLine("  </tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>3. MA TRẬN KIỂM TRA TẤT CẢ CÁC TỔ HỢP TẢI TRỌNG (ULS)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("  <tr><th>Tổ hợp</th><th>M (kNm)</th><th>N (kN)</th><th>V (kN)</th><th>Cắt Bu Lông</th><th>Kéo Bu Lông</th><th>Cắt-Kéo Bu Lông</th><th>Uốn Mặt Bích</th><th>Đường Hàn</th><th>Max FS</th><th>Kết luận</th></tr>");
		foreach (BeamColumnMomentComboResult comboResult in result.ComboResults)
		{
			string value4 = ((comboResult.State == MomentCheckState.Pass) ? "tag-pass" : "tag-fail");
			stringBuilder.AppendLine("  <tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
			handler.AppendLiteral("    <td><b>");
			handler.AppendFormatted(comboResult.ComboName);
			handler.AppendLiteral("</b></td>");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"right\">");
			handler.AppendFormatted(comboResult.MomentKnm, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"right\">");
			handler.AppendFormatted(comboResult.AxialKn, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"right\">");
			handler.AppendFormatted(comboResult.ShearKn, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder23.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\">");
			handler.AppendFormatted(comboResult.BoltShearRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder24.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\">");
			handler.AppendFormatted(comboResult.BoltTensionRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\">");
			handler.AppendFormatted(comboResult.BoltCombinedRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\">");
			handler.AppendFormatted(comboResult.EndPlateRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\">");
			handler.AppendFormatted(comboResult.WeldRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center bold\">");
			handler.AppendFormatted(comboResult.MaxRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			handler.AppendLiteral("    <td class=\"center\"><span class=\"");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("\">");
			handler.AppendFormatted((comboResult.State == MomentCheckState.Pass) ? "ĐẠT" : "K.ĐẠT");
			handler.AppendLiteral("</span></td>");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder.AppendLine("  </tr>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<div style=\"margin-top: 24px; font-size: 9pt; color: #57606A; text-align: right;\">");
		stringBuilder.AppendLine("  <i>HtStructural — Giải pháp BIM & Kết cấu thép tiêu chuẩn TCVN</i>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	public static void naXxrNK7fhj(IEnumerable<BeamColumnMomentConnectionItem> ienumerable_0, string string_0)
	{
		if (ienumerable_0 == null || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Mã nút,Cấu kiện Dầm,Cấu kiện Cột,Tầng,Mặt bích,Bu lông,Que hàn,Max FS (%),Trạng thái,Tổ hợp khống chế");
		foreach (BeamColumnMomentConnectionItem item in ienumerable_0)
		{
			if (item.Result == null)
			{
				item.Result = BeamColumnMomentCalculator.Calculate(item.Input);
			}
			BeamColumnMomentDesignInput input = item.Input;
			BeamColumnMomentDesignResult result = item.Result;
			string value = $"{input.PlateHeightMm}x{input.PlateWidthMm}x{input.PlateThicknessMm}";
			string value2 = $"{input.BoltRowCount * 2}x{input.BoltGrade} M{input.BoltDiameterMm:F0}";
			string value3 = $"hwf={input.WeldFlangeLegHwfMm}/hww={input.WeldWebLegHwwMm}";
			string value4 = ((result.OverallState != MomentCheckState.Pass) ? "KHONG DAT" : "DAT");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(27, 10, stringBuilder2);
			handler.AppendLiteral("\"");
			handler.AppendFormatted(item.ConnectionId);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(input.BeamName);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(input.ColumnName);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(input.Story);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("\",");
			handler.AppendFormatted(result.MaxRatio * 100.0, "F1");
			handler.AppendLiteral(",\"");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(result.GovCombo);
			handler.AppendLiteral("\"");
			stringBuilder2.AppendLine(ref handler);
		}
		File.WriteAllText(string_0, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	private static string KwUxrcksvA6(object object_1)
	{
		int num = (int)((FrameworkElement)object_1).ActualWidth;
		int num2 = (int)((FrameworkElement)object_1).ActualHeight;
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(num, num2, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)object_1);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	internal static bool inS4xL6xqAM9oxiDjCTA()
	{
		return xVFp4j6xOS3X70Wjwm9i == null;
	}
}
