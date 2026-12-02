using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class SimpleCommand : ICommand
{
	private readonly Action<object> U3nnNZRynXF;

	private readonly Predicate<object> NaQnNPBqm9W;

	internal static object sbsY56hK3jbbtM5EOSpB;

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

	public SimpleCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		U3nnNZRynXF = action_1 ?? throw new ArgumentNullException("execute");
		NaQnNPBqm9W = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (NaQnNPBqm9W == null)
		{
			return true;
		}
		return NaQnNPBqm9W(parameter);
	}

	public void Execute(object parameter)
	{
		U3nnNZRynXF(parameter);
	}

	internal static bool fummNuhKZoR80RUQbHSk()
	{
		return sbsY56hK3jbbtM5EOSpB == null;
	}
}
