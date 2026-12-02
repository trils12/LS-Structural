using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class DetailerRelayCommand : ICommand
{
	private readonly Action<object?> hodTMXQgGiE;

	private readonly Func<object?, bool>? KoiTM0Pwtg5;

	internal static object? AlFLStrl7bvahyV5pqr5;

	public event EventHandler? CanExecuteChanged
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

	public DetailerRelayCommand(Action<object?> execute, Func<object?, bool>? func_1 = null)
	{
		hodTMXQgGiE = execute;
		KoiTM0Pwtg5 = func_1;
	}

	public bool CanExecute(object? parameter)
	{
		if (KoiTM0Pwtg5 != null)
		{
			return KoiTM0Pwtg5(parameter);
		}
		return true;
	}

	public void Execute(object? parameter)
	{
		hodTMXQgGiE(parameter);
	}

	internal static bool nbxMFtrlOKiS3odYmhP9()
	{
		return AlFLStrl7bvahyV5pqr5 == null;
	}
}
