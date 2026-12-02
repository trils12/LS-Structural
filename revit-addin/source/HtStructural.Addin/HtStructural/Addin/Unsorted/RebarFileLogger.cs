using System;
using System.IO;

namespace HtStructural.Addin.Unsorted;

public static class RebarFileLogger
{
	private static string FhEsPNbgWge;

	internal static object o3wCJIwi4UBrdXINSL4U;

	public static void Info(string message)
	{
		try
		{
			File.AppendAllText(FhEsPNbgWge, $"{DateTime.Now:HH:mm:ss} [INFO] {message}\n");
		}
		catch
		{
		}
	}

	public static void Error(string message, Exception ex = null)
	{
		try
		{
			string value = ((ex != null) ? (" | Ex: " + ex.Message + "\n" + ex.StackTrace) : "");
			File.AppendAllText(FhEsPNbgWge, $"{DateTime.Now:HH:mm:ss} [ERROR] {message}{value}\n");
		}
		catch
		{
		}
	}

	static RebarFileLogger()
	{
		FhEsPNbgWge = "c:\\Temp\\HtRebarLog.txt";
	}

	internal static bool FF2cx5wio7fY9vjUgWD8()
	{
		return o3wCJIwi4UBrdXINSL4U == null;
	}
}
