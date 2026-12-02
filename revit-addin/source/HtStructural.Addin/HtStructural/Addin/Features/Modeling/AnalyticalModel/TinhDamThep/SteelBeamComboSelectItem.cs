using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public class SteelBeamComboSelectItem : INotifyPropertyChanged
{
	private bool nhQxpiDNd1S;

	[CompilerGenerated]
	private string dROxpeZBPPp;

	private static object grl5d26PNFx3Sgl3CAkO;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return dROxpeZBPPp;
		}
		[CompilerGenerated]
		set
		{
			dROxpeZBPPp = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return nhQxpiDNd1S;
		}
		set
		{
			if (nhQxpiDNd1S != value)
			{
				nhQxpiDNd1S = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool foWgKW6Pc89f7daBU3hq()
	{
		return grl5d26PNFx3Sgl3CAkO == null;
	}
}
