using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class DelegateCommand : ICommand
{
	private readonly Action<object> yRJxjX5Hwei;

	private readonly Predicate<object> xSbxj08erf9;

	internal static object UWLnsZ6iK6Be2lNZbyBi;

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

	public DelegateCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		yRJxjX5Hwei = action_1 ?? throw new ArgumentNullException("execute");
		xSbxj08erf9 = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (xSbxj08erf9 == null)
		{
			return true;
		}
		return xSbxj08erf9(parameter);
	}

	public void Execute(object parameter)
	{
		yRJxjX5Hwei(parameter);
	}

	internal static bool AFVrA46iEBHlrSMjkn5H()
	{
		return UWLnsZ6iK6Be2lNZbyBi == null;
	}
}
