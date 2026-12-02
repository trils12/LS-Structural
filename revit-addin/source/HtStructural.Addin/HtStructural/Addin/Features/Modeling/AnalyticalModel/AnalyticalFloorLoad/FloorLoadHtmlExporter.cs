using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public static class FloorLoadHtmlExporter
{
	public static void wSBjNOUsZfX(string string_0, IList<DeadLoadConfig> ilist_0, IList<LiveLoadConfig> ilist_1 = null)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine(".fl-table { width: 100%; border-collapse: collapse; font-family: 'Times New Roman', serif; font-size: 14px; margin-bottom: 25px; text-align: center; }");
		stringBuilder.AppendLine(".fl-table th, .fl-table td { border: 1px solid #bdc3c7; padding: 6px; }");
		stringBuilder.AppendLine(".fl-title-bg { background-color: #ecf0f1; color: #333333; font-weight: bold; font-size: 16px; text-transform: uppercase; }");
		stringBuilder.AppendLine(".fl-header-bg { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
		stringBuilder.AppendLine(".fl-total-bg { background-color: #fdf2e9; font-weight: bold; }");
		stringBuilder.AppendLine(".fl-live-note { font-style: italic; text-align: left; border: none; padding: 5px 0 5px 5px; }");
		stringBuilder.AppendLine(".fl-live-hdr { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("<div class=\"floorload-fragment\">");
		foreach (DeadLoadConfig qW0Bjvij4bd in ilist_0.OrderBy((DeadLoadConfig c) => c.TenCauTao).ToList())
		{
			if (qW0Bjvij4bd.Layers == null || qW0Bjvij4bd.Layers.Count == 0)
			{
				continue;
			}
			stringBuilder.AppendLine("<table class=\"fl-table\">");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td colspan=\"7\" class=\"fl-title-bg\">SÀN ");
			handler.AppendFormatted(qW0Bjvij4bd.TenCauTao);
			handler.AppendLiteral("</td></tr>");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder.AppendLine("<tr class=\"fl-header-bg\">");
			stringBuilder.AppendLine("<th>STT</th><th>Các lớp vật liệu</th><th>d<br/>(mm)</th><th>g<br/>(kN/m³)</th><th>γf</th><th>qk,t<br/>(kN/m²)</th><th>qd,t<br/>(kN/m²)</th>");
			stringBuilder.AppendLine("</tr>");
			int num = 1;
			foreach (FloorLoadLayer layer in qW0Bjvij4bd.Layers)
			{
				string value = ((layer.Thickness <= 0.0) ? "-" : layer.Thickness.ToString());
				stringBuilder.AppendLine("<tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(num++);
				handler.AppendLiteral("</td>");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
				handler.AppendLiteral("<td style='text-align: left;'>");
				handler.AppendFormatted(layer.Name);
				handler.AppendLiteral("</td>");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(value);
				handler.AppendLiteral("</td>");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(layer.UnitWeight, "0.0");
				handler.AppendLiteral("</td>");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(layer.LoadFactor, "0.0");
				handler.AppendLiteral("</td>");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(layer.Load, "0.00");
				handler.AppendLiteral("</td>");
				stringBuilder9.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(layer.DesignLoad, "0.00");
				handler.AppendLiteral("</td>");
				stringBuilder10.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
			}
			double value2 = qW0Bjvij4bd.Layers.Sum((FloorLoadLayer l) => l.Load);
			double value3 = qW0Bjvij4bd.Layers.Sum((FloorLoadLayer l) => l.DesignLoad);
			stringBuilder.AppendLine("<tr class=\"fl-total-bg\">");
			stringBuilder.AppendLine("<td colspan=\"5\">Tổng tải trọng phân bố trên sàn</td>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(value2, "0.00");
			handler.AppendLiteral("</td>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(value3, "0.00");
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder.AppendLine("</tr>");
			LiveLoadConfig liveLoadConfig2 = null;
			if (ilist_1 != null && !string.IsNullOrEmpty(qW0Bjvij4bd.AssociatedLiveLoadName))
			{
				liveLoadConfig2 = ilist_1.FirstOrDefault((LiveLoadConfig x) => x.TenCongNang == qW0Bjvij4bd.AssociatedLiveLoadName);
			}
			stringBuilder.AppendLine("<tr><td colspan=\"7\" class=\"fl-live-note\">* Hoạt Tải (Tải trọng tạm thời):</td></tr>");
			stringBuilder.AppendLine("<tr class=\"fl-live-hdr\">");
			stringBuilder.AppendLine("<th>STT</th><th colspan=\"2\">Phân loại</th><th>qk,t<br/>(kN/m²)</th><th>γf</th><th>h</th><th>qd,t<br/>(kN/m²)</th>");
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("<tr>");
			if (liveLoadConfig2 == null)
			{
				stringBuilder.AppendLine("<td>1</td>");
				stringBuilder.AppendLine("<td colspan=\"6\">(Chưa gán hoạt tải)</td>");
			}
			else
			{
				double value4 = liveLoadConfig2.GiaTriTieuChuan * liveLoadConfig2.HeSoVuotTai;
				stringBuilder.AppendLine("<td>1</td>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
				handler.AppendLiteral("<td colspan=\"2\" style='text-align: left;'>");
				handler.AppendFormatted(liveLoadConfig2.TenCongNang);
				handler.AppendLiteral("</td>");
				stringBuilder13.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(liveLoadConfig2.GiaTriTieuChuan, "0.00");
				handler.AppendLiteral("</td>");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(liveLoadConfig2.HeSoVuotTai, "0.00");
				handler.AppendLiteral("</td>");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder.AppendLine("<td>-</td>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(value4, "0.00");
				handler.AppendLiteral("</td>");
				stringBuilder16.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
			stringBuilder.AppendLine("</table>");
		}
		stringBuilder.AppendLine("</div>");
		File.WriteAllText(Path.Combine(string_0, "ThuyetMinh_TaiSan.html"), stringBuilder.ToString(), Encoding.UTF8);
	}
}
