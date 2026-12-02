using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public class SteelPipeTrussRelayCommand : ICommand
{
	private readonly Action<object> oADMz7k7sEj;

	private readonly Predicate<object> rL6MzOkKrYF;

	private static object CQkZ3HQoWlPSlH4nWvyZ;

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

	public SteelPipeTrussRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		oADMz7k7sEj = action_1 ?? throw new ArgumentNullException("execute");
		rL6MzOkKrYF = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (rL6MzOkKrYF != null)
		{
			return rL6MzOkKrYF(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		oADMz7k7sEj(parameter);
	}

	internal static bool RCirP3Qo8PtgwnIKPHaY()
	{
		return CQkZ3HQoWlPSlH4nWvyZ == null;
	}
}
