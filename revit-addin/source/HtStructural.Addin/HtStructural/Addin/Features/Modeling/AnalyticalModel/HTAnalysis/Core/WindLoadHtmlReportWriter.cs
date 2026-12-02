using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class WindLoadHtmlReportWriter
{
	internal static object fAxnI86EWLiJ9ickZaro;

	public static void JxQNPNb3Q3d(string string_0, WindLoadViewModel windLoadViewModel_0)
	{
		string contents = d2RNPcUFY0k(windLoadViewModel_0);
		File.WriteAllText(Path.Combine(string_0, "ThuyetMinh_WindLoad.html"), contents, Encoding.UTF8);
	}

	public static string d2RNPcUFY0k(WindLoadViewModel windLoadViewModel_0)
	{
		if (windLoadViewModel_0.ResultsX.Count == 0 && windLoadViewModel_0.ResultsY.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine(".wl-table { width: 100%; border-collapse: collapse; font-family: 'Times New Roman', serif; font-size: 14px; margin-bottom: 20px; text-align: center; }");
		stringBuilder.AppendLine(".wl-table th, .wl-table td { border: 1px solid #bdc3c7; padding: 5px; }");
		stringBuilder.AppendLine(".wl-header-blue { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
		stringBuilder.AppendLine(".wl-sub-yellow { background-color: #ecf0f1; color: #333333; font-weight: bold; }");
		stringBuilder.AppendLine(".wl-param-table { width: 100%; border: none; font-family: 'Times New Roman', serif; font-size: 14px; margin-bottom: 15px; border-collapse: collapse; }");
		stringBuilder.AppendLine(".wl-param-table td { padding: 4px; border: none; vertical-align: top; }");
		stringBuilder.AppendLine(".wl-param-title { width: 45%; }");
		stringBuilder.AppendLine(".wl-dyn-title { color: #0000FF; font-weight: bold; text-align: center; }");
		stringBuilder.AppendLine(".wl-red { color: #1b7a2b; font-weight: bold; }");
		stringBuilder.AppendLine(".wl-blue { color: blue; font-weight: bold; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("<div class=\"windload-fragment\">");
		stringBuilder.AppendLine("<h4>1. Thông số</h4>");
		stringBuilder.AppendLine("<table class=\"wl-param-table\">");
		double value = ((windLoadViewModel_0.Stories.Count <= 0) ? 0.0 : windLoadViewModel_0.Stories.Max((WindStoryItem s) => s.Bx));
		double value2 = ((windLoadViewModel_0.Stories.Count <= 0) ? 0.0 : windLoadViewModel_0.Stories.Max((WindStoryItem s) => s.By));
		string text = ((windLoadViewModel_0.GfDetailX != null && windLoadViewModel_0.GfDetailX.IsRigid) ? "Kết cấu cứng (T < 1s)" : "Kết cấu mềm (T > 1s)");
		PDQNPTZOq8J(stringBuilder, "- Loại kết cấu:", "<span class='wl-red'>Kết cấu BT và BTCT</span>");
		PDQNPTZOq8J(stringBuilder, "- Trạng thái kết cấu:", "<span class='wl-red'>" + text + "</span>");
		PDQNPTZOq8J(stringBuilder, "- Vùng áp lực gió:", "<span class='wl-blue'>" + windLoadViewModel_0.WindZones[windLoadViewModel_0.SelectedWindZoneIndex].ZoneName + "</span>");
		PDQNPTZOq8J(stringBuilder, "- Dạng địa hình:", "<span class='wl-blue'>" + windLoadViewModel_0.Terrains[windLoadViewModel_0.SelectedTerrainIndex].TerrainName + "</span>");
		PDQNPTZOq8J(stringBuilder, "- Áp lực gió cơ sở (3s, Chu kỳ 20 năm):", $"W<sub>0</sub> = <span class='wl-red'>{windLoadViewModel_0.W0:0.00}</span> kN/m²");
		PDQNPTZOq8J(stringBuilder, "- Vận tốc gió (3s, Chu kỳ 50 năm):", $"V<sub>3s,50</sub> = <span class='wl-red'>{windLoadViewModel_0.V3s50:0.0}</span> m/s");
		PDQNPTZOq8J(stringBuilder, "- Áp lực gió 3s ứng với chu kỳ 10 năm:", $"W<sub>3s,10</sub> = γ<sub>T</sub>×W<sub>0</sub> = <span class='wl-red'>{windLoadViewModel_0.W3s10:0.00}</span> kN/m²");
		PDQNPTZOq8J(stringBuilder, "- Bề rộng đón gió theo phương X:", $"b_y = <span class='wl-blue'>{value2:0.0}</span> m");
		PDQNPTZOq8J(stringBuilder, "- Bề rộng đón gió theo phương Y:", $"b_x = <span class='wl-blue'>{value:0.0}</span> m");
		PDQNPTZOq8J(stringBuilder, "- Chiều cao công trình tính từ mặt đất:", $"h = <span class='wl-blue'>{windLoadViewModel_0.BuildingH:0.0}</span> m");
		PDQNPTZOq8J(stringBuilder, "- Chiều cao lan can tầng mái:", $"h_lc = <span class='wl-blue'>{windLoadViewModel_0.HeightParapet:0.0}</span> m");
		PDQNPTZOq8J(stringBuilder, "- Hệ số đỉnh cho thành phần xung của gió:", "g_Q = <span class='wl-red'>3.4</span>");
		double value3 = ((windLoadViewModel_0.GfDetailX == null) ? 3.4 : windLoadViewModel_0.GfDetailX.GR);
		PDQNPTZOq8J(stringBuilder, "- Hệ số đỉnh cho thành phần phản ứng của gió:", $"g_R = <span class='wl-red'>{value3:0.0}</span>");
		stringBuilder.AppendLine("<tr><td colspan='2'><br/></td></tr>");
		if (windLoadViewModel_0.GfDetailX != null)
		{
			WindTurbulenceParameters gfDetailX = windLoadViewModel_0.GfDetailX;
			PDQNPTZOq8J(stringBuilder, "- Độ rối ở độ cao tương đương z_s:", $"I(z_s) = c_r*(10/z_s)^1/6 = <span class='wl-red'>{gfDetailX.Izs:0.000}</span>, &nbsp;&nbsp; với c_r = <span class='wl-red'>{gfDetailX.Cr:0.00}</span>");
			PDQNPTZOq8J(stringBuilder, "- Chiều dài rối tại độ cao tương đương z_s:", $"L(z_s) = L*(z_s/10)^ε = <span class='wl-red'>{gfDetailX.Lzs:0.00}</span> m, &nbsp;&nbsp; với L* = <span class='wl-red'>{gfDetailX.Lstar:0.00}</span> m, &nbsp;&nbsp; ε = <span class='wl-red'>{gfDetailX.EpsilonVal:0.000}</span>");
			PDQNPTZOq8J(stringBuilder, "- Vận tốc gió:", $"V(z_s)_3600,50 = b*(z_s/10)^α * V_3s,50 = <span class='wl-red'>{gfDetailX.Vzs:0.0}</span> m/s, &nbsp;&nbsp; với b = <span class='wl-red'>{gfDetailX.BBar:0.00}</span>, &nbsp;&nbsp; β = <span class='wl-red'>{gfDetailX.Beta:0.000}</span>, &nbsp;&nbsp; α = <span class='wl-red'>{gfDetailX.AlphaBarVal:0.000}</span>");
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<table class=\"wl-param-table\">");
		stringBuilder.AppendLine("<tr><td class='wl-param-title'>- Phương</td><td class='wl-dyn-title'>Phương X</td><td class='wl-dyn-title'>Phương Y</td></tr>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(156, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>- Chu kì dao động:</td><td align='center'>T_1 = <span class='wl-red'>");
		handler.AppendFormatted(windLoadViewModel_0.T1XDisplay, "0.000");
		handler.AppendLiteral("</span> s</td><td align='center'>T_1 = <span class='wl-red'>");
		handler.AppendFormatted(windLoadViewModel_0.T1YDisplay, "0.000");
		handler.AppendLiteral("</span> s</td></tr>");
		stringBuilder3.AppendLine(ref handler);
		if (windLoadViewModel_0.GfDetailX != null && windLoadViewModel_0.GfDetailY != null)
		{
			WindTurbulenceParameters gfDetailX2 = windLoadViewModel_0.GfDetailX;
			WindTurbulenceParameters gfDetailY = windLoadViewModel_0.GfDetailY;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(134, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td></td><td align='center'>N_1 = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.N1, "0.000");
			handler.AppendLiteral("</span></td><td align='center'>N_1 = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.N1, "0.0000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(165, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số đỉnh cho TP cộng hưởng:</td><td align='center'>g_R = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.GR, "0.00");
			handler.AppendLiteral("</span></td><td align='center'>g_R = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.GR, "0.0000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(317, 6, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hàm số dẫn xuất khí động:</td><td align='center'>R_h = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.Rh, "0.000");
			handler.AppendLiteral("</span><br/>R_B = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.RB, "0.000");
			handler.AppendLiteral("</span><br/>R_d = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.Rd, "0.000");
			handler.AppendLiteral("</span></td><td align='center'>R_h = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.Rh, "0.000");
			handler.AppendLiteral("</span><br/>R_B = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.RB, "0.000");
			handler.AppendLiteral("</span><br/>R_d = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.Rd, "0.000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(161, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số kể đến TP phản ứng nền:</td><td align='center'>Q = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.Q, "0.000");
			handler.AppendLiteral("</span></td><td align='center'>Q = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.Q, "0.0000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(158, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số phản ứng cộng hưởng:</td><td align='center'>R = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailX2.R, "0.000");
			handler.AppendLiteral("</span></td><td align='center'>R = <span class='wl-red'>");
			handler.AppendFormatted(gfDetailY.R, "0.0000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder8.AppendLine(ref handler);
		}
		if (windLoadViewModel_0.AeroDetailX != null && windLoadViewModel_0.AeroDetailY != null)
		{
			AerodynamicCoefficientResult aeroDetailX = windLoadViewModel_0.AeroDetailX;
			AerodynamicCoefficientResult aeroDetailY = windLoadViewModel_0.AeroDetailY;
			stringBuilder.AppendLine("<tr><td colspan='3'><br/></td></tr>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(158, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số khí động lấy theo phụ lục:</td><td align='center'><span class='wl-blue'>");
			handler.AppendFormatted(aeroDetailX.UseF16 ? "F.16.1" : "F.4.1.1");
			handler.AppendLiteral("</span></td><td align='center'><span class='wl-blue'>");
			handler.AppendFormatted((!aeroDetailY.UseF16) ? "F.4.1.1" : "F.16.1");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(150, 4, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số d/b (hay h/d):</td><td align='center'>");
			handler.AppendFormatted((!aeroDetailX.UseF16) ? "h/d" : "d/b");
			handler.AppendLiteral(" = <span class='wl-red'>");
			handler.AppendFormatted(aeroDetailX.UseF16 ? aeroDetailX.DbRatio : aeroDetailX.HdRatio, "0.00");
			handler.AppendLiteral("</span></td><td align='center'>");
			handler.AppendFormatted(aeroDetailY.UseF16 ? "d/b" : "h/d");
			handler.AppendLiteral(" = <span class='wl-red'>");
			handler.AppendFormatted(aeroDetailY.UseF16 ? aeroDetailY.DbRatio : aeroDetailY.HdRatio, "0.00");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(169, 4, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Tỉ số khí động cơ bản Cx_inf (hoặc Ce):</td><td align='center'>");
			handler.AppendFormatted(aeroDetailX.UseF16 ? "Cx_inf" : "CeD");
			handler.AppendLiteral(" = <span class='wl-red'>");
			handler.AppendFormatted(aeroDetailX.UseF16 ? aeroDetailX.CxInf : aeroDetailX.CeD, "0.00");
			handler.AppendLiteral("</span></td><td align='center'>");
			handler.AppendFormatted((!aeroDetailY.UseF16) ? "CeD" : "Cx_inf");
			handler.AppendLiteral(" = <span class='wl-red'>");
			handler.AppendFormatted(aeroDetailY.UseF16 ? aeroDetailY.CxInf : aeroDetailY.CeD, "0.00");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(168, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số khí động cản chính diện C:</td><td align='center'>C_x = <span class='wl-red'>");
			handler.AppendFormatted(windLoadViewModel_0.CX, "0.000");
			handler.AppendLiteral("</span></td><td align='center'>C_y = <span class='wl-red'>");
			handler.AppendFormatted(windLoadViewModel_0.CY, "0.000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(160, 2, stringBuilder2);
			handler.AppendLiteral("<tr><td>- Hệ số hiệu ứng giật G_f:</td><td align='center'>G_f = <span class='wl-red'>");
			handler.AppendFormatted(windLoadViewModel_0.GfX, "0.000");
			handler.AppendLiteral("</span></td><td align='center'>G_f = <span class='wl-red'>");
			handler.AppendFormatted(windLoadViewModel_0.GfY, "0.000");
			handler.AppendLiteral("</span></td></tr>");
			stringBuilder13.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</table>");
		string value4 = windLoadViewModel_0.GammaNOptions[windLoadViewModel_0.SelectedGammaNIndex].Split('—')[1].Trim();
		string value5 = windLoadViewModel_0.PsiTOptions[windLoadViewModel_0.SelectedPsiTIndex].Split('—')[1].Trim();
		stringBuilder.AppendLine("<table class=\"wl-param-table\">");
		stringBuilder.AppendLine("<tr><td style='width: 30%'>- Tải trọng gió tiêu chuẩn:</td><td><span class='wl-red'>W_k = W3s,10 × k(ze) × c × Gf &nbsp;&nbsp; (kN/m²)</span></td></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(141, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>- Tải trọng gió tính toán:</td><td><span class='wl-red'>W_tt = γf × γn × ψ × W_k = ");
		handler.AppendFormatted(2.1, "0.0");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(windLoadViewModel_0.GammaNValue, "0.00");
		handler.AppendLiteral(" × ");
		handler.AppendFormatted(windLoadViewModel_0.PsiTValue, "0.0");
		handler.AppendLiteral(" × W_k &nbsp;&nbsp; (kN/m²)</span></td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(75, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td></td><td><i>γf = ");
		handler.AppendFormatted(2.1, "0.0");
		handler.AppendLiteral(" — Hệ số độ tin cậy về tải trọng gió</i></td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td></td><td><i>γn = ");
		handler.AppendFormatted(windLoadViewModel_0.GammaNValue, "0.00");
		handler.AppendLiteral(" — Hệ số tầm quan trọng của công trình (");
		handler.AppendFormatted(value4);
		handler.AppendLiteral(")</i></td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td></td><td><i>ψ = ");
		handler.AppendFormatted(windLoadViewModel_0.PsiTValue, "0.0");
		handler.AppendLiteral("  — Hệ số tổ hợp tải trọng (");
		handler.AppendFormatted(value5);
		handler.AppendLiteral(")</i></td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h4>2. Tính Toán</h4>");
		if (windLoadViewModel_0.ResultsX.Count > 0)
		{
			beYNP3P89kc(stringBuilder, "Gió theo Phương X", windLoadViewModel_0.ResultsX.ToList());
		}
		if (windLoadViewModel_0.ResultsY.Count > 0)
		{
			beYNP3P89kc(stringBuilder, "Gió theo Phương Y", windLoadViewModel_0.ResultsY.ToList());
		}
		stringBuilder.AppendLine("</div>");
		return stringBuilder.ToString();
	}

	private static void PDQNPTZOq8J(StringBuilder stringBuilder_0, string string_0, string string_1)
	{
		stringBuilder_0.AppendLine("<tr>");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder);
		handler.AppendLiteral("<td class='wl-param-title'>");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("</td>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
		handler.AppendLiteral("<td>");
		handler.AppendFormatted(string_1);
		handler.AppendLiteral("</td>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</tr>");
	}

	private static void beYNP3P89kc(StringBuilder stringBuilder_0, string string_0, List<WindStoryLoadResult> list_0)
	{
		stringBuilder_0.AppendLine("<table class=\"wl-table\">");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder);
		handler.AppendLiteral("<tr><th colspan=\"14\" class=\"wl-header-blue\">");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("</th></tr>");
		stringBuilder2.AppendLine(ref handler);
		string[] array = new string[14]
		{
			"Tầng", "H_i", "z", "z_e", "k(z_e)", "W_k", "B", "W_tt", "h_i", "F_k",
			"F_tt", "W dầm TC", "Đón gió TC", "Hút gió TC"
		};
		string[] array2 = new string[14]
		{
			"", "m", "m", "m", "", "kN/m²", "m", "kN/m²", "m", "kN",
			"kN", "kN/m", "kN/m", "kN/m"
		};
		stringBuilder_0.AppendLine("<tr class=\"wl-sub-yellow\">");
		string[] array3 = array;
		foreach (string value in array3)
		{
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<th>");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</th>");
			stringBuilder3.AppendLine(ref handler);
		}
		stringBuilder_0.AppendLine("</tr><tr class=\"wl-sub-yellow\" style='font-style:italic;'>");
		array3 = array2;
		foreach (string value2 in array3)
		{
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<th>");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("</th>");
			stringBuilder4.AppendLine(ref handler);
		}
		stringBuilder_0.AppendLine("</tr>");
		foreach (WindStoryLoadResult item in list_0.OrderByDescending((WindStoryLoadResult x) => x.Z))
		{
			stringBuilder_0.AppendLine("<tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.StoryName);
			handler.AppendLiteral("</td>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder6 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Hi, "0.###");
			handler.AppendLiteral("</td>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder7 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Z, "0.###");
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder8 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Ze, "0.###");
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder9 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Kze, "0.0000");
			handler.AppendLiteral("</td>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder10 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Wk, "0.000");
			handler.AppendLiteral("</td>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder11 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.BWidth, "0.###");
			handler.AppendLiteral("</td>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder12 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Wtt, "0.000");
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder13 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.TributaryH, "0.00");
			handler.AppendLiteral("</td>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder14 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Fk, "0.00");
			handler.AppendLiteral("</td>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder15 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.Ftt, "0.00");
			handler.AppendLiteral("</td>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder16 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.WBeamTc, "0.000");
			handler.AppendLiteral("</td>");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder17 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.WBeamWindward, "0.000");
			handler.AppendLiteral("</td>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder18 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(item.WBeamLeeward, "0.000");
			handler.AppendLiteral("</td>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder_0.AppendLine("</tr>");
		}
		stringBuilder_0.AppendLine("</table>");
	}

	internal static bool ye1WIZ6E8TgUvLnh3ltn()
	{
		return fAxnI86EWLiJ9ickZaro == null;
	}
}
