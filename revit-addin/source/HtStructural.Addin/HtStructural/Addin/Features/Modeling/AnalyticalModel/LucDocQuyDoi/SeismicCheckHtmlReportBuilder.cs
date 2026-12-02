using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public static class SeismicCheckHtmlReportBuilder
{
	internal static object OxiiD26EnfxVgRtguZZZ;

	private static string N(double? value, string format = "G12")
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString(format, CultureInfo.InvariantCulture);
			if (obj != null)
			{
				goto IL_002a;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_002a;
		IL_002a:
		return (string)obj;
	}

	private static string H(object value)
	{
		return WebUtility.HtmlEncode((string?)(value ?? ""));
	}

	public static string PSCN3utulls(SeismicCheckViewModel seismicCheckViewModel_0, int int_0)
	{
		ProjectInfo project = seismicCheckViewModel_0.Project;
		bool flag = int_0 == 2;
		bool flag2 = int_0 == 3;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<!doctype html><html lang='vi'><head><meta charset='utf-8'>");
		stringBuilder.Append("<title>Thuyết minh kiểm tra kháng chấn</title>");
		stringBuilder.Append("<style>");
		stringBuilder.Append("\r\nbody { font-family: 'Times New Roman', 'Segoe UI', Arial, sans-serif; font-size: 10.5pt; color: #111; margin: 20px auto; max-width: 960px; line-height: 1.35; }\r\n@page { size: A4 portrait; margin: 15mm 12mm 15mm 12mm; }\r\n@page landscape-page { size: A4 landscape; margin: 12mm 10mm 12mm 10mm; }\r\n.landscape { page: landscape-page; max-width: 1100px; }\r\n.header-box { width: 100%; border-collapse: collapse; margin-bottom: 12px; border: 1.5px solid #000; }\r\n.header-box td { padding: 4px 8px; font-size: 9.5pt; border: 1px solid #777; vertical-align: top; }\r\n.title-main { text-align: center; font-weight: bold; font-size: 13pt; text-transform: uppercase; margin-bottom: 2px; }\r\n.title-sub { text-align: center; font-size: 10pt; font-style: italic; margin-bottom: 10px; }\r\n.std-tag { font-size: 9pt; color: #900; font-weight: bold; text-align: right; }\r\n.formula-block { font-size: 9.5pt; margin-bottom: 10px; line-height: 1.4; }\r\n.formula-highlight { background: #fdf5e6; border: 1.5px solid #000; padding: 6px 12px; display: inline-block; font-weight: bold; font-size: 10pt; margin: 8px 0; }\r\n.failed-badge { color: #d32f2f; font-weight: bold; }\r\n.pass-badge { color: #2e7d32; font-weight: bold; }\r\ntable.data-table { width: 100%; border-collapse: collapse; margin-top: 8px; font-size: 9pt; }\r\ntable.data-table th, table.data-table td { border: 1px solid #444; padding: 3.5px 5px; text-align: center; }\r\ntable.data-table th { background: #e8eef5; font-weight: bold; }\r\ntable.data-table tr.failed-row { background: #ffebee; }\r\ntable.data-table tr.failed-row td.check-col { color: #d32f2f; font-weight: bold; }\r\ntable.data-table td.check-col { color: #2e7d32; }\r\n.action-bar { position: fixed; top: 12px; right: 12px; background: #fff; border: 1px solid #ccc; padding: 6px 12px; border-radius: 4px; box-shadow: 0 2px 8px rgba(0,0,0,0.15); z-index: 1000; }\r\n.action-bar button { padding: 6px 14px; background: #1976d2; color: #fff; border: none; border-radius: 3px; cursor: pointer; font-weight: bold; font-size: 9.5pt; }\r\n.action-bar button:hover { background: #1565c0; }\r\n@media print { .action-bar { display: none; } body { margin: 0; max-width: none; } }\r\n.flex-container { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 10px; }\r\n.flex-left { flex: 1; }\r\n.flex-right { width: 380px; text-align: right; margin-left: 15px; }\r\nsvg { border: 1px solid #ccc; background: #fafafa; border-radius: 3px; }\r\n.conclusion-box { margin-top: 14px; border: 1.5px solid #0d47a1; background: #f4f8fc; padding: 8px 12px; border-radius: 4px; font-size: 9.5pt; }\r\n.conclusion-box.failed { border-color: #d32f2f; background: #ffebee; }\r\n.conclusion-title { font-weight: bold; color: #0d47a1; margin-bottom: 4px; text-transform: uppercase; font-size: 10pt; }\r\n.conclusion-title.failed { color: #d32f2f; }\r\n");
		stringBuilder.Append("</style></head>");
		stringBuilder.Append("<body" + ((!flag2) ? "" : " class='landscape'") + ">");
		stringBuilder.Append("<div class='action-bar'><button onclick='window.print()'>In ấn / Lưu PDF (A4)</button></div>");
		stringBuilder.Append("<table class='header-box'>");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<td style='width:55%;'>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<div><b>Project / Dự án :</b> ");
		handler.AppendFormatted(H(project.ProjectName));
		handler.AppendLiteral("</div>");
		stringBuilder3.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("<div><b>Item / Hạng mục :</b> ");
		handler.AppendFormatted(H(project.ItemName));
		handler.AppendLiteral("</div>");
		stringBuilder4.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
		handler.AppendLiteral("<div><b>Address / Địa điểm :</b> ");
		handler.AppendFormatted(H(project.Address));
		handler.AppendLiteral("</div>");
		stringBuilder5.Append(ref handler);
		stringBuilder.Append("</td>");
		stringBuilder.Append("<td style='width:45%;'>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
		handler.AppendLiteral("<div class='std-tag'>");
		handler.AppendFormatted(H(seismicCheckViewModel_0.Standard));
		handler.AppendLiteral("</div>");
		stringBuilder6.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
		handler.AppendLiteral("<div><b>Date / Ngày :</b> ");
		handler.AppendFormatted(H(project.Date));
		handler.AppendLiteral("</div>");
		stringBuilder7.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
		handler.AppendLiteral("<div><b>Design / Thiết kế :</b> ");
		handler.AppendFormatted(H(project.Designer));
		handler.AppendLiteral("</div>");
		stringBuilder8.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
		handler.AppendLiteral("<div><b>Checker / Kiểm tra :</b> ");
		handler.AppendFormatted(H(project.Checker));
		handler.AppendLiteral("</div>");
		stringBuilder9.Append(ref handler);
		stringBuilder.Append("</td>");
		stringBuilder.Append("</tr></table>");
		if (!flag2)
		{
			SeismicMemberGroup seismicMemberGroup = (flag ? seismicCheckViewModel_0.Walls : seismicCheckViewModel_0.Columns);
			if (seismicMemberGroup.Results.Count != 0)
			{
				string value = (flag ? "VÁCH" : "CỘT");
				string value2 = ((!flag) ? "cột" : "vách");
				double num = SeismicCheckCalculator.Limit(seismicMemberGroup.Kind, seismicCheckViewModel_0.Ductility);
				double num2 = seismicMemberGroup.Results.Max((NormalizedAxialForceResult r) => r.Nu.GetValueOrDefault());
				bool flag3 = num2 > num;
				stringBuilder.Append("<div class='title-main'>PHỤ LỤC TÍNH TOÁN</div>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
				handler.AppendLiteral("<div class='title-main' style='color:#0d47a1; margin-bottom:6px;'>KIỂM TRA LỰC DỌC QUY ĐỔI CỦA ");
				handler.AppendFormatted(value);
				handler.AppendLiteral("</div>");
				stringBuilder10.Append(ref handler);
				stringBuilder.Append("<div class='formula-block'>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(133, 3, stringBuilder2);
				handler.AppendLiteral("<div>* Trong các ");
				handler.AppendFormatted(value2);
				handler.AppendLiteral(" kháng chấn chính (Cấp dẻo ");
				handler.AppendFormatted(H(seismicCheckViewModel_0.Ductility));
				handler.AppendLiteral("), giá trị thiết kế của lực dọc quy đổi <i>ν<sub>d</sub></i> không vượt quá <b>");
				handler.AppendFormatted(num, "0.##");
				handler.AppendLiteral("</b></div>");
				stringBuilder11.Append(ref handler);
				stringBuilder.Append("<div style='margin:4px 0 2px 20px; font-weight:bold;'><i>ν<sub>d</sub></i> = <i>N<sub>Ed</sub></i> / (<i>A<sub>c</sub></i> × <i>f<sub>cd</sub></i>)</div>");
				stringBuilder.Append("<div style='margin-left:20px; font-size:9pt;'>Trong đó: &nbsp; <i>N<sub>Ed</sub></i> — Lực dọc thiết kế tính toán theo tình huống thiết kế chịu động đất (kN)<br>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(121, 1, stringBuilder2);
				handler.AppendLiteral("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <i>A<sub>c</sub></i> — Tiết diện ");
				handler.AppendFormatted(value2);
				handler.AppendLiteral(" (m²)<br>");
				stringBuilder12.Append(ref handler);
				stringBuilder.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <i>f<sub>cd</sub></i> — Giá trị thiết kế của cường độ chịu nén bê tông (MPa)</div>");
				stringBuilder.Append("</div>");
				string value3 = (flag3 ? "&gt;" : "&le;");
				string value4 = ((!flag3) ? "<span class='pass-badge'>Ok</span>" : "<span class='failed-badge'>Failed</span>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(140, 4, stringBuilder2);
				handler.AppendLiteral("<div class='formula-highlight'>Kiểm tra : &nbsp;&nbsp; <i>ν<sub>d</sub><sup>max</sup></i> = ");
				handler.AppendFormatted(num2, "0.###");
				handler.AppendLiteral(" &nbsp; ");
				handler.AppendFormatted(value3);
				handler.AppendLiteral(" &nbsp; ");
				handler.AppendFormatted(num, "0.##");
				handler.AppendLiteral(" &nbsp;&nbsp;&nbsp;&nbsp; ");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("</div>");
				stringBuilder13.Append(ref handler);
				stringBuilder.Append("<table class='data-table'>");
				stringBuilder.Append("<thead><tr>");
				stringBuilder.Append("<th style='width:12%;'>Story</th>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
				handler.AppendLiteral("<th style='width:10%;'>");
				handler.AppendFormatted(value);
				handler.AppendLiteral("</th>");
				stringBuilder14.Append(ref handler);
				stringBuilder.Append("<th style='width:12%;'>Bê tông</th>");
				stringBuilder.Append("<th style='width:10%;'>f<sub>cd</sub><br><span style='font-weight:normal;font-size:8pt;'>MPa</span></th>");
				stringBuilder.Append("<th style='width:12%;'>N<sub>Ed</sub><br><span style='font-weight:normal;font-size:8pt;'>kN</span></th>");
				stringBuilder.Append("<th style='width:8%;'>b<br><span style='font-weight:normal;font-size:8pt;'>m</span></th>");
				stringBuilder.Append("<th style='width:8%;'>h<br><span style='font-weight:normal;font-size:8pt;'>m</span></th>");
				stringBuilder.Append("<th style='width:10%;'>A<sub>c</sub><br><span style='font-weight:normal;font-size:8pt;'>m²</span></th>");
				stringBuilder.Append("<th style='width:9%;'><i>ν<sub>d</sub></i></th>");
				stringBuilder.Append("<th style='width:9%;'>Check</th>");
				stringBuilder.Append("</tr></thead><tbody>");
				foreach (NormalizedAxialForceResult sTsBkLTtcuT in seismicMemberGroup.Results)
				{
					SeismicMemberItem? seismicMemberItem = seismicMemberGroup.Members.FirstOrDefault((SeismicMemberItem x) => x.Id == sTsBkLTtcuT.Id && x.Story == sTsBkLTtcuT.Story);
					double value5 = seismicMemberItem?.Width ?? 0.0;
					double value6 = seismicMemberItem?.Depth ?? 0.0;
					bool flag4 = sTsBkLTtcuT.Nu.GetValueOrDefault() > num;
					string value7 = ((!flag4) ? "" : " class='failed-row'");
					string value8 = (flag4 ? "Failed" : "Ok");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
					handler.AppendLiteral("<tr");
					handler.AppendFormatted(value7);
					handler.AppendLiteral(">");
					stringBuilder15.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder16 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(H(sTsBkLTtcuT.Story));
					handler.AppendLiteral("</td>");
					stringBuilder16.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder17 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("<td><b>");
					handler.AppendFormatted(H(sTsBkLTtcuT.Label));
					handler.AppendLiteral("</b></td>");
					stringBuilder17.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder18 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
					handler.AppendLiteral("<td style='color:#1565c0;'>");
					handler.AppendFormatted(H(sTsBkLTtcuT.Material));
					handler.AppendLiteral("</td>");
					stringBuilder18.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder19 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(N(sTsBkLTtcuT.Strength, "0.000"));
					handler.AppendLiteral("</td>");
					stringBuilder19.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder20 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(N(sTsBkLTtcuT.RawKn, "#,##0.###"));
					handler.AppendLiteral("</td>");
					stringBuilder20.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder21 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(N(value5, "0.000"));
					handler.AppendLiteral("</td>");
					stringBuilder21.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder22 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(N(value6, "0.000"));
					handler.AppendLiteral("</td>");
					stringBuilder22.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
					handler.AppendLiteral("<td>");
					handler.AppendFormatted(N(sTsBkLTtcuT.Area, "0.000"));
					handler.AppendLiteral("</td>");
					stringBuilder23.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder24 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
					handler.AppendLiteral("<td><b>");
					handler.AppendFormatted(N(sTsBkLTtcuT.Nu, "0.000"));
					handler.AppendLiteral("</b></td>");
					stringBuilder24.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder25 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
					handler.AppendLiteral("<td class='check-col'>");
					handler.AppendFormatted(value8);
					handler.AppendLiteral("</td>");
					stringBuilder25.Append(ref handler);
					stringBuilder.Append("</tr>");
				}
				stringBuilder.Append("</tbody></table>");
				string value9 = ((!flag3) ? "conclusion-box" : "conclusion-box failed");
				string value10 = ((!flag3) ? "conclusion-title" : "conclusion-title failed");
				string value11 = (flag3 ? $"Tồn tại cấu kiện {value2} có hệ số lực dọc quy đổi <i>ν<sub>d</sub></i> vượt quá giới hạn cho phép {num:0.##} theo TCVN 9386:2025. Cần tăng tiết diện {value2} hoặc nâng cấp mác bê tông để đảm bảo tính dẻo của kết cấu." : $"Tất cả các {value2} đều thỏa mãn điều kiện hạn chế lực dọc quy đổi (<i>ν<sub>d</sub></i> &le; <b>{num:0.##}</b>) theo TCVN 9386:2025 Mục {((!flag) ? "5.4.3.2.1" : "5.4.3.4.2")} đối với kết cấu cấp dẻo <b>{H(seismicCheckViewModel_0.Ductility)}</b>. Kết cấu đạt yêu cầu an toàn kháng chấn.");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
				handler.AppendLiteral("<div class='");
				handler.AppendFormatted(value9);
				handler.AppendLiteral("'>");
				stringBuilder26.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
				handler.AppendLiteral("<div class='");
				handler.AppendFormatted(value10);
				handler.AppendLiteral("'>KẾT LUẬN & ĐÁNH GIÁ (TCVN 9386:2025)</div>");
				stringBuilder27.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder28 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
				handler.AppendLiteral("<div>");
				handler.AppendFormatted(value11);
				handler.AppendLiteral("</div>");
				stringBuilder28.Append(ref handler);
				stringBuilder.Append("</div>");
				goto IL_195e;
			}
			throw new InvalidOperationException("Chưa có kết quả để xuất thuyết minh.");
		}
		double num3;
		bool flag5;
		object obj;
		if (seismicCheckViewModel_0.DeltaResults.Count != 0)
		{
			num3 = seismicCheckViewModel_0.DeltaResults.Max((PDeltaCheckResult r) => r.Theta.GetValueOrDefault());
			flag5 = num3 > 0.3;
			stringBuilder.Append("<div class='title-main'>PHỤ LỤC TÍNH TOÁN</div>");
			stringBuilder.Append("<div class='title-main' style='color:#0d47a1; margin-bottom:8px;'>KIỂM TRA ĐIỀU KIỆN P-DELTA</div>");
			stringBuilder.Append("<div class='flex-container'>");
			stringBuilder.Append("<div class='flex-left'>");
			stringBuilder.Append("<div class='formula-block'>");
			stringBuilder.Append("<div><b>Hệ số độ nhạy của chuyển vị tương đối giữa các tầng:</b></div>");
			stringBuilder.Append("<div style='margin:4px 0 2px 10px; font-weight:bold;'><i>θ</i> = (<i>P<sub>tot</sub></i> · <i>d<sub>r</sub></i>) / (<i>V<sub>tot</sub></i> · <i>h</i>) = (<i>q</i> · <i>d<sub>re</sub></i> · <i>P<sub>tot</sub></i>) / (<i>V<sub>tot</sub></i> · <i>h</i>)</div>");
			stringBuilder.Append("<div style='margin-left:10px; font-size:9pt;'>Trong đó:<br>");
			stringBuilder.Append("&nbsp;&nbsp;<i>P<sub>tot</sub></i> : Tổng tải trọng thẳng đứng (gravity load) tại tầng đang xét và các tầng trên nó (kN).<br>");
			stringBuilder.Append("&nbsp;&nbsp;<i>V<sub>tot</sub></i> : Tổng lực cắt tầng do động đất gây ra (kN).<br>");
			stringBuilder.Append("&nbsp;&nbsp;<i>d<sub>r</sub></i> = <i>q</i> · <i>d<sub>re</sub></i>: Chuyển vị thiết kế tương đối giữa các tầng.<br>");
			stringBuilder.Append("&nbsp;&nbsp;<i>d<sub>re</sub></i> : Chuyển vị lệch tầng được xác định bằng phương pháp tuyến tính (mm).<br>");
			stringBuilder.Append("&nbsp;&nbsp;<i>h</i> : Chiều cao tầng (m).<br>");
			string value12 = ((!seismicCheckViewModel_0.AlreadyDesign) ? N(seismicCheckViewModel_0.Qd, "0.##") : "1.0 <i>(Chuyển vị đầu vào là chuyển vị thiết kế d<sub>r</sub>)</i>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
			handler.AppendLiteral("&nbsp;&nbsp;<i>q</i> : Hệ số ứng xử = <b>");
			handler.AppendFormatted(value12);
			handler.AppendLiteral("</b></div>");
			stringBuilder29.Append(ref handler);
			stringBuilder.Append("<div style='margin-top:6px; font-size:9pt;'><b>* Điều kiện khống chế:</b><br>");
			stringBuilder.Append("&nbsp;&nbsp;• <i>θ</i> &le; 0.10: Không cần xét tới hiệu ứng bậc 2.<br>");
			stringBuilder.Append("&nbsp;&nbsp;• 0.10 &lt; <i>θ</i> &le; 0.20: Xét gần đúng bằng cách nhân các hệ quả tác động với 1/(1−<i>θ</i>).<br>");
			stringBuilder.Append("&nbsp;&nbsp;• <i>θ</i> &le; 0.30: Phải phân tích bậc hai; <i>θ</i> &gt; 0.30: Vượt quá giới hạn cho phép.</div>");
			stringBuilder.Append("</div>");
			string value13 = (flag5 ? "&gt;" : "&le;");
			string value14;
			if (flag5)
			{
				value14 = "<span class='failed-badge'>Failed (>0.30)</span>";
			}
			else
			{
				value14 = ((num3 > 0.1) ? "<span style='color:#e65100;font-weight:bold;'>Khuếch đại gần đúng</span>" : "<span class='pass-badge'>Ok (Bỏ qua bậc hai)</span>");
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(132, 3, stringBuilder2);
			handler.AppendLiteral("<div class='formula-highlight'>Kiểm tra : &nbsp;&nbsp; <i>θ<sup>max</sup></i> = ");
			handler.AppendFormatted(num3, "0.000");
			handler.AppendLiteral(" &nbsp; ");
			handler.AppendFormatted(value13);
			handler.AppendLiteral(" &nbsp; 0.10 &nbsp;&nbsp;&nbsp;&nbsp; ");
			handler.AppendFormatted(value14);
			handler.AppendLiteral("</div>");
			stringBuilder30.Append(ref handler);
			stringBuilder.Append("</div>");
			stringBuilder.Append("<div class='flex-right'>");
			stringBuilder.Append(rtwN31lA1Dc(seismicCheckViewModel_0.DeltaResults));
			stringBuilder.Append("</div>");
			stringBuilder.Append("</div>");
			stringBuilder.Append("<table class='data-table'>");
			stringBuilder.Append("<thead>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append("<th rowspan='2' style='width:12%;'>Tầng</th>");
			stringBuilder.Append("<th rowspan='2' style='width:9%;'>Cao độ<br><i>z</i> (m)</th>");
			stringBuilder.Append("<th rowspan='2' style='width:13%;'><i>P<sub>tot</sub></i><br>(kN)</th>");
			SeismicLoadCaseItem xCase = seismicCheckViewModel_0.XCase;
			if (xCase == null)
			{
				obj = null;
			}
			else
			{
				obj = xCase.Name;
				if (obj != null)
				{
					goto IL_0cea;
				}
			}
			obj = "EX";
			goto IL_0cea;
		}
		throw new InvalidOperationException("Chưa có kết quả P-Delta để xuất thuyết minh.");
		IL_0cea:
		stringBuilder.Append("<th colspan='5' style='background:#e3f2fd;'>Phương X (" + H(obj) + ")</th>");
		SeismicLoadCaseItem yCase = seismicCheckViewModel_0.YCase;
		object obj2;
		if (yCase != null)
		{
			obj2 = yCase.Name;
			if (obj2 != null)
			{
				goto IL_0d1e;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "EY";
		goto IL_0d1e;
		IL_0d1e:
		stringBuilder.Append("<th colspan='5' style='background:#fff3e0;'>Phương Y (" + H(obj2) + ")</th>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("<tr>");
		stringBuilder.Append("<th style='background:#e3f2fd;font-size:8pt;'>d<sub>re</sub> (mm)</th><th style='background:#e3f2fd;font-size:8pt;'>h<sub>i</sub> (mm)</th><th style='background:#e3f2fd;font-size:8pt;'>V<sub>tot</sub> (kN)</th><th style='background:#e3f2fd;font-size:8pt;'><i>θ<sub>X</sub></i></th><th style='background:#e3f2fd;font-size:8pt;'>Check</th>");
		stringBuilder.Append("<th style='background:#fff3e0;font-size:8pt;'>d<sub>re</sub> (mm)</th><th style='background:#fff3e0;font-size:8pt;'>h<sub>i</sub> (mm)</th><th style='background:#fff3e0;font-size:8pt;'>V<sub>tot</sub> (kN)</th><th style='background:#fff3e0;font-size:8pt;'><i>θ<sub>Y</sub></i></th><th style='background:#fff3e0;font-size:8pt;'>Check</th>");
		stringBuilder.Append("</tr>");
		stringBuilder.Append("</thead><tbody>");
		foreach (IGrouping<string, PDeltaCheckResult> item in from r in seismicCheckViewModel_0.DeltaResults
			group r by r.Story into g
			orderby g.First().Elevation descending
			select g)
		{
			PDeltaCheckResult pDeltaCheckResult2 = item.FirstOrDefault((PDeltaCheckResult r) => r.Direction == "X");
			PDeltaCheckResult pDeltaCheckResult3 = item.FirstOrDefault((PDeltaCheckResult r) => r.Direction == "Y");
			double value15 = pDeltaCheckResult2?.Elevation ?? pDeltaCheckResult3?.Elevation ?? 0.0;
			double value16 = pDeltaCheckResult2?.Ptot ?? pDeltaCheckResult3?.Ptot ?? 0.0;
			bool flag6 = (pDeltaCheckResult2?.Theta).GetValueOrDefault() > 0.3;
			bool flag7 = (pDeltaCheckResult3?.Theta).GetValueOrDefault() > 0.3;
			string value17 = ((flag6 | flag7) ? " class='failed-row'" : "");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
			handler.AppendLiteral("<tr");
			handler.AppendFormatted(value17);
			handler.AppendLiteral(">");
			stringBuilder31.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder32 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("<td><b>");
			handler.AppendFormatted(H(item.Key));
			handler.AppendLiteral("</b></td>");
			stringBuilder32.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder33 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(N(value15, "0.000"));
			handler.AppendLiteral("</td>");
			stringBuilder33.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder34 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<td>");
			handler.AppendFormatted(N(value16, "#,##0.###"));
			handler.AppendLiteral("</td>");
			stringBuilder34.Append(ref handler);
			if (pDeltaCheckResult2 != null)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder35 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(N(pDeltaCheckResult2.Dre, "0.000"));
				handler.AppendLiteral("</td>");
				stringBuilder35.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder36 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(N(pDeltaCheckResult2.Height * 1000.0, "#,##0.###"));
				handler.AppendLiteral("</td>");
				stringBuilder36.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder37 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(N(pDeltaCheckResult2.Vtot, "#,##0.###"));
				handler.AppendLiteral("</td>");
				stringBuilder37.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder38 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("<td><b>");
				handler.AppendFormatted(N(pDeltaCheckResult2.Theta, "0.000"));
				handler.AppendLiteral("</b></td>");
				stringBuilder38.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder39 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
				handler.AppendLiteral("<td class='check-col'>");
				handler.AppendFormatted((!flag6) ? "Ok" : "Failed");
				handler.AppendLiteral("</td>");
				stringBuilder39.Append(ref handler);
			}
			else
			{
				stringBuilder.Append("<td colspan='5'>-</td>");
			}
			if (pDeltaCheckResult3 != null)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder40 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(N(pDeltaCheckResult3.Dre, "0.000"));
				handler.AppendLiteral("</td>");
				stringBuilder40.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder41 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(N(pDeltaCheckResult3.Height * 1000.0, "#,##0.###"));
				handler.AppendLiteral("</td>");
				stringBuilder41.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder42 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(N(pDeltaCheckResult3.Vtot, "#,##0.###"));
				handler.AppendLiteral("</td>");
				stringBuilder42.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder43 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("<td><b>");
				handler.AppendFormatted(N(pDeltaCheckResult3.Theta, "0.000"));
				handler.AppendLiteral("</b></td>");
				stringBuilder43.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder44 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 1, stringBuilder2);
				handler.AppendLiteral("<td class='check-col'>");
				handler.AppendFormatted(flag7 ? "Failed" : "Ok");
				handler.AppendLiteral("</td>");
				stringBuilder44.Append(ref handler);
			}
			else
			{
				stringBuilder.Append("<td colspan='5'>-</td>");
			}
			stringBuilder.Append("</tr>");
		}
		stringBuilder.Append("</tbody></table>");
		string value18 = ((!flag5) ? "conclusion-box" : "conclusion-box failed");
		string value19 = ((!flag5) ? "conclusion-title" : "conclusion-title failed");
		string text = "";
		if (num3 > 0.1)
		{
			if (num3 > 0.2)
			{
				text = ((!(num3 > 0.3)) ? ($"• Hệ số độ nhạy chuyển vị tương đối lớn nhất <i>θ<sup>max</sup></i> = <b>{num3:0.000}</b> nằm trong khoảng 0.20 &lt; <i>θ</i> &le; 0.30.<br>" + "• <b>Kết luận:</b> <b>BẮT BUỘC</b> phải thực hiện phân tích kết cấu phi tuyến bậc hai (Nonlinear P-Delta Analysis) theo TCVN 9386:2025 Mục 4.4.2.2(4).") : ($"• Hệ số độ nhạy chuyển vị tương đối lớn nhất <i>θ<sup>max</sup></i> = <b>{num3:0.000}</b> &gt; 0.30 <b>VƯỢT QUÁ GIỚI HẠN CHO PHÉP</b>.<br>" + "• <b>Kết luận & Kiến nghị:</b> Kết cấu không đủ độ cứng ngang. Bắt buộc phải tăng kích thước cột hoặc bổ sung vách cứng để giảm chuyển vị lệch tầng theo TCVN 9386:2025 Mục 4.4.2.2(4)."));
			}
			else
			{
				double value20 = 1.0 / (1.0 - num3);
				text = $"• Hệ số độ nhạy chuyển vị tương đối lớn nhất <i>θ<sup>max</sup></i> = <b>{num3:0.000}</b> nằm trong khoảng 0.10 &lt; <i>θ</i> &le; 0.20.<br>• <b>Kết luận:</b> Cần xét đến hiệu ứng bậc hai gần đúng bằng cách nhân các hệ quả tác động động đất với hệ số khuếch đại <b>1 / (1 − <i>θ</i>) = {value20:0.00}</b> theo TCVN 9386:2025 Mục 4.4.2.2(3).";
			}
		}
		else
		{
			text = $"• Hệ số độ nhạy chuyển vị tương đối lớn nhất <i>θ<sup>max</sup></i> = <b>{num3:0.000}</b> &le; 0.10 tại tất cả các tầng.<br>" + "• <b>Kết luận:</b> Độ cứng chống biến dạng ngang của công trình đạt yêu cầu. <b>KHÔNG CẦN</b> xét tới hiệu ứng bậc hai (P-Delta) trong tính toán thiết kế theo TCVN 9386:2025 Mục 4.4.2.2(2).";
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder45 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
		handler.AppendLiteral("<div class='");
		handler.AppendFormatted(value18);
		handler.AppendLiteral("'>");
		stringBuilder45.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder46 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(78, 1, stringBuilder2);
		handler.AppendLiteral("<div class='");
		handler.AppendFormatted(value19);
		handler.AppendLiteral("'>KẾT LUẬN & KIẾN NGHỊ KỸ THUẬT (TCVN 9386:2025 Mục 4.4.2.2)</div>");
		stringBuilder46.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder47 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
		handler.AppendLiteral("<div>");
		handler.AppendFormatted(text);
		handler.AppendLiteral("</div>");
		stringBuilder47.Append(ref handler);
		stringBuilder.Append("</div>");
		goto IL_195e;
		IL_195e:
		stringBuilder.Append("<div style='margin-top:14px; font-size:8.5pt; color:#666; font-style:italic;'>");
		stringBuilder.Append("Ghi chú: Kết quả chỉ áp dụng tập dữ liệu đã chọn tại thời điểm đọc. Không thay thế kiểm tra tương tác N–Mx–My, cắt, cấu tạo và các điều kiện kháng chấn khác theo tiêu chuẩn.");
		stringBuilder.Append("</div>");
		stringBuilder.Append("</body></html>");
		return stringBuilder.ToString();
	}

	private static string rtwN31lA1Dc(IEnumerable<PDeltaCheckResult> ienumerable_0)
	{
		List<PDeltaCheckResult> list = ienumerable_0.Where((PDeltaCheckResult r) => r.Theta.HasValue).ToList();
		if (list.Count != 0)
		{
			double R4kBkjFN4K1 = list.Min((PDeltaCheckResult r) => r.Elevation);
			double num = list.Max((PDeltaCheckResult r) => r.Elevation);
			double EhdBkNbaS1I = Math.Max(1.0, num - R4kBkjFN4K1);
			double gaeBk9VEa1W = Math.Max(0.25, list.Max((PDeltaCheckResult r) => r.Theta.Value) * 1.15);
			int num2 = 360;
			int kyuBkli8Xvu = 40;
			int NCkBkx0acZW = 25;
			int G2hBkMuvGST = 360 - kyuBkli8Xvu - 25;
			int fudBkmcnjgJ = 240 - NCkBkx0acZW - 35;
			Func<double, double> SLEBkcZBMZh = (double th) => (double)kyuBkli8Xvu + (double)G2hBkMuvGST * th / gaeBk9VEa1W;
			Func<double, double> sZvBkTTDFO5 = (double el) => (double)(NCkBkx0acZW + fudBkmcnjgJ) - (double)fudBkmcnjgJ * (el - R4kBkjFN4K1) / EhdBkNbaS1I;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(58, 2, stringBuilder2);
			handler.AppendLiteral("<svg viewBox='0 0 ");
			handler.AppendFormatted(360);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(240);
			handler.AppendLiteral("' width='100%' height='240' role='img'>");
			stringBuilder3.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder2);
			handler.AppendLiteral("<rect x='");
			handler.AppendFormatted(kyuBkli8Xvu);
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(NCkBkx0acZW);
			handler.AppendLiteral("' width='");
			handler.AppendFormatted(G2hBkMuvGST);
			handler.AppendLiteral("' height='");
			handler.AppendFormatted(fudBkmcnjgJ);
			handler.AppendLiteral("' fill='#ffffff' stroke='#bbb' stroke-width='1'/>");
			stringBuilder4.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(99, 1, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(180);
			handler.AppendLiteral("' y='15' text-anchor='middle' font-size='10' font-weight='bold' fill='#222'>P-DELTA</text>");
			stringBuilder5.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 2, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(180);
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(232);
			handler.AppendLiteral("' text-anchor='middle' font-size='9' fill='#444'>θ (hệ số nhạy chuyển vị)</text>");
			stringBuilder6.Append(ref handler);
			double[] array = new double[2] { 0.1, 0.2 };
			foreach (double num4 in array)
			{
				if (!(num4 > gaeBk9VEa1W))
				{
					double value = SLEBkcZBMZh(num4);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(88, 4, stringBuilder2);
					handler.AppendLiteral("<line x1='");
					handler.AppendFormatted(value, "0.#");
					handler.AppendLiteral("' y1='");
					handler.AppendFormatted(NCkBkx0acZW);
					handler.AppendLiteral("' x2='");
					handler.AppendFormatted(value, "0.#");
					handler.AppendLiteral("' y2='");
					handler.AppendFormatted(NCkBkx0acZW + fudBkmcnjgJ);
					handler.AppendLiteral("' stroke='#d32f2f' stroke-dasharray='3 3' stroke-width='1'/>");
					stringBuilder7.Append(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(73, 3, stringBuilder2);
					handler.AppendLiteral("<text x='");
					handler.AppendFormatted(value, "0.#");
					handler.AppendLiteral("' y='");
					handler.AppendFormatted(NCkBkx0acZW + fudBkmcnjgJ + 12);
					handler.AppendLiteral("' text-anchor='middle' font-size='8' fill='#d32f2f'>");
					handler.AppendFormatted(num4, "0.00");
					handler.AppendLiteral("</text>");
					stringBuilder8.Append(ref handler);
				}
			}
			string[] array2 = new string[2] { "X", "Y" };
			foreach (string jPdBkPgQqgq in array2)
			{
				string value2 = ((!(jPdBkPgQqgq == "X")) ? "#f57c00" : "#1976d2");
				List<PDeltaCheckResult> list2 = (from r in list
					where r.Direction == jPdBkPgQqgq
					orderby r.Elevation
					select r).ToList();
				if (list2.Count <= 0)
				{
					continue;
				}
				string value3 = string.Join(" ", list2.Select((PDeltaCheckResult p) => $"{SLEBkcZBMZh(p.Theta.Value):0.#},{sZvBkTTDFO5(p.Elevation):0.#}"));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(60, 2, stringBuilder2);
				handler.AppendLiteral("<polyline points='");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("' fill='none' stroke='");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("' stroke-width='2'/>");
				stringBuilder9.Append(ref handler);
				foreach (PDeltaCheckResult item in list2)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(37, 3, stringBuilder2);
					handler.AppendLiteral("<circle cx='");
					handler.AppendFormatted(SLEBkcZBMZh(item.Theta.Value), "0.#");
					handler.AppendLiteral("' cy='");
					handler.AppendFormatted(sZvBkTTDFO5(item.Elevation), "0.#");
					handler.AppendLiteral("' r='2.5' fill='");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("'/>");
					stringBuilder10.Append(ref handler);
				}
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(105, 2, stringBuilder2);
			handler.AppendLiteral("<circle cx='");
			handler.AppendFormatted(num2 - 120);
			handler.AppendLiteral("' cy='12' r='3' fill='#1976d2'/><text x='");
			handler.AppendFormatted(num2 - 113);
			handler.AppendLiteral("' y='15' font-size='8' fill='#1976d2'>Theta X</text>");
			stringBuilder11.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(105, 2, stringBuilder2);
			handler.AppendLiteral("<circle cx='");
			handler.AppendFormatted(num2 - 65);
			handler.AppendLiteral("' cy='12' r='3' fill='#f57c00'/><text x='");
			handler.AppendFormatted(num2 - 58);
			handler.AppendLiteral("' y='15' font-size='8' fill='#f57c00'>Theta Y</text>");
			stringBuilder12.Append(ref handler);
			stringBuilder.Append("</svg>");
			return stringBuilder.ToString();
		}
		return "";
	}

	public static void MKiN37LpMdk(SeismicCheckViewModel seismicCheckViewModel_0, int int_0, string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		if (!string_0.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !string_0.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
		{
			string_0 = Path.ChangeExtension(string_0, ".xlsx");
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			dynamic val3;
			int num;
			double num9;
			bool flag5;
			int num10;
			int num11;
			dynamic val14;
			object obj;
			int num2;
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				val3 = val2.ActiveSheet;
				ProjectInfo project = seismicCheckViewModel_0.Project;
				bool flag = int_0 == 2;
				bool flag2 = int_0 == 3;
				val3.Name = (flag2 ? "KiemTraPDelta" : ((!flag) ? "KiemTraCot" : "KiemTraVach"));
				num = ((!flag2) ? 10 : 13);
				string text = (flag2 ? "M" : "J");
				string text2 = (flag2 ? "F" : "E");
				string text3 = (flag2 ? "G" : "F");
				val3.Range["A2:" + text2 + "2"].Merge();
				val3.Range["A2:" + text2 + "2"].Value2 = "Project / Dự án :   " + project.ProjectName;
				val3.Range["A3:" + text2 + "3"].Merge();
				val3.Range["A3:" + text2 + "3"].Value2 = "Item / Hạng mục :   " + project.ItemName;
				val3.Range["A4:" + text2 + "4"].Merge();
				val3.Range["A4:" + text2 + "4"].Value2 = "Address / Địa điểm :   " + project.Address;
				string text4 = ((!flag2) ? "I" : "J");
				val3.Range[text3 + "2:" + text4 + "2"].Merge();
				val3.Range[text3 + "2:" + text4 + "2"].Value2 = "Date / Ngày :   " + project.Date;
				string text5 = text;
				string text6 = (flag2 ? "K" : "I");
				dynamic val4 = val3.Range[text6 + "2:" + text5 + "2"];
				val4.Merge();
				val4.Value2 = seismicCheckViewModel_0.Standard;
				val4.Font.Bold = true;
				val4.Font.Color = 139;
				val4.HorizontalAlignment = -4152;
				val3.Range[text3 + "3:" + text + "3"].Merge();
				val3.Range[text3 + "3:" + text + "3"].Value2 = "Design / Thiết kế :   " + project.Designer;
				val3.Range[text3 + "4:" + text + "4"].Merge();
				val3.Range[text3 + "4:" + text + "4"].Value2 = "Checker / Kiểm tra :   " + project.Checker;
				dynamic val5 = val3.Range["A2:" + text + "4"];
				val5.Font.Size = 9.5;
				val5.Font.Name = "Segoe UI";
				val5.Borders.LineStyle = 1;
				val5.Borders.Weight = 2;
				val5.VerticalAlignment = -4108;
				val3.Rows[2].RowHeight = 18;
				val3.Rows[3].RowHeight = 18;
				val3.Rows[4].RowHeight = 18;
				dynamic val6 = val3.Range["A6:" + text + "6"];
				val6.Merge();
				val6.Value2 = "PHỤ LỤC TÍNH TOÁN";
				val6.Font.Bold = true;
				val6.Font.Size = 13;
				val6.Font.Name = "Segoe UI";
				val6.HorizontalAlignment = -4108;
				val6.VerticalAlignment = -4108;
				val3.Rows[6].RowHeight = 22;
				dynamic val7 = val3.Range["A7:" + text + "7"];
				val7.Merge();
				string text7 = ((!flag2) ? ("KIỂM TRA LỰC DỌC QUY ĐỔI CỦA " + ((!flag) ? "CỘT" : "VÁCH")) : "KIỂM TRA ĐIỀU KIỆN P-DELTA");
				val7.Value2 = text7;
				val7.Font.Bold = true;
				val7.Font.Size = 14;
				val7.Font.Name = "Segoe UI";
				val7.Font.Color = 10569485;
				val7.HorizontalAlignment = -4108;
				val7.VerticalAlignment = -4108;
				val3.Rows[7].RowHeight = 24;
				num2 = 9;
				if (!flag2)
				{
					SeismicMemberGroup seismicMemberGroup = ((!flag) ? seismicCheckViewModel_0.Columns : seismicCheckViewModel_0.Walls);
					if (seismicMemberGroup.Results.Count != 0)
					{
						string text8 = ((!flag) ? "CỘT" : "VÁCH");
						string text9 = ((!flag) ? "cột" : "vách");
						double num3 = SeismicCheckCalculator.Limit(seismicMemberGroup.Kind, seismicCheckViewModel_0.Ductility);
						double num4 = seismicMemberGroup.Results.Max((NormalizedAxialForceResult r) => r.Nu.GetValueOrDefault());
						bool flag3 = num4 > num3;
						val3.Range[$"A{num2}:{text}{num2}"].Merge();
						val3.Range[$"A{num2}:{text}{num2}"].Value2 = $"* Trong các {text9} kháng chấn chính (Cấp dẻo {seismicCheckViewModel_0.Ductility}), giá trị thiết kế của lực dọc quy đổi νd không vượt quá {num3:0.##}";
						val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 9.5;
						val3.Range[$"A{num2}:{text}{num2}"].Font.Italic = true;
						val3.Rows[num2].RowHeight = 16;
						num2++;
						val3.Range[$"A{num2}:{text}{num2}"].Merge();
						val3.Range[$"A{num2}:{text}{num2}"].Value2 = "     νd = Ned / (Ac × fcd)";
						val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 10;
						val3.Range[$"A{num2}:{text}{num2}"].Font.Bold = true;
						val3.Range[$"A{num2}:{text}{num2}"].Font.Italic = true;
						val3.Rows[num2].RowHeight = 18;
						num2++;
						val3.Range[$"A{num2}:{text}{num2}"].Merge();
						val3.Range[$"A{num2}:{text}{num2}"].Value2 = "     Trong đó:  Ned — Lực dọc thiết kế tính toán theo tình huống thiết kế chịu động đất (kN)";
						val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 9;
						val3.Range[$"A{num2}:{text}{num2}"].Font.Color = 4473924;
						val3.Rows[num2].RowHeight = 15;
						num2++;
						val3.Range[$"A{num2}:{text}{num2}"].Merge();
						val3.Range[$"A{num2}:{text}{num2}"].Value2 = "                Ac — Tiết diện " + text9 + " (m²)";
						val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 9;
						val3.Range[$"A{num2}:{text}{num2}"].Font.Color = 4473924;
						val3.Rows[num2].RowHeight = 15;
						num2++;
						val3.Range[$"A{num2}:{text}{num2}"].Merge();
						val3.Range[$"A{num2}:{text}{num2}"].Value2 = "                fcd — Giá trị thiết kế của cường độ chịu nén bê tông (MPa)";
						val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 9;
						val3.Range[$"A{num2}:{text}{num2}"].Font.Color = 4473924;
						val3.Rows[num2].RowHeight = 15;
						num2++;
						num2++;
						dynamic val8 = val3.Range[$"B{num2}:I{num2}"];
						val8.Merge();
						string value = ((!flag3) ? "<=" : ">");
						string value2 = (flag3 ? "Failed" : "Ok");
						val8.Value2 = $"Kiểm tra :    νd_max = {num4:0.###}   {value}   {num3:0.##}        {value2}";
						val8.Font.Bold = true;
						val8.Font.Size = 10.5;
						val8.Font.Name = "Segoe UI";
						val8.HorizontalAlignment = -4108;
						val8.VerticalAlignment = -4108;
						val8.Borders.LineStyle = 1;
						val8.Borders.Weight = 2;
						val3.Rows[num2].RowHeight = 26;
						if (!flag3)
						{
							val8.Interior.Color = 15332840;
							val8.Font.Color = 3308846;
						}
						else
						{
							val8.Interior.Color = 15657983;
							val8.Font.Color = 3092435;
						}
						num2 += 2;
						int num5 = num2;
						string[] array = new string[10] { "Story", text8, "Bê tông", "fcd\n(MPa)", "Ned\n(kN)", "b\n(m)", "h\n(m)", "Ac\n(m²)", "νd", "Check" };
						for (int num6 = 0; num6 < array.Length; num6++)
						{
							dynamic val9 = val3.Cells[num5, num6 + 1];
							val9.Value2 = array[num6];
							val9.Font.Bold = true;
							val9.Font.Size = 9.5;
							val9.Font.Name = "Segoe UI";
							val9.Interior.Color = 16117480;
							val9.HorizontalAlignment = -4108;
							val9.VerticalAlignment = -4108;
							val9.WrapText = true;
						}
						val3.Rows[num5].RowHeight = 28;
						num2 = num5 + 1;
						foreach (NormalizedAxialForceResult AgIBkJjf26Q in seismicMemberGroup.Results)
						{
							SeismicMemberItem? seismicMemberItem = seismicMemberGroup.Members.FirstOrDefault((SeismicMemberItem x) => x.Id == AgIBkJjf26Q.Id && x.Story == AgIBkJjf26Q.Story);
							double num7 = seismicMemberItem?.Width ?? 0.0;
							double num8 = seismicMemberItem?.Depth ?? 0.0;
							bool flag4 = AgIBkJjf26Q.Nu.GetValueOrDefault() > num3;
							val3.Cells[num2, 1].Value2 = AgIBkJjf26Q.Story;
							val3.Cells[num2, 2].Value2 = AgIBkJjf26Q.Label;
							val3.Cells[num2, 3].Value2 = AgIBkJjf26Q.Material;
							val3.Cells[num2, 4].Value2 = AgIBkJjf26Q.Strength.GetValueOrDefault();
							val3.Cells[num2, 5].Value2 = AgIBkJjf26Q.RawKn.GetValueOrDefault();
							val3.Cells[num2, 6].Value2 = num7;
							val3.Cells[num2, 7].Value2 = num8;
							val3.Cells[num2, 8].Value2 = AgIBkJjf26Q.Area.GetValueOrDefault();
							val3.Cells[num2, 9].Value2 = AgIBkJjf26Q.Nu.GetValueOrDefault();
							val3.Cells[num2, 10].Value2 = (flag4 ? "Failed" : "Ok");
							val3.Cells[num2, 1].HorizontalAlignment = -4108;
							val3.Cells[num2, 2].HorizontalAlignment = -4108;
							val3.Cells[num2, 2].Font.Bold = true;
							val3.Cells[num2, 3].HorizontalAlignment = -4108;
							val3.Cells[num2, 3].Font.Color = 12608789;
							val3.Cells[num2, 4].HorizontalAlignment = -4152;
							val3.Cells[num2, 5].HorizontalAlignment = -4152;
							val3.Cells[num2, 6].HorizontalAlignment = -4152;
							val3.Cells[num2, 7].HorizontalAlignment = -4152;
							val3.Cells[num2, 8].HorizontalAlignment = -4152;
							val3.Cells[num2, 9].HorizontalAlignment = -4152;
							val3.Cells[num2, 9].Font.Bold = true;
							val3.Cells[num2, 10].HorizontalAlignment = -4108;
							val3.Cells[num2, 10].Font.Bold = true;
							val3.Cells[num2, 4].NumberFormat = "0.000";
							val3.Cells[num2, 5].NumberFormat = "#,##0.###";
							val3.Cells[num2, 6].NumberFormat = "0.000";
							val3.Cells[num2, 7].NumberFormat = "0.000";
							val3.Cells[num2, 8].NumberFormat = "0.000";
							val3.Cells[num2, 9].NumberFormat = "0.000";
							val3.Rows[num2].RowHeight = 20;
							if (!flag4)
							{
								val3.Cells[num2, 10].Font.Color = 3308846;
							}
							else
							{
								dynamic val10 = val3.Range[val3.Cells[num2, 1], val3.Cells[num2, array.Length]];
								val10.Interior.Color = 15657983;
								val3.Cells[num2, 10].Font.Color = 3092435;
							}
							num2++;
						}
						dynamic val11 = val3.Range[val3.Cells[num5, 1], val3.Cells[num2 - 1, array.Length]];
						val11.Borders.LineStyle = 1;
						val11.Borders.Weight = 2;
						val3.PageSetup.Orientation = 1;
						num2 += 2;
						dynamic val12 = val3.Range[$"A{num2}:{text}{num2 + 2}"];
						val12.Merge();
						string text10 = "KẾT LUẬN & ĐÁNH GIÁ (TCVN 9386:2025):\n";
						string text11 = (flag3 ? $"• Tồn tại cấu kiện {text9} có hệ số lực dọc quy đổi νd vượt quá giới hạn cho phép {num3:0.##}.\n• Giá trị lớn nhất νd_max = {num4:0.###} > {num3:0.##}. Đề nghị tăng tiết diện hoặc nâng cấp mác bê tông để đảm bảo tính dẻo kết cấu." : $"• Tất cả các {text9} đều thỏa mãn điều kiện hạn chế lực dọc quy đổi (νd ≤ {num3:0.##}) theo TCVN 9386:2025 Mục {((!flag) ? "5.4.3.2.1" : "5.4.3.4.2")} đối với cấp dẻo {seismicCheckViewModel_0.Ductility}.\n• Giá trị lớn nhất νd_max = {num4:0.###} ≤ {num3:0.##}. Kết cấu đạt yêu cầu an toàn kháng chấn.");
						val12.Value2 = text10 + text11;
						val12.Font.Bold = true;
						val12.Font.Size = 9.5;
						val12.Font.Name = "Segoe UI";
						val12.HorizontalAlignment = -4131;
						val12.VerticalAlignment = -4108;
						val12.WrapText = true;
						val12.Borders.LineStyle = 1;
						val12.Borders.Weight = 2;
						val12.Interior.Color = ((!flag3) ? 15332840 : 15657983);
						val12.Font.Color = (flag3 ? 3092435 : 3308846);
						val3.Rows[num2].RowHeight = 44;
						num2 += 3;
						goto IL_4546;
					}
					throw new InvalidOperationException("Chưa có kết quả để xuất Excel.");
				}
				if (seismicCheckViewModel_0.DeltaResults.Count == 0)
				{
					throw new InvalidOperationException("Chưa có kết quả P-Delta để xuất Excel.");
				}
				num9 = seismicCheckViewModel_0.DeltaResults.Max((PDeltaCheckResult r) => r.Theta.GetValueOrDefault());
				flag5 = num9 > 0.3;
				val3.Range[$"A{num2}:{text}{num2}"].Merge();
				val3.Range[$"A{num2}:{text}{num2}"].Value2 = "Hệ số độ nhạy chuyển vị tương đối:  θ = (Ptot · dr) / (Vtot · h) = (q · dre · Ptot) / (Vtot · h)";
				val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 9.5;
				val3.Range[$"A{num2}:{text}{num2}"].Font.Italic = true;
				val3.Rows[num2].RowHeight = 16;
				num2++;
				string text12 = ((!seismicCheckViewModel_0.AlreadyDesign) ? $"q = {seismicCheckViewModel_0.Qd:0.##}" : "q = 1.0 (Chuyển vị đầu vào là chuyển vị thiết kế dr)");
				val3.Range[$"A{num2}:{text}{num2}"].Merge();
				val3.Range[$"A{num2}:{text}{num2}"].Value2 = "Hệ số ứng xử " + text12 + ";  θ ≤ 0.10 (Bỏ qua bậc 2);  0.10 < θ ≤ 0.20 (Khuếch đại);  θ ≤ 0.30";
				val3.Range[$"A{num2}:{text}{num2}"].Font.Size = 9.5;
				val3.Range[$"A{num2}:{text}{num2}"].Font.Bold = true;
				val3.Rows[num2].RowHeight = 18;
				num2 += 2;
				dynamic val13 = val3.Range[$"C{num2}:K{num2}"];
				val13.Merge();
				string value3 = (flag5 ? ">" : "<=");
				string value4;
				if (flag5)
				{
					value4 = "Failed (>0.30)";
				}
				else if (num9 > 0.1)
				{
					value4 = ((num9 > 0.2) ? "Phân tích bậc 2" : "Khuếch đại gần đúng");
				}
				else
				{
					value4 = "Ok (Bỏ qua bậc 2)";
				}
				val13.Value2 = $"Kiểm tra :    θ_max = {num9:0.000}   {value3}   0.100        {value4}";
				val13.Font.Bold = true;
				val13.Font.Size = 10.5;
				val13.Font.Name = "Segoe UI";
				val13.HorizontalAlignment = -4108;
				val13.VerticalAlignment = -4108;
				val13.Borders.LineStyle = 1;
				val13.Borders.Weight = 2;
				val3.Rows[num2].RowHeight = 26;
				if (flag5)
				{
					val13.Interior.Color = 15657983;
					val13.Font.Color = 3092435;
				}
				else
				{
					val13.Interior.Color = 15332840;
					val13.Font.Color = 3308846;
				}
				num2 += 2;
				num10 = num2;
				num11 = num2 + 1;
				val3.Range[$"A{num10}:A{num11}"].Merge();
				val3.Range[$"A{num10}:A{num11}"].Value2 = "Tầng";
				val3.Range[$"A{num10}:A{num11}"].Interior.Color = 16117480;
				val3.Range[$"B{num10}:B{num11}"].Merge();
				val3.Range[$"B{num10}:B{num11}"].Value2 = "Cao độ z\n(m)";
				val3.Range[$"B{num10}:B{num11}"].Interior.Color = 16117480;
				val3.Range[$"C{num10}:C{num11}"].Merge();
				val3.Range[$"C{num10}:C{num11}"].Value2 = "Ptot\n(kN)";
				val3.Range[$"C{num10}:C{num11}"].Interior.Color = 16117480;
				val3.Range[$"D{num10}:H{num10}"].Merge();
				val14 = val3.Range[$"D{num10}:H{num10}"];
				SeismicLoadCaseItem xCase = seismicCheckViewModel_0.XCase;
				if (xCase != null)
				{
					obj = xCase.Name;
					if (obj != null)
					{
						goto IL_6212;
					}
				}
				else
				{
					obj = null;
				}
				obj = "EX";
				goto IL_6212;
			}
			throw new InvalidOperationException("Máy tính chưa cài đặt Microsoft Excel. Vui lòng cài đặt Microsoft Office để xuất file .xlsx hoặc sử dụng nút 'Báo cáo A4' để xem và in ấn báo cáo HTML chuẩn A4.");
			IL_4546:
			val3.Application.ActiveWindow.DisplayGridlines = true;
			val3.Columns.AutoFit();
			for (int num12 = 1; num12 <= num; num12++)
			{
				if (val3.Columns[num12].ColumnWidth < 10)
				{
					val3.Columns[num12].ColumnWidth = 10;
				}
			}
			val3.PageSetup.PrintGridlines = true;
			val3.PageSetup.CenterHorizontally = true;
			val3.PageSetup.FitToPagesWide = 1;
			val3.PageSetup.FitToPagesTall = false;
			if (File.Exists(string_0))
			{
				File.Delete(string_0);
			}
			int num13 = (string_0.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? 51 : 56);
			val2.SaveAs(string_0, num13);
			return;
			IL_65b5:
			dynamic val15;
			object obj2;
			val15.Value2 = "Phương Y (" + (string?)obj2 + ")";
			val3.Range[$"I{num10}:M{num10}"].Interior.Color = 14742527;
			string[] array2 = new string[10] { "dre\n(mm)", "hi\n(mm)", "Vtot\n(kN)", "θX", "Check", "dre\n(mm)", "hi\n(mm)", "Vtot\n(kN)", "θY", "Check" };
			for (int num14 = 0; num14 < array2.Length; num14++)
			{
				dynamic val16 = val3.Cells[num11, num14 + 4];
				val16.Value2 = array2[num14];
				val16.Interior.Color = ((num14 >= 5) ? 14742527 : 16638947);
			}
			dynamic val17 = val3.Range[val3.Cells[num10, 1], val3.Cells[num11, 13]];
			val17.Font.Bold = true;
			val17.Font.Size = 9.5;
			val17.Font.Name = "Segoe UI";
			val17.HorizontalAlignment = -4108;
			val17.VerticalAlignment = -4108;
			val17.WrapText = true;
			val3.Rows[num10].RowHeight = 22;
			val3.Rows[num11].RowHeight = 22;
			num2 = num11 + 1;
			foreach (IGrouping<string, PDeltaCheckResult> item in from r in seismicCheckViewModel_0.DeltaResults
				group r by r.Story into g
				orderby g.First().Elevation descending
				select g)
			{
				PDeltaCheckResult pDeltaCheckResult2 = item.FirstOrDefault((PDeltaCheckResult r) => r.Direction == "X");
				PDeltaCheckResult pDeltaCheckResult3 = item.FirstOrDefault((PDeltaCheckResult r) => r.Direction == "Y");
				double num15 = pDeltaCheckResult2?.Elevation ?? pDeltaCheckResult3?.Elevation ?? 0.0;
				double num16 = pDeltaCheckResult2?.Ptot ?? pDeltaCheckResult3?.Ptot ?? 0.0;
				val3.Cells[num2, 1].Value2 = item.Key;
				val3.Cells[num2, 2].Value2 = num15;
				val3.Cells[num2, 3].Value2 = num16;
				bool flag6 = (pDeltaCheckResult2?.Theta).GetValueOrDefault() > 0.3;
				bool flag7 = (pDeltaCheckResult3?.Theta).GetValueOrDefault() > 0.3;
				if (pDeltaCheckResult2 != null)
				{
					val3.Cells[num2, 4].Value2 = pDeltaCheckResult2.Dre;
					val3.Cells[num2, 5].Value2 = pDeltaCheckResult2.Height * 1000.0;
					val3.Cells[num2, 6].Value2 = pDeltaCheckResult2.Vtot;
					val3.Cells[num2, 7].Value2 = pDeltaCheckResult2.Theta.GetValueOrDefault();
					val3.Cells[num2, 8].Value2 = ((!flag6) ? "Ok" : "Failed");
					val3.Cells[num2, 8].Font.Color = (flag6 ? 3092435 : 3308846);
					val3.Cells[num2, 8].Font.Bold = true;
				}
				if (pDeltaCheckResult3 != null)
				{
					val3.Cells[num2, 9].Value2 = pDeltaCheckResult3.Dre;
					val3.Cells[num2, 10].Value2 = pDeltaCheckResult3.Height * 1000.0;
					val3.Cells[num2, 11].Value2 = pDeltaCheckResult3.Vtot;
					val3.Cells[num2, 12].Value2 = pDeltaCheckResult3.Theta.GetValueOrDefault();
					val3.Cells[num2, 13].Value2 = (flag7 ? "Failed" : "Ok");
					val3.Cells[num2, 13].Font.Color = ((!flag7) ? 3308846 : 3092435);
					val3.Cells[num2, 13].Font.Bold = true;
				}
				val3.Cells[num2, 1].HorizontalAlignment = -4108;
				val3.Cells[num2, 2].HorizontalAlignment = -4152;
				val3.Cells[num2, 3].HorizontalAlignment = -4152;
				val3.Cells[num2, 4].HorizontalAlignment = -4152;
				val3.Cells[num2, 5].HorizontalAlignment = -4152;
				val3.Cells[num2, 6].HorizontalAlignment = -4152;
				val3.Cells[num2, 7].HorizontalAlignment = -4152;
				val3.Cells[num2, 7].Font.Bold = true;
				val3.Cells[num2, 8].HorizontalAlignment = -4108;
				val3.Cells[num2, 9].HorizontalAlignment = -4152;
				val3.Cells[num2, 10].HorizontalAlignment = -4152;
				val3.Cells[num2, 11].HorizontalAlignment = -4152;
				val3.Cells[num2, 12].HorizontalAlignment = -4152;
				val3.Cells[num2, 12].Font.Bold = true;
				val3.Cells[num2, 13].HorizontalAlignment = -4108;
				val3.Cells[num2, 2].NumberFormat = "0.000";
				val3.Cells[num2, 3].NumberFormat = "#,##0.###";
				val3.Cells[num2, 4].NumberFormat = "0.000";
				val3.Cells[num2, 5].NumberFormat = "#,##0.###";
				val3.Cells[num2, 6].NumberFormat = "#,##0.###";
				val3.Cells[num2, 7].NumberFormat = "0.000";
				val3.Cells[num2, 9].NumberFormat = "0.000";
				val3.Cells[num2, 10].NumberFormat = "#,##0.###";
				val3.Cells[num2, 11].NumberFormat = "#,##0.###";
				val3.Cells[num2, 12].NumberFormat = "0.000";
				val3.Rows[num2].RowHeight = 20;
				if (flag6 | flag7)
				{
					dynamic val18 = val3.Range[val3.Cells[num2, 1], val3.Cells[num2, 13]];
					val18.Interior.Color = 15657983;
				}
				num2++;
			}
			dynamic val19 = val3.Range[val3.Cells[num10, 1], val3.Cells[num2 - 1, 13]];
			val19.Borders.LineStyle = 1;
			val19.Borders.Weight = 2;
			val3.PageSetup.Orientation = 2;
			int num17 = num2 + 1;
			try
			{
				dynamic val20 = val3.ChartObjects();
				double num18 = (double)val3.Cells[num17, 2].Left;
				double num19 = (double)val3.Cells[num17, 2].Top;
				double num20 = 600.0;
				double num21 = 280.0;
				dynamic val21 = val20.Add(num18, num19, num20, num21);
				dynamic val22 = val21.Chart;
				val22.ChartType = 65;
				val22.HasTitle = true;
				val22.ChartTitle.Text = "BIỂU ĐỒ HỆ SỐ ĐỘ NHẠY CHUYỂN VỊ P-DELTA (θ)";
				val22.ChartTitle.Font.Size = 11;
				val22.ChartTitle.Font.Bold = true;
				val22.ChartTitle.Font.Name = "Segoe UI";
				dynamic val23 = val22.SeriesCollection();
				while (val23.Count > 0)
				{
					val23.Item(1).Delete();
				}
				int num22 = num11 + 1;
				int num23 = num2 - 1;
				dynamic val24 = val23.NewSeries();
				SeismicLoadCaseItem xCase2 = seismicCheckViewModel_0.XCase;
				object obj3;
				if (xCase2 != null)
				{
					obj3 = xCase2.Name;
					if (obj3 != null)
					{
						goto IL_bae0;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "EX";
				goto IL_bae0;
				IL_b48a:
				dynamic val25;
				object obj4;
				val25.Name = "θY (" + (string?)obj4 + ")";
				val25.XValues = val3.Range[val3.Cells[num22, 1], val3.Cells[num23, 1]];
				val25.Values = val3.Range[val3.Cells[num22, 12], val3.Cells[num23, 12]];
				val25.Format.Line.ForeColor.RGB = 31989;
				val25.Format.Line.Weight = 2.25;
				val22.HasLegend = true;
				val22.Legend.Position = -4160;
				goto end_IL_a9c5;
				IL_bae0:
				val24.Name = "θX (" + (string?)obj3 + ")";
				val24.XValues = val3.Range[val3.Cells[num22, 1], val3.Cells[num23, 1]];
				val24.Values = val3.Range[val3.Cells[num22, 7], val3.Cells[num23, 7]];
				val24.Format.Line.ForeColor.RGB = 13792793;
				val24.Format.Line.Weight = 2.25;
				val25 = val23.NewSeries();
				SeismicLoadCaseItem yCase = seismicCheckViewModel_0.YCase;
				if (yCase == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = yCase.Name;
					if (obj4 != null)
					{
						goto IL_b48a;
					}
				}
				obj4 = "EY";
				goto IL_b48a;
				end_IL_a9c5:;
			}
			catch
			{
			}
			int num24 = num17 + 16;
			dynamic val26 = val3.Range[$"A{num24}:M{num24 + 3}"];
			val26.Merge();
			string text13 = "KẾT LUẬN & KIẾN NGHỊ KỸ THUẬT (TCVN 9386:2025 Mục 4.4.2.2):\n";
			string text14 = "";
			if (!(num9 <= 0.1))
			{
				if (num9 > 0.2)
				{
					text14 = ((!(num9 > 0.3)) ? ($"• Hệ số độ nhạy chuyển vị tương đối lớn nhất θ_max = {num9:0.000} nằm trong khoảng 0.20 < θ ≤ 0.30.\n" + "• Kết luận: BẮT BUỘC phải thực hiện phân tích kết cấu phi tuyến bậc hai (Nonlinear P-Delta Analysis) theo TCVN 9386:2025 Mục 4.4.2.2(4).") : ($"• Hệ số độ nhạy chuyển vị tương đối lớn nhất θ_max = {num9:0.000} > 0.30 VƯỢT QUÁ GIỚI HẠN CHO PHÉP.\n" + "• Kết luận & Kiến nghị: Kết cấu không đủ độ cứng ngang. Bắt buộc phải tăng kích thước cột hoặc bổ sung vách cứng để giảm chuyển vị lệch tầng theo TCVN 9386:2025 Mục 4.4.2.2(4)."));
				}
				else
				{
					double value5 = 1.0 / (1.0 - num9);
					text14 = $"• Hệ số độ nhạy chuyển vị tương đối lớn nhất θ_max = {num9:0.000} nằm trong khoảng 0.10 < θ ≤ 0.20.\n• Kết luận: Cần xét đến hiệu ứng bậc hai gần đúng bằng cách nhân các hệ quả tác động động đất với hệ số khuếch đại 1/(1-θ) = {value5:0.00} theo TCVN 9386:2025 Mục 4.4.2.2(3).";
				}
			}
			else
			{
				text14 = $"• Hệ số độ nhạy chuyển vị tương đối lớn nhất θ_max = {num9:0.000} ≤ 0.10 tại tất cả các tầng.\n" + "• Kết luận: Độ cứng chống biến dạng ngang của công trình đạt yêu cầu. KHÔNG CẦN xét tới hiệu ứng bậc hai (P-Delta) trong tính toán thiết kế theo TCVN 9386:2025 Mục 4.4.2.2(2).";
			}
			val26.Value2 = text13 + text14;
			val26.Font.Bold = true;
			val26.Font.Size = 9.5;
			val26.Font.Name = "Segoe UI";
			val26.HorizontalAlignment = -4131;
			val26.VerticalAlignment = -4108;
			val26.WrapText = true;
			val26.Borders.LineStyle = 1;
			val26.Borders.Weight = 2;
			val26.Interior.Color = (flag5 ? 15657983 : ((num9 > 0.1) ? 14742527 : 15332840));
			val26.Font.Color = (flag5 ? 3092435 : ((num9 > 0.1) ? 870305 : 3308846));
			val3.Rows[num24].RowHeight = 55;
			num2 = num24 + 4;
			goto IL_4546;
			IL_6212:
			val14.Value2 = "Phương X (" + (string?)obj + ")";
			val3.Range[$"D{num10}:H{num10}"].Interior.Color = 16638947;
			val3.Range[$"I{num10}:M{num10}"].Merge();
			val15 = val3.Range[$"I{num10}:M{num10}"];
			SeismicLoadCaseItem yCase2 = seismicCheckViewModel_0.YCase;
			if (yCase2 != null)
			{
				obj2 = yCase2.Name;
				if (obj2 != null)
				{
					goto IL_65b5;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "EY";
			goto IL_65b5;
		}
		finally
		{
			if (val2 != null)
			{
				Marshal.ReleaseComObject(val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.ReleaseComObject(val);
			}
		}
	}

	internal static bool VPNlBd6EsDqa7l4xtqsj()
	{
		return OxiiD26EnfxVgRtguZZZ == null;
	}
}
