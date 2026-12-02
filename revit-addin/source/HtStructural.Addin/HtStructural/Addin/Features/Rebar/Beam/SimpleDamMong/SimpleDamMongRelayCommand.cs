using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Beam.SimpleDamMong;

public class SimpleDamMongRelayCommand : ICommand
{
	private readonly Action<object> y1EecE817kG;

	private readonly Func<object, bool> IPFec48Ox6O;

	internal static object ku87MGQxDpeNevej92Gf;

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

	public SimpleDamMongRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		y1EecE817kG = action_1 ?? throw new ArgumentNullException("execute");
		IPFec48Ox6O = func_1;
	}

	public bool CanExecute(object parameter)
	{
		if (IPFec48Ox6O == null)
		{
			return true;
		}
		return IPFec48Ox6O(parameter);
	}

	public void Execute(object parameter)
	{
		y1EecE817kG(parameter);
	}

	internal static bool YVwlGnQxbKwGuxLAVsFl()
	{
		return ku87MGQxDpeNevej92Gf == null;
	}
}
