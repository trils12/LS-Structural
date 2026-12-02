using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussRelayCommand : ICommand
{
	private readonly Action<object> mNClMjv9g61;

	private readonly Func<object, bool> Fv6lMN89k2E;

	private static object UYWkORQvHC9LaXU832Ct;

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

	public TrussRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		mNClMjv9g61 = action_1 ?? throw new ArgumentNullException("execute");
		Fv6lMN89k2E = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (Fv6lMN89k2E == null)
		{
			return true;
		}
		return Fv6lMN89k2E(parameter);
	}

	public void Execute(object parameter)
	{
		mNClMjv9g61(parameter);
	}

	internal static bool ImF1XmQvUe6FGCvel6tO()
	{
		return UYWkORQvHC9LaXU832Ct == null;
	}
}
