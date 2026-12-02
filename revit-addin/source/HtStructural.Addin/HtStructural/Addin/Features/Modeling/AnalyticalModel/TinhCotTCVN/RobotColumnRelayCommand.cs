using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class RobotColumnRelayCommand : ICommand
{
	private readonly Action<object> wGFmQSoktl7;

	private readonly Func<object, bool> iSVmQW5L78a;

	internal static object UNhpNb6bz4MqQK7FAUKj;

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

	public RobotColumnRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		wGFmQSoktl7 = action_1 ?? throw new ArgumentNullException("execute");
		iSVmQW5L78a = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (iSVmQW5L78a == null)
		{
			return true;
		}
		return iSVmQW5L78a(parameter);
	}

	public void Execute(object parameter)
	{
		wGFmQSoktl7(parameter);
	}

	internal static bool nrfqdi6vVd17LnoD9Sqx()
	{
		return UNhpNb6bz4MqQK7FAUKj == null;
	}
}
