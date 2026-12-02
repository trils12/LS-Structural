using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

public class RebarNumberRelayCommand : ICommand
{
	private Action<object> RuXeLyIEApR;

	private Func<object, bool> pSieLSHISvb;

	internal static object wAL6PHQMRaC7FPnVc42y;

	public event EventHandler CanExecuteChanged
	{
		add
		{
			CommandManager.RequerySuggested += value;
		}
		remove
		{
			CommandManager.RequerySuggested -= value;
		}
	}

	public RebarNumberRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		RuXeLyIEApR = action_1;
		pSieLSHISvb = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (pSieLSHISvb != null)
		{
			return pSieLSHISvb(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		RuXeLyIEApR(parameter);
	}

	internal static bool gXNFV0QMJot5s2aYkCaV()
	{
		return wAL6PHQMRaC7FPnVc42y == null;
	}
}
