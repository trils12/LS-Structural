using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

internal static class WallLoadHtmlReportWriter
{
	private static object p0TOxGQYKCsU100VqOZc;

	public static void B9o9R5354CU(string string_0, AnalyticalWallLoadViewModel analyticalWallLoadViewModel_0)
	{
		string contents = Wjq9RuxaevZ(analyticalWallLoadViewModel_0);
		File.WriteAllText(Path.Combine(string_0, "ThuyetMinh_WallLoad.html"), contents, Encoding.UTF8);
	}

	public static string Wjq9RuxaevZ(AnalyticalWallLoadViewModel analyticalWallLoadViewModel_0)
	{
		if (analyticalWallLoadViewModel_0.Configs != null && analyticalWallLoadViewModel_0.Configs.Count != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<style>");
			stringBuilder.AppendLine(".wl-table { width: 100%; border-collapse: collapse; font-family: 'Times New Roman', serif; font-size: 14px; margin-bottom: 20px; text-align: center; }");
			stringBuilder.AppendLine(".wl-table th, .wl-table td { border: 1px solid #bdc3c7; padding: 5px; }");
			stringBuilder.AppendLine(".wl-header-blue { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
			stringBuilder.AppendLine(".wl-title-bg { background-color: #ecf0f1; color: #333333; font-weight: bold; font-size: 15px; }");
			stringBuilder.AppendLine(".wl-subtotal-bg { background-color: #fdf2e9; font-weight: bold; }");
			stringBuilder.AppendLine(".wl-section2-bg { background-color: #f8f9f9; font-weight: bold; }");
			stringBuilder.AppendLine(".wl-section3-hdr { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
			stringBuilder.AppendLine("</style>");
			stringBuilder.AppendLine("<div class=\"wallload-fragment\">");
			double num = 0.8;
			List<AnalyticalWallLoadConfig> list = analyticalWallLoadViewModel_0.Configs.OrderBy((AnalyticalWallLoadConfig c) => c.TenCauTao).ToList();
			List<WallLoadAltWallLoadLevelItem> list2 = analyticalWallLoadViewModel_0.LevelItems?.Where((WallLoadAltWallLoadLevelItem l) => l.IsChecked).OrderBy((WallLoadAltWallLoadLevelItem l) => l.Elevation).ToList();
			bool flag = list2 != null && list2.Count > 0;
			int[] array = new int[5] { 2800, 3500, 3000, 1500, 1100 };
			foreach (AnalyticalWallLoadConfig item in list)
			{
				double dayVuaTrat = item.DayVuaTrat;
				double num2 = dayVuaTrat / 1000.0 * item.TrongLuongRiengVua;
				double num3 = num2 * item.HeSoVuotTaiVua;
				double num4 = item.DayGachMem / 1000.0 * item.TrongLuongRiengGach;
				double num5 = num4 * item.HeSoVuotTaiGach;
				double num6 = num2 + num4;
				double num7 = num3 + num5;
				double value = num6 * num;
				double value2 = num7 * num;
				stringBuilder.AppendLine("<table class=\"wl-table\">");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
				handler.AppendLiteral("<tr><td colspan=\"7\" class=\"wl-title-bg\">Tường xây ");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.TenCauTao));
				handler.AppendLiteral("</td></tr>");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder.AppendLine("<tr class=\"wl-header-blue\">");
				stringBuilder.AppendLine("<th>STT</th><th>Các lớp vật liệu</th><th>d (mm)</th><th>g (kN/m³)</th><th>γf</th><th>qk,t (kN/m²)</th><th>qd,t (kN/m²)</th>");
				stringBuilder.AppendLine("</tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(114, 5, stringBuilder2);
				handler.AppendLiteral("<tr><td>1</td><td style='text-align:left;'>Vữa trát (2 bên)</td><td>");
				handler.AppendFormatted(dayVuaTrat);
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.TrongLuongRiengVua, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.HeSoVuotTaiVua, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(num2, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral("</td></tr>");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(108, 6, stringBuilder2);
				handler.AppendLiteral("<tr><td>2</td><td style='text-align:left;'>Gạch rỗng ");
				handler.AppendFormatted((int)item.DayGachMem);
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.DayGachMem);
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.TrongLuongRiengGach, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.HeSoVuotTaiGach, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(num4, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(num5, "F2");
				handler.AppendLiteral("</td></tr>");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(94, 2, stringBuilder2);
				handler.AppendLiteral("<tr class=\"wl-subtotal-bg\"><td colspan=\"5\">Tổng tải trọng trên 1m²</td><td>");
				handler.AppendFormatted(num6, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(num7, "F2");
				handler.AppendLiteral("</td></tr>");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder.AppendLine("<tr><td colspan=\"7\" style=\"border:none; text-align:left; padding-top:10px;\"><i>* Tổng tải trọng trên 1m² có tính đến hệ số lỗ mở :</i></td></tr>");
				stringBuilder.AppendLine("<tr class=\"wl-section2-bg\">");
				stringBuilder.AppendLine("<th>STT</th><th>Hệ số lỗ mở</th><th>qk,t (kN/m²)</th><th>qd,t (kN/m²)</th><th colspan=\"3\"></th>");
				stringBuilder.AppendLine("</tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(67, 3, stringBuilder2);
				handler.AppendLiteral("<tr><td>1</td><td>");
				handler.AppendFormatted(num, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(value, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(value2, "F2");
				handler.AppendLiteral("</td><td colspan=\"3\"></td></tr>");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder.AppendLine("<tr><td colspan=\"7\" style=\"border:none; text-align:left; padding-top:10px;\"><i>* Tải trọng phân bố quy đổi theo chiều dài (kN/m):</i></td></tr>");
				if (!flag)
				{
					stringBuilder.AppendLine("<tr class=\"wl-section3-hdr\">");
					stringBuilder.AppendLine("<th rowspan=\"2\">STT</th><th rowspan=\"2\">H (mm)</th><th rowspan=\"2\">Hệ số lỗ mở</th><th colspan=\"2\">Không có cửa</th><th colspan=\"2\">Có cửa</th>");
					stringBuilder.AppendLine("</tr>");
					stringBuilder.AppendLine("<tr class=\"wl-section3-hdr\">");
					stringBuilder.AppendLine("<th>qk,t (kN/m)</th><th>qd,t (kN/m)</th><th>qk,t (kN/m)</th><th>qd,t (kN/m)</th>");
					stringBuilder.AppendLine("</tr>");
					for (int num8 = 0; num8 < array.Length; num8++)
					{
						int num9 = array[num8];
						double num10 = (double)num9 / 1000.0;
						double value3 = num6 * num10;
						double value4 = num7 * num10;
						double value5 = num6 * num * num10;
						double value6 = num7 * num * num10;
						string value7 = ((num8 % 2 != 1) ? "" : "background-color:#F2F2F2;");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(81, 8, stringBuilder2);
						handler.AppendLiteral("<tr style=\"");
						handler.AppendFormatted(value7);
						handler.AppendLiteral("\"><td>");
						handler.AppendFormatted(num8 + 1);
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(num9);
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(num, "F1");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value3, "F2");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value4, "F2");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value5, "F2");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value6, "F2");
						handler.AppendLiteral("</td></tr>");
						stringBuilder8.AppendLine(ref handler);
					}
				}
				else
				{
					stringBuilder.AppendLine("<tr class=\"wl-section3-hdr\">");
					stringBuilder.AppendLine("<th rowspan=\"2\">STT</th><th rowspan=\"2\">Tên tầng</th><th rowspan=\"2\">C.Cao Tầng (mm)</th><th rowspan=\"2\">C.Cao Tường (mm)</th><th rowspan=\"2\">Hệ số lỗ mở</th><th colspan=\"2\">Không có cửa</th><th colspan=\"2\">Có cửa</th>");
					stringBuilder.AppendLine("</tr>");
					stringBuilder.AppendLine("<tr class=\"wl-section3-hdr\">");
					stringBuilder.AppendLine("<th>qk,t (kN/m)</th><th>qd,t (kN/m)</th><th>qk,t (kN/m)</th><th>qd,t (kN/m)</th>");
					stringBuilder.AppendLine("</tr>");
					for (int num11 = 0; num11 < list2.Count; num11++)
					{
						WallLoadAltWallLoadLevelItem wallLoadAltWallLoadLevelItem2 = list2[num11];
						double num12 = wallLoadAltWallLoadLevelItem2.WallHeight / 1000.0;
						double value8 = num6 * num12;
						double value9 = num7 * num12;
						double value10 = num6 * num * num12;
						double value11 = num7 * num * num12;
						string value12 = ((num11 % 2 != 1) ? "" : "background-color:#F2F2F2;");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(99, 10, stringBuilder2);
						handler.AppendLiteral("<tr style=\"");
						handler.AppendFormatted(value12);
						handler.AppendLiteral("\"><td>");
						handler.AppendFormatted(num11 + 1);
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(wallLoadAltWallLoadLevelItem2.LevelName));
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(wallLoadAltWallLoadLevelItem2.StoryHeight);
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(wallLoadAltWallLoadLevelItem2.WallHeight);
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(num, "F1");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value8, "F2");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value9, "F2");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value10, "F2");
						handler.AppendLiteral("</td><td>");
						handler.AppendFormatted(value11, "F2");
						handler.AppendLiteral("</td></tr>");
						stringBuilder9.AppendLine(ref handler);
					}
				}
				stringBuilder.AppendLine("</table>");
				stringBuilder.AppendLine("<br/>");
			}
			stringBuilder.AppendLine("</div>");
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	internal static bool ol3F5kQYERGmmYwSBWVD()
	{
		return p0TOxGQYKCsU100VqOZc == null;
	}
}
