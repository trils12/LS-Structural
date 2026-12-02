using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public abstract class PolylineBeamObservableBase : INotifyPropertyChanged
{
	private static object T7Ql5YQmbpAPWnLVVY5n;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void M7CeJsXiY0d([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool IrVLNTQmv2HBpGVXk7GV()
	{
		return T7Ql5YQmbpAPWnLVVY5n == null;
	}
}
