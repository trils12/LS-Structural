using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ObservableObject : INotifyPropertyChanged
{
	private static object? Ms6UkJhEWHs0TNbWHlUi;

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool xxB7NGhE8udW3xSw5mH9()
	{
		return Ms6UkJhEWHs0TNbWHlUi == null;
	}
}
