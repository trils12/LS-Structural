using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class RebarTypeManagerRelayCommand : ICommand
{
	private readonly Action<object?> p8gelX7fZqj;

	private readonly Predicate<object?>? uJyel0gntyX;

	internal static object? WEUBwVQ9mom9uTKeXRLB;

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

	public RebarTypeManagerRelayCommand(Action<object?> execute, Predicate<object?>? predicate_1 = null)
	{
		p8gelX7fZqj = execute ?? throw new ArgumentNullException("execute");
		uJyel0gntyX = predicate_1;
	}

	public bool CanExecute(object? parameter)
	{
		return uJyel0gntyX?.Invoke(parameter) ?? true;
	}

	public void Execute(object? parameter)
	{
		p8gelX7fZqj(parameter);
	}

	internal static bool DcJBHNQ9jyDiXupU8Ya9()
	{
		return WEUBwVQ9mom9uTKeXRLB == null;
	}
}
