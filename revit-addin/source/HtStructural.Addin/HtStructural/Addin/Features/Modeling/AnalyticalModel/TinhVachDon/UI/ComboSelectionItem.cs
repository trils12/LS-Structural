using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class ComboSelectionItem : INotifyPropertyChanged
{
	private string iGHNHIUXpg2;

	private bool bE2NHyDPx3w;

	private static object dpAZDl6ODqIsZWEWNoqG;

	public string Name
	{
		get
		{
			return iGHNHIUXpg2;
		}
		set
		{
			iGHNHIUXpg2 = value;
			otvNHfTx09t("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return bE2NHyDPx3w;
		}
		set
		{
			bE2NHyDPx3w = value;
			otvNHfTx09t("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void otvNHfTx09t([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool aP21oU6Ob3oLStp68ExN()
	{
		return dpAZDl6ODqIsZWEWNoqG == null;
	}
}
