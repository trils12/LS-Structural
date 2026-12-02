using System;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class ReportHtmlHelper
{
	private static object kLRHRC6vjSbKTkVeawYn;

	public static string UvGm6Y7Xk41(ReportProjectInfo reportProjectInfo_0 = null)
	{
		double value = reportProjectInfo_0?.MarginTop ?? 20.0;
		double value2 = reportProjectInfo_0?.MarginBottom ?? 20.0;
		double value3 = reportProjectInfo_0?.MarginLeft ?? 20.0;
		double value4 = reportProjectInfo_0?.MarginRight ?? 0.0;
		return $"\r\n@page {{ size: A4 portrait; margin: {Math.Round(value, 1)}mm {Math.Round(value4, 1)}mm {Math.Round(value2, 1)}mm {Math.Round(value3, 1)}mm; }}\r\n@page landscape_page {{ size: A4 landscape; margin: {Math.Round(value, 1)}mm {Math.Round(value4, 1)}mm {Math.Round(value2, 1)}mm {Math.Round(value3, 1)}mm; }}\r\n.landscape-section {{ page: landscape_page; width: 100%; }}\r\n" + "\r\nbody {\r\n    font-family: 'Times New Roman', Times, serif;\r\n    font-size: 12pt;\r\n    color: #000;\r\n    line-height: 1.5;\r\n}\r\nh1 { font-size: 16pt; text-align: center; font-weight: bold; margin: 0 0 6px 0; text-transform: uppercase; }\r\nh2 { font-size: 14pt; font-weight: bold; margin: 16px 0 6px 0; text-transform: uppercase; border-bottom: 1px solid #000; padding-bottom: 3px; }\r\nh3 { font-size: 13pt; font-weight: bold; margin: 12px 0 4px 0; }\r\nh4 { font-size: 12pt; font-weight: bold; margin: 8px 0 4px 0; }\r\np  { margin: 4px 0 8px 0; text-align: justify; }\r\n.p6-table { width: 100%; border-collapse: collapse; margin-bottom: 12px; font-size: 11pt; }\r\n.p6-table th, .p6-table td { border: 1px solid #333; padding: 5px 8px; text-align: center; vertical-align: middle; }\r\n.p6-table th { background-color: #d9d9d9; font-weight: bold; }\r\n.p6-table td.left { text-align: left; }\r\n.p6-table td.right { text-align: right; }\r\n.page-break { page-break-before: always; }\r\n.cover-page { text-align: center; padding-top: 80mm; }\r\n.cover-title { font-size: 20pt; font-weight: bold; text-transform: uppercase; margin-bottom: 20px; line-height: 1.4; }\r\n.cover-subtitle { font-size: 14pt; color: #333; margin-bottom: 10px; }\r\n.cover-meta { font-size: 12pt; margin: 4px 0; }\r\n.cover-date { font-size: 12pt; margin-top: 30px; }\r\n.section-num { color: #1a1a8c; }\r\n.formula { font-family: 'Courier New', monospace; font-size: 11pt; background: #f5f5f5; border: 1px solid #ccc; padding: 6px 10px; margin: 8px 0; }\r\n.note { font-style: italic; font-size: 11pt; color: #555; margin: 4px 0; }\r\n.result-ok  { color: #006600; font-weight: bold; }\r\n.result-ng  { color: #cc0000; font-weight: bold; }\r\n.toc-line   { display: flex; justify-content: space-between; margin: 3px 0; }\r\n.toc-dots   { flex: 1; border-bottom: 1px dotted #666; margin: 0 4px 4px 4px; }\r\n.toc-page   { font-weight: bold; }\r\n.highlight-box { border: 1px solid #aaa; background: #f9f9f9; padding: 8px 12px; margin: 8px 0; }\r\nimg.logo    { max-height: 80px; max-width: 200px; }\r\n";
	}

	public static string aPAm6dRReWf(string string_0, string string_1, ReportProjectInfo reportProjectInfo_0 = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html><html><head>");
		stringBuilder.AppendLine("<meta charset=\"UTF-8\">");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
		handler.AppendLiteral("<title>");
		handler.AppendFormatted(VtCm6pDU8Db(string_0));
		handler.AppendLiteral("</title>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder.AppendLine("<style>");
		stringBuilder.AppendLine(UvGm6Y7Xk41(reportProjectInfo_0));
		stringBuilder.AppendLine("</style>");
		stringBuilder.AppendLine("</head><body>");
		stringBuilder.AppendLine(string_1);
		stringBuilder.AppendLine("</body></html>");
		return stringBuilder.ToString();
	}

	public static string VtCm6pDU8Db(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return string_0.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
				.Replace("\"", "&quot;")
				.Replace("'", "&#39;");
		}
		return "";
	}

	public static string RUBm6tHX05d(string string_0 = "")
	{
		return "<div class=\"page-break\" id=\"" + string_0 + "\"></div>";
	}

	public static string H2(string num, string title)
	{
		string text = (string.IsNullOrWhiteSpace(num) ? "" : ("<span class=\"section-num\">" + VtCm6pDU8Db(num) + ":</span>&nbsp;"));
		return "<h2>" + text + VtCm6pDU8Db(title) + "</h2>";
	}

	public static string cbPm6zP5fu8(string string_0, string string_1, string string_2 = "")
	{
		string value = ((!string.IsNullOrEmpty(string_2)) ? ("<td>" + VtCm6pDU8Db(string_2) + "</td>") : "");
		return $"<tr><td class=\"left\">{VtCm6pDU8Db(string_0)}</td><td>{VtCm6pDU8Db(string_1)}</td>{value}</tr>";
	}

	public static string cH5mrVfV7kM(params string[] headers)
	{
		StringBuilder stringBuilder = new StringBuilder("<tr>");
		foreach (string string_ in headers)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("<th>");
			handler.AppendFormatted(VtCm6pDU8Db(string_));
			handler.AppendLiteral("</th>");
			stringBuilder2.Append(ref handler);
		}
		stringBuilder.Append("</tr>");
		return stringBuilder.ToString();
	}

	public static string RoPmrnbkN83(double double_0, int int_0 = 2)
	{
		return double_0.ToString("N" + int_0);
	}

	public static string H6QmrsJXgka()
	{
		return "<div style=\"border-top: 3px solid #1a1a8c; border-bottom: 1px solid #1a1a8c; height: 8px; margin: 16px 0;\"></div>";
	}

	internal static bool akeT7H6vNjpdpEFBWk4M()
	{
		return kLRHRC6vjSbKTkVeawYn == null;
	}
}
