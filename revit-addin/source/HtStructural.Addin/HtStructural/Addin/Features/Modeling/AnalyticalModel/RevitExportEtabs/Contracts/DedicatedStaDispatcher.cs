#define TRACE
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class DedicatedStaDispatcher : IDisposable
{
	private readonly BlockingCollection<Action> f7EjvF9uK8I = new BlockingCollection<Action>();

	private readonly Thread Ps4jvY6Vduk;

	private readonly CancellationTokenSource biljvdcsNy7 = new CancellationTokenSource();

	private bool MCcjvp7UkqA;

	private static object lS86Le6IyLfheDSaBOWa;

	public DedicatedStaDispatcher(string string_0 = "HtEtabsStaWorker")
	{
		Ps4jvY6Vduk = new Thread(rV5jv4seE0x)
		{
			Name = string_0,
			IsBackground = true
		};
		Ps4jvY6Vduk.SetApartmentState(ApartmentState.STA);
		Ps4jvY6Vduk.Start();
	}

	private void rV5jv4seE0x()
	{
		try
		{
			foreach (Action item in f7EjvF9uK8I.GetConsumingEnumerable(biljvdcsNy7.Token))
			{
				try
				{
					item?.Invoke();
				}
				catch (Exception value)
				{
					Trace.WriteLine($"[DedicatedStaDispatcher] Unhandled exception: {value}");
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	public Task<T> gc9jvosnvwd<T>(Func<T> func_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		if (!MCcjvp7UkqA)
		{
			TaskCompletionSource<T> ENyBcuq9Dv5 = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
			if (!cancellationToken_0.IsCancellationRequested)
			{
				f7EjvF9uK8I.Add(() =>
				{
					if (cancellationToken_0.IsCancellationRequested)
					{
						ENyBcuq9Dv5.TrySetCanceled();
						return;
					}
					try
					{
						T result = func_0();
						ENyBcuq9Dv5.TrySetResult(result);
					}
					catch (Exception exception)
					{
						ENyBcuq9Dv5.TrySetException(exception);
					}
				});
				return ENyBcuq9Dv5.Task;
			}
			ENyBcuq9Dv5.SetCanceled();
			return ENyBcuq9Dv5.Task;
		}
		throw new ObjectDisposedException("DedicatedStaDispatcher");
	}

	public Task VHIjvA4Y1K6(Action action_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		if (!MCcjvp7UkqA)
		{
			TaskCompletionSource<bool> eMQBcqFP6SD = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			if (cancellationToken_0.IsCancellationRequested)
			{
				eMQBcqFP6SD.SetCanceled();
				return eMQBcqFP6SD.Task;
			}
			f7EjvF9uK8I.Add(() =>
			{
				if (cancellationToken_0.IsCancellationRequested)
				{
					eMQBcqFP6SD.TrySetCanceled();
					return;
				}
				try
				{
					action_0();
					eMQBcqFP6SD.TrySetResult(result: true);
				}
				catch (Exception exception)
				{
					eMQBcqFP6SD.TrySetException(exception);
				}
			});
			return eMQBcqFP6SD.Task;
		}
		throw new ObjectDisposedException("DedicatedStaDispatcher");
	}

	public void Dispose()
	{
		if (MCcjvp7UkqA)
		{
			return;
		}
		MCcjvp7UkqA = true;
		try
		{
			f7EjvF9uK8I.CompleteAdding();
			biljvdcsNy7.Cancel();
			if (Ps4jvY6Vduk.IsAlive)
			{
				Ps4jvY6Vduk.Join(500);
			}
			f7EjvF9uK8I.Dispose();
			biljvdcsNy7.Dispose();
		}
		catch
		{
		}
	}

	internal static bool UJrirU6ISAqlUksTChDw()
	{
		return lS86Le6IyLfheDSaBOWa == null;
	}
}
