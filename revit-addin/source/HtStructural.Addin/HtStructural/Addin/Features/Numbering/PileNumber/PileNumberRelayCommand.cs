using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

public class PileNumberRelayCommand : ICommand
{
	private readonly Action<object> N6KUhdmu60X;

	private readonly Predicate<object> ObsUhpRIxMv;

	internal static object ihemJOwv02u9xZL7DL24;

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

	public PileNumberRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		N6KUhdmu60X = action_1 ?? throw new ArgumentNullException("execute");
		ObsUhpRIxMv = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (ObsUhpRIxMv != null)
		{
			return ObsUhpRIxMv(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		N6KUhdmu60X(parameter);
	}

	internal static bool eQoMikwv22krY70yOngS()
	{
		return ihemJOwv02u9xZL7DL24 == null;
	}
}
