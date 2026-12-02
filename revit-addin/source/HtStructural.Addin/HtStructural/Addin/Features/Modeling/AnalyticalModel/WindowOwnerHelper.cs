using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class WindowOwnerHelper
{
	private static bool r9YnpTx0GGE;

	private static readonly object q8Xnp3EIqVr;

	private static object vWnTSBwn0YdyXWxsMyEJ;

	public static void A2KnpjAn2gy()
	{
		if (Application.Current == null)
		{
			new Application();
		}
		CsiAssemblyLoader.Initialize();
	}

	private static bool SQenpN08AmN()
	{
		return Thread.CurrentThread.GetApartmentState() == ApartmentState.STA;
	}

	public static void SetRevitOwner(Window window, object uiApp)
	{
		if (window == null || uiApp == null)
		{
			return;
		}
		try
		{
			PropertyInfo property = typeof(UIApplication).GetProperty("MainWindowHandle");
			if (property != null)
			{
				nint num = (nint)property.GetValue(uiApp);
				if (num != IntPtr.Zero)
				{
					new WindowInteropHelper(window).Owner = num;
					return;
				}
			}
		}
		catch
		{
		}
		try
		{
			Process currentProcess = Process.GetCurrentProcess();
			if (currentProcess.MainWindowHandle != IntPtr.Zero)
			{
				new WindowInteropHelper(window).Owner = currentProcess.MainWindowHandle;
				return;
			}
		}
		catch
		{
		}
		if (Application.Current?.MainWindow != null)
		{
			window.Owner = Application.Current.MainWindow;
		}
	}

	public static bool? XIAnpcgOwgV(Window window_0, UIApplication uiapplication_0)
	{
		if (window_0 != null)
		{
			if (!SQenpN08AmN())
			{
				Exception oco3nKbrDeg = null;
				bool? AuQ3namPQDw = null;
				ManualResetEvent aQJ3nEERvOQ = new ManualResetEvent(initialState: false);
				try
				{
					Thread thread = new Thread(() =>
					{
						try
						{
							A2KnpjAn2gy();
							SetRevitOwner(window_0, uiapplication_0);
							AuQ3namPQDw = window_0.ShowDialog();
						}
						catch (Exception ex)
						{
							oco3nKbrDeg = ex;
						}
						finally
						{
							aQJ3nEERvOQ.Set();
						}
					});
					thread.IsBackground = true;
					thread.SetApartmentState(ApartmentState.STA);
					thread.Start();
					aQJ3nEERvOQ.WaitOne();
				}
				finally
				{
					if (aQJ3nEERvOQ != null)
					{
						((IDisposable)aQJ3nEERvOQ).Dispose();
					}
				}
				if (oco3nKbrDeg == null)
				{
					return AuQ3namPQDw;
				}
				throw oco3nKbrDeg;
			}
			A2KnpjAn2gy();
			SetRevitOwner(window_0, uiapplication_0);
			return window_0.ShowDialog();
		}
		return null;
	}

	static WindowOwnerHelper()
	{
		r9YnpTx0GGE = false;
		q8Xnp3EIqVr = new object();
	}

	internal static bool scXBQxwn2nCtIo0xoGYQ()
	{
		return vWnTSBwn0YdyXWxsMyEJ == null;
	}
}
