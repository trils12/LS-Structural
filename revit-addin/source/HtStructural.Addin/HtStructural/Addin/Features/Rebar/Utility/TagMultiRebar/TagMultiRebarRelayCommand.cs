using System;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Utility.TagMultiRebar;

public class TagMultiRebarRelayCommand : ICommand
{
	private readonly Action<object> SocUVYMesMJ;

	private readonly Predicate<object> bn3UVd4KYph;

	private static object BCtJfAwcWROqK68ToChu;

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

	public TagMultiRebarRelayCommand(Action<object> action_1, Predicate<object> predicate_1 = null)
	{
		SocUVYMesMJ = action_1;
		bn3UVd4KYph = predicate_1;
	}

	public bool CanExecute(object parameter)
	{
		return bn3UVd4KYph?.Invoke(parameter) ?? true;
	}

	public void Execute(object parameter)
	{
		SocUVYMesMJ(parameter);
	}

	internal static bool ja6YfRwc8LaWxEysfaly()
	{
		return BCtJfAwcWROqK68ToChu == null;
	}
}
