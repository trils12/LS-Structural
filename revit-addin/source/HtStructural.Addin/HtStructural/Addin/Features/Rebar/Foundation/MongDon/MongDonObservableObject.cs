using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public class MongDonObservableObject : INotifyPropertyChanged
{
	private static object y7EKGewd0O6Zke9AjIQ9;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void CPmCanLAX3m([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool leyhtTwd2nSTxwHc9EgF()
	{
		return y7EKGewd0O6Zke9AjIQ9 == null;
	}
}
