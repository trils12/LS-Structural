using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class CalcReportHtmlStyles
{
	public static void xaj9wzWpvZG(string string_0, SlabMaterial slabMaterial_0, SlabDetailingConfig slabDetailingConfig_0, ObservableCollection<SlabSummaryRow> observableCollection_0)
	{
		if (observableCollection_0 == null || observableCollection_0.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine(".ts-table { width: 100%; border-collapse: collapse; font-family: 'Times New Roman', serif; font-size: 13px; margin-bottom: 20px; text-align: center; }");
		stringBuilder.AppendLine(".ts-table th, .ts-table td { border: 1px solid #000; padding: 4px; }");
		stringBuilder.AppendLine(".ts-hdr { background-color: #E2EFDA; font-weight: bold; }");
		stringBuilder.AppendLine(".ts-highlight { color: #0000FF; font-weight: bold; }");
		stringBuilder.AppendLine(".ts-danger { color: #FF0000; font-weight: bold; }");
		stringBuilder.AppendLine(".ts-success { color: #008000; font-weight: bold; }");
		stringBuilder.AppendLine(".ts-title { text-align: center; color: #0000FF; font-weight: bold; font-size: 16px; margin-bottom: 20px; text-transform: uppercase; font-family: 'Times New Roman', serif; }");
		stringBuilder.AppendLine(".ts-input-table { width: 100%; border-collapse: collapse; font-family: 'Times New Roman', serif; font-size: 13px; margin-bottom: 20px; }");
		stringBuilder.AppendLine(".ts-input-table td { padding: 3px 2px; vertical-align: middle; }");
		stringBuilder.AppendLine(".ts-val-box { border: 1px dashed #000; text-align: center; display: inline-block; min-width: 45px; padding: 1px 2px; font-weight: normal; color: #000; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("<div class=\"tinhsan-fragment\">");
		Enum.TryParse<ConcreteGrade>(slabMaterial_0.ConcreteGrade, out var result);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(result);
		string text = slabMaterial_0.SteelGradeMain.Replace("-", "");
		if (text == "CB240T")
		{
			text = "CB240T";
		}
		Enum.TryParse<RebarGrade>(text, out var result2);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(result2);
		string text2 = slabMaterial_0.SteelGradeSub.Replace("-", "");
		if (text2 == "CB240T")
		{
			text2 = "CB240T";
		}
		Enum.TryParse<RebarGrade>(text2, out var result3);
		RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(result3);
		stringBuilder.AppendLine("<div class=\"ts-title\">PHỤ LỤC TÍNH TOÁN<br/>THIẾT KẾ SÀN</div>");
		stringBuilder.AppendLine("<table class=\"ts-input-table\">");
		stringBuilder.AppendLine("<tr><td colspan=\"10\"><b>1. Vật liệu</b></td></tr>");
		stringBuilder.AppendLine("<tr>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(106, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"width:10%; padding-left:15px;\">* Bê tông :</td><td style=\"width:8%;\" class=\"ts-highlight\">");
		handler.AppendFormatted(slabMaterial_0.ConcreteGrade);
		handler.AppendLiteral("</td>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"width:5%; text-align:right;\">Rb =</td><td style=\"width:9%;\"><span class=\"ts-val-box\">");
		handler.AppendFormatted(concrete.Rb, "F1");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"width:5%; text-align:right;\">Eb =</td><td style=\"width:9%;\"><span class=\"ts-val-box\">");
		handler.AppendFormatted(concrete.Eb, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("<td colspan=\"4\"></td>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder.AppendLine("<td></td><td></td>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rbt =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(concrete.Rbt, "F2");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">γb =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(slabMaterial_0.GammaB);
		handler.AppendLiteral("</span></td>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine("<td colspan=\"4\"></td>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder.AppendLine("<td></td><td></td>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rb,ser =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(concrete.Rbn, "F2");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine("<td colspan=\"6\"></td>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr><td colspan=\"10\">&nbsp;</td></tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"padding-left:15px;\">* Cốt thép φ≥10</td><td class=\"ts-highlight\">");
		handler.AppendFormatted(slabMaterial_0.SteelGradeMain);
		handler.AppendLiteral("</td>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rs =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rsc =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsc, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(113, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"width:5%; text-align:right;\">Rsw =</td><td style=\"width:9%;\"><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsw, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(113, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"width:5%; text-align:right;\">Es =</td><td style=\"width:15%;\"><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Es, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(163, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"padding-left:15px;\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;φ&lt;10</td><td class=\"ts-highlight\">");
		handler.AppendFormatted(slabMaterial_0.SteelGradeSub);
		handler.AppendLiteral("</td>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rs =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Rs, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rsc =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Rsc, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(85, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Rsw =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Rsw, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"text-align:right;\">Es =</td><td><span class=\"ts-val-box\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Es, "F0");
		handler.AppendLiteral("</span> MPa</td>");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr><td colspan=\"10\">&nbsp;</td></tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 1, stringBuilder2);
		handler.AppendLiteral("<td style=\"padding-left:15px; font-weight:bold;\">* Môi trường :</td><td class=\"ts-highlight\">");
		handler.AppendFormatted(slabDetailingConfig_0.Humidity);
		handler.AppendLiteral("</td>");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine("<td colspan=\"2\">εb1,red = <span class=\"ts-val-box\">0.0015</span> (ngắn hạn)</td>");
		stringBuilder.AppendLine("<td colspan=\"2\">εb1,red = <span class=\"ts-val-box\">0.0028</span> (dài hạn)</td>");
		stringBuilder.AppendLine("<td colspan=\"4\">φb = <span class=\"ts-val-box\">2.5</span></td>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder.AppendLine("<td style=\"padding-left:15px; font-weight:bold;\">* Vết nứt :</td><td></td>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(72, 1, stringBuilder2);
		handler.AppendLiteral("<td colspan=\"2\">acrc1 = <span class=\"ts-val-box\">");
		handler.AppendFormatted(slabDetailingConfig_0.CrackLimitShort);
		handler.AppendLiteral("</span> (ngắn hạn)</td>");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 1, stringBuilder2);
		handler.AppendLiteral("<td colspan=\"2\">acrc2 = <span class=\"ts-val-box\">");
		handler.AppendFormatted(slabDetailingConfig_0.CrackLimitLong);
		handler.AppendLiteral("</span> (dài hạn)</td>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine("<td colspan=\"4\"></td>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<table class=\"ts-table\">");
		stringBuilder.AppendLine("<tr class=\"ts-hdr\">");
		stringBuilder.AppendLine("<th rowspan=\"3\">Tầng</th><th rowspan=\"3\">Strip</th><th rowspan=\"3\">Strip ID</th><th colspan=\"2\">Tiết diện</th><th colspan=\"2\">Trọng tâm</th><th colspan=\"5\">Thép lớp trên</th><th colspan=\"5\">Thép lớp dưới</th><th colspan=\"5\">Kiểm tra vết nứt</th>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr class=\"ts-hdr\">");
		stringBuilder.AppendLine("<th>b</th><th>hs</th><th>a<sup>Top</sup></th><th>a<sup>Bot</sup></th><th>M<sup>Top</sup></th><th>As<sup>Top</sup></th><th>Bố trí</th><th>As,ch<sup>Top</sup></th><th>Fs</th><th>M<sup>Bot</sup></th><th>As<sup>Bot</sup></th><th>Bố trí</th><th>As,ch<sup>Bot</sup></th><th>Fs</th><th>M<sup>nh</sup></th><th>M<sup>dh</sup></th><th>acrc<sup>nh</sup></th><th>acrc<sup>dh</sup></th><th>Check</th>");
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr class=\"ts-hdr\">");
		stringBuilder.AppendLine("<th>mm</th><th>mm</th><th>mm</th><th>mm</th><th>kNm</th><th>mm²</th><th>-</th><th>mm²</th><th>-</th><th>kNm</th><th>mm²</th><th>-</th><th>mm²</th><th>-</th><th>kNm</th><th>kNm</th><th><span class=\"ts-danger\">" + slabDetailingConfig_0.CrackLimitShort + "</span></th><th><span class=\"ts-danger\">" + slabDetailingConfig_0.CrackLimitLong + "</span></th><th>-</th>");
		stringBuilder.AppendLine("</tr>");
		int num = 0;
		foreach (SlabSummaryRow item in observableCollection_0)
		{
			if (item != null)
			{
				string text3 = ((!string.IsNullOrEmpty(item.StripName)) ? item.StripName : "");
				if (text3.Contains("-"))
				{
					text3 = text3.Split('-')[0];
				}
				string value = ((num % 2 != 1) ? "" : "background-color:#F2F2F2;");
				string value2;
				if (item.Fs_Top == "-")
				{
					value2 = "";
				}
				else
				{
					value2 = ((!item.IsFsTopOk) ? "ts-danger" : "ts-success");
				}
				string value3;
				if (item.Fs_Bot == "-")
				{
					value3 = "";
				}
				else
				{
					value3 = ((!item.IsFsBotOk) ? "ts-danger" : "ts-success");
				}
				string value4;
				if (item.CrackCheckStatus == "-")
				{
					value4 = "";
				}
				else
				{
					value4 = ((!(item.CrackCheckStatus == "ĐẠT")) ? "ts-danger" : "ts-success");
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
				handler.AppendLiteral("<tr style=\"");
				handler.AppendFormatted(value);
				handler.AppendLiteral("\">");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.StoryName));
				handler.AppendLiteral("</td>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text3));
				handler.AppendLiteral("</td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.StripName));
				handler.AppendLiteral("</td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.Width_b * 1000.0);
				handler.AppendLiteral("</td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.Thickness_hs);
				handler.AppendLiteral("</td>");
				stringBuilder27.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder28 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-highlight\">");
				handler.AppendFormatted(item.a_Top);
				handler.AppendLiteral("</td>");
				stringBuilder28.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder29 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-highlight\">");
				handler.AppendFormatted(item.a_Bot);
				handler.AppendLiteral("</td>");
				stringBuilder29.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-highlight\">");
				handler.AppendFormatted((Math.Abs(item.M_Top) <= 0.0) ? "" : Math.Abs(item.M_Top).ToString());
				handler.AppendLiteral("</td>");
				stringBuilder30.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder31 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted((Math.Round(item.AsReq_Top, 0) <= 0.0) ? "" : Math.Round(item.AsReq_Top, 0).ToString());
				handler.AppendLiteral("</td>");
				stringBuilder31.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder32 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-highlight\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.RebarLayout_Top));
				handler.AppendLiteral("</td>");
				stringBuilder32.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder33 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted((Math.Round(item.AsProv_Top, 0) <= 0.0) ? "" : Math.Round(item.AsProv_Top, 0).ToString());
				handler.AppendLiteral("</td>");
				stringBuilder33.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder34 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(item.Fs_Top);
				handler.AppendLiteral("</td>");
				stringBuilder34.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder35 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-highlight\">");
				handler.AppendFormatted((Math.Abs(item.M_Bot) <= 0.0) ? "" : Math.Abs(item.M_Bot).ToString());
				handler.AppendLiteral("</td>");
				stringBuilder35.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder36 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted((Math.Round(item.AsReq_Bot, 0) <= 0.0) ? "" : Math.Round(item.AsReq_Bot, 0).ToString());
				handler.AppendLiteral("</td>");
				stringBuilder36.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder37 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-highlight\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.RebarLayout_Bot));
				handler.AppendLiteral("</td>");
				stringBuilder37.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder38 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted((Math.Round(item.AsProv_Bot, 0) <= 0.0) ? "" : Math.Round(item.AsProv_Bot, 0).ToString());
				handler.AppendLiteral("</td>");
				stringBuilder38.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder39 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(item.Fs_Bot);
				handler.AppendLiteral("</td>");
				stringBuilder39.AppendLine(ref handler);
				double num2 = ((!double.TryParse(item.a_crc_Short ?? "0", out var result4)) ? 0.0 : result4);
				double num3 = ((!double.TryParse(item.a_crc_Long ?? "0", out var result5)) ? 0.0 : result5);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder40 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted((item.M_Short <= 0.0) ? "" : item.M_Short.ToString());
				handler.AppendLiteral("</td>");
				stringBuilder40.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder41 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted((item.M_Long <= 0.0) ? "" : item.M_Long.ToString());
				handler.AppendLiteral("</td>");
				stringBuilder41.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder42 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-danger\">");
				handler.AppendFormatted((num2 <= 0.0) ? "" : num2.ToString());
				handler.AppendLiteral("</td>");
				stringBuilder42.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder43 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
				handler.AppendLiteral("<td class=\"ts-danger\">");
				handler.AppendFormatted((num3 <= 0.0) ? "" : num3.ToString());
				handler.AppendLiteral("</td>");
				stringBuilder43.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder44 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.CrackCheckStatus));
				handler.AppendLiteral("</td>");
				stringBuilder44.AppendLine(ref handler);
				stringBuilder.AppendLine("</tr>");
				num++;
			}
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("</div>");
		File.WriteAllText(Path.Combine(string_0, "ThuyetMinh_TinhSan.html"), stringBuilder.ToString(), Encoding.UTF8);
	}
}
