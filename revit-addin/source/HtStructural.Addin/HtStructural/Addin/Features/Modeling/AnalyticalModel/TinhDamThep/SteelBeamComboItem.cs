using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public class SteelBeamComboItem : INotifyPropertyChanged
{
	private bool HfNxYKTPoKy = true;

	private string JojxYESev97 = string.Empty;

	internal static object qOfugi6ZF9Jb3uhFUHkU;

	public string Name
	{
		get
		{
			return JojxYESev97;
		}
		set
		{
			JojxYESev97 = value;
			RguxYaFeCbu("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return HfNxYKTPoKy;
		}
		set
		{
			HfNxYKTPoKy = value;
			RguxYaFeCbu("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RguxYaFeCbu([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool R9NBBH6ZYBPmYekBu61K()
	{
		return qOfugi6ZF9Jb3uhFUHkU == null;
	}
}
