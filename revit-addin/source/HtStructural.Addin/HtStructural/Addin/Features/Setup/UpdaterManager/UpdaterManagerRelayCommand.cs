using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Setup.UpdaterManager;

public class UpdaterManagerRelayCommand : ICommand
{
	private readonly Action<object> GxBLaQhP3MJ;

	private readonly Predicate<object> PlELa62HoWf;

	internal static object OCWdoww7bF6LHaqaC8uV;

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

	public UpdaterManagerRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		GxBLaQhP3MJ = action_1 ?? throw new ArgumentNullException("execute");
		PlELa62HoWf = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (PlELa62HoWf == null)
		{
			return true;
		}
		return PlELa62HoWf(parameter);
	}

	public void Execute(object parameter)
	{
		GxBLaQhP3MJ(parameter);
	}

	internal static bool mkvqKNw7vUrOZyGvfIv2()
	{
		return OCWdoww7bF6LHaqaC8uV == null;
	}
}
