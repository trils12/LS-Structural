using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public class FamilyBrowserRelayCommand : ICommand
{
	private readonly Action<object> ljlLBL19NeF;

	private readonly Predicate<object> qXELBCGTfSb;

	internal static object QUETguwSQ7MP2wMxY7iZ;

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

	public FamilyBrowserRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		ljlLBL19NeF = action_1;
		qXELBCGTfSb = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (qXELBCGTfSb != null)
		{
			return qXELBCGTfSb(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		ljlLBL19NeF(parameter);
	}

	internal static bool ocrkNYwS65EfoXIXOmIa()
	{
		return QUETguwSQ7MP2wMxY7iZ == null;
	}
}
