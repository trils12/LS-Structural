using System;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

internal static class SubcategoryPainterLogger
{
	private static readonly object Pq5LhTHC7lv;

	private static string AewLh3fsCcB;

	private static object Ev8n7iwWiv2Eyix4i0Pp;

	internal static string FilePath
	{
		get
		{
			if (AewLh3fsCcB == null)
			{
				lock (Pq5LhTHC7lv)
				{
					if (AewLh3fsCcB == null)
					{
						try
						{
							string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs");
							Directory.CreateDirectory(text);
							AewLh3fsCcB = Path.Combine(text, "SubcategoryPainter_" + DateTime.Now.ToString("yyyyMMdd") + ".log");
						}
						catch
						{
							AewLh3fsCcB = string.Empty;
						}
					}
				}
				return AewLh3fsCcB;
			}
			return AewLh3fsCcB;
		}
	}

	internal static void Section(string title)
	{
		JBELhcSZLZo(Environment.NewLine + "===== " + title + " =====");
	}

	internal static void Log(string message)
	{
		JBELhcSZLZo("  " + message);
	}

	internal static void Error(object message, Exception ex = null)
	{
		JBELhcSZLZo("  [ERROR] " + (string?)message + ((ex == null) ? string.Empty : (" :: " + ex)));
	}

	private static void JBELhcSZLZo(string string_1)
	{
		string filePath = FilePath;
		if (string.IsNullOrEmpty(filePath))
		{
			return;
		}
		try
		{
			lock (Pq5LhTHC7lv)
			{
				File.AppendAllText(filePath, DateTime.Now.ToString("HH:mm:ss.fff") + "  " + string_1 + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}

	static SubcategoryPainterLogger()
	{
		Pq5LhTHC7lv = new object();
	}

	internal static bool BDTYFZwWeyQDtLqVgXTQ()
	{
		return Ev8n7iwWiv2Eyix4i0Pp == null;
	}
}
