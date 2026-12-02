using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

internal static class NoteHtmlReportExporter
{
	internal static object i4n3CjwIdujtoe8oex1Q;

	public static string Export(IEnumerable<CoordinationNote> source, string folder, string reportTitle = "Báo cáo Ghi chú Phối hợp")
	{
		List<CoordinationNote> fSGPJfrLOCk = (source ?? Enumerable.Empty<CoordinationNote>()).ToList();
		Directory.CreateDirectory(folder);
		int count = fSGPJfrLOCk.Count;
		int num = manL3GddC0G("Open");
		int num2 = manL3GddC0G("In progress");
		int num3 = manL3GddC0G("Resolved");
		int num4 = manL3GddC0G("Blocked");
		CoordinationNote? coordinationNote2 = fSGPJfrLOCk.FirstOrDefault();
		object obj;
		if (coordinationNote2 != null)
		{
			obj = coordinationNote2.ProjectName;
			if (obj != null)
			{
				goto IL_007c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Dự án";
		goto IL_007c;
		IL_007c:
		string text = (string)obj;
		CoordinationNote? coordinationNote3 = fSGPJfrLOCk.FirstOrDefault();
		object obj2;
		if (coordinationNote3 != null)
		{
			obj2 = coordinationNote3.ReportName;
			if (obj2 != null)
			{
				goto IL_009a;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "Báo cáo chung";
		goto IL_009a;
		IL_009a:
		string object_ = (string)obj2;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html>");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\" />");
		stringBuilder.AppendLine("<meta charset=\"utf-8\" />");
		stringBuilder.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />");
		stringBuilder.AppendLine("<title>" + g3EL3BpP3Zm(reportTitle) + " - " + g3EL3BpP3Zm(text) + "</title>");
		stringBuilder.AppendLine("<style type=\"text/css\">");
		stringBuilder.AppendLine("* { box-sizing: border-box; -webkit-box-sizing: border-box; -moz-box-sizing: border-box; margin: 0; padding: 0; }");
		stringBuilder.AppendLine("body { font-family: 'Segoe UI', Tahoma, Arial, sans-serif; background-color: #0f141c; color: #e1e7ec; line-height: 1.5; padding: 20px; font-size: 13px; }");
		stringBuilder.AppendLine(".container { max-width: 1200px; margin: 0 auto; }");
		stringBuilder.AppendLine(".header-hero { background-color: #1b2838; border: 1px solid #2a3f55; border-radius: 8px; padding: 20px 24px; margin-bottom: 16px; }");
		stringBuilder.AppendLine(".header-hero h1 { font-size: 22px; font-weight: bold; color: #40a9ff; margin-bottom: 6px; }");
		stringBuilder.AppendLine(".header-hero .subtitle { font-size: 12px; color: #8ba2b5; }");
		stringBuilder.AppendLine(".stats-row { overflow: hidden; margin-bottom: 16px; }");
		stringBuilder.AppendLine(".stat-card { float: left; width: 18.5%; margin-right: 1.8%; background-color: #16202c; border: 1px solid #243447; border-radius: 6px; padding: 12px 14px; }");
		stringBuilder.AppendLine(".stat-card.last { margin-right: 0; }");
		stringBuilder.AppendLine(".stat-card .num { font-size: 22px; font-weight: bold; color: #ffffff; }");
		stringBuilder.AppendLine(".stat-card .label { font-size: 11px; text-transform: uppercase; color: #8ba2b5; margin-top: 2px; }");
		stringBuilder.AppendLine(".stat-card.open .num { color: #ff4081; }");
		stringBuilder.AppendLine(".stat-card.progress .num { color: #ffb300; }");
		stringBuilder.AppendLine(".stat-card.resolved .num { color: #4caf50; }");
		stringBuilder.AppendLine(".stat-card.blocked .num { color: #9e9e9e; }");
		stringBuilder.AppendLine(".toolbar { background-color: #16202c; border: 1px solid #243447; border-radius: 6px; padding: 10px 14px; margin-bottom: 16px; overflow: hidden; }");
		stringBuilder.AppendLine(".search-input { float: left; width: 280px; background-color: #0f141c; border: 1px solid #2a3f55; color: #ffffff; padding: 6px 10px; border-radius: 4px; font-size: 12px; }");
		stringBuilder.AppendLine(".filter-group { float: left; margin-left: 10px; }");
		stringBuilder.AppendLine(".filter-btn { background-color: #1f2d3d; border: 1px solid #2a3f55; color: #c3d1de; padding: 6px 12px; border-radius: 4px; font-size: 12px; cursor: pointer; margin-right: 4px; }");
		stringBuilder.AppendLine(".filter-btn:hover { background-color: #26384c; color: #ffffff; }");
		stringBuilder.AppendLine(".filter-btn.active { background-color: #1890ff; color: #ffffff; border-color: #1890ff; font-weight: bold; }");
		stringBuilder.AppendLine(".print-btn { float: right; background-color: #2e7d32; border: 1px solid #388e3c; color: #ffffff; padding: 6px 14px; border-radius: 4px; font-size: 12px; cursor: pointer; font-weight: bold; }");
		stringBuilder.AppendLine(".main-wrap { overflow: hidden; }");
		stringBuilder.AppendLine(".sidebar-toc { float: left; width: 260px; background-color: #16202c; border: 1px solid #243447; border-radius: 6px; padding: 14px; }");
		stringBuilder.AppendLine(".sidebar-toc h3 { font-size: 12px; text-transform: uppercase; color: #8ba2b5; margin-bottom: 10px; padding-bottom: 6px; border-bottom: 1px solid #243447; }");
		stringBuilder.AppendLine(".toc-item { display: block; color: #c3d1de; text-decoration: none; font-size: 11px; padding: 6px 8px; border-radius: 4px; margin-bottom: 4px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }");
		stringBuilder.AppendLine(".toc-item:hover { background-color: #1f2d3d; color: #40a9ff; }");
		stringBuilder.AppendLine(".main-content { margin-left: 280px; }");
		stringBuilder.AppendLine(".note-card { background-color: #16202c; border: 1px solid #243447; border-radius: 8px; padding: 18px; margin-bottom: 18px; }");
		stringBuilder.AppendLine(".note-title { font-size: 16px; font-weight: bold; color: #ffffff; margin-bottom: 10px; }");
		stringBuilder.AppendLine(".note-index { display: inline-block; background-color: #1890ff; color: #ffffff; font-size: 11px; font-weight: bold; padding: 2px 7px; border-radius: 3px; margin-right: 8px; }");
		stringBuilder.AppendLine(".badge-group { margin-bottom: 12px; }");
		stringBuilder.AppendLine(".badge { display: inline-block; font-size: 11px; font-weight: bold; padding: 3px 8px; border-radius: 12px; margin-right: 6px; margin-bottom: 4px; }");
		stringBuilder.AppendLine(".badge.open { background-color: #4a1525; color: #ff4081; border: 1px solid #ff4081; }");
		stringBuilder.AppendLine(".badge.inprogress { background-color: #4a3a10; color: #ffb300; border: 1px solid #ffb300; }");
		stringBuilder.AppendLine(".badge.resolved { background-color: #153818; color: #4caf50; border: 1px solid #4caf50; }");
		stringBuilder.AppendLine(".badge.blocked { background-color: #333333; color: #aaaaaa; border: 1px solid #777777; }");
		stringBuilder.AppendLine(".badge.priority { background-color: #1f2d3d; color: #90caf9; border: 1px solid #2a3f55; }");
		stringBuilder.AppendLine(".badge.sheet { background-color: #0d2838; color: #40a9ff; border: 1px solid #174866; }");
		stringBuilder.AppendLine(".badge.owner { background-color: #1f2d3d; color: #ce93d8; border: 1px solid #2a3f55; }");
		stringBuilder.AppendLine(".note-desc { background-color: #0f141c; border-left: 3px solid #1890ff; padding: 10px 14px; border-radius: 0 4px 4px 0; font-size: 12px; color: #c3d1de; margin-bottom: 14px; white-space: pre-wrap; }");
		stringBuilder.AppendLine(".note-img-box { border: 1px solid #243447; border-radius: 6px; background-color: #0a0d12; text-align: center; padding: 8px; }");
		stringBuilder.AppendLine(".note-img { max-width: 100%; height: auto; display: block; margin: 0 auto; }");
		stringBuilder.AppendLine(".note-empty-img { padding: 24px; color: #607d8b; font-size: 12px; text-align: center; }");
		stringBuilder.AppendLine(".note-footer { font-size: 11px; color: #607d8b; margin-top: 12px; padding-top: 8px; border-top: 1px solid #1e2c3c; overflow: hidden; }");
		stringBuilder.AppendLine(".note-footer .left { float: left; }");
		stringBuilder.AppendLine(".note-footer .right { float: right; }");
		stringBuilder.AppendLine("@media print {");
		stringBuilder.AppendLine("  body { background-color: #ffffff !important; color: #000000 !important; padding: 0 !important; }");
		stringBuilder.AppendLine("  .toolbar, .sidebar-toc, .print-btn { display: none !important; }");
		stringBuilder.AppendLine("  .main-content { margin-left: 0 !important; }");
		stringBuilder.AppendLine("  .header-hero { background-color: #f0f4f8 !important; color: #000000 !important; border: 1px solid #cccccc !important; }");
		stringBuilder.AppendLine("  .header-hero h1 { color: #1565c0 !important; }");
		stringBuilder.AppendLine("  .stat-card { background-color: #fafafa !important; border: 1px solid #dddddd !important; }");
		stringBuilder.AppendLine("  .stat-card .num { color: #111111 !important; }");
		stringBuilder.AppendLine("  .note-card { background-color: #ffffff !important; border: 1px solid #cccccc !important; margin-bottom: 16px !important; page-break-inside: avoid !important; }");
		stringBuilder.AppendLine("  .note-title { color: #111111 !important; }");
		stringBuilder.AppendLine("  .note-desc { background-color: #f9f9f9 !important; color: #222222 !important; border-left-color: #1976d2 !important; }");
		stringBuilder.AppendLine("  .note-img-box { border-color: #cccccc !important; background-color: #ffffff !important; }");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("<div class=\"container\">");
		stringBuilder.AppendLine("<div class=\"header-hero\">");
		stringBuilder.AppendLine("  <h1>" + g3EL3BpP3Zm(reportTitle) + "</h1>");
		stringBuilder.AppendLine("  <div class=\"subtitle\">Dự án: <strong>" + g3EL3BpP3Zm(text) + "</strong> &bull; Đợt: <strong>" + g3EL3BpP3Zm(object_) + "</strong> &bull; Xuất lúc: " + g3EL3BpP3Zm(DateTime.Now.ToString("yyyy-MM-dd HH:mm")) + "</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div class=\"stats-row\">");
		stringBuilder.AppendLine("  <div class=\"stat-card\"><div class=\"num\">" + count + "</div><div class=\"label\">Tổng ghi chú</div></div>");
		stringBuilder.AppendLine("  <div class=\"stat-card open\"><div class=\"num\">" + num + "</div><div class=\"label\">Chưa xử lý</div></div>");
		stringBuilder.AppendLine("  <div class=\"stat-card progress\"><div class=\"num\">" + num2 + "</div><div class=\"label\">Đang xử lý</div></div>");
		stringBuilder.AppendLine("  <div class=\"stat-card resolved\"><div class=\"num\">" + num3 + "</div><div class=\"label\">Đã xử lý</div></div>");
		stringBuilder.AppendLine("  <div class=\"stat-card blocked last\"><div class=\"num\">" + num4 + "</div><div class=\"label\">Bị chặn</div></div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div class=\"toolbar\">");
		stringBuilder.AppendLine("  <input type=\"text\" id=\"search\" class=\"search-input\" placeholder=\"Tìm kiếm ghi chú, người phụ trách, số Sheet...\" />");
		stringBuilder.AppendLine("  <div class=\"filter-group\">");
		stringBuilder.AppendLine("    <button class=\"filter-btn active\" data-filter=\"all\">Tất cả (" + count + ")</button>");
		stringBuilder.AppendLine("    <button class=\"filter-btn\" data-filter=\"Open\">Chưa xử lý (" + num + ")</button>");
		stringBuilder.AppendLine("    <button class=\"filter-btn\" data-filter=\"In progress\">Đang xử lý (" + num2 + ")</button>");
		stringBuilder.AppendLine("    <button class=\"filter-btn\" data-filter=\"Resolved\">Đã xử lý (" + num3 + ")</button>");
		stringBuilder.AppendLine("  </div>");
		stringBuilder.AppendLine("  <button class=\"print-btn\" onclick=\"window.print()\">In / Xuất PDF</button>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<div class=\"main-wrap\">");
		stringBuilder.AppendLine("  <div class=\"sidebar-toc\">");
		stringBuilder.AppendLine("    <h3>MỤC LỤC GHI CHÚ</h3>");
		if (fSGPJfrLOCk.Count != 0)
		{
			for (int i = 0; i < fSGPJfrLOCk.Count; i++)
			{
				CoordinationNote coordinationNote4 = fSGPJfrLOCk[i];
				stringBuilder.AppendLine("    <a href=\"#note-" + coordinationNote4.Id + "\" class=\"toc-item\" title=\"" + g3EL3BpP3Zm(coordinationNote4.Title) + "\">" + (i + 1) + ". " + g3EL3BpP3Zm(coordinationNote4.Title) + "</a>");
			}
		}
		else
		{
			stringBuilder.AppendLine("    <div style=\"color:#607d8b; font-size:11px;\">Chưa có ghi chú nào.</div>");
		}
		stringBuilder.AppendLine("  </div>");
		stringBuilder.AppendLine("  <div class=\"main-content\" id=\"notes-container\">");
		if (fSGPJfrLOCk.Count != 0)
		{
			for (int j = 0; j < fSGPJfrLOCk.Count; j++)
			{
				CoordinationNote coordinationNote5 = fSGPJfrLOCk[j];
				string text2 = g3EL3BpP3Zm((coordinationNote5.Title + " " + coordinationNote5.Description + " " + coordinationNote5.Owner + " " + coordinationNote5.ReviewSheetNumber + " " + coordinationNote5.ReviewSheetName).ToLowerInvariant());
				string text3 = (coordinationNote5.Status ?? "").ToLowerInvariant().Replace(" ", "");
				stringBuilder.AppendLine("    <div id=\"note-" + coordinationNote5.Id + "\" class=\"note-card\" data-status=\"" + g3EL3BpP3Zm(coordinationNote5.Status) + "\" data-search=\"" + text2 + "\">");
				stringBuilder.AppendLine("      <div class=\"note-title\"><span class=\"note-index\">" + (j + 1) + "</span>" + g3EL3BpP3Zm(coordinationNote5.Title) + "</div>");
				stringBuilder.AppendLine("      <div class=\"badge-group\">");
				stringBuilder.AppendLine("        <span class=\"badge " + text3 + "\">" + g3EL3BpP3Zm(coordinationNote5.StatusDisplayName) + "</span>");
				stringBuilder.AppendLine("        <span class=\"badge priority\">Ưu tiên: " + g3EL3BpP3Zm(coordinationNote5.PriorityDisplayName) + "</span>");
				if (!string.IsNullOrWhiteSpace(coordinationNote5.Owner))
				{
					stringBuilder.AppendLine("        <span class=\"badge owner\">Phụ trách: " + g3EL3BpP3Zm(coordinationNote5.Owner) + "</span>");
				}
				if (coordinationNote5.HasReviewSheet)
				{
					stringBuilder.AppendLine("        <span class=\"badge sheet\">Sheet: " + g3EL3BpP3Zm(coordinationNote5.ReviewSheetNumber) + " - " + g3EL3BpP3Zm(coordinationNote5.ReviewSheetName) + "</span>");
				}
				stringBuilder.AppendLine("      </div>");
				if (!string.IsNullOrWhiteSpace(coordinationNote5.Description))
				{
					stringBuilder.AppendLine("      <div class=\"note-desc\">" + g3EL3BpP3Zm(coordinationNote5.Description) + "</div>");
				}
				stringBuilder.AppendLine("      <div class=\"note-img-box\">");
				if (string.IsNullOrWhiteSpace(coordinationNote5.ImageFile) || !File.Exists(coordinationNote5.ImageFile))
				{
					stringBuilder.AppendLine("        <div class=\"note-empty-img\">Ghi chú này chưa có hình ảnh đính kèm.</div>");
				}
				else
				{
					try
					{
						string text4 = Convert.ToBase64String(File.ReadAllBytes(coordinationNote5.ImageFile));
						stringBuilder.AppendLine("        <img class=\"note-img\" alt=\"" + g3EL3BpP3Zm(coordinationNote5.Title) + "\" src=\"data:image/png;base64," + text4 + "\" />");
					}
					catch
					{
						stringBuilder.AppendLine("        <div class=\"note-empty-img\">Không thể đọc tệp ảnh chú thích.</div>");
					}
				}
				stringBuilder.AppendLine("      </div>");
				stringBuilder.AppendLine("      <div class=\"note-footer\">");
				stringBuilder.AppendLine("        <div class=\"left\">Tạo lúc: " + g3EL3BpP3Zm(coordinationNote5.CreatedAt) + "</div>");
				stringBuilder.AppendLine("        <div class=\"right\">Cập nhật: " + g3EL3BpP3Zm(coordinationNote5.UpdatedAt) + "</div>");
				stringBuilder.AppendLine("      </div>");
				stringBuilder.AppendLine("    </div>");
			}
		}
		else
		{
			stringBuilder.AppendLine("    <div class=\"note-card\"><div class=\"note-title\">Chưa có ghi chú nào trong đợt báo cáo này</div></div>");
		}
		stringBuilder.AppendLine("  </div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("<script type=\"text/javascript\">");
		stringBuilder.AppendLine("try {");
		stringBuilder.AppendLine("  var searchBox = document.getElementById('search');");
		stringBuilder.AppendLine("  var currentFilter = 'all';");
		stringBuilder.AppendLine("  function getNodes(cls) {");
		stringBuilder.AppendLine("    var all = document.getElementsByTagName('div');");
		stringBuilder.AppendLine("    var res = [];");
		stringBuilder.AppendLine("    for (var i = 0; i < all.length; i++) {");
		stringBuilder.AppendLine("      if ((' ' + all[i].className + ' ').indexOf(' ' + cls + ' ') !== -1) {");
		stringBuilder.AppendLine("        res.push(all[i]);");
		stringBuilder.AppendLine("      }");
		stringBuilder.AppendLine("    }");
		stringBuilder.AppendLine("    return res;");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  function getButtons() {");
		stringBuilder.AppendLine("    var btns = document.getElementsByTagName('button');");
		stringBuilder.AppendLine("    var res = [];");
		stringBuilder.AppendLine("    for (var i = 0; i < btns.length; i++) {");
		stringBuilder.AppendLine("      if ((' ' + btns[i].className + ' ').indexOf(' filter-btn ') !== -1) {");
		stringBuilder.AppendLine("        res.push(btns[i]);");
		stringBuilder.AppendLine("      }");
		stringBuilder.AppendLine("    }");
		stringBuilder.AppendLine("    return res;");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  function applyFilters() {");
		stringBuilder.AppendLine("    var cards = getNodes('note-card');");
		stringBuilder.AppendLine("    var query = (searchBox && searchBox.value ? searchBox.value : '').toLowerCase();");
		stringBuilder.AppendLine("    for (var i = 0; i < cards.length; i++) {");
		stringBuilder.AppendLine("      var card = cards[i];");
		stringBuilder.AppendLine("      var status = card.getAttribute('data-status') || '';");
		stringBuilder.AppendLine("      var search = card.getAttribute('data-search') || '';");
		stringBuilder.AppendLine("      var statusMatch = (currentFilter === 'all' || status.toLowerCase() === currentFilter.toLowerCase());");
		stringBuilder.AppendLine("      var searchMatch = (!query || search.indexOf(query) !== -1);");
		stringBuilder.AppendLine("      if (statusMatch && searchMatch) {");
		stringBuilder.AppendLine("        card.style.display = 'block';");
		stringBuilder.AppendLine("      } else {");
		stringBuilder.AppendLine("        card.style.display = 'none';");
		stringBuilder.AppendLine("      }");
		stringBuilder.AppendLine("    }");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  var buttons = getButtons();");
		stringBuilder.AppendLine("  for (var b = 0; b < buttons.length; b++) {");
		stringBuilder.AppendLine("    (function(btn) {");
		stringBuilder.AppendLine("      btn.onclick = function() {");
		stringBuilder.AppendLine("        for (var k = 0; k < buttons.length; k++) {");
		stringBuilder.AppendLine("          buttons[k].className = buttons[k].className.replace(/\\bactive\\b/g, '').replace(/\\s+/g, ' ').replace(/^\\s+|\\s+$/g, '');");
		stringBuilder.AppendLine("        }");
		stringBuilder.AppendLine("        btn.className += ' active';");
		stringBuilder.AppendLine("        currentFilter = btn.getAttribute('data-filter') || 'all';");
		stringBuilder.AppendLine("        applyFilters();");
		stringBuilder.AppendLine("      };");
		stringBuilder.AppendLine("    })(buttons[b]);");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  if (searchBox) {");
		stringBuilder.AppendLine("    searchBox.onkeyup = applyFilters;");
		stringBuilder.AppendLine("    searchBox.onchange = applyFilters;");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("} catch(e) {}");
		stringBuilder.AppendLine("</script>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		string path = "BaoCao_GhiChu_" + NoteStorage.ebRL3DAo7QP(text, "DuAn") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".html";
		string text5 = Path.Combine(folder, path);
		File.WriteAllText(text5, stringBuilder.ToString(), Encoding.UTF8);
		return text5;
		int manL3GddC0G(string string_0)
		{
			return Enumerable.Count(fSGPJfrLOCk, (CoordinationNote n) => string.Equals(n.Status, string_0, StringComparison.OrdinalIgnoreCase));
		}
	}

	[CompilerGenerated]
	internal static string g3EL3BpP3Zm(object object_1)
	{
		return WebUtility.HtmlEncode((string?)(object_1 ?? string.Empty));
	}

	internal static bool DZ0MHmwIpnvB7sMCjArl()
	{
		return i4n3CjwIdujtoe8oex1Q == null;
	}
}
