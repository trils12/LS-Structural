using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public class SteelBoxTrussRelayCommand : ICommand
{
	private readonly Action<object> m7c9HP39oc1;

	private readonly Predicate<object> jVy9HRr1oPI;

	private static object bao6QcQk2QQBXl08JAFF;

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

	public SteelBoxTrussRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		m7c9HP39oc1 = action_1 ?? throw new ArgumentNullException("execute");
		jVy9HRr1oPI = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (jVy9HRr1oPI == null)
		{
			return true;
		}
		return jVy9HRr1oPI(parameter);
	}

	public void Execute(object parameter)
	{
		m7c9HP39oc1(parameter);
	}

	internal static bool UpAOQgQkfDoWUukVLbkc()
	{
		return bao6QcQk2QQBXl08JAFF == null;
	}
}
