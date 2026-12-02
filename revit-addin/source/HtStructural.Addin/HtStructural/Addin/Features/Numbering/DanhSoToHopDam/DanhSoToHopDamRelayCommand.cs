using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

public class DanhSoToHopDamRelayCommand : ICommand
{
	private readonly Action<object> IRkU6rIYPF4;

	private readonly Predicate<object> H8vU6XV2v6d;

	internal static object BiI245wBBmuiSTQq2hfU;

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

	public DanhSoToHopDamRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		IRkU6rIYPF4 = action_1 ?? throw new ArgumentNullException("execute");
		H8vU6XV2v6d = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		if (H8vU6XV2v6d != null)
		{
			return H8vU6XV2v6d(parameter);
		}
		return true;
	}

	public void Execute(object parameter)
	{
		IRkU6rIYPF4(parameter);
	}

	internal static bool z1bvkBwBGBELBacjIa6n()
	{
		return BiI245wBBmuiSTQq2hfU == null;
	}
}
