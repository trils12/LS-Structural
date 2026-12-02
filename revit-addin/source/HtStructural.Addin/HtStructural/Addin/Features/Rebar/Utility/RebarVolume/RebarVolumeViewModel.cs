using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarVolume;

public class RebarVolumeViewModel : INotifyPropertyChanged
{
	private string ktWeUoTBqFL = "HT_RebarVolume";

	private bool HMReUkTv1ws = true;

	private bool iwHeUAcHbW0 = true;

	private bool hnFeUFsp2GE = true;

	private bool pUfeUY3QMhj = true;

	private bool pGaeUdOueRr = true;

	private string aRReUp8nGlX;

	internal static object kKfVNrQMV8SVv38Q5cu9;

	public string ParameterName
	{
		get
		{
			return ktWeUoTBqFL;
		}
		set
		{
			ktWeUoTBqFL = value;
			OnPropertyChanged("ParameterName");
		}
	}

	public bool IncludeColumns
	{
		get
		{
			return HMReUkTv1ws;
		}
		set
		{
			HMReUkTv1ws = value;
			OnPropertyChanged("IncludeColumns");
		}
	}

	public bool IncludeFraming
	{
		get
		{
			return iwHeUAcHbW0;
		}
		set
		{
			iwHeUAcHbW0 = value;
			OnPropertyChanged("IncludeFraming");
		}
	}

	public bool IncludeFoundations
	{
		get
		{
			return hnFeUFsp2GE;
		}
		set
		{
			hnFeUFsp2GE = value;
			OnPropertyChanged("IncludeFoundations");
		}
	}

	public bool IncludeFloors
	{
		get
		{
			return pUfeUY3QMhj;
		}
		set
		{
			pUfeUY3QMhj = value;
			OnPropertyChanged("IncludeFloors");
		}
	}

	public bool IncludeWalls
	{
		get
		{
			return pGaeUdOueRr;
		}
		set
		{
			pGaeUdOueRr = value;
			OnPropertyChanged("IncludeWalls");
		}
	}

	public string StatusMessage
	{
		get
		{
			return aRReUp8nGlX;
		}
		set
		{
			aRReUp8nGlX = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool XQB982QMnWlSrY0fZexv()
	{
		return kKfVNrQMV8SVv38Q5cu9 == null;
	}
}
