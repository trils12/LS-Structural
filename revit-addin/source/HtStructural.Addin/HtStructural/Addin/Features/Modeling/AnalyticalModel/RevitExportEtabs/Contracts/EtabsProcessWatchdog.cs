using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsProcessWatchdog : IDisposable
{
	private Timer ULNjv7gg5P5;

	private int EgDjvOQo1Q2;

	private bool hwFjvqTiU1j;

	[CompilerGenerated]
	private Action<int> hxVjvgs7X7y;

	[CompilerGenerated]
	private Action<int> IXBjvalmpE2;

	internal static object P43adG6I2DcbcQbh7aXT;

	public bool IsRunning => ULNjv7gg5P5 != null;

	public event Action<int> OnConnectionLost
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = hxVjvgs7X7y;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref hxVjvgs7X7y, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = hxVjvgs7X7y;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref hxVjvgs7X7y, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> OnProcessExited
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = IXBjvalmpE2;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref IXBjvalmpE2, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = IXBjvalmpE2;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref IXBjvalmpE2, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void wTEjv5HxtII(int int_1, int int_2 = 5000)
	{
		tqUjv1q8Gil();
		EgDjvOQo1Q2 = int_1;
		ULNjv7gg5P5 = new Timer(PkvjvuxEhIE, null, int_2, int_2);
	}

	private void PkvjvuxEhIE(object object_1)
	{
		if (EgDjvOQo1Q2 <= 0)
		{
			return;
		}
		try
		{
			Process processById = Process.GetProcessById(EgDjvOQo1Q2);
			if (processById.HasExited)
			{
				tqUjv1q8Gil();
				IXBjvalmpE2?.Invoke(EgDjvOQo1Q2);
				hxVjvgs7X7y?.Invoke(EgDjvOQo1Q2);
			}
			else
			{
				_ = processById.Responding;
			}
		}
		catch (ArgumentException)
		{
			tqUjv1q8Gil();
			IXBjvalmpE2?.Invoke(EgDjvOQo1Q2);
			hxVjvgs7X7y?.Invoke(EgDjvOQo1Q2);
		}
		catch
		{
		}
	}

	public void tqUjv1q8Gil()
	{
		ULNjv7gg5P5?.Dispose();
		ULNjv7gg5P5 = null;
	}

	public void Dispose()
	{
		if (!hwFjvqTiU1j)
		{
			hwFjvqTiU1j = true;
			tqUjv1q8Gil();
		}
	}

	internal static bool xOpRqx6Ify2XJANC3F4h()
	{
		return P43adG6I2DcbcQbh7aXT == null;
	}
}
