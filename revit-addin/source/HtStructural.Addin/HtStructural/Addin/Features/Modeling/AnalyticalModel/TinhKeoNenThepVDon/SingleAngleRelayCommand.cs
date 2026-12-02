using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public class SingleAngleRelayCommand : ICommand
{
	private readonly Action<object> hRZMka23pDB;

	private readonly Predicate<object> PWhMkKMCpu5;

	internal static object z0EQF9QEKm3OujDZnN8U;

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

	public SingleAngleRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		hRZMka23pDB = action_1 ?? throw new ArgumentNullException("execute");
		PWhMkKMCpu5 = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (PWhMkKMCpu5 != null)
		{
			return PWhMkKMCpu5(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		hRZMka23pDB(parameter);
	}

	internal static bool ibi4alQEEdLxcSraf0Dk()
	{
		return z0EQF9QEKm3OujDZnN8U == null;
	}
}
