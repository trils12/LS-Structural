using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public class MongDonRelayCommand : ICommand
{
	private readonly Action<object> s31CKMlkDG6;

	private readonly Predicate<object> XAaCK99BJ1E;

	private static object nf9DeJwdaCC8rSCXGKlZ;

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

	public MongDonRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		s31CKMlkDG6 = action_1 ?? throw new ArgumentNullException("execute");
		XAaCK99BJ1E = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (XAaCK99BJ1E != null)
		{
			return XAaCK99BJ1E(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		s31CKMlkDG6(parameter);
	}

	internal static bool UNDW6PwdKOHpai0yFFLb()
	{
		return nf9DeJwdaCC8rSCXGKlZ == null;
	}
}
