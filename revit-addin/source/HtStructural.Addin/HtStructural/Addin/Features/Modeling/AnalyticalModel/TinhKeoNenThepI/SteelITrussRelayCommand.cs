using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public class SteelITrussRelayCommand : ICommand
{
	private readonly Action<object> V8aMEbxxJXK;

	private readonly Predicate<object> XbZMEvroauF;

	internal static object ygNMnyQKAjwiISgZHfsH;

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

	public SteelITrussRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		V8aMEbxxJXK = action_1 ?? throw new ArgumentNullException("execute");
		XbZMEvroauF = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (XbZMEvroauF != null)
		{
			return XbZMEvroauF(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		V8aMEbxxJXK(parameter);
	}

	internal static bool PwNUwSQKFuWNB8IFpq1T()
	{
		return ygNMnyQKAjwiISgZHfsH == null;
	}
}
