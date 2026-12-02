using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class TinhMongCocRobotRelayCommand : ICommand
{
	private readonly Action<object> q0291kq2DnZ;

	private readonly Predicate<object> pFh91A15Cgo;

	internal static object Y0kyad6slvuZ4rwnLB2O;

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

	public TinhMongCocRobotRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		q0291kq2DnZ = action_1 ?? throw new ArgumentNullException("execute");
		pFh91A15Cgo = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (pFh91A15Cgo == null)
		{
			return true;
		}
		return pFh91A15Cgo(parameter);
	}

	public void Execute(object parameter)
	{
		q0291kq2DnZ(parameter);
	}

	internal static bool buQGgT6sM6y4MPTttjJp()
	{
		return Y0kyad6slvuZ4rwnLB2O == null;
	}
}
