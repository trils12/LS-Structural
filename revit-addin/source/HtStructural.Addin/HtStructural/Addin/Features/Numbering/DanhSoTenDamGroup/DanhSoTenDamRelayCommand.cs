using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;

public class DanhSoTenDamRelayCommand : ICommand
{
	private readonly Action<object> WDOUXBcYaZc;

	private readonly Predicate<object> eG6UXGkNWds;

	internal static object tdem0xwBovabJgiNLs2S;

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

	public DanhSoTenDamRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		WDOUXBcYaZc = action_1 ?? throw new ArgumentNullException("execute");
		eG6UXGkNWds = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (eG6UXGkNWds == null)
		{
			return true;
		}
		return eG6UXGkNWds(parameter);
	}

	public void Execute(object parameter)
	{
		WDOUXBcYaZc(parameter);
	}

	internal static bool OkkCFvwBkHSxqsOXgDv8()
	{
		return tdem0xwBovabJgiNLs2S == null;
	}
}
