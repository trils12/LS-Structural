using System;
using System.IO;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public static class CadLinkExportFileHelper
{
	private static readonly string Bmxc08YSJD5;

	internal static object PeEIjwrnOerMCcHtODC1;

	public static string KQ7c0ScW5Bi(string string_1)
	{
		if (!Directory.Exists(Bmxc08YSJD5))
		{
			Directory.CreateDirectory(Bmxc08YSJD5);
		}
		string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		string text2 = Path.GetFileNameWithoutExtension(string_1);
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "CadLink";
		}
		string path = text2 + "_" + text + ".dwg";
		return Path.Combine(Bmxc08YSJD5, path);
	}

	public static void Pboc0WXZcMG(int int_0 = 7)
	{
		try
		{
			if (!Directory.Exists(Bmxc08YSJD5))
			{
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Bmxc08YSJD5);
			DateTime dateTime = DateTime.Now.AddDays(-int_0);
			FileInfo[] files = directoryInfo.GetFiles("*.dwg");
			foreach (FileInfo fileInfo in files)
			{
				if (fileInfo.LastWriteTime < dateTime)
				{
					try
					{
						fileInfo.Delete();
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	static CadLinkExportFileHelper()
	{
		Bmxc08YSJD5 = Path.Combine(Path.GetTempPath(), "HtStructural", "CadLink");
	}

	internal static bool lvZyPMrnqhgXf1EWpaaD()
	{
		return PeEIjwrnOerMCcHtODC1 == null;
	}
}
