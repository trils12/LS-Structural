using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiChatMessage
{
	[CompilerGenerated]
	private string qAjL1UHNwIO = "user";

	[CompilerGenerated]
	private string CopL1LW3GH8 = string.Empty;

	[CompilerGenerated]
	private string? R7TL1CejLU3;

	[CompilerGenerated]
	private List<string>? ldyL1ifrrMD;

	[CompilerGenerated]
	private List<AiToolCall>? voUL1eyR78n;

	[CompilerGenerated]
	private string? sYLL1lSMB0A;

	[CompilerGenerated]
	private string? EwRL1Mehl65;

	[CompilerGenerated]
	private string? ybIL19gVFd2;

	private static object? m5dPj6w19l8caWrEN5db;

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return qAjL1UHNwIO;
		}
		[CompilerGenerated]
		set
		{
			qAjL1UHNwIO = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return CopL1LW3GH8;
		}
		[CompilerGenerated]
		set
		{
			CopL1LW3GH8 = value;
		}
	}

	public string? ImageBase64
	{
		[CompilerGenerated]
		get
		{
			return R7TL1CejLU3;
		}
		[CompilerGenerated]
		set
		{
			R7TL1CejLU3 = value;
		}
	}

	public List<string>? ImagesBase64
	{
		[CompilerGenerated]
		get
		{
			return ldyL1ifrrMD;
		}
		[CompilerGenerated]
		set
		{
			ldyL1ifrrMD = value;
		}
	}

	public List<AiToolCall>? ToolCalls
	{
		[CompilerGenerated]
		get
		{
			return voUL1eyR78n;
		}
		[CompilerGenerated]
		set
		{
			voUL1eyR78n = value;
		}
	}

	public string? ToolCallId
	{
		[CompilerGenerated]
		get
		{
			return sYLL1lSMB0A;
		}
		[CompilerGenerated]
		set
		{
			sYLL1lSMB0A = value;
		}
	}

	public string? ToolName
	{
		[CompilerGenerated]
		get
		{
			return EwRL1Mehl65;
		}
		[CompilerGenerated]
		set
		{
			EwRL1Mehl65 = value;
		}
	}

	public string? ReasoningContent
	{
		[CompilerGenerated]
		get
		{
			return ybIL19gVFd2;
		}
		[CompilerGenerated]
		set
		{
			ybIL19gVFd2 = value;
		}
	}

	public List<string> qpxL1sPs8bs()
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		if (ImagesBase64 != null)
		{
			for (int i = 0; i < ImagesBase64.Count; i++)
			{
				string text = u5cL1HSHWbo(ImagesBase64[i]);
				if (!string.IsNullOrEmpty(text) && hashSet.Add(text))
				{
					list.Add(text);
				}
			}
		}
		string text2 = u5cL1HSHWbo(ImageBase64);
		if (!string.IsNullOrEmpty(text2) && hashSet.Add(text2))
		{
			list.Add(text2);
		}
		return list;
	}

	private static string u5cL1HSHWbo(string? raw)
	{
		if (!string.IsNullOrWhiteSpace(raw))
		{
			string text = raw.Trim();
			int num = text.IndexOf(',');
			if (num > 0 && text.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(num + 1).Trim();
			}
			return text;
		}
		return string.Empty;
	}

	internal static bool rVpkyew1xrkCdBEy1nbD()
	{
		return m5dPj6w19l8caWrEN5db == null;
	}
}
