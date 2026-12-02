using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;

public class MergerRelayCommand : ICommand
{
	private readonly Action<object> EBTLiInJoBN;

	private readonly Func<object, bool> JpjLiyLjZBO;

	private static object IxXT9lw0uINt7TeIg3nJ;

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

	public MergerRelayCommand(Action<object> action_1, Func<object, bool> func_1 = null)
	{
		EBTLiInJoBN = action_1 ?? throw new ArgumentNullException("execute");
		JpjLiyLjZBO = func_1 ?? ((Func<object, bool>)((object _) => true));
	}

	public bool CanExecute(object parameter)
	{
		return JpjLiyLjZBO(parameter);
	}

	public void Execute(object parameter)
	{
		EBTLiInJoBN(parameter);
	}

	internal static bool cHTI7ww01KagDssodMad()
	{
		return IxXT9lw0uINt7TeIg3nJ == null;
	}
}
