using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

internal static class FoundationPerfLogger
{
	private sealed class Scope : IDisposable
	{
		private readonly string BK836b0ABu3;

		private readonly Stopwatch md936vp6P3P = Stopwatch.StartNew();

		internal static object QoA9uLroPQdk3q9r8XFp;

		public Scope(string string_1)
		{
			BK836b0ABu3 = string_1;
		}

		public void Dispose()
		{
			md936vp6P3P.Stop();
			JansXdhO4aq($"[{l6ysXp9uaK8.ElapsedMilliseconds,7} ms] {BK836b0ABu3}: {md936vp6P3P.ElapsedMilliseconds} ms");
		}

		internal static bool O12hx9roRb6ie0SOJ35X()
		{
			return QoA9uLroPQdk3q9r8XFp == null;
		}
	}

	private static readonly Stopwatch l6ysXp9uaK8;

	private static readonly object J1fsXtrpVpT;

	private static object tpmJdvwM67jhqDPxBXke;

	public static string LogPath => Path.Combine(Path.GetTempPath(), "HtFoundationPerf.log");

	public static void oSssXAIrF8Y(string string_0)
	{
		l6ysXp9uaK8.Restart();
		JansXdhO4aq($"===== {DateTime.Now:yyyy-MM-dd HH:mm:ss} {string_0} =====");
	}

	public static void Mark(string step)
	{
		JansXdhO4aq($"[{l6ysXp9uaK8.ElapsedMilliseconds,7} ms] {step}");
	}

	public static void qRPsXF3AfTO(string string_0)
	{
		if (l6ysXp9uaK8.IsRunning && l6ysXp9uaK8.ElapsedMilliseconds < 10000L)
		{
			Mark(string_0);
		}
	}

	public static IDisposable ScxsXYUd3JT(string string_0)
	{
		return new Scope(string_0);
	}

	private static void JansXdhO4aq(string string_0)
	{
		try
		{
			lock (J1fsXtrpVpT)
			{
				File.AppendAllText(LogPath, string_0 + Environment.NewLine, Encoding.UTF8);
			}
		}
		catch
		{
		}
	}

	static FoundationPerfLogger()
	{
		l6ysXp9uaK8 = new Stopwatch();
		J1fsXtrpVpT = new object();
	}

	internal static bool XHywrSwMrPj44Pfq6qQN()
	{
		return tpmJdvwM67jhqDPxBXke == null;
	}
}
