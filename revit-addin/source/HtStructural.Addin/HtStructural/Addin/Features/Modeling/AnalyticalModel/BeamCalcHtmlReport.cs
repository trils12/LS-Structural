using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class BeamCalcHtmlReport
{
	private static object ytqUqf65ARt03nxL9FGZ;

	public static void WhojW671Zvg(string string_0, object object_1, TinhDamTCVNViewModel tinhDamTCVNViewModel_0, bool bool_0 = false)
	{
		List<BeamBatchItem> list = tinhDamTCVNViewModel_0.BatchItems.ToList();
		BeamDesignInput input = tinhDamTCVNViewModel_0.Input;
		if (list.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("<title>Thuyết Minh Tính Toán Dầm</title>");
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine("body { font-family: 'Arial', sans-serif; font-size: 13px; color: #333; line-height: 1.4; margin: 0; padding: 20px; background-color: #f7f9fc; }");
		stringBuilder.AppendLine(".container { max-width: 1400px; margin: 0 auto; background: #fff; padding: 20px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); border-radius: 8px; overflow-x: auto; }");
		stringBuilder.AppendLine("h1 { text-align: center; color: #2c3e50; font-size: 22px; text-transform: uppercase; margin-bottom: 5px; }");
		stringBuilder.AppendLine("h2 { color: #2980b9; font-size: 18px; border-bottom: 2px solid #3498db; padding-bottom: 5px; margin-top: 30px; }");
		stringBuilder.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 10px; margin-bottom: 20px; font-size: 11px; }");
		stringBuilder.AppendLine("th, td { border: 1px solid #bdc3c7; padding: 4px 4px; text-align: center; word-wrap: break-word; }");
		stringBuilder.AppendLine("@media print { .container { padding: 0; box-shadow: none; max-width: 100%; } table { font-size: 9.5px; } th, td { padding: 2px 3px; } body { padding: 0; } }");
		stringBuilder.AppendLine("th { background-color: #dce6f1; color: #2c3e50; font-weight: bold; }");
		stringBuilder.AppendLine("tr:nth-child(even) { background-color: #f8f9f9; }");
		stringBuilder.AppendLine("tr.group-end td { border-bottom: 2px solid #2c3e50; }");
		stringBuilder.AppendLine(".info-table th { background-color: #ecf0f1; color: #333; text-align: left; width: 40%; }");
		stringBuilder.AppendLine(".info-table td { text-align: left; }");
		stringBuilder.AppendLine(".pass { color: #27ae60; font-weight: bold; }");
		stringBuilder.AppendLine(".fail { color: #e74c3c; font-weight: bold; }");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<h1>PHỤ LỤC TÍNH TOÁN DẦM (TCVN 5574:2018)</h1>");
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.LongitudinalRebarGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(input.StirrupRebarGrade);
		stringBuilder.AppendLine("<h2>1. Thông số Vật Liệu & Tiêu chuẩn</h2>");
		stringBuilder.AppendLine("<div style=\"display: flex; gap: 20px;\">");
		stringBuilder.AppendLine("<div style=\"width: 30%;\">");
		stringBuilder.AppendLine("<table class=\"info-table\">");
		stringBuilder.AppendLine("<tr><th colspan=\"2\">Bê tông</th></tr>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(77, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Cấp độ bền</th><td style=\"color:#2980b9;font-weight:bold;\">");
		handler.AppendFormatted(input.ConcreteGrade);
		handler.AppendLiteral("</td></tr>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rb (MPa)</th><td>");
		handler.AppendFormatted(concrete.Rb);
		handler.AppendLiteral("</td></tr>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rbt (MPa)</th><td>");
		handler.AppendFormatted(concrete.Rbt);
		handler.AppendLiteral("</td></tr>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Eb (MPa)</th><td>");
		handler.AppendFormatted(concrete.Eb);
		handler.AppendLiteral("</td></tr>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rbt,ser (MPa)</th><td>");
		handler.AppendFormatted(concrete.RbtSer);
		handler.AppendLiteral("</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div style=\"width: 35%;\">");
		stringBuilder.AppendLine("<table class=\"info-table\">");
		stringBuilder.AppendLine("<tr><th colspan=\"2\">Thép dọc (φ ≥ 10)</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(76, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Loại thép</th><td style=\"color:#2980b9;font-weight:bold;\">");
		handler.AppendFormatted(input.LongitudinalRebarGrade);
		handler.AppendLiteral("</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rs (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs);
		handler.AppendLiteral("</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rsc (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsc);
		handler.AppendLiteral("</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rsw (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsw);
		handler.AppendLiteral("</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Es (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Es);
		handler.AppendLiteral("</td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div style=\"width: 35%;\">");
		stringBuilder.AppendLine("<table class=\"info-table\">");
		stringBuilder.AppendLine("<tr><th colspan=\"2\">Thép đai (φ < 10)</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(76, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Loại thép</th><td style=\"color:#2980b9;font-weight:bold;\">");
		handler.AppendFormatted(input.StirrupRebarGrade);
		handler.AppendLiteral("</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rs (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Rs);
		handler.AppendLiteral("</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rsc (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Rsc);
		handler.AppendLiteral("</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Rsw (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Rsw);
		handler.AppendLiteral("</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("<tr><th>Es (MPa)</th><td>");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u4.Es);
		handler.AppendLiteral("</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		if (bool_0)
		{
			stringBuilder.AppendLine("<h3>Giới hạn Bề rộng vết nứt:</h3>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
			handler.AppendLiteral("<p>Ngắn hạn: <strong>");
			handler.AppendFormatted(input.CrackLimitShort);
			handler.AppendLiteral(" mm</strong> | Dài hạn: <strong>");
			handler.AppendFormatted(input.CrackLimitLong);
			handler.AppendLiteral(" mm</strong></p>");
			stringBuilder18.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("<h2>2. Hệ thống Mặt bằng Bố trí</h2>");
		List<string> list2 = (from x in list
			select x.StoryName into s
			where !string.IsNullOrEmpty(s)
			select s).Distinct().ToList();
		if (list2.Count == 0)
		{
			list2.Add("");
		}
		foreach (string item in list2)
		{
			string value = (string.IsNullOrEmpty(item) ? "Mặt Bằng Chung" : ("Mặt Bằng " + item));
			if (tinhDamTCVNViewModel_0.ShowBeamName || tinhDamTCVNViewModel_0.ShowSection || tinhDamTCVNViewModel_0.ShowGroupName)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
				handler.AppendLiteral("<h3>");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" - Thông tin Cấu kiện & Tiết diện</h3>");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder.AppendLine("<div style=\"margin-bottom: 30px; text-align: center;\">");
				stringBuilder.AppendLine(n87jWrmgLUS(tinhDamTCVNViewModel_0, item, "SectionLabel"));
				stringBuilder.AppendLine("</div>");
			}
			if (tinhDamTCVNViewModel_0.ShowTopRebar || tinhDamTCVNViewModel_0.ShowBotRebar)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
				handler.AppendLiteral("<h3>");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" - Bố trí Thép dọc</h3>");
				stringBuilder20.AppendLine(ref handler);
				stringBuilder.AppendLine("<div style=\"margin-bottom: 30px; text-align: center;\">");
				stringBuilder.AppendLine(n87jWrmgLUS(tinhDamTCVNViewModel_0, item));
				stringBuilder.AppendLine("</div>");
			}
			if (tinhDamTCVNViewModel_0.ShowStirrup)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("<h3>");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" - Bố trí Cốt đai</h3>");
				stringBuilder21.AppendLine(ref handler);
				stringBuilder.AppendLine("<div style=\"margin-bottom: 30px; text-align: center;\">");
				stringBuilder.AppendLine(n87jWrmgLUS(tinhDamTCVNViewModel_0, item, "Stirrup"));
				stringBuilder.AppendLine("</div>");
			}
		}
		stringBuilder.AppendLine("<h2>3. Chi tiết Tính toán Thép Dầm</h2>");
		stringBuilder.AppendLine("<table id=\"dataTable\">");
		stringBuilder.AppendLine("<thead>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder.AppendLine("<th rowspan=\"2\">Nhóm Dầm</th>");
		stringBuilder.AppendLine("<th rowspan=\"2\">STT</th>");
		stringBuilder.AppendLine("<th rowspan=\"2\">Label</th>");
		stringBuilder.AppendLine("<th colspan=\"3\">Tiết diện &amp; BV (mm)</th>");
		stringBuilder.AppendLine("<th rowspan=\"2\">Vị trí</th>");
		stringBuilder.AppendLine("<th colspan=\"3\">Chiều cao hiệu dụng (mm)</th>");
		stringBuilder.AppendLine("<th colspan=\"5\">Thép Lớp Trên</th>");
		stringBuilder.AppendLine("<th colspan=\"5\">Thép Lớp Dưới</th>");
		stringBuilder.AppendLine("<th colspan=\"5\">Thép Đai (Shear)</th>");
		if (bool_0)
		{
			stringBuilder.AppendLine("<th colspan=\"3\">Vết Nứt (mm)</th>");
		}
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("<tr>");
		stringBuilder.AppendLine("<th>b</th><th>h</th><th>c</th>");
		stringBuilder.AppendLine("<th>a<sub>Top</sub></th><th>a<sub>Bot</sub></th><th>h<sub>0</sub></th>");
		stringBuilder.AppendLine("<th>M_Top<br>(kNm)</th><th>Y/Cầu<br>(cm²)</th><th>Thép<br>chọn</th><th>B.Trí<br>(cm²)</th><th>FS</th>");
		stringBuilder.AppendLine("<th>M_Bot<br>(kNm)</th><th>Y/Cầu<br>(cm²)</th><th>Thép<br>chọn</th><th>B.Trí<br>(cm²)</th><th>FS</th>");
		stringBuilder.AppendLine("<th>Q<br>(kN)</th><th>n</th><th>d<br>(mm)</th><th>sw<br>(mm)</th><th>Qu<br>(kN)</th>");
		if (bool_0)
		{
			stringBuilder.AppendLine("<th>w_Top</th><th>w_Bot</th><th>Check</th>");
		}
		stringBuilder.AppendLine("</tr>");
		stringBuilder.AppendLine("</thead>");
		stringBuilder.AppendLine("<tbody>");
		int count = list.Count;
		int[] array = new int[count];
		for (int num = 0; num < count; num++)
		{
			if (array[num] == 0)
			{
				string text = list[num].GroupName ?? list[num].RevitBeamName;
				int num2 = 1;
				for (int num3 = num + 1; num3 < count && (list[num3].GroupName ?? list[num3].RevitBeamName) == text; num3++)
				{
					num2++;
				}
				array[num] = num2;
				for (int num4 = num + 1; num4 < num + num2; num4++)
				{
					array[num4] = -1;
				}
			}
		}
		int[] array2 = new int[count];
		for (int num5 = 0; num5 < count; num5++)
		{
			if (array2[num5] == 0)
			{
				string etabsName = list[num5].EtabsName;
				int num6 = 1;
				for (int num7 = num5 + 1; num7 < count && list[num7].EtabsName == etabsName; num7++)
				{
					num6++;
				}
				array2[num5] = num6;
				for (int num8 = num5 + 1; num8 < num5 + num6; num8++)
				{
					array2[num8] = -1;
				}
			}
		}
		string[] array3 = new string[count];
		string[] array4 = new string[count];
		foreach (IGrouping<string, BeamBatchItem> item2 in from b in list
			group b by b.GroupName ?? b.RevitBeamName)
		{
			if (item2.Any((BeamBatchItem x) => !string.IsNullOrEmpty(x.RevitBeamName)))
			{
				List<string> list3 = (from x in item2
					select x.EtabsName into e
					where !string.IsNullOrEmpty(e)
					select e).Distinct().ToList();
				for (int num9 = 0; num9 < list3.Count; num9++)
				{
					string text2 = list3[num9];
					string text3 = $"Nhịp {num9 + 1}";
					for (int num10 = 0; num10 < count; num10++)
					{
						if (list[num10].EtabsName == text2 && (list[num10].GroupName ?? list[num10].RevitBeamName) == item2.Key)
						{
							array3[num10] = text3;
							array4[num10] = list[num10].EtabsName;
						}
					}
				}
				continue;
			}
			for (int num11 = 0; num11 < count; num11++)
			{
				if ((list[num11].GroupName ?? list[num11].RevitBeamName) == item2.Key)
				{
					array3[num11] = list[num11].GroupDetailName;
					array4[num11] = ((!string.IsNullOrEmpty(list[num11].RevitBeamName)) ? list[num11].RevitBeamName : list[num11].EtabsName);
				}
			}
		}
		for (int num12 = 0; num12 < count; num12++)
		{
			BeamBatchItem beamBatchItem = list[num12];
			string value2 = beamBatchItem.GroupName ?? beamBatchItem.RevitBeamName;
			string value3 = ((num12 != count - 1 && array[num12 + 1] <= 0) ? "" : " class=\"group-end\"");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
			handler.AppendLiteral("<tr");
			handler.AppendFormatted(value3);
			handler.AppendLiteral(">");
			stringBuilder22.AppendLine(ref handler);
			if (array[num12] > 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(96, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array[num12]);
				handler.AppendLiteral("\" style=\"vertical-align: middle; background-color: #ecf0f1;\"><strong>");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("</strong></td>");
				stringBuilder23.AppendLine(ref handler);
			}
			if (array2[num12] > 0)
			{
				string value4 = (string.IsNullOrEmpty(array3[num12]) ? beamBatchItem.GroupDetailName : array3[num12]);
				string value5;
				if (string.IsNullOrEmpty(array4[num12]))
				{
					value5 = ((!string.IsNullOrEmpty(beamBatchItem.RevitBeamName)) ? beamBatchItem.RevitBeamName : beamBatchItem.EtabsName);
				}
				else
				{
					value5 = array4[num12];
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array2[num12]);
				handler.AppendLiteral("\" style=\"vertical-align: middle;\">");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("</td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(73, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array2[num12]);
				handler.AppendLiteral("\" style=\"vertical-align: middle; white-space: nowrap;\">");
				handler.AppendFormatted(value5);
				handler.AppendLiteral("</td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array2[num12]);
				handler.AppendLiteral("\" style=\"vertical-align: middle;\">");
				handler.AppendFormatted(beamBatchItem.b);
				handler.AppendLiteral("</td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array2[num12]);
				handler.AppendLiteral("\" style=\"vertical-align: middle;\">");
				handler.AppendFormatted(beamBatchItem.h);
				handler.AppendLiteral("</td>");
				stringBuilder27.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder28 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("<td rowspan=\"");
				handler.AppendFormatted(array2[num12]);
				handler.AppendLiteral("\" style=\"vertical-align: middle;\">");
				handler.AppendFormatted(beamBatchItem.Cover);
				handler.AppendLiteral("</td>");
				stringBuilder28.AppendLine(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(beamBatchItem.Location);
			handler.AppendLiteral("</td>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.ACalcTop, 1));
			handler.AppendLiteral("</td>");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.ACalcBot, 1));
			handler.AppendLiteral("</td>");
			stringBuilder31.AppendLine(ref handler);
			double value6 = ((beamBatchItem.Location != null && (beamBatchItem.Location.Contains("Nhịp") || beamBatchItem.Location.Contains("Giữa"))) ? beamBatchItem.H0Bot : beamBatchItem.H0Top);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder32 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(value6, 1));
			handler.AppendLiteral("</td>");
			stringBuilder32.AppendLine(ref handler);
			double value7 = ((beamBatchItem.AsRequiredTop <= 0.0) ? 0.0 : Math.Round(beamBatchItem.AsProvidedTopArea / beamBatchItem.AsRequiredTop, 2));
			string value8 = (beamBatchItem.IsPassTop ? "pass" : "fail");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder33 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.MomentTop, 2));
			handler.AppendLiteral("</td>");
			stringBuilder33.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder34 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.AsRequiredTop, 2));
			handler.AppendLiteral("</td>");
			stringBuilder34.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder35 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
			handler.AppendLiteral("<td style=\"white-space: nowrap;\">");
			handler.AppendFormatted(beamBatchItem.RebarProvidedTop);
			handler.AppendLiteral("</td>");
			stringBuilder35.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder36 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.AsProvidedTopArea, 2));
			handler.AppendLiteral("</td>");
			stringBuilder36.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder37 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"");
			handler.AppendFormatted(value8);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(value7, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder37.AppendLine(ref handler);
			double value9 = ((beamBatchItem.AsRequiredBot <= 0.0) ? 0.0 : Math.Round(beamBatchItem.AsProvidedBotArea / beamBatchItem.AsRequiredBot, 2));
			string value10 = (beamBatchItem.IsPassBot ? "pass" : "fail");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder38 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.MomentBot, 2));
			handler.AppendLiteral("</td>");
			stringBuilder38.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder39 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.AsRequiredBot, 2));
			handler.AppendLiteral("</td>");
			stringBuilder39.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder40 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
			handler.AppendLiteral("<td style=\"white-space: nowrap;\">");
			handler.AppendFormatted(beamBatchItem.RebarProvidedBot);
			handler.AppendLiteral("</td>");
			stringBuilder40.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder41 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.AsProvidedBotArea, 2));
			handler.AppendLiteral("</td>");
			stringBuilder41.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder42 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"");
			handler.AppendFormatted(value10);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(value9, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder42.AppendLine(ref handler);
			string value11 = ((!beamBatchItem.IsPassShear) ? "fail" : "pass");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder43 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(Math.Round(beamBatchItem.ShearQ, 2));
			handler.AppendLiteral("</td>");
			stringBuilder43.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder44 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(beamBatchItem.StirrupLegs);
			handler.AppendLiteral("</td>");
			stringBuilder44.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder45 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(beamBatchItem.StirrupDiam);
			handler.AppendLiteral("</td>");
			stringBuilder45.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder46 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(beamBatchItem.StirrupSpacing);
			handler.AppendLiteral("</td>");
			stringBuilder46.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder47 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("<td class=\"");
			handler.AppendFormatted(value11);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(Math.Round(beamBatchItem.QuProvided, 2));
			handler.AppendLiteral("</td>");
			stringBuilder47.AppendLine(ref handler);
			if (bool_0)
			{
				string value12 = (beamBatchItem.IsPassCrack ? "pass" : "fail");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder48 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(Math.Round(beamBatchItem.CrackWidthTop, 3));
				handler.AppendLiteral("</td>");
				stringBuilder48.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder49 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(Math.Round(beamBatchItem.CrackWidthBot, 3));
				handler.AppendLiteral("</td>");
				stringBuilder49.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder50 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
				handler.AppendLiteral("<td class=\"");
				handler.AppendFormatted(value12);
				handler.AppendLiteral("\">");
				handler.AppendFormatted((!beamBatchItem.IsPassCrack) ? "NOT" : "OK");
				handler.AppendLiteral("</td>");
				stringBuilder50.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</tr>");
		}
		stringBuilder.AppendLine("</tbody>");
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<br><hr><br>");
		stringBuilder.AppendLine("<h2>4. Bảng Chú Dẫn Ký Hiệu &amp; Cơ Sở Lý Thuyết Tính Toán (TCVN 5574:2018)</h2>");
		stringBuilder.AppendLine("<div style=\"background-color: #f8fafc; border: 1px solid #cbd5e1; border-radius: 6px; padding: 16px; margin-bottom: 24px; font-size: 13px; line-height: 1.6;\">");
		stringBuilder.AppendLine("<h3 style=\"color: #0284c7; margin-top: 0;\">4.1. Quy ước hình học và Chiều cao làm việc hiệu dụng h<sub>0</sub></h3>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li><strong>b, h (mm):</strong> Bề rộng và chiều cao tiết diện dầm chữ nhật.</li>");
		stringBuilder.AppendLine("<li><strong>c (mm):</strong> Chiều dày lớp bê tông bảo vệ cốt thép theo Điều 10.3.1 TCVN 5574:2018 (mặc định dầm c = 25 mm).</li>");
		stringBuilder.AppendLine("<li><strong>a<sub>Top</sub>, a<sub>Bot</sub> (mm):</strong> Khoảng cách từ mép chịu kéo ngoài cùng của bê tông đến trọng tâm nhóm cốt thép chịu kéo (lớp trên và lớp dưới). Tính theo công thức trọng tâm: <code>a = &Sigma;(A<sub>si</sub> &middot; a<sub>i</sub>) / &Sigma;A<sub>si</sub></code>.</li>");
		stringBuilder.AppendLine("<li><strong>h<sub>0</sub> = h - a (mm):</strong> Chiều cao làm việc hiệu dụng của tiết diện dầm. Phần mềm hỗ trợ 4 phương án tính: (1) Tự động kể cả đai; (2) Tự động bỏ qua đai; (3) Quy ước c+15/c+35 mm; (4) Cố định theo a chỉ định.</li>");
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("<h3 style=\"color: #16a34a;\">4.2. Kiểm toán cốt thép dọc và Khả năng chịu uốn (TTGH I - Điều 8.1.2)</h3>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li><strong>M<sub>Top</sub>, M<sub>Bot</sub> (kNm):</strong> Mô men uốn tính toán tại gối và nhịp dầm.</li>");
		stringBuilder.AppendLine("<li><strong>A<sub>s,yc</sub> (cm²):</strong> Diện tích cốt thép yêu cầu tính toán theo TTGH1 để đảm bảo điều kiện chịu uốn.</li>");
		stringBuilder.AppendLine("<li><strong>A<sub>s,bt</sub> (cm²):</strong> Diện tích cốt thép bố trí thực tế từ các thanh thép được chọn.</li>");
		stringBuilder.AppendLine("<li><strong>Hệ số an toàn uốn FS:</strong> <code>FS = A<sub>s,bt</sub> / A<sub>s,yc</sub> &ge; 1.0</code> (PASS khi FS &ge; 1.0).</li>");
		stringBuilder.AppendLine("<li><strong>Chiều cao vùng nén &amp; hàm lượng cốt thép:</strong> Khống chế <code>&xi; = x / h<sub>0</sub> &le; &xi;<sub>R</sub></code> (hoặc <code>&alpha;<sub>m</sub> &le; A<sub>h</sub></code> khi bật giới hạn cốt kép sớm) và <code>&mu;<sub>min</sub> &le; &mu; &le; &mu;<sub>max</sub></code> theo TCVN 5574:2018.</li>");
		stringBuilder.AppendLine("</ul>");
		stringBuilder.AppendLine("<h3 style=\"color: #d97706;\">4.3. Kiểm toán cốt thép đai và Khả năng chịu cắt (TTGH I - Điều 8.1.3)</h3>");
		stringBuilder.AppendLine("<ul>");
		stringBuilder.AppendLine("<li><strong>Q (kN):</strong> Lực cắt tính toán lớn nhất tại tiết diện đang xét.</li>");
		stringBuilder.AppendLine("<li><strong>n, d, sw:</strong> Số nhánh đai, đường kính thanh đai (mm) và bước đai (mm).</li>");
		stringBuilder.AppendLine("<li><strong>Q<sub>u</sub> = Q<sub>b</sub> + Q<sub>sw</sub> (kN):</strong> Khả năng chịu cắt tổng cộng của dầm trên tiết diện nghiêng theo Điều 8.1.3 TCVN 5574:2018. Điều kiện bền: <code>Q &le; Q<sub>u</sub></code>.</li>");
		stringBuilder.AppendLine("</ul>");
		if (bool_0)
		{
			stringBuilder.AppendLine("<h3 style=\"color: #9333ea;\">4.4. Kiểm toán bề rộng vết nứt (TTGH II - Điều 8.2.2)</h3>");
			stringBuilder.AppendLine("<ul>");
			stringBuilder.AppendLine("<li><strong>w<sub>Top</sub>, w<sub>Bot</sub> (mm):</strong> Bề rộng vết nứt tính toán tại thớ trên và thớ dưới dầm theo Điều 8.2.2 TCVN 5574:2018.</li>");
			stringBuilder.AppendLine("<li><strong>Giới hạn nứt cho phép:</strong> Bề rộng vết nứt ngắn hạn <code>a<sub>crc,short</sub> &le; 0.4 mm</code>; dài hạn <code>a<sub>crc,long</sub> &le; 0.3 mm</code>.</li>");
			stringBuilder.AppendLine("</ul>");
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		string path = "ThuyetMinh_TinhDam.html";
		File.WriteAllText(Path.Combine(string_0, path), stringBuilder.ToString(), Encoding.UTF8);
	}

	public static string n87jWrmgLUS(TinhDamTCVNViewModel tinhDamTCVNViewModel_0, string string_0, string string_1 = "MainRebar")
	{
		List<IGrouping<string, BeamBatchItem>> list = (from b in tinhDamTCVNViewModel_0.BatchItems
			where string.IsNullOrEmpty(string_0) || b.StoryName == string_0
			group b by b.EtabsName into g
			where Math.Abs(g.First().X1) + Math.Abs(g.First().Y1) + Math.Abs(g.First().X2) + Math.Abs(g.First().Y2) > 0.001
			select g).ToList();
		List<PlanColumnItem> list2 = tinhDamTCVNViewModel_0.ColumnPlanItems.Where((PlanColumnItem planColumnItem) => string.IsNullOrEmpty(string_0) || planColumnItem.StoryName == string_0).ToList();
		List<PlanSlabItem> list3 = tinhDamTCVNViewModel_0.PlanSlabs.Where((PlanSlabItem s) => string.IsNullOrEmpty(string_0) || s.StoryName == string_0).ToList();
		if (list.Count != 0 || list2.Count != 0 || list3.Count != 0)
		{
			List<double> list4 = new List<double>();
			List<double> list5 = new List<double>();
			foreach (IGrouping<string, BeamBatchItem> item in list)
			{
				BeamBatchItem beamBatchItem = item.First();
				list4.Add(beamBatchItem.X1);
				list4.Add(beamBatchItem.X2);
				list5.Add(beamBatchItem.Y1);
				list5.Add(beamBatchItem.Y2);
			}
			foreach (PlanColumnItem item2 in list2)
			{
				list4.Add(item2.CenterX);
				list5.Add(item2.CenterY);
			}
			if (tinhDamTCVNViewModel_0.ShowSlab)
			{
				foreach (PlanSlabItem item3 in list3)
				{
					if (item3.XPoints != null)
					{
						list4.AddRange(item3.XPoints);
					}
					if (item3.YPoints != null)
					{
						list5.AddRange(item3.YPoints);
					}
				}
			}
			if (list4.Count != 0 && list5.Count != 0)
			{
				double u8eBu8E1D0u = list4.Min();
				double num = list4.Max();
				double num2 = list5.Min();
				double oqPBu70gsUu = list5.Max();
				double num3 = num - u8eBu8E1D0u;
				double num4 = oqPBu70gsUu - num2;
				if (!(num3 >= 0.001))
				{
					num3 = 1.0;
				}
				if (!(num4 >= 0.001))
				{
					num4 = 1.0;
				}
				double num5 = 1200.0;
				double num6 = 800.0;
				double P80BuSsYAY8 = 80.0;
				double num7 = 40.0;
				double CrsBuusW1v2 = 60.0;
				double num8 = 40.0;
				double num9 = num5 - P80BuSsYAY8 - num7;
				double num10 = num6 - CrsBuusW1v2 - num8;
				double QDwBu5U0a7J = Math.Min(num9 / num3, num10 / num4);
				double l0FBuWq6Fia = (num9 - num3 * QDwBu5U0a7J) / 2.0;
				double LtwBu19dTDt = (num10 - num4 * QDwBu5U0a7J) / 2.0;
				Func<double, double> itMBuOiZj0c = (double x) => P80BuSsYAY8 + l0FBuWq6Fia + (x - u8eBu8E1D0u) * QDwBu5U0a7J;
				Func<double, double> rFLBuqJqQFX = (double y) => CrsBuusW1v2 + LtwBu19dTDt + (oqPBu70gsUu - y) * QDwBu5U0a7J;
				double double_ = num3 * 0.01 + 0.01;
				List<double> list6 = ((tinhDamTCVNViewModel_0.GridXs == null || tinhDamTCVNViewModel_0.GridXs.Count <= 0) ? rTnjWWd0YjW(list4, double_) : tinhDamTCVNViewModel_0.GridXs);
				List<double> list7 = ((tinhDamTCVNViewModel_0.GridYs != null && tinhDamTCVNViewModel_0.GridYs.Count > 0) ? tinhDamTCVNViewModel_0.GridYs : rTnjWWd0YjW(list5, double_));
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(137, 2, stringBuilder2);
				handler.AppendLiteral("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 ");
				handler.AppendFormatted(num5);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(num6);
				handler.AppendLiteral("\" width=\"100%\" height=\"auto\" style=\"background-color:#1e1e1e; border-radius: 8px;\">");
				stringBuilder3.AppendLine(ref handler);
				if (tinhDamTCVNViewModel_0.ShowSlab)
				{
					foreach (PlanSlabItem item4 in list3)
					{
						if (item4.XPoints != null && item4.XPoints.Count >= 3)
						{
							string value = string.Join(" ", item4.XPoints.Zip(item4.YPoints, (double x, double y) => $"{itMBuOiZj0c(x):F2},{rFLBuqJqQFX(y):F2}"));
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder4 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(95, 1, stringBuilder2);
							handler.AppendLiteral("<polygon points=\"");
							handler.AppendFormatted(value);
							handler.AppendLiteral("\" fill=\"rgba(0,150,255,0.15)\" stroke=\"rgba(0,150,255,0.4)\" stroke-width=\"1\" />");
							stringBuilder4.AppendLine(ref handler);
						}
					}
				}
				double value2 = 14.0;
				int num11 = 1;
				double num12 = 70.0;
				for (int num13 = 0; num13 < list6.Count; num13++)
				{
					double arg = list6[num13];
					string value3 = ((tinhDamTCVNViewModel_0.GridXNames != null && num13 < tinhDamTCVNViewModel_0.GridXNames.Count) ? tinhDamTCVNViewModel_0.GridXNames[num13] : num11.ToString());
					double value4 = itMBuOiZj0c(arg);
					double num14 = rFLBuqJqQFX(oqPBu70gsUu) - 30.0;
					double value5 = rFLBuqJqQFX(num2) + 20.0;
					double value6 = num14 - num12;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
					handler.AppendLiteral("<line x1=\"");
					handler.AppendFormatted(value4, "F2");
					handler.AppendLiteral("\" y1=\"");
					handler.AppendFormatted(value6, "F2");
					handler.AppendLiteral("\" x2=\"");
					handler.AppendFormatted(value4, "F2");
					handler.AppendLiteral("\" y2=\"");
					handler.AppendFormatted(value5, "F2");
					handler.AppendLiteral("\" stroke=\"rgba(255,255,255,0.3)\" stroke-width=\"0.5\" />");
					stringBuilder5.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(87, 3, stringBuilder2);
					handler.AppendLiteral("<circle cx=\"");
					handler.AppendFormatted(value4, "F2");
					handler.AppendLiteral("\" cy=\"");
					handler.AppendFormatted(value6, "F2");
					handler.AppendLiteral("\" r=\"");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\" fill=\"none\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"1\" />");
					stringBuilder6.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(119, 3, stringBuilder2);
					handler.AppendLiteral("<text x=\"");
					handler.AppendFormatted(value4, "F2");
					handler.AppendLiteral("\" y=\"");
					handler.AppendFormatted(value6, "F2");
					handler.AppendLiteral("\" fill=\"#fff\" font-size=\"10\" font-family=\"Arial\" text-anchor=\"middle\" alignment-baseline=\"middle\">");
					handler.AppendFormatted(WebUtility.HtmlEncode(value3));
					handler.AppendLiteral("</text>");
					stringBuilder7.AppendLine(ref handler);
					num11++;
				}
				char c = 'A';
				double num15 = 70.0;
				List<double> list8 = list7.OrderByDescending((double v) => v).ToList();
				for (int num16 = 0; num16 < list8.Count; num16++)
				{
					double arg2 = list8[num16];
					int num17 = list7.Count - 1 - num16;
					string value7 = ((tinhDamTCVNViewModel_0.GridYNames != null && num17 >= 0 && num17 < tinhDamTCVNViewModel_0.GridYNames.Count) ? tinhDamTCVNViewModel_0.GridYNames[num17] : c.ToString());
					double value8 = rFLBuqJqQFX(arg2);
					double num18 = itMBuOiZj0c(u8eBu8E1D0u) - 30.0;
					double value9 = itMBuOiZj0c(num) + 20.0;
					double value10 = num18 - num15;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
					handler.AppendLiteral("<line x1=\"");
					handler.AppendFormatted(value10, "F2");
					handler.AppendLiteral("\" y1=\"");
					handler.AppendFormatted(value8, "F2");
					handler.AppendLiteral("\" x2=\"");
					handler.AppendFormatted(value9, "F2");
					handler.AppendLiteral("\" y2=\"");
					handler.AppendFormatted(value8, "F2");
					handler.AppendLiteral("\" stroke=\"rgba(255,255,255,0.3)\" stroke-width=\"0.5\" />");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(87, 3, stringBuilder2);
					handler.AppendLiteral("<circle cx=\"");
					handler.AppendFormatted(value10, "F2");
					handler.AppendLiteral("\" cy=\"");
					handler.AppendFormatted(value8, "F2");
					handler.AppendLiteral("\" r=\"");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\" fill=\"none\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"1\" />");
					stringBuilder9.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(119, 3, stringBuilder2);
					handler.AppendLiteral("<text x=\"");
					handler.AppendFormatted(value10, "F2");
					handler.AppendLiteral("\" y=\"");
					handler.AppendFormatted(value8, "F2");
					handler.AppendLiteral("\" fill=\"#fff\" font-size=\"10\" font-family=\"Arial\" text-anchor=\"middle\" alignment-baseline=\"middle\">");
					handler.AppendFormatted(WebUtility.HtmlEncode(value7));
					handler.AppendLiteral("</text>");
					stringBuilder10.AppendLine(ref handler);
					if (c < 'Z')
					{
						c = (char)(c + 1);
					}
				}
				if (list6.Count > 1)
				{
					double num19 = rFLBuqJqQFX(oqPBu70gsUu) - 50.0;
					for (int num20 = 1; num20 < list6.Count; num20++)
					{
						double num21 = itMBuOiZj0c(list6[num20 - 1]);
						double num22 = itMBuOiZj0c(list6[num20]);
						double value11 = Math.Abs(list6[num20] - list6[num20 - 1]);
						if (!(Math.Abs(num22 - num21) < 20.0))
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder11 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
							handler.AppendLiteral("<line x1=\"");
							handler.AppendFormatted(num21, "F2");
							handler.AppendLiteral("\" y1=\"");
							handler.AppendFormatted(num19, "F2");
							handler.AppendLiteral("\" x2=\"");
							handler.AppendFormatted(num22, "F2");
							handler.AppendLiteral("\" y2=\"");
							handler.AppendFormatted(num19, "F2");
							handler.AppendLiteral("\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"0.8\" />");
							stringBuilder11.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder12 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
							handler.AppendLiteral("<line x1=\"");
							handler.AppendFormatted(num21, "F2");
							handler.AppendLiteral("\" y1=\"");
							handler.AppendFormatted(num19 - 4.0, "F2");
							handler.AppendLiteral("\" x2=\"");
							handler.AppendFormatted(num21, "F2");
							handler.AppendLiteral("\" y2=\"");
							handler.AppendFormatted(num19 + 4.0, "F2");
							handler.AppendLiteral("\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"0.8\" />");
							stringBuilder12.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder13 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
							handler.AppendLiteral("<line x1=\"");
							handler.AppendFormatted(num22, "F2");
							handler.AppendLiteral("\" y1=\"");
							handler.AppendFormatted(num19 - 4.0, "F2");
							handler.AppendLiteral("\" x2=\"");
							handler.AppendFormatted(num22, "F2");
							handler.AppendLiteral("\" y2=\"");
							handler.AppendFormatted(num19 + 4.0, "F2");
							handler.AppendLiteral("\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"0.8\" />");
							stringBuilder13.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder14 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(108, 3, stringBuilder2);
							handler.AppendLiteral("<text x=\"");
							handler.AppendFormatted((num21 + num22) / 2.0, "F2");
							handler.AppendLiteral("\" y=\"");
							handler.AppendFormatted(num19 - 6.0, "F2");
							handler.AppendLiteral("\" fill=\"rgba(200,200,200,0.7)\" font-size=\"9\" font-family=\"Arial\" text-anchor=\"middle\">");
							handler.AppendFormatted(value11, "F2");
							handler.AppendLiteral("m</text>");
							stringBuilder14.AppendLine(ref handler);
						}
					}
				}
				if (list7.Count > 1)
				{
					double num23 = itMBuOiZj0c(u8eBu8E1D0u) - 50.0;
					for (int num24 = 1; num24 < list7.Count; num24++)
					{
						double num25 = rFLBuqJqQFX(list7[num24 - 1]);
						double num26 = rFLBuqJqQFX(list7[num24]);
						double value12 = Math.Abs(list7[num24] - list7[num24 - 1]);
						if (!(Math.Abs(num25 - num26) < 20.0))
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder15 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
							handler.AppendLiteral("<line x1=\"");
							handler.AppendFormatted(num23, "F2");
							handler.AppendLiteral("\" y1=\"");
							handler.AppendFormatted(num26, "F2");
							handler.AppendLiteral("\" x2=\"");
							handler.AppendFormatted(num23, "F2");
							handler.AppendLiteral("\" y2=\"");
							handler.AppendFormatted(num25, "F2");
							handler.AppendLiteral("\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"0.8\" />");
							stringBuilder15.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder16 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
							handler.AppendLiteral("<line x1=\"");
							handler.AppendFormatted(num23 - 4.0, "F2");
							handler.AppendLiteral("\" y1=\"");
							handler.AppendFormatted(num25, "F2");
							handler.AppendLiteral("\" x2=\"");
							handler.AppendFormatted(num23 + 4.0, "F2");
							handler.AppendLiteral("\" y2=\"");
							handler.AppendFormatted(num25, "F2");
							handler.AppendLiteral("\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"0.8\" />");
							stringBuilder16.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder17 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
							handler.AppendLiteral("<line x1=\"");
							handler.AppendFormatted(num23 - 4.0, "F2");
							handler.AppendLiteral("\" y1=\"");
							handler.AppendFormatted(num26, "F2");
							handler.AppendLiteral("\" x2=\"");
							handler.AppendFormatted(num23 + 4.0, "F2");
							handler.AppendLiteral("\" y2=\"");
							handler.AppendFormatted(num26, "F2");
							handler.AppendLiteral("\" stroke=\"rgba(200,200,200,0.7)\" stroke-width=\"0.8\" />");
							stringBuilder17.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder18 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(134, 5, stringBuilder2);
							handler.AppendLiteral("<text x=\"");
							handler.AppendFormatted(num23 - 6.0, "F2");
							handler.AppendLiteral("\" y=\"");
							handler.AppendFormatted((num25 + num26) / 2.0, "F2");
							handler.AppendLiteral("\" fill=\"rgba(200,200,200,0.7)\" font-size=\"9\" font-family=\"Arial\" text-anchor=\"middle\" transform=\"rotate(-90 ");
							handler.AppendFormatted(num23 - 6.0, "F2");
							handler.AppendLiteral(" ");
							handler.AppendFormatted((num25 + num26) / 2.0, "F2");
							handler.AppendLiteral(")\">");
							handler.AppendFormatted(value12, "F2");
							handler.AppendLiteral("m</text>");
							stringBuilder18.AppendLine(ref handler);
						}
					}
				}
				foreach (PlanColumnItem item5 in list2)
				{
					double num27 = itMBuOiZj0c(item5.CenterX);
					double num28 = rFLBuqJqQFX(item5.CenterY);
					double val = item5.Width / 1000.0 * QDwBu5U0a7J;
					double val2 = item5.Depth / 1000.0 * QDwBu5U0a7J;
					val = Math.Max(val, 6.0);
					val2 = Math.Max(val2, 6.0);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder19 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(116, 4, stringBuilder2);
					handler.AppendLiteral("<rect x=\"");
					handler.AppendFormatted(num27 - val / 2.0, "F2");
					handler.AppendLiteral("\" y=\"");
					handler.AppendFormatted(num28 - val2 / 2.0, "F2");
					handler.AppendLiteral("\" width=\"");
					handler.AppendFormatted(val, "F2");
					handler.AppendLiteral("\" height=\"");
					handler.AppendFormatted(val2, "F2");
					handler.AppendLiteral("\" fill=\"rgba(180,180,180,0.47)\" stroke=\"rgba(220,220,220,0.78)\" stroke-width=\"1\" />");
					stringBuilder19.AppendLine(ref handler);
				}
				double result = 2.0;
				double.TryParse(tinhDamTCVNViewModel_0.MinBeamLength, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
				double result2 = 14.0;
				double result3 = 14.0;
				double.TryParse(tinhDamTCVNViewModel_0.TextOffsetTop, NumberStyles.Float, CultureInfo.InvariantCulture, out result2);
				double.TryParse(tinhDamTCVNViewModel_0.TextOffsetBot, NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
				double result4 = 8.0;
				double.TryParse(tinhDamTCVNViewModel_0.PlanFontSize, NumberStyles.Float, CultureInfo.InvariantCulture, out result4);
				if (!(result4 >= 4.0))
				{
					result4 = 4.0;
				}
				if (!(result4 <= 24.0))
				{
					result4 = 24.0;
				}
				foreach (IGrouping<string, BeamBatchItem> item6 in list)
				{
					BeamBatchItem beamBatchItem2 = item6.First();
					double num29 = itMBuOiZj0c(beamBatchItem2.X1);
					double num30 = rFLBuqJqQFX(beamBatchItem2.Y1);
					double num31 = itMBuOiZj0c(beamBatchItem2.X2);
					double num32 = rFLBuqJqQFX(beamBatchItem2.Y2);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder20 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
					handler.AppendLiteral("<line x1=\"");
					handler.AppendFormatted(num29, "F2");
					handler.AppendLiteral("\" y1=\"");
					handler.AppendFormatted(num30, "F2");
					handler.AppendLiteral("\" x2=\"");
					handler.AppendFormatted(num31, "F2");
					handler.AppendLiteral("\" y2=\"");
					handler.AppendFormatted(num32, "F2");
					handler.AppendLiteral("\" stroke=\"#4CAF50\" stroke-width=\"2\" />");
					stringBuilder20.AppendLine(ref handler);
					double num33 = Math.Sqrt(Math.Pow(beamBatchItem2.X2 - beamBatchItem2.X1, 2.0) + Math.Pow(beamBatchItem2.Y2 - beamBatchItem2.Y1, 2.0));
					double value13 = Math.Atan2(num32 - num30, num31 - num29) * 180.0 / Math.PI;
					int num34;
					int num35;
					if (Math.Abs(value13) <= 45.0)
					{
						num34 = 0;
					}
					else
					{
						num34 = ((Math.Abs(value13) < 135.0) ? 1 : 0);
						if (num34 != 0)
						{
							num35 = -90;
							goto IL_09b7;
						}
					}
					num35 = 0;
					goto IL_09b7;
					IL_09b7:
					double double_2 = num35;
					double num36 = ((num34 != 0) ? (-1) : 0);
					double num37 = ((num34 == 0) ? (-1) : 0);
					bool flag = num33 <= result;
					BeamBatchItem beamBatchItem3 = item6.FirstOrDefault((BeamBatchItem r) => r.Location == "Start");
					BeamBatchItem beamBatchItem4 = item6.FirstOrDefault((BeamBatchItem r) => r.Location == "Mid");
					BeamBatchItem beamBatchItem5 = item6.FirstOrDefault((BeamBatchItem r) => r.Location == "End");
					BeamBatchItem beamBatchItem_ = beamBatchItem2;
					double[] array = (flag ? new double[1] { 0.5 } : new double[3]
					{
						1.0 / 6.0,
						0.5,
						5.0 / 6.0
					});
					BeamBatchItem[] array2 = (flag ? new BeamBatchItem[1] { beamBatchItem4 } : new BeamBatchItem[3] { beamBatchItem3, beamBatchItem4, beamBatchItem5 });
					string[] array3 = (flag ? new string[1] { "Mid" } : new string[3] { "Start", "Mid", "End" });
					string text = "#00E5FF";
					string text2 = "#FF6B6B";
					for (int num38 = 0; num38 < array.Length; num38++)
					{
						double num39 = array[num38];
						double num40 = num29 + (num31 - num29) * num39;
						double num41 = num30 + (num32 - num30) * num39;
						BeamBatchItem beamBatchItem6 = array2[num38];
						string text3 = array3[num38];
						List<(string, string)> list9 = epvjW0H72VT(tinhDamTCVNViewModel_0, beamBatchItem_, beamBatchItem6, text3, text, text2, string_1);
						if (list9.Count > 0)
						{
							double double_3 = num40 + num36 * result2;
							double double_4 = num41 + num37 * result2;
							lIPjWXkN2R9(stringBuilder, double_3, double_4, list9, result4, double_2, bool_0: true, num36, num37);
						}
						List<(string, string)> list10 = S24jW2P2UMs(tinhDamTCVNViewModel_0, beamBatchItem6, text3, text, text2, string_1);
						if (list10.Count > 0)
						{
							double double_5 = num40 - num36 * result3;
							double double_6 = num41 - num37 * result3;
							lIPjWXkN2R9(stringBuilder, double_5, double_6, list10, result4, double_2, bool_0: false, 0.0 - num36, 0.0 - num37);
						}
					}
				}
				stringBuilder.AppendLine("</svg>");
				return stringBuilder.ToString();
			}
			return "";
		}
		return "";
	}

	private static void lIPjWXkN2R9(StringBuilder stringBuilder_0, double double_0, double double_1, List<(string, string)> list_0, double double_2, double double_3, bool bool_0, double double_4, double double_5)
	{
		if (list_0.Count == 0)
		{
			return;
		}
		double num = double_2 * 1.3;
		for (int i = 0; i < list_0.Count; i++)
		{
			double num2 = (double)i * num;
			double num3 = double_0 + double_4 * num2;
			double num4 = double_1 + double_5 * num2;
			string value = "middle";
			double num5 = num3;
			double num6 = num4;
			if (Math.Abs(double_3) >= 0.1)
			{
				num5 = (bool_0 ? (num5 - num * 0.3) : (num5 + num * 0.8));
			}
			else
			{
				num6 = (bool_0 ? (num6 - num * 0.3) : (num6 + num * 0.8));
			}
			string value2 = ((!(Math.Abs(double_3) > 0.1)) ? "" : $" transform=\"rotate({double_3.ToString(CultureInfo.InvariantCulture)} {num5.ToString(CultureInfo.InvariantCulture)} {num6.ToString(CultureInfo.InvariantCulture)})\"");
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(107, 7, stringBuilder_0);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num5.ToString(CultureInfo.InvariantCulture));
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num6.ToString(CultureInfo.InvariantCulture));
			handler.AppendLiteral("\" fill=\"");
			handler.AppendFormatted(list_0[i].Item2);
			handler.AppendLiteral("\" font-size=\"");
			handler.AppendFormatted(double_2.ToString(CultureInfo.InvariantCulture));
			handler.AppendLiteral("\" font-family=\"Arial\" text-anchor=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" alignment-baseline=\"middle\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(">");
			handler.AppendFormatted(WebUtility.HtmlEncode(list_0[i].Item1));
			handler.AppendLiteral("</text>");
			stringBuilder_0.AppendLine(ref handler);
		}
	}

	private static List<(string, string)> epvjW0H72VT(TinhDamTCVNViewModel tinhDamTCVNViewModel_0, BeamBatchItem beamBatchItem_0, BeamBatchItem beamBatchItem_1, string string_0, object object_1, object object_2, string string_1)
	{
		List<(string, string)> list = new List<(string, string)>();
		switch (string_1)
		{
		default:
			return list;
		case "SectionLabel":
			if (string_0 == "Mid")
			{
				if (tinhDamTCVNViewModel_0.ShowGroupName && !string.IsNullOrEmpty(beamBatchItem_0.GroupName))
				{
					list.Add(("[" + beamBatchItem_0.GroupName + "]", (string)object_1));
				}
				if (tinhDamTCVNViewModel_0.ShowDetailName && !string.IsNullOrEmpty(beamBatchItem_0.GroupDetailName) && beamBatchItem_0.GroupDetailName != beamBatchItem_0.GroupName)
				{
					list.Add(("[" + beamBatchItem_0.GroupDetailName + "]", (string)object_1));
				}
				if (tinhDamTCVNViewModel_0.ShowBeamName)
				{
					list.Add((beamBatchItem_0.RevitBeamName, (string)object_1));
				}
				if (tinhDamTCVNViewModel_0.ShowSection)
				{
					list.Add(($"{beamBatchItem_0.b}x{beamBatchItem_0.h}", (string)object_1));
				}
			}
			return list;
		case "MainRebar":
			if (tinhDamTCVNViewModel_0.ShowTopRebar && beamBatchItem_1 != null && !string.IsNullOrEmpty(beamBatchItem_1.RebarProvidedTop))
			{
				string item = (string)((!beamBatchItem_1.IsPassTop) ? object_2 : CcSjWfkWXQ0(beamBatchItem_1.RebarProvidedTop));
				list.Add((beamBatchItem_1.RebarProvidedTop, item));
				if (tinhDamTCVNViewModel_0.ShowRebarArea)
				{
					list.Add(($"As={beamBatchItem_1.AsRequiredTop:F2}/{beamBatchItem_1.AsProvidedTopArea:F2}", item));
				}
			}
			if (tinhDamTCVNViewModel_0.ShowCrackCheck && beamBatchItem_1 != null)
			{
				double crackWidthTop = beamBatchItem_1.CrackWidthTop;
				if (crackWidthTop > 0.0001)
				{
					list.Add(($"{crackWidthTop:F3}" + ((!beamBatchItem_1.IsPassCrackTop) ? "✗" : ""), B37jWy1XGcK(crackWidthTop, beamBatchItem_1.IsPassCrackTop)));
				}
			}
			return list;
		case "Stirrup":
			if (tinhDamTCVNViewModel_0.ShowStirrup && beamBatchItem_1 != null && !string.IsNullOrEmpty(beamBatchItem_1.StirrupProvided))
			{
				string text = nnIjWSLaTEf(beamBatchItem_1.StirrupProvided);
				list.Add((text, (string)((!beamBatchItem_1.IsPassShear) ? object_2 : E7hjWIC96Pd(text))));
			}
			if (tinhDamTCVNViewModel_0.ShowStirrupCheck && beamBatchItem_1 != null)
			{
				list.Add(((!beamBatchItem_1.IsPassShear) ? "Đai: ✗" : "Đai: ✓", (string)((!beamBatchItem_1.IsPassShear) ? object_2 : object_1)));
			}
			return list;
		}
	}

	private static List<(string, string)> S24jW2P2UMs(TinhDamTCVNViewModel tinhDamTCVNViewModel_0, BeamBatchItem beamBatchItem_0, object object_1, object object_2, object object_3, string string_0)
	{
		List<(string, string)> list = new List<(string, string)>();
		if (string_0 == "MainRebar")
		{
			if (tinhDamTCVNViewModel_0.ShowBotRebar && beamBatchItem_0 != null && !string.IsNullOrEmpty(beamBatchItem_0.RebarProvidedBot))
			{
				string item = (string)((!beamBatchItem_0.IsPassBot) ? object_3 : CcSjWfkWXQ0(beamBatchItem_0.RebarProvidedBot));
				list.Add((beamBatchItem_0.RebarProvidedBot, item));
				if (tinhDamTCVNViewModel_0.ShowRebarArea)
				{
					list.Add(($"As={beamBatchItem_0.AsRequiredBot:F2}/{beamBatchItem_0.AsProvidedBotArea:F2}", item));
				}
			}
			if (tinhDamTCVNViewModel_0.ShowCrackCheck && beamBatchItem_0 != null)
			{
				double crackWidthBot = beamBatchItem_0.CrackWidthBot;
				if (crackWidthBot > 0.0001)
				{
					list.Add(($"{crackWidthBot:F3}" + ((!beamBatchItem_0.IsPassCrackBot) ? "✗" : ""), B37jWy1XGcK(crackWidthBot, beamBatchItem_0.IsPassCrackBot)));
				}
			}
		}
		return list;
	}

	private static string CcSjWfkWXQ0(object object_1)
	{
		Match match = Regex.Match((string)(object_1 ?? ""), "d(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return "#00E5FF";
		}
		if (result > 12)
		{
			if (result <= 14)
			{
				return "#00D2D2";
			}
			if (result <= 16)
			{
				return "#FFFF82";
			}
			if (result <= 18)
			{
				return "#FFC33C";
			}
			if (result > 20)
			{
				if (result > 22)
				{
					if (result > 25)
					{
						if (result > 28)
						{
							return "#C81414";
						}
						return "#F02828";
					}
					return "#FF3C14";
				}
				return "#FF5F0A";
			}
			return "#FF911E";
		}
		return "#64B0FF";
	}

	private static string E7hjWIC96Pd(object object_1)
	{
		Match match = Regex.Match((string)(object_1 ?? ""), "a(\\d+)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			if (result <= 60)
			{
				return "#F02828";
			}
			if (result <= 80)
			{
				return "#FF5F0A";
			}
			if (result > 100)
			{
				if (result <= 130)
				{
					return "#FFC33C";
				}
				if (result <= 160)
				{
					return "#FFFF82";
				}
				if (result > 200)
				{
					return "#64B0FF";
				}
				return "#00D2D2";
			}
			return "#FF911E";
		}
		return "#00E5FF";
	}

	private static string B37jWy1XGcK(double double_0, bool bool_0)
	{
		if (!bool_0)
		{
			return "#FF5050";
		}
		if (double_0 >= 0.15)
		{
			if (double_0 >= 0.25)
			{
				if (double_0 >= 0.3)
				{
					return "#FF8200";
				}
				return "#FFC800";
			}
			return "#A0D732";
		}
		return "#50C850";
	}

	private static string nnIjWSLaTEf(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			Match match = Regex.Match(string_0, "[đd]?[aá]?i?\\s*d(\\d+)[aA](\\d+)\\s*\\((\\d+)\\s*(?:nh[aá]nh|legs?)\\)", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				return string_0;
			}
			return $"{match.Groups[3].Value}d{match.Groups[1].Value}a{match.Groups[2].Value}";
		}
		return string_0;
	}

	private static List<double> rTnjWWd0YjW(List<double> list_0, double double_0)
	{
		List<double> list = list_0.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		double? num = null;
		List<double> list3 = new List<double>();
		foreach (double item in list)
		{
			if (!num.HasValue || !(Math.Abs(item - num.Value) > double_0))
			{
				list3.Add(item);
				num = item;
				continue;
			}
			list2.Add(list3.Average());
			list3 = new List<double> { item };
			num = item;
		}
		if (list3.Count > 0)
		{
			list2.Add(list3.Average());
		}
		return list2;
	}

	internal static bool XEX4fF65Ffqv2ZD1dS9Q()
	{
		return ytqUqf65ARt03nxL9FGZ == null;
	}
}
