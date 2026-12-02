using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public static class HtFemLogger
{
	private static readonly object TwCNOUBbsWI;

	private static bool T3fNOLoaxyQ;

	[CompilerGenerated]
	private static readonly string U47NOCmUymU;

	internal static object M4nFo76YA0vB0YOUSRK4;

	public static string LogDirectory
	{
		[CompilerGenerated]
		get
		{
			return U47NOCmUymU;
		}
	}

	public static string CurrentLogFile => Path.Combine(U47NOCmUymU, $"HtFem_{DateTime.Now:yyyyMMdd}.log");

	public static void Info(string message)
	{
		JrxNOsamrTW("INFO ", message, null);
	}

	public static void Warn(string message, Exception? ex = null)
	{
		JrxNOsamrTW("WARN ", message, ex);
	}

	public static void Error(string message, Exception? ex = null)
	{
		JrxNOsamrTW("ERROR", message, ex);
	}

	private static void JrxNOsamrTW(string string_1, string string_2, Exception? ex)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append(" [").Append(string_1)
				.Append("] ")
				.Append("[T")
				.Append(Thread.CurrentThread.ManagedThreadId)
				.Append("] ")
				.AppendLine(string_2);
			if (ex != null)
			{
				stringBuilder.AppendLine(ex.ToString());
			}
			lock (TwCNOUBbsWI)
			{
				Directory.CreateDirectory(U47NOCmUymU);
				if (!T3fNOLoaxyQ)
				{
					T3fNOLoaxyQ = true;
					rMXNOHxX2p9();
				}
				File.AppendAllText(CurrentLogFile, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}

	private static void rMXNOHxX2p9()
	{
		try
		{
			DateTime GNkGBi7fnBP = DateTime.Now.AddDays(-14.0);
			foreach (FileInfo item in from f in new DirectoryInfo(U47NOCmUymU).GetFiles("HtFem_*.log")
				where f.LastWriteTime < GNkGBi7fnBP
				select f)
			{
				item.Delete();
			}
		}
		catch
		{
		}
	}

	static HtFemLogger()
	{
		TwCNOUBbsWI = new object();
		U47NOCmUymU = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs");
	}

	internal static bool ryATHu6YFMbi3dh1noSg()
	{
		return M4nFo76YA0vB0YOUSRK4 == null;
	}
}
