using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangObservableObject : INotifyPropertyChanged
{
	private static object hgaXgTwpsskPCrx0m16k;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void xrHCEcTLJ7U([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool mYySNEwpHW2f0K5IjNMy()
	{
		return hgaXgTwpsskPCrx0m16k == null;
	}
}
