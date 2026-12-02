using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public class DoubleAngleRelayCommand : ICommand
{
	private readonly Action<object> u2vMdZlLIl1;

	private readonly Predicate<object> BOWMdPguh2I;

	internal static object F8P9ngQ47jk47CoHEB1L;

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

	public DoubleAngleRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		u2vMdZlLIl1 = action_1 ?? throw new ArgumentNullException("execute");
		BOWMdPguh2I = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (BOWMdPguh2I != null)
		{
			return BOWMdPguh2I(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		u2vMdZlLIl1(parameter);
	}

	internal static bool uApxscQ4OihhPi8QbZAV()
	{
		return F8P9ngQ47jk47CoHEB1L == null;
	}
}
