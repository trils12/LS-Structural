using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class CircularColumnRelayCommand : ICommand
{
	private readonly Action<object> YFvmbTUoocP;

	private readonly Func<object, bool> XsFmb3rEL7M;

	private static object Wiyfxw6bciMtUtol98nZ;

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

	public CircularColumnRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		YFvmbTUoocP = action_1 ?? throw new ArgumentNullException("execute");
		XsFmb3rEL7M = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (XsFmb3rEL7M == null)
		{
			return true;
		}
		return XsFmb3rEL7M(parameter);
	}

	public void Execute(object parameter)
	{
		YFvmbTUoocP(parameter);
	}

	internal static bool Ab2QxV6bTU6iiDSDk5JG()
	{
		return Wiyfxw6bciMtUtol98nZ == null;
	}
}
