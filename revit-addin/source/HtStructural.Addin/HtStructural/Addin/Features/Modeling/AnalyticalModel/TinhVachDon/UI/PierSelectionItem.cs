using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class PierSelectionItem : INotifyPropertyChanged
{
	private string xZQNHr29LMb;

	private bool gmTNHX00QZk;

	internal static object TDrtnI6OP5yLuNuPBabx;

	public string Name
	{
		get
		{
			return xZQNHr29LMb;
		}
		set
		{
			xZQNHr29LMb = value;
			DtjNH6uf8MI("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return gmTNHX00QZk;
		}
		set
		{
			gmTNHX00QZk = value;
			DtjNH6uf8MI("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void DtjNH6uf8MI([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool rlCNif6OR6iosV9e2Rxv()
	{
		return TDrtnI6OP5yLuNuPBabx == null;
	}
}
