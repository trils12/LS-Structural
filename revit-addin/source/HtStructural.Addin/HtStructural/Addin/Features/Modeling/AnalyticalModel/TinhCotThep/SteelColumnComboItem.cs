using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

public sealed class SteelColumnComboItem : INotifyPropertyChanged
{
	private bool RCUxNvvIEOC;

	private string paoxNB2jJ95;

	private static object Og6s0e6eRoL0pYV8Ygfn;

	public string Name
	{
		get
		{
			return paoxNB2jJ95;
		}
		set
		{
			paoxNB2jJ95 = value;
			LEbxNbLvtHY("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return RCUxNvvIEOC;
		}
		set
		{
			RCUxNvvIEOC = value;
			LEbxNbLvtHY("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void LEbxNbLvtHY([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool Jk3Buj6eJAIacpo0TPjt()
	{
		return Og6s0e6eRoL0pYV8Ygfn == null;
	}
}
