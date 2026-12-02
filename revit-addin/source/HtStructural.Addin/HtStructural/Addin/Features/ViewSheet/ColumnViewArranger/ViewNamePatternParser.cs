using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public static class ViewNamePatternParser
{
	internal static object vTkoLSwrsLf3llU9FLRU;

	public static bool TrbUprvWbQa(string string_0, string string_1, out ViewNameMatch viewNameMatch_0)
	{
		viewNameMatch_0 = null;
		if (string.IsNullOrWhiteSpace(string_0) || string.IsNullOrWhiteSpace(string_1))
		{
			return false;
		}
		foreach (string item in tLMUp2KtcLd(string_1))
		{
			Match match;
			try
			{
				match = Lo2Upfq28rb(item).Match(string_0.Trim());
			}
			catch (ArgumentException)
			{
				continue;
			}
			if (match.Success && match.Groups["Column"].Success)
			{
				string text = JPjUpy3oe7i(match.Groups["Column"].Value);
				if (!string.IsNullOrWhiteSpace(text))
				{
					viewNameMatch_0 = new ViewNameMatch
					{
						ColumnCode = text,
						Level = ((!match.Groups["Level"].Success) ? string.Empty : match.Groups["Level"].Value.Trim()),
						Pattern = item
					};
					return true;
				}
			}
		}
		return false;
	}

	public static string E1mUpXwbtqg(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			return Regex.Replace(string_0.Trim(), "\\s+", " ").ToUpperInvariant();
		}
		return string.Empty;
	}

	public static string bKjUp0FLVMJ(string string_0)
	{
		return Regex.Replace(E1mUpXwbtqg(string_0), "(?<=[\\p{L}\\p{N}])[\\s_.-]+(?=[\\p{L}\\p{N}])", string.Empty);
	}

	private static IEnumerable<string> tLMUp2KtcLd(string string_0)
	{
		return string_0.Replace("\r", string.Empty).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
	}

	private static Regex Lo2Upfq28rb(string string_0)
	{
		string text = string_0.Trim();
		if (text.IndexOf("{Column}", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			StringBuilder stringBuilder = new StringBuilder("^\\s*");
			int num = 0;
			foreach (Match item in new Regex("\\{(Column|Level|Any)\\}", RegexOptions.IgnoreCase).Matches(text))
			{
				goQUpIUYfQk(stringBuilder, text.Substring(num, item.Index - num));
				string value = item.Groups[1].Value;
				if (value.Equals("Column", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("(?<Column>.+?)");
				}
				else if (value.Equals("Level", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("(?<Level>.+?)");
				}
				else
				{
					stringBuilder.Append(".+?");
				}
				num = item.Index + item.Length;
			}
			goQUpIUYfQk(stringBuilder, text.Substring(num));
			stringBuilder.Append("\\s*$");
			return new Regex(stringBuilder.ToString(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}
		throw new ArgumentException("Mau ten phai co token {Column}.");
	}

	private static void goQUpIUYfQk(StringBuilder stringBuilder_0, string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < string_0.Length; i++)
		{
			char c = string_0[i];
			if (char.IsWhiteSpace(c))
			{
				if (!flag)
				{
					stringBuilder_0.Append("\\s+");
				}
				flag = true;
			}
			else
			{
				flag = false;
				stringBuilder_0.Append(Regex.Escape(c.ToString()));
			}
		}
	}

	private static string JPjUpy3oe7i(string string_0)
	{
		return Regex.Replace(Regex.Replace((string_0 != null) ? string_0.Trim() : string.Empty, "\\s*\\(\\s*(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*\\)\\s*$", string.Empty, RegexOptions.IgnoreCase), "\\s+(đoạn|doan)\\s+\\d+([-/\\s]+\\d+)?\\s*$", string.Empty, RegexOptions.IgnoreCase).Trim();
	}

	internal static bool HTE3F9wrHM9DxcAFXWFl()
	{
		return vTkoLSwrsLf3llU9FLRU == null;
	}
}
