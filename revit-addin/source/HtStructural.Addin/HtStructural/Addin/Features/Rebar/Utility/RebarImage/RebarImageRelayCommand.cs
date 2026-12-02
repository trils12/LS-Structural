using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

public class RebarImageRelayCommand : ICommand
{
	private readonly Action<object> mekeVzvhFXF;

	private readonly Func<object, bool> iLdenVjmo6S;

	private static object otVsggQeIBBu3iTVoZZ0;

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

	public RebarImageRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		mekeVzvhFXF = action_1 ?? throw new ArgumentNullException("execute");
		iLdenVjmo6S = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (iLdenVjmo6S == null)
		{
			return true;
		}
		return iLdenVjmo6S(parameter);
	}

	public void Execute(object parameter)
	{
		mekeVzvhFXF(parameter);
	}

	internal static bool mOuTnwQey9hF4hDOUdS9()
	{
		return otVsggQeIBBu3iTVoZZ0 == null;
	}
}
