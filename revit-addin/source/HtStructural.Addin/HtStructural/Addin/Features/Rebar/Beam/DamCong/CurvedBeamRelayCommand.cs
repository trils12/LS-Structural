using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

public class CurvedBeamRelayCommand : ICommand
{
	private readonly Action YJ0ex6NbVrY;

	private readonly Func<bool> CrGexrXKEBY;

	internal static object J0HqG5Q9AIM8qGqOK3Mq;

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

	public CurvedBeamRelayCommand(Action action_1, Func<bool> func_1 = null)
	{
		YJ0ex6NbVrY = action_1 ?? throw new ArgumentNullException("execute");
		CrGexrXKEBY = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (CrGexrXKEBY == null)
		{
			return true;
		}
		return CrGexrXKEBY();
	}

	public void Execute(object parameter)
	{
		YJ0ex6NbVrY();
	}

	internal static bool Fuc0w8Q9FPDKhg7ahPWB()
	{
		return J0HqG5Q9AIM8qGqOK3Mq == null;
	}
}
