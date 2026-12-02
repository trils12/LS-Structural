using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangRelayCommand : ICommand
{
	private readonly Action<object> nG0CzL9tuvd;

	private readonly Predicate<object> FopCzCYH1EC;

	internal static object BamkdFwpqVQqD7a8FaIL;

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

	public MongBangRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		nG0CzL9tuvd = action_1 ?? throw new ArgumentNullException("execute");
		FopCzCYH1EC = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (FopCzCYH1EC != null)
		{
			return FopCzCYH1EC(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		nG0CzL9tuvd(parameter);
	}

	internal static bool JfQck9wpgPP54rKA0npP()
	{
		return BamkdFwpqVQqD7a8FaIL == null;
	}
}
