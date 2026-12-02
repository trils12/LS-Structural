using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public class SteelChannelBeamComboItem : INotifyPropertyChanged
{
	private bool vGFxq9LeXZT = true;

	private string LaDxqxm6BiN = string.Empty;

	private static object WI4Xpw6TH5PPCFr6JPwF;

	public string Name
	{
		get
		{
			return LaDxqxm6BiN;
		}
		set
		{
			LaDxqxm6BiN = value;
			OrxxqMhiqO2("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return vGFxq9LeXZT;
		}
		set
		{
			vGFxq9LeXZT = value;
			OrxxqMhiqO2("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OrxxqMhiqO2([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool IpVhlC6TUhV9wIbhka2G()
	{
		return WI4Xpw6TH5PPCFr6JPwF == null;
	}
}
