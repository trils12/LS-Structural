#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class LogHelper
{
	private static readonly object xLAndUj9Axg;

	private static StreamWriter? WZRndLPkY9l;

	private static string? OydndCfGRv9;

	private static bool ViRndiY6O2v;

	internal static object WOvfTnwVSHKy2JT6X2Fn;

	public static bool IsEnabled => ViRndiY6O2v;

	static LogHelper()
	{
		xLAndUj9Axg = new object();
		try
		{
			if (LGnnYpqKda2())
			{
				Initialize();
			}
		}
		catch
		{
			ViRndiY6O2v = false;
		}
	}

	private static bool LGnnYpqKda2()
	{
		try
		{
			if (Environment.GetEnvironmentVariable("HTSTRUCTURAL_LOG") == "1")
			{
				return true;
			}
			return File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "enable-log.txt"));
		}
		catch
		{
			return false;
		}
	}

	public static void Initialize(string? logDirectory = null, string? logFileName = null)
	{
		lock (xLAndUj9Axg)
		{
			if (WZRndLPkY9l != null)
			{
				return;
			}
			try
			{
				if (logDirectory == null)
				{
					logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs");
				}
				Directory.CreateDirectory(logDirectory);
				if (logFileName == null)
				{
					logFileName = $"HtStructural_{DateTime.Now:yyyyMMdd_HHmmss}.log";
				}
				OydndCfGRv9 = Path.Combine(logDirectory, logFileName);
				WZRndLPkY9l = new StreamWriter(OydndCfGRv9, append: true, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
				{
					AutoFlush = true
				};
				ViRndiY6O2v = true;
				WZRndLPkY9l.WriteLine($"=== HT-Structural log started {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
			}
			catch
			{
				WZRndLPkY9l = null;
				ViRndiY6O2v = false;
			}
		}
	}

	public static void yrXnYtfXAUh(bool bool_1)
	{
		if (!bool_1)
		{
			Close();
		}
		else
		{
			Initialize();
		}
	}

	public static void Log(string message)
	{
		if (ViRndiY6O2v)
		{
			TuEndnJZcEa(message);
		}
	}

	public static void dJPnYzDI6v1(string string_1, Exception? ex = null)
	{
		try
		{
			System.Diagnostics.Trace.WriteLine("[ERROR] " + string_1 + ": " + ex?.Message);
		}
		catch
		{
		}
		if (ViRndiY6O2v)
		{
			TuEndnJZcEa($"[ERROR] {string_1}: {ex}");
		}
	}

	public static void WjZndVAcK3k(string string_1)
	{
		if (ViRndiY6O2v)
		{
			TuEndnJZcEa("[WARN] " + string_1);
		}
	}

	public static void Trace(string message)
	{
		if (ViRndiY6O2v)
		{
			TuEndnJZcEa("[TRACE] " + message);
		}
	}

	private static void TuEndnJZcEa(string string_1)
	{
		try
		{
			lock (xLAndUj9Axg)
			{
				if (WZRndLPkY9l != null)
				{
					WZRndLPkY9l.WriteLine($"{DateTime.Now:HH:mm:ss.fff}  {string_1}");
				}
			}
		}
		catch
		{
		}
	}

	public static void fNHndsZyglE()
	{
		try
		{
			lock (xLAndUj9Axg)
			{
				WZRndLPkY9l?.Flush();
			}
		}
		catch
		{
		}
	}

	public static void Close()
	{
		try
		{
			lock (xLAndUj9Axg)
			{
				if (WZRndLPkY9l != null)
				{
					WZRndLPkY9l.WriteLine($"=== HT-Structural log closed {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
					WZRndLPkY9l.Flush();
					WZRndLPkY9l.Dispose();
					WZRndLPkY9l = null;
				}
				ViRndiY6O2v = false;
			}
		}
		catch
		{
		}
	}

	public static string? SFNndHM4qyH()
	{
		return OydndCfGRv9;
	}

	internal static bool WPBvkQwVWDoUnKFREFPI()
	{
		return WOvfTnwVSHKy2JT6X2Fn == null;
	}
}
