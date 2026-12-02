using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public sealed class SteelPipeTrussComboItem : INotifyPropertyChanged
{
	private bool gDaMtiI6ube;

	private string I3WMtemjMVr = string.Empty;

	private static object cAbfvbQocAAUnSqGOlqy;

	public string Name
	{
		get
		{
			return I3WMtemjMVr;
		}
		set
		{
			I3WMtemjMVr = value;
			XgSMtCoECld("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return gDaMtiI6ube;
		}
		set
		{
			gDaMtiI6ube = value;
			XgSMtCoECld("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void XgSMtCoECld([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool aUFUpZQoTpWVjadaOSmC()
	{
		return cAbfvbQocAAUnSqGOlqy == null;
	}
}
