using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class SeismicObservableBase : INotifyPropertyChanged
{
	internal static object fApR8M6KHAERCbrJSjLg;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void N2ANjgoa0ni([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	protected bool Set<T>(ref T field, T value, [CallerMemberName] string name = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			N2ANjgoa0ni(name);
			return true;
		}
		return false;
	}

	internal static bool DFGby46KUhHaU0VsLBWh()
	{
		return fApR8M6KHAERCbrJSjLg == null;
	}
}
