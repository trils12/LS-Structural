using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.PierNumber;

public class PierNumberRelayCommand : ICommand
{
	private readonly Action yfAmOQLLDGj;

	private readonly Func<bool> A8AmO6Jccwc;

	[CompilerGenerated]
	private EventHandler UENmOrVSSrq;

	internal static object oyHZFT6hTpCQ5rFXdEkU;

	public event EventHandler CanExecuteChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = UENmOrVSSrq;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref UENmOrVSSrq, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = UENmOrVSSrq;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref UENmOrVSSrq, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public PierNumberRelayCommand(Action action_1, Func<bool> func_1 = null)
	{
		yfAmOQLLDGj = action_1 ?? throw new ArgumentNullException("execute");
		A8AmO6Jccwc = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (A8AmO6Jccwc != null)
		{
			return A8AmO6Jccwc();
		}
		return true;
	}

	public void Execute(object parameter)
	{
		yfAmOQLLDGj();
	}

	public void CSrmOw0vZVM()
	{
		UENmOrVSSrq?.Invoke(this, EventArgs.Empty);
	}

	internal static bool cvsVJ56h3csBIxTIJgTm()
	{
		return oyHZFT6hTpCQ5rFXdEkU == null;
	}
}
