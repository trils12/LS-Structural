using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingHtmlReportBuilder
{
	internal static object n7Ad9nQzRT61l091txKH;

	public static string D1D9fSAYCiD(RobotPadFootingResult robotPadFootingResult_0)
	{
		if (robotPadFootingResult_0 == null)
		{
			return "<h3>Không có kết quả</h3>";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\r\n<!DOCTYPE html>\r\n<html lang='vi'>\r\n<head>\r\n<meta http-equiv='X-UA-Compatible' content='IE=edge' />\r\n<meta charset='UTF-8'>\r\n<style>\r\nbody{background:#0e1117;color:#dce6f0;font-family:'IBM Plex Sans',sans-serif;font-size:13px;padding:0;margin:0;}\r\n.tm-hdr{padding:12px 20px;border-bottom:1px solid rgba(44,62,86,0.9);display:flex;align-items:center;gap:12px;background:#141922}\r\n.tm-hdr h2{font-size:14px;font-weight:500;color:#dce6f0;margin:0;}\r\n.tm-hdr .sub{font-size:11px;color:#7a8fa8;margin-left:4px}\r\n.chip{display:inline-flex;align-items:center;padding:2px 8px;border-radius:10px;font-size:10px;font-family:'JetBrains Mono',monospace}\r\n.chip.cy{background:rgba(77,217,232,0.1);color:#4dd9e8;border:1px solid #4dd9e8; opacity:0.6;}\r\n.chip.am{background:rgba(232,162,58,0.12);color:#e8a23a}\r\n.chip.gn{background:rgba(61,186,82,0.1);color:#3dba52}\r\n.sumbar{display:flex;gap:6px;padding:10px 20px;background:#141922;border-bottom:1px solid rgba(44,62,86,0.9)}\r\n.sm{flex:1;background:#1a2131;border:1px solid rgba(44,62,86,0.9);border-radius:7px;padding:8px 12px}\r\n.sm .l{font-size:9px;color:#3f526a;text-transform:uppercase;margin-bottom:3px}\r\n.sm .v{font-family:'JetBrains Mono',monospace;font-size:16px;font-weight:500;line-height:1}\r\n.sm .v.cy{color:#4dd9e8}.sm .v.gn{color:#3dba52}.sm .v.am{color:#e8a23a}.sm .v.rd{color:#e8504a}\r\n.sm .u{font-size:9px;color:#3f526a;margin-top:2px;font-family:'JetBrains Mono',monospace}\r\n.tm-scroll{padding:16px 20px;display:flex;flex-direction:column;gap:12px}\r\n.sec{background:#141922;border:1px solid rgba(44,62,86,0.9);border-radius:9px;overflow:hidden}\r\n.sec-hdr{display:flex;align-items:center;gap:9px;padding:9px 14px;background:#1a2131;border-bottom:1px solid rgba(44,62,86,0.9)}\r\n.sec-num{font-family:'JetBrains Mono',monospace;font-size:9px;padding:2px 7px;border-radius:10px;background:#0e1117;color:#7a8fa8;border:1px solid rgba(44,62,86,0.9)}\r\n.sec-title{font-size:12px;font-weight:500;color:#dce6f0;flex:1}\r\n.sec-std{font-size:10px;color:#3f526a;font-family:'JetBrains Mono',monospace}\r\n.sec-body{padding:12px}\r\n.cb{border:1px solid rgba(44,62,86,0.9);border-radius:7px;overflow:hidden;margin-bottom:8px}\r\n.cb:last-child{margin-bottom:0}\r\n.cb-lbl{padding:5px 12px;background:#212d3d;font-size:9px;color:#3f526a;font-weight:500;border-bottom:1px solid rgba(44,62,86,0.9)}\r\n.cr{display:flex;align-items:stretch;border-bottom:1px solid rgba(44,62,86,.45)}\r\n.cr:last-child{border-bottom:none}\r\n.cr-sym{width:108px;padding:6px 12px;font-family:'JetBrains Mono',monospace;font-size:11px;color:#4dd9e8;border-right:1px solid rgba(44,62,86,.4);display:flex;align-items:center}\r\n.cr-formula{flex:1;padding:6px 12px;font-family:'JetBrains Mono',monospace;font-size:11px;color:#7a8fa8;border-right:1px solid rgba(44,62,86,.4);display:flex;flex-direction:column;justify-content:center}\r\n.cr-val{width:130px;padding:6px 12px;font-family:'JetBrains Mono',monospace;font-size:12px;font-weight:500;color:#dce6f0;text-align:right;}\r\n.cr-val.cy{color:#4dd9e8}.cr-val.am{color:#e8a23a}.cr-val.neg{color:#e87a76}.cr-val.gn{color:#3dba52}.cr-val.rd{color:#e8504a}\r\n.ck{display:flex;align-items:center;gap:10px;padding:7px 12px;border-bottom:1px solid rgba(44,62,86,.35)}\r\n.ck:last-child{border-bottom:none}\r\n.ck-lhs{font-family:'JetBrains Mono',monospace;font-size:11px;color:#dce6f0;min-width:160px}\r\n.ck-op{font-family:'JetBrains Mono',monospace;font-size:11px;color:#3f526a;width:18px;text-align:center}\r\n.ck-rhs{font-family:'JetBrains Mono',monospace;font-size:11px;color:#7a8fa8;flex:1}\r\n.ck-tag{padding:2px 9px;border-radius:10px;font-size:10px;font-weight:500;font-family:'JetBrains Mono',monospace}\r\n.ck-tag.ok{background:rgba(61,186,82,0.1);color:#3dba52;border:1px solid rgba(61,186,82,.25)}\r\n.ck-tag.fail{background:rgba(232,80,74,0.1);color:#e8504a;border:1px solid rgba(232,80,74,.25)}\r\n.ck-dc{font-family:'JetBrains Mono',monospace;font-size:10px;color:#3f526a;min-width:36px;text-align:right}\r\n</style>\r\n</head>\r\n<body>\r\n");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(77, 5, stringBuilder2);
		handler.AppendLiteral("<div class='tm-hdr'><h2>");
		handler.AppendFormatted(robotPadFootingResult_0.NodeId);
		handler.AppendLiteral(" <span class='sub'>· ");
		handler.AppendFormatted(robotPadFootingResult_0.FootingId);
		handler.AppendLiteral(" · Lx×Ly = ");
		handler.AppendFormatted(robotPadFootingResult_0.Config.Lx_mm);
		handler.AppendLiteral("×");
		handler.AppendFormatted(robotPadFootingResult_0.Config.Ly_mm);
		handler.AppendLiteral(" · Hr = ");
		handler.AppendFormatted(robotPadFootingResult_0.Config.Hr_mm);
		handler.AppendLiteral("</span></h2>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("<div style='margin-left:auto;display:flex;gap:6px'>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder2);
		handler.AppendLiteral("<span class='chip ");
		handler.AppendFormatted(robotPadFootingResult_0.AllPass ? "gn" : "am");
		handler.AppendLiteral("'>");
		handler.AppendFormatted((!robotPadFootingResult_0.AllPass) ? "Không thoả" : "Thoả");
		handler.AppendLiteral("</span>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine("</div></div>");
		stringBuilder.AppendLine("<div class='sumbar'>");
		double num = robotPadFootingResult_0.pmax / (1.2 * robotPadFootingResult_0.R_kN_m2);
		string value = ((num > 1.0) ? "rd" : "gn");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 4, stringBuilder2);
		handler.AppendLiteral("<div class='sm'><div class='l'>p_max / 1.2R</div><div class='v ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("'>");
		handler.AppendFormatted(num * 100.0, "F0");
		handler.AppendLiteral("%</div><div class='u'>");
		handler.AppendFormatted(robotPadFootingResult_0.pmax, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(1.2 * robotPadFootingResult_0.R_kN_m2, "F1");
		handler.AppendLiteral("</div></div>");
		stringBuilder5.AppendLine(ref handler);
		double num2 = robotPadFootingResult_0.Nct_TH1 / robotPadFootingResult_0.Nkt_TH1;
		string value2 = ((num2 > 1.0) ? "rd" : "gn");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 4, stringBuilder2);
		handler.AppendLiteral("<div class='sm'><div class='l'>Chọc thủng</div><div class='v ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("'>");
		handler.AppendFormatted(num2 * 100.0, "F0");
		handler.AppendLiteral("%</div><div class='u'>");
		handler.AppendFormatted(robotPadFootingResult_0.Nct_TH1, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(robotPadFootingResult_0.Nkt_TH1, "F1");
		handler.AppendLiteral("</div></div>");
		stringBuilder6.AppendLine(ref handler);
		string value3 = ((robotPadFootingResult_0.k_sliding < 1.2) ? "rd" : "gn");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(111, 2, stringBuilder2);
		handler.AppendLiteral("<div class='sm'><div class='l'>Ổn định trượt</div><div class='v ");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("'>k = ");
		handler.AppendFormatted(robotPadFootingResult_0.k_sliding, "F2");
		handler.AppendLiteral("</div><div class='u'>kc = 1.2</div></div>");
		stringBuilder7.AppendLine(ref handler);
		string value4 = "am";
		if (robotPadFootingResult_0.Chosen_x != null)
		{
			value4 = "gn";
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(105, 3, stringBuilder2);
		handler.AppendLiteral("<div class='sm'><div class='l'>Cốt thép</div><div class='v ");
		handler.AppendFormatted(value4);
		handler.AppendLiteral("'>Φ");
		handler.AppendFormatted(robotPadFootingResult_0.Chosen_x?.Diameter_mm ?? 0);
		handler.AppendLiteral(" a");
		handler.AppendFormatted(robotPadFootingResult_0.Chosen_x?.Spacing_mm ?? 0);
		handler.AppendLiteral("</div><div class='u'>Phương X</div></div>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div class='tm-scroll'>");
		foreach (RobotPadCheckResult allCheck in robotPadFootingResult_0.AllChecks)
		{
			_ = allCheck;
		}
		stringBuilder.AppendLine("<div class='sec'>");
		stringBuilder.AppendLine("<div class='sec-hdr'><span class='sec-num'>§1</span><span class='sec-title'>Chi tiết tính toán cốt thép & kiểm tra</span></div>");
		stringBuilder.AppendLine("<div class='sec-body'>");
		stringBuilder.AppendLine("<div class='cb'>");
		stringBuilder.AppendLine("<div class='cb-lbl'>CÁC ĐIỀU KIỆN KIỂM TRA</div>");
		foreach (RobotPadCheckResult allCheck2 in robotPadFootingResult_0.AllChecks)
		{
			string value5 = ((!allCheck2.Pass) ? "fail" : "ok");
			string value6 = (allCheck2.Pass ? "Thoả" : "Không");
			string value7 = "";
			if (allCheck2.Ratio >= 0.0 && !double.IsNaN(allCheck2.Ratio))
			{
				value7 = $"{allCheck2.Ratio * 100.0:F0}%";
			}
			stringBuilder.AppendLine("<div class='ck'>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 3, stringBuilder2);
			handler.AppendLiteral("<span class='ck-lhs'>");
			handler.AppendFormatted(allCheck2.Label);
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(allCheck2.Value, "F2");
			handler.AppendLiteral(" ");
			handler.AppendFormatted(allCheck2.Unit);
			handler.AppendLiteral("</span>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
			handler.AppendLiteral("<span class='ck-op'>");
			handler.AppendFormatted(allCheck2.Operator);
			handler.AppendLiteral("</span>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
			handler.AppendLiteral("<span class='ck-rhs'>");
			handler.AppendFormatted(allCheck2.Limit, "F2");
			handler.AppendLiteral(" ");
			handler.AppendFormatted(allCheck2.Unit);
			handler.AppendLiteral("</span>");
			stringBuilder11.AppendLine(ref handler);
			if (!string.IsNullOrEmpty(value7))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
				handler.AppendLiteral("<span class='ck-dc'>D/C: ");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("</span>");
				stringBuilder12.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
			handler.AppendLiteral("<span class='ck-tag ");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("'>");
			handler.AppendFormatted(value6);
			handler.AppendLiteral("</span>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div class='cb'>");
		stringBuilder.AppendLine("<div class='cb-lbl'>THÉP ĐÃ CHỌN</div>");
		if (robotPadFootingResult_0.Chosen_x != null)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(134, 3, stringBuilder2);
			handler.AppendLiteral("<div class='cr'><div class='cr-sym'>Thép dọc X</div><div class='cr-formula'>As,yc = ");
			handler.AppendFormatted(robotPadFootingResult_0.As_req_x, "F1");
			handler.AppendLiteral(" mm²/m</div><div class='cr-val gn'>Φ");
			handler.AppendFormatted(robotPadFootingResult_0.Chosen_x.Diameter_mm);
			handler.AppendLiteral(" a");
			handler.AppendFormatted(robotPadFootingResult_0.Chosen_x.Spacing_mm);
			handler.AppendLiteral("</div></div>");
			stringBuilder14.AppendLine(ref handler);
		}
		if (robotPadFootingResult_0.Chosen_y != null)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(134, 3, stringBuilder2);
			handler.AppendLiteral("<div class='cr'><div class='cr-sym'>Thép dọc Y</div><div class='cr-formula'>As,yc = ");
			handler.AppendFormatted(robotPadFootingResult_0.As_req_y, "F1");
			handler.AppendLiteral(" mm²/m</div><div class='cr-val gn'>Φ");
			handler.AppendFormatted(robotPadFootingResult_0.Chosen_y.Diameter_mm);
			handler.AppendLiteral(" a");
			handler.AppendFormatted(robotPadFootingResult_0.Chosen_y.Spacing_mm);
			handler.AppendLiteral("</div></div>");
			stringBuilder15.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body></html>");
		return stringBuilder.ToString();
	}

	internal static bool QyT2ANQzJPpve4YK8Vp9()
	{
		return n7Ad9nQzRT61l091txKH == null;
	}
}
