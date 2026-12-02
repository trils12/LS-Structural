using System;
using System.IO;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public static class AnalyticalStairsLogger
{
	private static readonly string LogFilePath;

	private static object DLMUWP6fJGD4lpmS0HAo;

	public static void jrljR8bpVW0()
	{
		try
		{
			if (File.Exists(LogFilePath))
			{
				File.Delete(LogFilePath);
			}
		}
		catch
		{
		}
	}

	public static void VZ8jR5rb52S(string string_0)
	{
		try
		{
			string value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
			string contents = $"[{value}] {string_0}{Environment.NewLine}";
			File.AppendAllText(LogFilePath, contents);
		}
		catch
		{
		}
	}

	public static void vTpjRue2sOg(string string_0, Exception exception_0)
	{
		try
		{
			string value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
			string contents = $"[{value}] ERROR - {string_0}: {exception_0.Message}{Environment.NewLine}{exception_0.StackTrace}{Environment.NewLine}";
			File.AppendAllText(LogFilePath, contents);
		}
		catch
		{
		}
	}

	static AnalyticalStairsLogger()
	{
		LogFilePath = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), "AnalyticalStairs_Log.txt");
	}

	internal static bool Cjvh8N6fDR5vQHeECTab()
	{
		return DLMUWP6fJGD4lpmS0HAo == null;
	}
}
