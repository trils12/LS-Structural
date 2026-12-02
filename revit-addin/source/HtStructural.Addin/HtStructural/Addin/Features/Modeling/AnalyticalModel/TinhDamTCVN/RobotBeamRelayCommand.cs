using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class RobotBeamRelayCommand : ICommand
{
	private readonly Action<object> GhPmHtGtSpA;

	private readonly Func<object, bool> itumHzQbXyg;

	internal static object riajoE6RnLdLCOCYvkv5;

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

	public RobotBeamRelayCommand(Action<object> action_1, Func<object, bool> func_0 = null)
	{
		GhPmHtGtSpA = action_1;
		itumHzQbXyg = func_0;
	}

	public bool CanExecute(object parameter)
	{
		if (itumHzQbXyg != null)
		{
			return itumHzQbXyg(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		GhPmHtGtSpA(parameter);
	}

	internal static bool bqU43j6RssbC6s54KarI()
	{
		return riajoE6RnLdLCOCYvkv5 == null;
	}
}
