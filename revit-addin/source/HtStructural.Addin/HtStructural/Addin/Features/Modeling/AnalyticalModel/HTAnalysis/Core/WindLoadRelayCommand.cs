using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class WindLoadRelayCommand : ICommand
{
	private readonly Action<object> ChLNDKjNQA2;

	private readonly Func<object, bool> h6MNDETupNL;

	internal static object UmfHQo649KojjwBJjPJv;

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

	public WindLoadRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		ChLNDKjNQA2 = action_1 ?? throw new ArgumentNullException("execute");
		h6MNDETupNL = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (h6MNDETupNL != null)
		{
			return h6MNDETupNL(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		ChLNDKjNQA2(parameter);
	}

	internal static bool sG1L8764xlDWqxjNeA6y()
	{
		return UmfHQo649KojjwBJjPJv == null;
	}
}
