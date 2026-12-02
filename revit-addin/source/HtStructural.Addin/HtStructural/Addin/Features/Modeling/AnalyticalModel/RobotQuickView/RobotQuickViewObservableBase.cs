using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public class RobotQuickViewObservableBase : INotifyPropertyChanged
{
	private static object VEYfut615NLXnNeK1nqN;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OCCjFTNkthk([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected bool YeXjF3oxENc<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			OCCjFTNkthk(propertyName);
			return true;
		}
		return false;
	}

	internal static bool VduEtD61uOHOGAdVBbvs()
	{
		return VEYfut615NLXnNeK1nqN == null;
	}
}
