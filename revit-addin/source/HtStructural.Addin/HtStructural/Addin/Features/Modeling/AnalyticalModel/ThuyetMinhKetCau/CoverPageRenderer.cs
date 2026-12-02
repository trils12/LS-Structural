using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class CoverPageRenderer
{
	public static string Render(ReportProjectInfo info, IList<(string id, string title, string html)> sections)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<div class=\"cover-page\">");
		StringBuilder stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		if (!string.IsNullOrEmpty(info.LogoPath) && File.Exists(info.LogoPath))
		{
			try
			{
				string text = Path.GetExtension(info.LogoPath).ToLower().TrimStart('.');
				string value = ((!(text == "jpg") && !(text == "jpeg")) ? "image/png" : "image/jpeg");
				string value2 = Convert.ToBase64String(File.ReadAllBytes(info.LogoPath));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(90, 2, stringBuilder2);
				handler.AppendLiteral("<div style=\"margin-bottom: 20px;\"><img class=\"logo\" src=\"data:");
				handler.AppendFormatted(value);
				handler.AppendLiteral(";base64,");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("\" alt=\"Logo\"/></div>");
				stringBuilder3.AppendLine(ref handler);
			}
			catch
			{
			}
		}
		stringBuilder.AppendLine(ReportHtmlHelper.H6QmrsJXgka());
		stringBuilder.AppendLine("<div class=\"cover-subtitle\" style=\"margin-top: 20px; font-weight: bold; font-size: 13pt;\">THUYẾT MINH KẾT CẤU</div>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
		handler.AppendLiteral("<div class=\"cover-title\">");
		handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(info.TenCongTrinh));
		handler.AppendLiteral("</div>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine(ReportHtmlHelper.H6QmrsJXgka());
		stringBuilder.AppendLine("<table class=\"cover-meta\" style=\"width: 60%; margin: 20px auto; border: none;\">");
		if (!string.IsNullOrWhiteSpace(info.DiaDiem))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(156, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td style=\"border: none; text-align: right; width: 40%;\"><b>Địa điểm:</b></td><td style=\"border: none; text-align: left; padding-left: 12px;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(info.DiaDiem));
			handler.AppendLiteral("</td></tr>");
			stringBuilder5.AppendLine(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(info.ChuDauTu))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(146, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td style=\"border: none; text-align: right;\"><b>Chủ đầu tư:</b></td><td style=\"border: none; text-align: left; padding-left: 12px;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(info.ChuDauTu));
			handler.AppendLiteral("</td></tr>");
			stringBuilder6.AppendLine(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(info.DonViThietKe))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(151, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td style=\"border: none; text-align: right;\"><b>Đơn vị thiết kế:</b></td><td style=\"border: none; text-align: left; padding-left: 12px;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(info.DonViThietKe));
			handler.AppendLiteral("</td></tr>");
			stringBuilder7.AppendLine(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(info.NguoiLap))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(145, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td style=\"border: none; text-align: right;\"><b>Người lập:</b></td><td style=\"border: none; text-align: left; padding-left: 12px;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(info.NguoiLap));
			handler.AppendLiteral("</td></tr>");
			stringBuilder8.AppendLine(ref handler);
		}
		if (!string.IsNullOrWhiteSpace(info.NguoiKiemTra))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(150, 1, stringBuilder2);
			handler.AppendLiteral("<tr><td style=\"border: none; text-align: right;\"><b>Người kiểm tra:</b></td><td style=\"border: none; text-align: left; padding-left: 12px;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(info.NguoiKiemTra));
			handler.AppendLiteral("</td></tr>");
			stringBuilder9.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</table>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 3, stringBuilder2);
		handler.AppendLiteral("<div class=\"cover-date\"><i>Ngày ");
		handler.AppendFormatted(info.NgayThang, "dd");
		handler.AppendLiteral(" tháng ");
		handler.AppendFormatted(info.NgayThang, "MM");
		handler.AppendLiteral(" năm ");
		handler.AppendFormatted(info.NgayThang, "yyyy");
		handler.AppendLiteral("</i></div>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder.AppendLine("</div>");
		if ((sections != null && sections.Count > 0) || info.UseCustomTOC)
		{
			stringBuilder.AppendLine(ReportHtmlHelper.RUBm6tHX05d("toc"));
			stringBuilder.AppendLine("<h2>MỤC LỤC</h2>");
			stringBuilder.AppendLine("<div style=\"margin-top: 16px;\">");
			if (!info.UseCustomTOC || info.CustomTOC == null)
			{
				if (sections != null)
				{
					foreach (Match item in Regex.Matches(string.Join("\n", sections.Select(((string id, string title, string html) s) => s.html)), "<(h[23])[^>]*>(.*?)</\\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline))
					{
						string text2 = item.Groups[1].Value.ToLower();
						string text3 = Regex.Replace(item.Groups[2].Value, "<.*?>", string.Empty);
						text3 = text3.Replace("&nbsp;", " ").Trim();
						text3 = WebUtility.HtmlDecode(text3);
						if (!string.IsNullOrWhiteSpace(text3) && (!(text2 == "h2") || Regex.IsMatch(text3, "^(phần|phụ lục)\\s+", RegexOptions.IgnoreCase)) && (!(text2 == "h3") || Regex.IsMatch(text3, "^\\s*\\d+(\\.\\d+|/)")))
						{
							string value3 = ((!(text2 == "h3")) ? "margin-top: 8px;" : "margin-left: 30px;");
							string value4 = ((!(text2 == "h3")) ? "bold" : "normal");
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder11 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
							handler.AppendLiteral("<div class=\"toc-line\" style=\"");
							handler.AppendFormatted(value3);
							handler.AppendLiteral("\">");
							stringBuilder11.AppendLine(ref handler);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder12 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
							handler.AppendLiteral("  <span style=\"font-weight: ");
							handler.AppendFormatted(value4);
							handler.AppendLiteral(";\">");
							handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text3));
							handler.AppendLiteral("</span>");
							stringBuilder12.AppendLine(ref handler);
							stringBuilder.AppendLine("  <span class=\"toc-dots\"></span>");
							stringBuilder.AppendLine("  <span class=\"toc-page\">---</span>");
							stringBuilder.AppendLine("</div>");
						}
					}
				}
			}
			else
			{
				foreach (TableOfContentsEntry item2 in info.CustomTOC)
				{
					if (!string.IsNullOrWhiteSpace(item2.Title))
					{
						string value5 = ((!item2.Level.Equals("H3", StringComparison.OrdinalIgnoreCase)) ? "margin-top: 8px;" : "margin-left: 30px;");
						string value6 = ((!item2.Level.Equals("H3", StringComparison.OrdinalIgnoreCase)) ? "bold" : "normal");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder13 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
						handler.AppendLiteral("<div class=\"toc-line\" style=\"");
						handler.AppendFormatted(value5);
						handler.AppendLiteral("\">");
						stringBuilder13.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder14 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2);
						handler.AppendLiteral("  <span style=\"font-weight: ");
						handler.AppendFormatted(value6);
						handler.AppendLiteral(";\">");
						handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item2.Title));
						handler.AppendLiteral("</span>");
						stringBuilder14.AppendLine(ref handler);
						stringBuilder.AppendLine("  <span class=\"toc-dots\"></span>");
						stringBuilder.AppendLine("  <span class=\"toc-page\">---</span>");
						stringBuilder.AppendLine("</div>");
					}
				}
			}
			stringBuilder.AppendLine("</div>");
		}
		return stringBuilder.ToString();
	}
}
