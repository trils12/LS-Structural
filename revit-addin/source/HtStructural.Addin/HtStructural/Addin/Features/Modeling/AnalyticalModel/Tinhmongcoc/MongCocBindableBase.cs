using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public abstract class MongCocBindableBase : INotifyPropertyChanged
{
	internal static object F6bluJ6H4bU3akXoXlB2;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected bool LWC9A8iJWmY<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			OnPropertyChanged(propertyName);
			return true;
		}
		return false;
	}

	internal static bool BnBroA6HoMfiUmsNYwxP()
	{
		return F6bluJ6H4bU3akXoXlB2 == null;
	}
}
