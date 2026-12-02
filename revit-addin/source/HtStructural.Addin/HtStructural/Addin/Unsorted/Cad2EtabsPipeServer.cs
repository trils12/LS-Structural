using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HtStructural.Addin.Unsorted;

public class Cad2EtabsPipeServer : IDisposable
{
	private CancellationTokenSource S8bcXT5LoBw;

	private Task tiRcX3jJgQ3;

	[CompilerGenerated]
	private Action<string> IBTcXZ1J2p3;

	[CompilerGenerated]
	private bool JLecXPRgXw0;

	internal static object RbutSrrnZDsPGrUqcNZB;

	public bool IsRunning
	{
		[CompilerGenerated]
		get
		{
			return JLecXPRgXw0;
		}
		[CompilerGenerated]
		private set
		{
			JLecXPRgXw0 = value;
		}
	}

	public event Action<string> OnMessageReceived
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = IBTcXZ1J2p3;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref IBTcXZ1J2p3, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = IBTcXZ1J2p3;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref IBTcXZ1J2p3, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void Start()
	{
		if (!IsRunning)
		{
			S8bcXT5LoBw = new CancellationTokenSource();
			tiRcX3jJgQ3 = Task.Run(() =>
			{
				GcFcXN1JABh(S8bcXT5LoBw.Token);
			}, S8bcXT5LoBw.Token);
			IsRunning = true;
		}
	}

	public void ASNcXj3BhPC()
	{
		if (!IsRunning)
		{
			return;
		}
		S8bcXT5LoBw?.Cancel();
		try
		{
			using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", "HT_CAD2ETABS_PIPE", PipeDirection.Out);
			namedPipeClientStream.Connect(100);
		}
		catch
		{
		}
		tiRcX3jJgQ3?.Wait(500);
		S8bcXT5LoBw?.Dispose();
		IsRunning = false;
	}

	private void GcFcXN1JABh(CancellationToken cancellationToken_0)
	{
		while (!cancellationToken_0.IsCancellationRequested)
		{
			try
			{
				using NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream("HT_CAD2ETABS_PIPE", PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
				namedPipeServerStream.WaitForConnectionAsync(cancellationToken_0).Wait(cancellationToken_0);
				if (cancellationToken_0.IsCancellationRequested)
				{
					break;
				}
				using (StreamReader streamReader = new StreamReader(namedPipeServerStream, Encoding.UTF8))
				{
					string text = streamReader.ReadToEnd();
					if (!string.IsNullOrWhiteSpace(text))
					{
						IBTcXZ1J2p3?.Invoke(text);
					}
				}
				continue;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
				Task.Delay(1000, cancellationToken_0).ContinueWith((Task t) =>
				{
				}).Wait();
			}
		}
	}

	public void Dispose()
	{
		ASNcXj3BhPC();
	}

	[CompilerGenerated]
	private void jfScXcShIBc()
	{
		GcFcXN1JABh(S8bcXT5LoBw.Token);
	}

	internal static bool tWMk2prnPJyFHwu9sN9W()
	{
		return RbutSrrnZDsPGrUqcNZB == null;
	}
}
