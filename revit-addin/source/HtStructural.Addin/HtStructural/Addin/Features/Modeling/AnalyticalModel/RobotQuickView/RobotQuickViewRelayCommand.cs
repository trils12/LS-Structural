using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public class RobotQuickViewRelayCommand : ICommand
{
	private readonly Action<object> eF4jFm4ZJLS;

	private readonly Func<bool> yfUjFjJ2wvL;

	internal static object hf0GtA61SCCy1kIoNNgl;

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

	public RobotQuickViewRelayCommand(Action action_1)
		: this((object _) =>
		{
			action_1();
		})
	{
	}

	public RobotQuickViewRelayCommand(Action<object> action_1, Func<bool> func_1 = null)
	{
		eF4jFm4ZJLS = action_1;
		yfUjFjJ2wvL = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (yfUjFjJ2wvL == null)
		{
			return true;
		}
		return yfUjFjJ2wvL();
	}

	public void Execute(object parameter)
	{
		eF4jFm4ZJLS(parameter);
	}

	internal static bool bwZY6F61WYBpaeBDanwi()
	{
		return hf0GtA61SCCy1kIoNNgl == null;
	}
}
