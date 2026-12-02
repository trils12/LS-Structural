using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCombinationRelayCommand : ICommand
{
	private readonly Action<object> YmZmd0D13YC;

	private readonly Func<object, bool> tf4md2mLCbR;

	internal static object FssAw466jKtBgYsNdJ9B;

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

	public LoadCombinationRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		YmZmd0D13YC = action_1;
		tf4md2mLCbR = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (tf4md2mLCbR != null)
		{
			return tf4md2mLCbR(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		YmZmd0D13YC(parameter);
	}

	internal static bool TaMBDI66Nrvx3vWCxaEN()
	{
		return FssAw466jKtBgYsNdJ9B == null;
	}
}
