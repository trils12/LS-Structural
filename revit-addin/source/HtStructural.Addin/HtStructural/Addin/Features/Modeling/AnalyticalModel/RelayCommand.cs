using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RelayCommand : ICommand
{
	private readonly Action<object> sJ5sP3jlPFm;

	private readonly Predicate<object> p1esPZCVMnF;

	private static object WBKn6PwiAw0J5KGNBbOP;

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

	public RelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		sJ5sP3jlPFm = action_1 ?? throw new ArgumentNullException("execute");
		p1esPZCVMnF = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (p1esPZCVMnF != null)
		{
			return p1esPZCVMnF(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		sJ5sP3jlPFm(parameter);
	}

	internal static bool sxCFfGwiFpkmcnLubs93()
	{
		return WBKn6PwiAw0J5KGNBbOP == null;
	}
}
