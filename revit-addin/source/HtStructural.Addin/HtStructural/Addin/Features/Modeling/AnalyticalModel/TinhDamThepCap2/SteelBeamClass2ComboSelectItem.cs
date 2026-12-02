using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public class SteelBeamClass2ComboSelectItem : INotifyPropertyChanged
{
	private bool B8dxAl4hZNn;

	[CompilerGenerated]
	private string KvdxAMcujRj;

	private static object HUfoAq6ZsRVsgAfdHyF4;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return KvdxAMcujRj;
		}
		[CompilerGenerated]
		set
		{
			KvdxAMcujRj = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return B8dxAl4hZNn;
		}
		set
		{
			if (B8dxAl4hZNn != value)
			{
				B8dxAl4hZNn = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool wZHKfN6ZHLRf5wAugDl6()
	{
		return HUfoAq6ZsRVsgAfdHyF4 == null;
	}
}
