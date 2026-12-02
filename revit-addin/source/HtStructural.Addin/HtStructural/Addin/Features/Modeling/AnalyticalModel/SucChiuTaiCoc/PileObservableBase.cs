using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public abstract class PileObservableBase : INotifyPropertyChanged
{
	internal static object Dmg2nO6s3LRNfoP979mN;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected bool Jg19gEEACcY<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			OnPropertyChanged(propertyName);
			return true;
		}
		return false;
	}

	internal static bool wV81Ux6sZuIXquuXf1jg()
	{
		return Dmg2nO6s3LRNfoP979mN == null;
	}
}
