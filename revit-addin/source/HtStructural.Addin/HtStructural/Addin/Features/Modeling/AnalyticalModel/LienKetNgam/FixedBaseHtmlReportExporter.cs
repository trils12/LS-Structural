using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public static class FixedBaseHtmlReportExporter
{
	internal static object WhO3AY6jXw3DLPDcjP8D;

	private static string E(object value)
	{
		return WebUtility.HtmlEncode(Convert.ToString(value, CultureInfo.InvariantCulture));
	}

	public static void GCwxyiBVAur(string string_0, FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseDesignResult fixedBaseDesignResult_0, FixedBaseComboForce fixedBaseComboForce_0, byte[] byte_0)
	{
		if (fixedBaseDesignInput_0 != null && fixedBaseDesignResult_0 != null)
		{
			string contents = NN6xylVLACB(fixedBaseDesignInput_0, fixedBaseDesignResult_0, fixedBaseComboForce_0, byte_0);
			File.WriteAllText(string_0, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
	}

	public static void cE1xyeCybFA(string string_0, object object_1, FixedBaseDesignResult fixedBaseDesignResult_0)
	{
		if (fixedBaseDesignResult_0 == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("STT,Hạng mục,Nội dung kiểm tra,Công thức,Giá trị tính,Giới hạn,Tỷ số huy động,Đánh giá,Tiêu chuẩn tham chiếu,Ghi chú");
		foreach (FixedBaseCheckItem checkItem in fixedBaseDesignResult_0.CheckItems)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(27, 10, stringBuilder2);
			handler.AppendFormatted(checkItem.Index);
			handler.AppendLiteral(",\"");
			handler.AppendFormatted(checkItem.Category);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.Description);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.Formula);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.CalculatedValue);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.LimitValue);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.RatioPercentText);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.State);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.StandardRef);
			handler.AppendLiteral("\",\"");
			handler.AppendFormatted(checkItem.Note);
			handler.AppendLiteral("\"");
			stringBuilder2.AppendLine(ref handler);
		}
		File.WriteAllText(string_0, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	public static string NN6xylVLACB(FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseDesignResult fixedBaseDesignResult_0, FixedBaseComboForce fixedBaseComboForce_0, byte[] byte_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("<title>Thuyết minh Kiểm toán Chân cột Ngàm — ");
		handler.AppendFormatted(E(fixedBaseDesignInput_0.ColumnName));
		handler.AppendLiteral("</title>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 25px; background: #f8fafc; color: #1e293b; line-height: 1.6; }");
		stringBuilder.AppendLine(".container { max-width: 960px; margin: 0 auto; background: #ffffff; padding: 40px; border-radius: 8px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); }");
		stringBuilder.AppendLine("h1 { font-size: 20px; color: #0f172a; border-bottom: 2px solid #0284c7; padding-bottom: 8px; margin-bottom: 16px; text-transform: uppercase; }");
		stringBuilder.AppendLine("h2 { font-size: 15px; color: #0369a1; margin-top: 25px; margin-bottom: 10px; border-left: 4px solid #0284c7; padding-left: 10px; }");
		stringBuilder.AppendLine("table { width: 100%; border-collapse: collapse; margin: 12px 0 20px 0; font-size: 13px; }");
		stringBuilder.AppendLine("th, td { border: 1px solid #cbd5e1; padding: 7px 10px; text-align: left; vertical-align: middle; }");
		stringBuilder.AppendLine("th { background: #f1f5f9; color: #334155; font-weight: 600; text-align: center; }");
		stringBuilder.AppendLine(".center { text-align: center; }");
		stringBuilder.AppendLine(".right { text-align: right; }");
		stringBuilder.AppendLine(".pass { color: #16a34a; font-weight: bold; }");
		stringBuilder.AppendLine(".fail { color: #dc2626; font-weight: bold; }");
		stringBuilder.AppendLine(".review { color: #d97706; font-weight: bold; }");
		stringBuilder.AppendLine(".badge { display: inline-block; padding: 4px 12px; border-radius: 4px; font-weight: bold; color: #ffffff; font-size: 13px; }");
		stringBuilder.AppendLine(".badge-pass { background: #16a34a; }");
		stringBuilder.AppendLine(".badge-fail { background: #dc2626; }");
		stringBuilder.AppendLine(".badge-review { background: #d97706; }");
		stringBuilder.AppendLine(".step-card { background: #f8fafc; border: 1px solid #e2e8f0; border-left: 3px solid #0284c7; border-radius: 6px; padding: 12px 16px; margin-bottom: 12px; }");
		stringBuilder.AppendLine(".step-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 6px; }");
		stringBuilder.AppendLine(".step-title { font-weight: bold; font-size: 13.5px; color: #0f172a; }");
		stringBuilder.AppendLine(".step-formula { background: #f1f5f9; border: 1px solid #e2e8f0; border-radius: 4px; padding: 6px 10px; margin: 5px 0; font-family: Consolas, monospace; font-size: 12.5px; color: #b45309; }");
		stringBuilder.AppendLine(".step-eval { font-weight: bold; font-size: 12.5px; margin-top: 5px; }");
		stringBuilder.AppendLine(".step-note { font-size: 11.5px; font-style: italic; color: #64748b; margin-top: 4px; }");
		stringBuilder.AppendLine(".meta-box { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; padding: 12px 16px; margin-bottom: 16px; font-size: 13.5px; }");
		stringBuilder.AppendLine("@media print { body { background: #fff; margin: 0; } .container { box-shadow: none; padding: 0; max-width: 100%; } .step-card { break-inside: avoid; } }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>THUYẾT MINH KIỂM TOÁN CHÂN CỘT NGÀM THÉP CHỮ I/H — TCVN 5575:2024</h1>");
		stringBuilder.AppendLine("<div class=\"meta-box\">");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(150, 6, stringBuilder2);
		handler.AppendLiteral("<p style=\"margin:2px 0;\"><strong>Cột kiểm toán:</strong> ");
		handler.AppendFormatted(E(fixedBaseDesignInput_0.ColumnName));
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tầng:</strong> ");
		handler.AppendFormatted(E(fixedBaseDesignInput_0.Story));
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tiết diện cột:</strong> H");
		handler.AppendFormatted(fixedBaseDesignInput_0.HeightMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeWidthMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebThicknessMm, "0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeThicknessMm, "0");
		handler.AppendLiteral("</p>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(114, 6, stringBuilder2);
		handler.AppendLiteral("<p style=\"margin:2px 0;\"><strong>Bản đế:</strong> ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateLengthMm, "0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateWidthMm, "0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateThicknessMm, "0");
		handler.AppendLiteral(" mm &nbsp;|&nbsp; <strong>Bu lông neo:</strong> ");
		handler.AppendFormatted(fixedBaseDesignInput_0.TotalBoltCount);
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltSizeName);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(fixedBaseDesignInput_0.AnchorSteelName);
		handler.AppendLiteral(")</p>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(189, 4, stringBuilder2);
		handler.AppendLiteral("<p style=\"margin:2px 0;\"><strong>Tổ hợp khống chế:</strong> <span style=\"color:#0284c7; font-weight:bold;\">");
		handler.AppendFormatted(E(fixedBaseDesignResult_0.GoverningComboName));
		handler.AppendLiteral("</span> &nbsp;|&nbsp; <strong>Nội lực ULS:</strong> N = ");
		handler.AppendFormatted(fixedBaseComboForce_0?.AxialKn, "F2");
		handler.AppendLiteral(" kN, V = ");
		handler.AppendFormatted(fixedBaseComboForce_0?.ResultantShearKn, "F2");
		handler.AppendLiteral(" kN, M = ");
		handler.AppendFormatted(fixedBaseComboForce_0?.MomentXKnm, "F2");
		handler.AppendLiteral(" kNm</p>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("</div>");
		string value;
		if (fixedBaseDesignResult_0.OverallState != FixedBaseCheckState.Pass)
		{
			value = ((fixedBaseDesignResult_0.OverallState != FixedBaseCheckState.Fail) ? "badge-review" : "badge-fail");
		}
		else
		{
			value = "badge-pass";
		}
		string value2;
		if (fixedBaseDesignResult_0.OverallState != FixedBaseCheckState.Pass)
		{
			value2 = ((fixedBaseDesignResult_0.OverallState != FixedBaseCheckState.Fail) ? "CẦN LƯU Ý" : "KHÔNG ĐẠT");
		}
		else
		{
			value2 = "ĐẠT AN TOÀN";
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(153, 3, stringBuilder2);
		handler.AppendLiteral("<p style=\"font-size:14px;\"><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\">");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("</span> &nbsp;&nbsp; (Hệ số huy động lớn nhất: <strong>");
		handler.AppendFormatted(fixedBaseDesignResult_0.OverallRatioPercentText);
		handler.AppendLiteral("</strong>)</p>");
		stringBuilder7.AppendLine(ref handler);
		if (byte_0 != null && byte_0.Length != 0)
		{
			stringBuilder.AppendLine("<div style=\"text-align:center; margin: 20px 0;\">");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(190, 1, stringBuilder2);
			handler.AppendLiteral("<img style=\"max-width:100%; max-height:420px; border:1px solid #e2e8f0; border-radius:6px; box-shadow:0 2px 4px rgba(0,0,0,0.05);\" alt=\"Liên kết chân cột ngàm\" src=\"data:image/png;base64,");
			handler.AppendFormatted(Convert.ToBase64String(byte_0));
			handler.AppendLiteral("\"/>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder.AppendLine("<p style=\"font-size:11.5px; color:#64748b; margin-top:4px; font-style:italic;\">Mô phỏng 3D liên kết chân cột ngàm I/H với sườn cánh, bu lông neo và vùng nén móng ULS</p>");
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("<h2>1. Thông số hình học &amp; Vật liệu tính toán</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th style=\"width:35%;\">Bộ phận &amp; Hạng mục</th><th style=\"width:15%;\">Ký hiệu</th><th style=\"width:35%;\">Giá trị thiết kế</th><th style=\"width:15%;\">Đơn vị</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều cao tiết diện cột</td><td class=\"center\">H</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.HeightMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bề rộng bản cánh cột</td><td class=\"center\">B</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeWidthMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(109, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bề dày bản bụng / cánh</td><td class=\"center\">tw / tf</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.WebThicknessMm, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FlangeThicknessMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(125, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bản đế thép (Dài x Rộng x Dày)</td><td class=\"center\">Lp x Bp x tp</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateLengthMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateWidthMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(fixedBaseDesignInput_0.PlateThicknessMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(110, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Vật liệu thép kết cấu</td><td class=\"center\">fy / fyd</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.FyMpa, "F0");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(fixedBaseDesignInput_0.FyMpa / fixedBaseDesignInput_0.GammaM, "F2");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bê tông móng</td><td class=\"center\">Rb / qd</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.RbMpa, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(fixedBaseDesignResult_0.LimitBearingStressMpa, "F2");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(127, 4, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bu lông neo (");
		handler.AppendFormatted(fixedBaseDesignInput_0.TotalBoltCount);
		handler.AppendLiteral(" thanh)</td><td class=\"center\">db / Asa / fba</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltDiameterMm, "F0");
		handler.AppendLiteral(" mm / ");
		handler.AppendFormatted(fixedBaseDesignInput_0.BoltAsaMm2, "F0");
		handler.AppendLiteral(" mm² / ");
		handler.AppendFormatted(0.8 * fixedBaseDesignInput_0.AnchorFyMpa, "F1");
		handler.AppendLiteral(" MPa</td><td class=\"center\">-</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(121, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Đường hàn góc cánh / bụng</td><td class=\"center\">hwf / hww</td><td>");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldSizeFlangeMm, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldSizeWebMm, "F1");
		handler.AppendLiteral(" (Que ");
		handler.AppendFormatted(fixedBaseDesignInput_0.WeldRodName);
		handler.AppendLiteral(")</td><td class=\"center\">mm</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>2. Bảng tổng hợp đối soát kiểm toán (8 cột chuẩn vàng Gold)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th>STT</th><th>Hạng mục kiểm tra</th><th>Công thức kiểm tra</th><th>Diễn giải thế số</th><th>Giá trị tính</th><th>Giới hạn</th><th>Tỷ số huy động</th><th>Đánh giá</th><th>Tiêu chuẩn tham chiếu</th></tr>");
		foreach (FixedBaseCheckItem checkItem in fixedBaseDesignResult_0.CheckItems)
		{
			string value3;
			if (checkItem.State != FixedBaseCheckState.Pass)
			{
				value3 = ((checkItem.State != FixedBaseCheckState.Fail) ? "review" : "fail");
			}
			else
			{
				value3 = "pass";
			}
			string value4;
			if (checkItem.State != FixedBaseCheckState.Pass)
			{
				value4 = ((checkItem.State != FixedBaseCheckState.Fail) ? "LƯU Ý" : "K.ĐẠT");
			}
			else
			{
				value4 = "ĐẠT (OK)";
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(297, 11, stringBuilder2);
			handler.AppendLiteral("<tr><td class=\"center\">");
			handler.AppendFormatted(checkItem.Index);
			handler.AppendLiteral("</td><td><strong>");
			handler.AppendFormatted(E(checkItem.Name));
			handler.AppendLiteral("</strong><br/><small style=\"color:#64748b;\">");
			handler.AppendFormatted(E(checkItem.Description));
			handler.AppendLiteral("</small></td><td><code>");
			handler.AppendFormatted(E(checkItem.Formula));
			handler.AppendLiteral("</code></td><td><small>");
			handler.AppendFormatted(E(checkItem.Substitution));
			handler.AppendLiteral("</small></td><td class=\"center\">");
			handler.AppendFormatted(E(checkItem.CalculatedValue));
			handler.AppendLiteral("</td><td class=\"center\">");
			handler.AppendFormatted(E(checkItem.LimitValue));
			handler.AppendLiteral("</td><td class=\"center\"><strong>");
			handler.AppendFormatted(checkItem.RatioPercentText);
			handler.AppendLiteral("</strong></td><td class=\"center ");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("</td><td style=\"font-size:11.5px;\">");
			handler.AppendFormatted(E(checkItem.StandardRef));
			handler.AppendLiteral("</td></tr>");
			stringBuilder17.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</table>");
		if (fixedBaseDesignResult_0.Panels != null && fixedBaseDesignResult_0.Panels.Count > 0)
		{
			stringBuilder.AppendLine("<h2>3. Bảng phân tích mô-men uốn và chiều dày các ô bản đế (Panels)</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th>Mã ô</th><th>Loại liên kết</th><th>Cạnh a (mm)</th><th>Cạnh b (mm)</th><th>Tỷ số b/a</th><th>M_max (N·mm/mm)</th><th>tp,req (mm)</th><th>Đánh giá</th></tr>");
			foreach (FixedBasePlatePanelResult panel in fixedBaseDesignResult_0.Panels)
			{
				string value5 = ((!panel.IsGoverning) ? "" : "style=\"background:#fef9c3; font-weight:bold;\"");
				string value6 = ((!panel.IsGoverning) ? "<span style=\"color:#16a34a;\">Thỏa mãn</span>" : "<span style=\"color:#b45309;\">★ Khống chế</span>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(186, 9, stringBuilder2);
				handler.AppendLiteral("<tr ");
				handler.AppendFormatted(value5);
				handler.AppendLiteral("><td class=\"center\">");
				handler.AppendFormatted(E(panel.ShortCode));
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(E(panel.TypeName));
				handler.AppendLiteral("</td><td class=\"center\">");
				handler.AppendFormatted(panel.DimA, "F0");
				handler.AppendLiteral("</td><td class=\"center\">");
				handler.AppendFormatted(panel.DimD, "F0");
				handler.AppendLiteral("</td><td class=\"center\">");
				handler.AppendFormatted(panel.Ratio, "F2");
				handler.AppendLiteral("</td><td class=\"right\">");
				handler.AppendFormatted(panel.MomentM, "F1");
				handler.AppendLiteral("</td><td class=\"center\">");
				handler.AppendFormatted(panel.ThicknessReq, "F1");
				handler.AppendLiteral("</td><td class=\"center\">");
				handler.AppendFormatted(value6);
				handler.AppendLiteral("</td></tr>");
				stringBuilder18.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</table>");
		}
		stringBuilder.AppendLine("<h2>4. Báo cáo thuyết minh tính toán chi tiết (Chuẩn Excel TCVN 5575:2024)</h2>");
		stringBuilder.AppendLine("<pre style=\"background:#f8fafc; border:1px solid #cbd5e1; border-radius:6px; padding:16px; font-family:Consolas, 'Courier New', monospace; font-size:12px; line-height:1.45; overflow-x:auto; white-space:pre-wrap; color:#1e293b;\">");
		stringBuilder.AppendLine(E(fixedBaseDesignResult_0.FullExplanationText));
		stringBuilder.AppendLine("</pre>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	internal static bool tYwjgo6j0YDSr6qCpi0d()
	{
		return WhO3AY6jXw3DLPDcjP8D == null;
	}
}
