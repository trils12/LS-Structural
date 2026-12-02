using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBaseHtmlReportExporter
{
	internal static object pwRf9K6c9J3JGoc65RTh;

	private static string E(object value)
	{
		return WebUtility.HtmlEncode(Convert.ToString(value, CultureInfo.InvariantCulture));
	}

	public static void Export(string path, PinnedBaseDesignInput input, PinnedBaseDesignResult result, byte[] png)
	{
		if (input != null && result != null)
		{
			string contents = OixxuwnG68p(input, result, png);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
	}

	public static void oD2xuhba8iF(PinnedBaseDesignInput pinnedBaseDesignInput_0, PinnedBaseDesignResult pinnedBaseDesignResult_0, byte[] byte_0 = null)
	{
		if (pinnedBaseDesignInput_0 != null && pinnedBaseDesignResult_0 != null)
		{
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_ChanCotKhop_{pinnedBaseDesignInput_0.ColumnName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			Export(text, pinnedBaseDesignInput_0, pinnedBaseDesignResult_0, byte_0);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	public static string OixxuwnG68p(PinnedBaseDesignInput pinnedBaseDesignInput_0, PinnedBaseDesignResult pinnedBaseDesignResult_0, byte[] byte_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"utf-8\"/>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("<title>Thuyết minh Kiểm toán Chân cột Khớp — ");
		handler.AppendFormatted(E(pinnedBaseDesignInput_0.ColumnName));
		handler.AppendLiteral("</title>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 30px; background: #f8fafc; color: #1e293b; line-height: 1.6; }");
		stringBuilder.AppendLine(".container { max-width: 920px; margin: 0 auto; background: #ffffff; padding: 40px; border-radius: 8px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); }");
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
		stringBuilder.AppendLine("code { font-family: Consolas, monospace; background: #f1f5f9; padding: 2px 5px; border-radius: 3px; font-size: 12.5px; color: #b45309; }");
		stringBuilder.AppendLine(".step-card { background: #f8fafc; border: 1px solid #e2e8f0; border-left: 3px solid #0284c7; border-radius: 6px; padding: 12px 16px; margin-bottom: 12px; }");
		stringBuilder.AppendLine(".step-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 6px; }");
		stringBuilder.AppendLine(".step-title { font-weight: bold; font-size: 13.5px; color: #0f172a; }");
		stringBuilder.AppendLine(".step-clause { font-size: 12px; color: #64748b; }");
		stringBuilder.AppendLine(".step-formula { background: #f1f5f9; border: 1px solid #e2e8f0; border-radius: 4px; padding: 6px 10px; margin: 5px 0; font-family: Consolas, monospace; font-size: 12.5px; color: #b45309; }");
		stringBuilder.AppendLine(".step-sub { background: #ffffff; border: 1px solid #e2e8f0; border-radius: 4px; padding: 6px 10px; margin: 5px 0; font-family: Consolas, monospace; font-size: 12px; color: #334155; }");
		stringBuilder.AppendLine(".step-eval { font-weight: bold; font-size: 12.5px; margin-top: 5px; }");
		stringBuilder.AppendLine(".step-note { font-size: 11.5px; font-style: italic; color: #64748b; margin-top: 4px; }");
		stringBuilder.AppendLine(".meta-box { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; padding: 12px 16px; margin-bottom: 16px; font-size: 13.5px; }");
		stringBuilder.AppendLine(".meta-box strong { color: #0f172a; }");
		stringBuilder.AppendLine(".role-badge { display: inline-block; padding: 2px 7px; border-radius: 3px; font-size: 11px; font-weight: bold; }");
		stringBuilder.AppendLine(".role-gov { background: #fef3c7; color: #b45309; border: 1px solid #fcd34d; }");
		stringBuilder.AppendLine(".role-sub { background: #f1f5f9; color: #64748b; }");
		stringBuilder.AppendLine("@media print { body { background: #fff; margin: 0; } .container { box-shadow: none; padding: 0; max-width: 100%; } .step-card { break-inside: avoid; } }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>KIỂM TOÁN LIÊN KẾT CHÂN CỘT KHỚP THÉP CHỮ I/H — TCVN 5575:2024</h1>");
		stringBuilder.AppendLine("<div class=\"meta-box\">");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(217, 5, stringBuilder2);
		handler.AppendLiteral("<p style=\"margin:2px 0;\"><strong>Cột:</strong> ");
		handler.AppendFormatted(E(pinnedBaseDesignInput_0.ColumnName));
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tầng:</strong> ");
		handler.AppendFormatted(E(pinnedBaseDesignInput_0.Story));
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Tiết diện cột:</strong> ");
		handler.AppendFormatted(E(pinnedBaseDesignInput_0.SectionText));
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Bản đế:</strong> ");
		handler.AppendFormatted(E(pinnedBaseDesignInput_0.PlateText));
		handler.AppendLiteral(" &nbsp;|&nbsp; <strong>Bu lông:</strong> ");
		handler.AppendFormatted(E(pinnedBaseDesignInput_0.BoltText));
		handler.AppendLiteral("</p>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(180, 2, stringBuilder2);
		handler.AppendLiteral("<p style=\"margin:2px 0;\"><strong>Tổ hợp nguy hiểm nhất:</strong> <span style=\"color:#0284c7; font-weight:bold;\">");
		handler.AppendFormatted(E(pinnedBaseDesignResult_0.GoverningComboName));
		handler.AppendLiteral("</span> &nbsp;|&nbsp; <strong>Hạng mục nguy hiểm nhất:</strong> ");
		handler.AppendFormatted(E(pinnedBaseDesignResult_0.MaxRatioCheckName));
		handler.AppendLiteral("</p>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("</div>");
		string value;
		if (pinnedBaseDesignResult_0.OverallText == "ĐẠT")
		{
			value = "badge-pass";
		}
		else
		{
			value = ((pinnedBaseDesignResult_0.OverallText == "KHÔNG ĐẠT") ? "badge-fail" : "badge-review");
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(153, 3, stringBuilder2);
		handler.AppendLiteral("<p style=\"font-size:14px;\"><strong>KẾT LUẬN TỔNG THỂ:</strong> <span class=\"badge ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\">");
		handler.AppendFormatted(E(pinnedBaseDesignResult_0.OverallText));
		handler.AppendLiteral("</span> &nbsp;&nbsp; (Hệ số huy động lớn nhất: <strong>");
		handler.AppendFormatted(pinnedBaseDesignResult_0.MaxRatio, "F3");
		handler.AppendLiteral("</strong>)</p>");
		stringBuilder6.AppendLine(ref handler);
		if (byte_0 != null && byte_0.Length != 0)
		{
			stringBuilder.AppendLine("<div style=\"text-align:center; margin: 20px 0;\">");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(185, 1, stringBuilder2);
			handler.AppendLiteral("<img style=\"max-width:100%; max-height:420px; border:1px solid #e2e8f0; border-radius:6px; box-shadow:0 2px 4px rgba(0,0,0,0.05);\" alt=\"Liên kết chân cột\" src=\"data:image/png;base64,");
			handler.AppendFormatted(Convert.ToBase64String(byte_0));
			handler.AppendLiteral("\"/>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder.AppendLine("<p style=\"font-size:11.5px; color:#64748b; margin-top:4px; font-style:italic;\">Mô phỏng hình học 3D liên kết chân cột khớp (Revit / OpenTK Canvas)</p>");
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("<h2>1. Thông số hình học &amp; Vật liệu tính toán</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th style=\"width:35%;\">Bộ phận &amp; Hạng mục</th><th style=\"width:15%;\">Ký hiệu</th><th style=\"width:35%;\">Giá trị thiết kế</th><th style=\"width:15%;\">Đơn vị</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(122, 4, stringBuilder2);
		handler.AppendLiteral("<tr><td>Tiết diện cột chữ I/H</td><td class=\"center\">H x B x tw x tf</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.HeightMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeWidthMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WebThicknessMm, "F1");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FlangeThicknessMm, "F1");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Đầu cột phay tì (truyền nén qua tì)</td><td class=\"center\">—</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.IsEndMilled ? "Có phay tì" : "Không phay tì");
		handler.AppendLiteral("</td><td class=\"center\">—</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Kích thước bản đế</td><td class=\"center\">Lp x Bp x tp</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateLengthMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateWidthMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.PlateThicknessMm, "F0");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(105, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều dày lớp vữa đệm</td><td class=\"center\">t_grout</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.GroutThicknessMm, "F0");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		if (!(pinnedBaseDesignInput_0.FoundationWidthMm <= 0.0) && pinnedBaseDesignInput_0.FoundationLengthMm > 0.0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(115, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>Kích thước bệ móng bê tông</td><td class=\"center\">B_m x L_m</td><td>");
			handler.AppendFormatted(pinnedBaseDesignInput_0.FoundationWidthMm, "F0");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.FoundationLengthMm, "F0");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder12.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Sườn bụng cột</td><td class=\"center\">h_sb x t_sb</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.HasWebStiffener ? $"{pinnedBaseDesignInput_0.WebStiffenerHeightMm:F0} x {pinnedBaseDesignInput_0.WebStiffenerThicknessMm:F1} mm ({pinnedBaseDesignInput_0.WebStiffenerCount} vị trí)" : "Không bố trí");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Sườn cánh cột</td><td class=\"center\">h_sc x t_sc</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.HasFlangeStiffener ? $"{pinnedBaseDesignInput_0.FlangeStiffenerHeightMm:F0} x {pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm:F1} mm ({pinnedBaseDesignInput_0.FlangeStiffenerCount} vị trí)" : "Không bố trí");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(155, 4, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bu lông neo chân cột</td><td class=\"center\">d / n / Asa</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSizeName);
		handler.AppendLiteral(" (d=");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltDiameterMm, "F0");
		handler.AppendLiteral(" mm) &nbsp;|&nbsp; n=");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltCountTotal);
		handler.AppendLiteral(" &nbsp;|&nbsp; Asa=");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltAsaMm2, "F0");
		handler.AppendLiteral(" mm²</td><td class=\"center\">—</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(110, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Khoảng cách bu lông neo</td><td class=\"center\">sx x sy</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSpacingXMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.BoltSpacingYMm, "F0");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(108, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều sâu chôn bu lông neo</td><td class=\"center\">L_neo</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.EmbedmentDepthMm, "F0");
		handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mác thép bu lông neo / fy</td><td class=\"center\">fy_neo</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.AnchorSteelName);
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.AnchorFyMpa, "F0");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder18.AppendLine(ref handler);
		if (!pinnedBaseDesignInput_0.HasShearKey)
		{
			stringBuilder.AppendLine("<tr><td>Then chống cắt</td><td class=\"center\">—</td><td>Không dùng then (Cắt truyền qua ma sát / bu lông)</td><td class=\"center\">—</td></tr>");
		}
		else
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(106, 3, stringBuilder2);
			handler.AppendLiteral("<tr><td>Then chống cắt</td><td class=\"center\">b x t x h</td><td>");
			handler.AppendFormatted(pinnedBaseDesignInput_0.ShearKeyWidthMm, "F0");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.ShearKeyThicknessMm, "F0");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.ShearKeyDepthMm, "F0");
			handler.AppendLiteral("</td><td class=\"center\">mm</td></tr>");
			stringBuilder19.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(162, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Đường hàn liên kết chân cột</td><td class=\"center\">hf_cánh / hf_bụng</td><td>hf cánh = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldSizeFlangeMm, "F0");
		handler.AppendLiteral(" mm &nbsp;|&nbsp; hf bụng = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldSizeWebMm, "F0");
		handler.AppendLiteral(" mm</td><td class=\"center\">mm</td></tr>");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(99, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Que hàn / Fwun</td><td class=\"center\">Fwun</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.WeldRodName);
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FwunMpa, "F0");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(130, 4, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mác thép bản đế &amp; cột</td><td class=\"center\">Mác / fy / fu</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.MaterialPresetName);
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FyMpa, "F0");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FuMpa, "F0");
		handler.AppendLiteral(" (γm = ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.GammaM, "F2");
		handler.AppendLiteral(")</td><td class=\"center\">MPa</td></tr>");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(110, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Bê tông móng</td><td class=\"center\">Cấp / Rb / Rbt</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.ConcreteName);
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.RbMpa, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(pinnedBaseDesignInput_0.RbtMpa, "F2");
		handler.AppendLiteral("</td><td class=\"center\">MPa</td></tr>");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Hệ số ma sát đáy bản đế</td><td class=\"center\">μ</td><td>");
		handler.AppendFormatted(pinnedBaseDesignInput_0.FrictionCoefficient, "F2");
		handler.AppendLiteral("</td><td class=\"center\">—</td></tr>");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h2>2. Bảng kết quả kiểm toán tổng hợp (TCVN 5575:2024)</h2>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine("<tr><th style=\"width:5%;\">STT</th><th style=\"width:22%;\">Hạng mục kiểm tra &amp; Ký hiệu</th><th style=\"width:18%;\">Công thức</th><th style=\"width:20%;\">Diễn giải thế số</th><th style=\"width:15%;\">Kết quả &amp; So sánh</th><th style=\"width:7%;\">Tỷ số</th><th style=\"width:7%;\">Đánh giá</th><th style=\"width:6%;\">Tiêu chuẩn</th></tr>");
		foreach (PinnedBaseCheckItem check in pinnedBaseDesignResult_0.Checks)
		{
			string value2;
			if (check.State != PinnedBaseCheckState.Pass)
			{
				value2 = ((check.State != PinnedBaseCheckState.Fail) ? "review" : "fail");
			}
			else
			{
				value2 = "pass";
			}
			stringBuilder.AppendLine("<tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\">");
			handler.AppendFormatted(check.Index);
			handler.AppendLiteral("</td>");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
			handler.AppendLiteral("<td><strong>");
			handler.AppendFormatted(E(check.Name));
			handler.AppendLiteral("</strong><br/><small style=\"color:#0284c7;\">");
			handler.AppendFormatted(E(check.Symbol));
			handler.AppendLiteral("</small></td>");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
			handler.AppendLiteral("<td><code>");
			handler.AppendFormatted(E(check.Formula));
			handler.AppendLiteral("</code></td>");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("<td><small>");
			handler.AppendFormatted(E(check.Substitution));
			handler.AppendLiteral("</small></td>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 3, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\">");
			handler.AppendFormatted(E(check.Demand));
			handler.AppendLiteral(" ≤ ");
			handler.AppendFormatted(E(check.Capacity));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(E(check.Unit));
			handler.AppendLiteral("</td>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\"><strong>");
			handler.AppendFormatted(E(check.RatioPercentText));
			handler.AppendLiteral("</strong></td>");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"center ");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(E(check.StatusText));
			handler.AppendLiteral("</td>");
			stringBuilder31.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder32 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
			handler.AppendLiteral("<td class=\"center\"><small>");
			handler.AppendFormatted(E(check.Clause));
			handler.AppendLiteral("</small></td>");
			stringBuilder32.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</table>");
		if (pinnedBaseDesignResult_0.Panels.Count > 0)
		{
			stringBuilder.AppendLine("<h2>3. Phân tích mô-men &amp; Chiều dày các ô bản đế</h2>");
			stringBuilder.AppendLine("<table>");
			stringBuilder.AppendLine("<tr><th style=\"width:8%;\">Ô bản</th><th style=\"width:24%;\">Vị trí / Dạng liên kết</th><th style=\"width:16%;\">Kích thước (mm)</th><th style=\"width:10%;\">Tỷ số cạnh</th><th style=\"width:10%;\">Hệ số tra</th><th style=\"width:14%;\">M max (kNm/m)</th><th style=\"width:10%;\">tp y/c (mm)</th><th style=\"width:8%;\">Vai trò</th></tr>");
			foreach (PinnedBasePlatePanelResult panel in pinnedBaseDesignResult_0.Panels)
			{
				string value3 = ((!panel.IsGoverning) ? "role-sub" : "role-gov");
				string value4 = (panel.IsGoverning ? "style=\"background:#fffbeb; font-weight:600;\"" : "");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder33 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
				handler.AppendLiteral("<tr ");
				handler.AppendFormatted(value4);
				handler.AppendLiteral(">");
				stringBuilder33.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder34 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><strong>");
				handler.AppendFormatted(E(panel.ShortCode));
				handler.AppendLiteral("</strong></td>");
				stringBuilder34.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder35 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(E(panel.Name));
				handler.AppendLiteral("<br/><small style=\"color:#64748b;\">");
				handler.AppendFormatted(E(panel.TypeName));
				handler.AppendLiteral("</small></td>");
				stringBuilder35.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder36 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(E(panel.DimensionsText));
				handler.AppendLiteral("</td>");
				stringBuilder36.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder37 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(E(panel.RatioText));
				handler.AppendLiteral("</td>");
				stringBuilder37.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder38 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(E(panel.AlphaText));
				handler.AppendLiteral("</td>");
				stringBuilder38.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder39 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(E(panel.MomentText));
				handler.AppendLiteral("</td>");
				stringBuilder39.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder40 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\">");
				handler.AppendFormatted(E(panel.RequiredThicknessText));
				handler.AppendLiteral("</td>");
				stringBuilder40.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder41 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(57, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"center\"><span class=\"role-badge ");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(E(panel.RoleBadgeText));
				handler.AppendLiteral("</span></td>");
				stringBuilder41.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</table>");
		}
		stringBuilder.AppendLine("<h2>4. Thuyết minh diễn giải chi tiết từng bước tính</h2>");
		foreach (PinnedBaseExplanationStep explanationStep in pinnedBaseDesignResult_0.ExplanationSteps)
		{
			string value5;
			if (explanationStep.State != PinnedBaseCheckState.Pass)
			{
				value5 = ((explanationStep.State != PinnedBaseCheckState.Fail) ? "review" : "fail");
			}
			else
			{
				value5 = "pass";
			}
			stringBuilder.AppendLine("<div class=\"step-card\">");
			stringBuilder.AppendLine("  <div class=\"step-header\">");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder42 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
			handler.AppendLiteral("    <div class=\"step-title\">[");
			handler.AppendFormatted(explanationStep.Index);
			handler.AppendLiteral("] ");
			handler.AppendFormatted(E(explanationStep.Title));
			handler.AppendLiteral("</div>");
			stringBuilder42.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder43 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
			handler.AppendLiteral("    <div class=\"step-clause\">");
			handler.AppendFormatted(E(explanationStep.Clause));
			handler.AppendLiteral("</div>");
			stringBuilder43.AppendLine(ref handler);
			stringBuilder.AppendLine("  </div>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder44 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
			handler.AppendLiteral("  <div class=\"step-formula\"><strong>Công thức:</strong> ");
			handler.AppendFormatted(E(explanationStep.Formula));
			handler.AppendLiteral("</div>");
			stringBuilder44.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder45 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
			handler.AppendLiteral("  <div class=\"step-sub\"><strong>Thay số:</strong> ");
			handler.AppendFormatted(E(explanationStep.Substitution));
			handler.AppendLiteral("</div>");
			stringBuilder45.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder46 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder2);
			handler.AppendLiteral("  <div class=\"step-eval ");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\"><strong>Đánh giá:</strong> ");
			handler.AppendFormatted(E(explanationStep.Evaluation));
			handler.AppendLiteral(" &nbsp; (");
			handler.AppendFormatted(E(explanationStep.StateBadgeText));
			handler.AppendLiteral(")</div>");
			stringBuilder46.AppendLine(ref handler);
			if (!string.IsNullOrWhiteSpace(explanationStep.Note))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder47 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
				handler.AppendLiteral("  <div class=\"step-note\">* ");
				handler.AppendFormatted(E(explanationStep.Note));
				handler.AppendLiteral("</div>");
				stringBuilder47.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</div>");
		}
		if (pinnedBaseDesignResult_0.ComboResults.Count > 0)
		{
			stringBuilder.AppendLine("<h2>5. Bảng tổng hợp chi tiết — Thuyết minh bản đế chân cột (Theo TCVN 5575:2024)</h2>");
			stringBuilder.AppendLine("<div style=\"background:#f8fafc; border:1px solid #cbd5e1; border-radius:6px; padding:12px 16px; margin-bottom:12px;\">");
			stringBuilder.AppendLine("  <div style=\"display:flex; justify-content:space-between; flex-wrap:wrap; font-size:12.5px;\">");
			stringBuilder.AppendLine("    <div style=\"min-width:230px; line-height:1.7;\">");
			stringBuilder.AppendLine("      <strong style=\"color:#0369a1; font-size:13px;\">A. THÔNG SỐ THIẾT KẾ</strong><br/>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder48 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
			handler.AppendLiteral("      1.1 Bu lông neo: &nbsp; <strong>");
			handler.AppendFormatted(E(pinnedBaseDesignInput_0.AnchorSteelName));
			handler.AppendLiteral("</strong> (d = ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.BoltDiameterMm, "F0");
			handler.AppendLiteral(" mm)<br/>");
			stringBuilder48.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder49 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
			handler.AppendLiteral("      1.2 Thép tấm: &nbsp; <strong>");
			handler.AppendFormatted(E(pinnedBaseDesignInput_0.MaterialPresetName));
			handler.AppendLiteral("</strong> (fy = ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.FyMpa, "F0");
			handler.AppendLiteral(" MPa)<br/>");
			stringBuilder49.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder50 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(64, 2, stringBuilder2);
			handler.AppendLiteral("      1.3 Đường hàn: &nbsp; <strong>");
			handler.AppendFormatted(E(pinnedBaseDesignInput_0.WeldRodName));
			handler.AppendLiteral("</strong> (Fwun = ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.FwunMpa, "F0");
			handler.AppendLiteral(" MPa)<br/>");
			stringBuilder50.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder51 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
			handler.AppendLiteral("      1.4 Bê tông móng: &nbsp; <strong>");
			handler.AppendFormatted(E(pinnedBaseDesignInput_0.ConcreteName));
			handler.AppendLiteral("</strong> (Rb = ");
			handler.AppendFormatted(pinnedBaseDesignInput_0.RbMpa, "F1");
			handler.AppendLiteral(" MPa)");
			stringBuilder51.AppendLine(ref handler);
			stringBuilder.AppendLine("    </div>");
			stringBuilder.AppendLine("    <div style=\"color:#334155; line-height:1.7; font-size:12px;\">");
			stringBuilder.AppendLine("      (1) - Kiểm tra tiết diện ngang bu lông đối với bu lông chịu kéo<br/>");
			stringBuilder.AppendLine("      (2) - Kiểm tra ứng suất bản đế (ép mặt bê tông móng)<br/>");
			stringBuilder.AppendLine("      (3) - Kiểm tra chiều dày bản đế<br/>");
			stringBuilder.AppendLine("      (4) - Kiểm tra bu lông neo chống lực trượt V<br/>");
			stringBuilder.AppendLine("      (5) - Kiểm tra đường hàn (Cánh &amp; Bụng)");
			stringBuilder.AppendLine("    </div>");
			stringBuilder.AppendLine("  </div>");
			stringBuilder.AppendLine("</div>");
			stringBuilder.AppendLine("<h3 style=\"font-size:13.5px; color:#0369a1; margin:10px 0 6px 0;\">B. TÍNH TOÁN THEO TỔ HỢP</h3>");
			stringBuilder.AppendLine("<div style=\"overflow-x:auto;\">");
			stringBuilder.AppendLine("<table style=\"font-size:11.5px; margin-top:6px;\">");
			stringBuilder.AppendLine("<thead>");
			stringBuilder.AppendLine("<tr>");
			stringBuilder.AppendLine("  <th colspan=\"3\" style=\"background:#e2e8f0;\">Thông tin cấu kiện</th>");
			stringBuilder.AppendLine("  <th rowspan=\"2\" style=\"vertical-align:middle; background:#e2e8f0;\">Cấu kiện</th>");
			stringBuilder.AppendLine("  <th rowspan=\"2\" style=\"vertical-align:middle; background:#e2e8f0;\">Bản đế</th>");
			stringBuilder.AppendLine("  <th colspan=\"3\" style=\"background:#e2e8f0;\">Thông số lực</th>");
			stringBuilder.AppendLine("  <th colspan=\"2\" style=\"background:#e2e8f0;\">Kiểm tra mục (1)</th>");
			stringBuilder.AppendLine("  <th colspan=\"2\" style=\"background:#e2e8f0;\">Kiểm tra mục (2)</th>");
			stringBuilder.AppendLine("  <th colspan=\"2\" style=\"background:#e2e8f0;\">Kiểm tra mục (3)</th>");
			stringBuilder.AppendLine("  <th colspan=\"2\" style=\"background:#e2e8f0;\">Kiểm tra mục (4)</th>");
			stringBuilder.AppendLine("  <th colspan=\"4\" style=\"background:#e2e8f0;\">Kiểm tra mục (5)</th>");
			stringBuilder.AppendLine("  <th colspan=\"2\" style=\"background:#e2e8f0;\">Tổng thể</th>");
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr>");
			stringBuilder.AppendLine("  <th>Tên</th><th>Phần tử</th><th>Vị trí (m)</th>");
			stringBuilder.AppendLine("  <th>Tổ hợp</th><th>N (kN)</th><th>V (kN)</th>");
			stringBuilder.AppendLine("  <th>FS</th><th>Kết luận</th>");
			stringBuilder.AppendLine("  <th>FS</th><th>Kết luận</th>");
			stringBuilder.AppendLine("  <th>FS</th><th>Kết luận</th>");
			stringBuilder.AppendLine("  <th>FS</th><th>Kết luận</th>");
			stringBuilder.AppendLine("  <th>FS Cánh</th><th>Kết luận</th><th>FS Bụng</th><th>Kết luận</th>");
			stringBuilder.AppendLine("  <th>Max FS</th><th>Đánh giá</th>");
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("</thead>");
			stringBuilder.AppendLine("<tbody>");
			foreach (PinnedBaseComboResult comboResult in pinnedBaseDesignResult_0.ComboResults)
			{
				string value6 = ((!(comboResult.ComboName == pinnedBaseDesignResult_0.GoverningComboName)) ? "" : "style=\"background:#fffbeb;\"");
				string value7 = ((comboResult.BoltRatio > 1.0) ? "fail" : "pass");
				string value8 = ((comboResult.BearingRatio > 1.0) ? "fail" : "pass");
				string value9 = ((comboResult.PlateRatio > 1.0) ? "fail" : "pass");
				string value10 = ((comboResult.ShearTransferRatio > 1.0) ? "fail" : "pass");
				string value11 = ((comboResult.FlangeWeldRatio > 1.0) ? "fail" : "pass");
				string value12 = ((comboResult.WebWeldRatio > 1.0) ? "fail" : "pass");
				string value13 = ((comboResult.MaxRatio > 1.0) ? "fail" : "pass");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder52 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
				handler.AppendLiteral("<tr ");
				handler.AppendFormatted(value6);
				handler.AppendLiteral(">");
				stringBuilder52.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder53 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\" style=\"color:#0284c7; font-weight:bold;\">");
				handler.AppendFormatted(E(comboResult.ColumnName));
				handler.AppendLiteral("</td>");
				stringBuilder53.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder54 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(E(comboResult.Story));
				handler.AppendLiteral("</td>");
				stringBuilder54.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder55 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(E(comboResult.Location));
				handler.AppendLiteral("</td>");
				stringBuilder55.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder56 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
				handler.AppendLiteral("  <td style=\"font-family:Consolas, monospace; font-size:11px;\"><strong>");
				handler.AppendFormatted(E(comboResult.SectionText));
				handler.AppendLiteral("</strong></td>");
				stringBuilder56.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder57 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
				handler.AppendLiteral("  <td style=\"font-family:Consolas, monospace; font-size:11px;\"><strong>");
				handler.AppendFormatted(E(comboResult.PlateText));
				handler.AppendLiteral("</strong></td>");
				stringBuilder57.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder58 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
				handler.AppendLiteral("  <td><strong>");
				handler.AppendFormatted(E(comboResult.ComboName));
				handler.AppendLiteral("</strong></td>");
				stringBuilder58.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder59 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
				handler.AppendLiteral("  <td class=\"right\">");
				handler.AppendFormatted(comboResult.AxialKn, "F3");
				handler.AppendLiteral("</td>");
				stringBuilder59.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder60 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
				handler.AppendLiteral("  <td class=\"right\">");
				handler.AppendFormatted(comboResult.ShearKn, "F3");
				handler.AppendLiteral("</td>");
				stringBuilder60.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder61 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(comboResult.BoltRatio, "F3");
				handler.AppendLiteral("</td><td class=\"center ");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(comboResult.BoltStateText);
				handler.AppendLiteral("</td>");
				stringBuilder61.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder62 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(comboResult.BearingRatio, "F3");
				handler.AppendLiteral("</td><td class=\"center ");
				handler.AppendFormatted(value8);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(comboResult.BearingStateText);
				handler.AppendLiteral("</td>");
				stringBuilder62.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder63 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(comboResult.PlateRatio, "F3");
				handler.AppendLiteral("</td><td class=\"center ");
				handler.AppendFormatted(value9);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(comboResult.PlateStateText);
				handler.AppendLiteral("</td>");
				stringBuilder63.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder64 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(comboResult.ShearTransferRatio, "F3");
				handler.AppendLiteral("</td><td class=\"center ");
				handler.AppendFormatted(value10);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(comboResult.ShearStateText);
				handler.AppendLiteral("</td>");
				stringBuilder64.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder65 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(comboResult.FlangeWeldRatio, "F3");
				handler.AppendLiteral("</td><td class=\"center ");
				handler.AppendFormatted(value11);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(comboResult.FlangeWeldStateText);
				handler.AppendLiteral("</td>");
				stringBuilder65.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder66 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\">");
				handler.AppendFormatted(comboResult.WebWeldRatio, "F3");
				handler.AppendLiteral("</td><td class=\"center ");
				handler.AppendFormatted(value12);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(comboResult.WebWeldStateText);
				handler.AppendLiteral("</td>");
				stringBuilder66.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder67 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(43, 1, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center\"><strong>");
				handler.AppendFormatted(comboResult.MaxRatio, "F3");
				handler.AppendLiteral("</strong></td>");
				stringBuilder67.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder68 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
				handler.AppendLiteral("  <td class=\"center ");
				handler.AppendFormatted(value13);
				handler.AppendLiteral("\"><strong>");
				handler.AppendFormatted(comboResult.StateText);
				handler.AppendLiteral("</strong></td>");
				stringBuilder68.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</tbody>");
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("</div>");
		}
		if (pinnedBaseDesignResult_0.Warnings.Count > 0)
		{
			stringBuilder.AppendLine("<h2>6. Cảnh báo kỹ thuật &amp; Khuyến nghị cấu tạo</h2>");
			stringBuilder.AppendLine("<div style=\"padding:12px 16px; background:#fffbeb; border:1px solid #fde68a; border-radius:6px; color:#92400e; font-size:13px;\">");
			foreach (string warning in pinnedBaseDesignResult_0.Warnings)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder69 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
				handler.AppendLiteral("<p style=\"margin:4px 0;\">&bull; ");
				handler.AppendFormatted(E(warning));
				handler.AppendLiteral("</p>");
				stringBuilder69.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</div>");
		}
		if (!string.IsNullOrEmpty(pinnedBaseDesignResult_0.FullExplanationText))
		{
			stringBuilder.AppendLine("<h2>6. Toàn văn Thuyết minh tính toán chi tiết (170 dòng - Chuẩn Excel TCVN 5575:2024)</h2>");
			stringBuilder.AppendLine("<div style=\"background:#1e293b; color:#e2e8f0; padding:12px 16px; border-radius:6px; overflow-x:auto;\">");
			stringBuilder.AppendLine("<pre style=\"font-family:Consolas, monospace; font-size:11.5px; line-height:1.45; margin:0;\">");
			stringBuilder.AppendLine(E(pinnedBaseDesignResult_0.FullExplanationText));
			stringBuilder.AppendLine("</pre>");
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	public static void hblxuQRN3P1(string string_0, PinnedBaseDesignResult pinnedBaseDesignResult_0)
	{
		Func<string, string> func = (string s) => "\"" + (((s ?? "").Length <= 0 || "=+-@".IndexOf(s[0]) < 0) ? (s ?? "") : ("'" + s)).Replace("\"", "\"\"") + "\"";
		StringBuilder stringBuilder = new StringBuilder("Tên,Phần tử,Vị trí (m),Cấu kiện,Bản đế,Tổ hợp,N (kN),V (kN),Mục 1 FS,Mục 1 KL,Mục 2 FS,Mục 2 KL,Mục 3 FS,Mục 3 KL,Mục 4 FS,Mục 4 KL,Mục 5 FS Cánh,Mục 5 KL Cánh,Mục 5 FS Bụng,Mục 5 KL Bụng,Max FS,Tổng thể\r\n");
		foreach (PinnedBaseComboResult comboResult in pinnedBaseDesignResult_0.ComboResults)
		{
			stringBuilder.Append(func(comboResult.ColumnName)).Append(',').Append(func(comboResult.Story))
				.Append(',')
				.Append(func(comboResult.Location))
				.Append(',')
				.Append(func(comboResult.SectionText))
				.Append(',')
				.Append(func(comboResult.PlateText))
				.Append(',')
				.Append(func(comboResult.ComboName))
				.Append(',')
				.Append(comboResult.AxialKn.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(comboResult.ShearKn.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(comboResult.BoltRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.BoltStateText))
				.Append(',')
				.Append(comboResult.BearingRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.BearingStateText))
				.Append(',')
				.Append(comboResult.PlateRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.PlateStateText))
				.Append(',')
				.Append(comboResult.ShearTransferRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.ShearStateText))
				.Append(',')
				.Append(comboResult.FlangeWeldRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.FlangeWeldStateText))
				.Append(',')
				.Append(comboResult.WebWeldRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.WebWeldStateText))
				.Append(',')
				.Append(comboResult.MaxRatio.ToString("F3", CultureInfo.InvariantCulture))
				.Append(',')
				.Append(func(comboResult.StateText))
				.Append("\r\n");
		}
		File.WriteAllText(string_0, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	internal static bool fCYVmv6cxLebLJuBR0QH()
	{
		return pwRf9K6c9J3JGoc65RTh == null;
	}
}
