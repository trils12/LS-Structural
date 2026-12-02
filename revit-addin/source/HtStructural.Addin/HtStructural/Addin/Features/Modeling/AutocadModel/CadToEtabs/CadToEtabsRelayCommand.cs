using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class CadToEtabsRelayCommand : ICommand
{
	private readonly Action<object> aS5cQIWHku7;

	private readonly Func<object, bool> S2ucQy7UROV;

	internal static object x48uPqrVgJbXfy0pSwQF;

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

	public CadToEtabsRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		aS5cQIWHku7 = action_1 ?? throw new ArgumentNullException("execute");
		S2ucQy7UROV = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (S2ucQy7UROV != null)
		{
			return S2ucQy7UROV(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		aS5cQIWHku7(parameter);
	}

	internal static bool EZv7A3rVauhY0dTfMpdK()
	{
		return x48uPqrVgJbXfy0pSwQF == null;
	}
}
