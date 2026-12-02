using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

public class DanhSoTenMongRelayCommand : ICommand
{
	private readonly Action<object> LMTUQCU97gf;

	private readonly Predicate<object> hupUQiYh8iq;

	private static object FB9K3mwvzw9HRbJYQkg6;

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

	public DanhSoTenMongRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		LMTUQCU97gf = action_1 ?? throw new ArgumentNullException("execute");
		hupUQiYh8iq = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (hupUQiYh8iq != null)
		{
			return hupUQiYh8iq(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		LMTUQCU97gf(parameter);
	}

	internal static bool vexojiwBVtJJck9s9Ecu()
	{
		return FB9K3mwvzw9HRbJYQkg6 == null;
	}
}
