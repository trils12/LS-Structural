using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class FootingRelayCommand : ICommand
{
	private Action bVb95NR3hxa;

	private Func<bool> xDb95cAxP2Z;

	private static object zJ5KEi6VIseAPx68p3ri;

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

	public FootingRelayCommand(Action action_1, Func<bool> func_1 = null)
	{
		bVb95NR3hxa = action_1;
		xDb95cAxP2Z = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (xDb95cAxP2Z != null)
		{
			return xDb95cAxP2Z();
		}
		return true;
	}

	public void Execute(object parameter)
	{
		bVb95NR3hxa();
	}

	internal static bool nxtJHh6VyBhY4wBkZAo0()
	{
		return zJ5KEi6VIseAPx68p3ri == null;
	}
}
