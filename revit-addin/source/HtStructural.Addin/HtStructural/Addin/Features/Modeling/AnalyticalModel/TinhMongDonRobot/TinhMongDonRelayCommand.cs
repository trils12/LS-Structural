using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public class TinhMongDonRelayCommand : ICommand
{
	private Action C7V92S8QEJj;

	private Func<bool> GQl92W8pD2K;

	internal static object HNkQf1QzHFvx3bk8HWUT;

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

	public TinhMongDonRelayCommand(Action action_1, Func<bool> func_1 = null)
	{
		C7V92S8QEJj = action_1;
		GQl92W8pD2K = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (GQl92W8pD2K != null)
		{
			return GQl92W8pD2K();
		}
		return true;
	}

	public void Execute(object parameter)
	{
		C7V92S8QEJj();
	}

	internal static bool mlwjxdQzUmMdcRmHUdYn()
	{
		return HNkQf1QzHFvx3bk8HWUT == null;
	}
}
