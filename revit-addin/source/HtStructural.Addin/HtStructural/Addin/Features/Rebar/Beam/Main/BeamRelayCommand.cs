using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamRelayCommand : ICommand
{
	private readonly Action<object> qSxHLUFw3J2;

	private readonly Predicate<object> giGHLLABXf8;

	internal static object bnhWWVw9FvjUIbCitEEJ;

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

	public BeamRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		qSxHLUFw3J2 = action_1 ?? throw new ArgumentNullException("execute");
		giGHLLABXf8 = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (giGHLLABXf8 != null)
		{
			return giGHLLABXf8(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		qSxHLUFw3J2(parameter);
	}

	internal static bool fWGJGMw9Ywcn0CilnAmb()
	{
		return bnhWWVw9FvjUIbCitEEJ == null;
	}
}
