using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class TinhmongcocRelayCommand : ICommand
{
	private readonly Action<object> NTx9Y34P2da;

	private readonly Predicate<object> h1j9YZCN8F6;

	internal static object y08pRQ6UpMUKISu85PSq;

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

	public TinhmongcocRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		NTx9Y34P2da = action_1 ?? throw new ArgumentNullException("execute");
		h1j9YZCN8F6 = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (h1j9YZCN8F6 == null)
		{
			return true;
		}
		return h1j9YZCN8F6(parameter);
	}

	public void Execute(object parameter)
	{
		NTx9Y34P2da(parameter);
	}

	internal static bool vsURtx6UtUsEXi0PejUu()
	{
		return y08pRQ6UpMUKISu85PSq == null;
	}
}
