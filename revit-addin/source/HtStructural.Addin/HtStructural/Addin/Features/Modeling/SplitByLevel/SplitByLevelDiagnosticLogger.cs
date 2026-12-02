using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Windows.Threading;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

internal static class SplitByLevelDiagnosticLogger
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static EventHandler<FirstChanceExceptionEventArgs> IsXJB5gcIP9;

		public static UnhandledExceptionEventHandler vpVJBuEJD9y;

		public static DispatcherUnhandledExceptionEventHandler iVSJB15eBnf;
	}

	private static readonly object NAUlDZypNCI;

	private static bool QXGlDP6p5ou;

	private static bool vrilDR8t5MC;

	private static DispatcherTimer? qXQlDJcO8h4;

	internal static object wFKhIkQhkObsj3d5ZCTO;

	internal static string LogPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs", "SplitByLevel_diag.log");

	internal static void lodlDmEikAl()
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		lock (NAUlDZypNCI)
		{
			if (!QXGlDP6p5ou)
			{
				QXGlDP6p5ou = true;
				AppDomain.CurrentDomain.FirstChanceException += yP7lDjItCOX;
				AppDomain.CurrentDomain.UnhandledException += SKDlDNpYuWi;
				Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
				DispatcherUnhandledExceptionEventHandler val = _003C_003EO.iVSJB15eBnf;
				if (val == null)
				{
					DispatcherUnhandledExceptionEventHandler val2 = xkAlDcSXXDP;
					_003C_003EO.iVSJB15eBnf = val2;
					val = val2;
				}
				currentDispatcher.UnhandledException += val;
				qXQlDJcO8h4 = new DispatcherTimer((DispatcherPriority)4, currentDispatcher)
				{
					Interval = TimeSpan.FromSeconds(30.0)
				};
				qXQlDJcO8h4.Tick += (object? sender, EventArgs e) =>
				{
					DispatcherTimer? val5 = qXQlDJcO8h4;
					if (val5 != null)
					{
						val5.Stop();
					}
					vrilDR8t5MC = false;
					sIflD3Pcyx1("INFO", "Het thoi gian theo doi first-chance.");
				};
			}
			vrilDR8t5MC = true;
			DispatcherTimer? val3 = qXQlDJcO8h4;
			if (val3 != null)
			{
				val3.Stop();
			}
			DispatcherTimer? val4 = qXQlDJcO8h4;
			if (val4 != null)
			{
				val4.Start();
			}
			sIflD3Pcyx1("INFO", "=== Mo lenh Chia Cot/Vach Theo Tang ===");
		}
	}

	private static void yP7lDjItCOX(object? sender, FirstChanceExceptionEventArgs e)
	{
		if (vrilDR8t5MC && e.Exception != null)
		{
			string text;
			try
			{
				text = e.Exception.ToString();
			}
			catch
			{
				return;
			}
			if (text.IndexOf("HtStructural", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				sIflD3Pcyx1("FIRST-CHANCE", text);
			}
		}
	}

	private static void SKDlDNpYuWi(object? sender, UnhandledExceptionEventArgs e)
	{
		Exception obj = e.ExceptionObject as Exception;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.ToString();
			if (obj2 != null)
			{
				goto IL_0029;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "<khong ro>";
		goto IL_0029;
		IL_0029:
		sIflD3Pcyx1("UNHANDLED (app domain)", (string)obj2);
	}

	private static void xkAlDcSXXDP(object? sender, DispatcherUnhandledExceptionEventArgs e)
	{
		string text;
		try
		{
			Exception exception = e.Exception;
			object obj;
			if (exception != null)
			{
				obj = exception.ToString();
				if (obj != null)
				{
					goto IL_001f;
				}
			}
			else
			{
				obj = null;
			}
			obj = "<khong ro>";
			goto IL_001f;
			IL_001f:
			text = (string)obj;
		}
		catch
		{
			return;
		}
		if (text.IndexOf("HtStructural", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			sIflD3Pcyx1("DISPATCHER UNHANDLED", text);
			e.Handled = true;
		}
	}

	internal static void BrBlDTbJ0pK(string string_0, object object_2)
	{
		object obj;
		if (object_2 != null)
		{
			obj = object_2.ToString();
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = null;
		}
		obj = "<null>";
		goto IL_0019;
		IL_0019:
		sIflD3Pcyx1(string_0, (string)obj);
	}

	internal static void sIflD3Pcyx1(string string_0, string string_1)
	{
		try
		{
			string logPath = LogPath;
			string directoryName = Path.GetDirectoryName(logPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 2, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(DateTime.Now, "HH:mm:ss.fff");
			handler.AppendLiteral("] [");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("]");
			stringBuilder2.AppendLine(ref handler);
			stringBuilder.AppendLine(string_1);
			stringBuilder.AppendLine(new string('-', 78));
			File.AppendAllText(logPath, stringBuilder.ToString(), Encoding.UTF8);
		}
		catch
		{
		}
	}

	static SplitByLevelDiagnosticLogger()
	{
		NAUlDZypNCI = new object();
	}

	internal static bool UWVpwTQhAsJ4g1QVJofE()
	{
		return wFKhIkQhkObsj3d5ZCTO == null;
	}
}
