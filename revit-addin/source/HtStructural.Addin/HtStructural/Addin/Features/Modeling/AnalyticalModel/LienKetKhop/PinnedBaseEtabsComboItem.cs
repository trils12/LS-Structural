using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseEtabsComboItem : INotifyPropertyChanged
{
	private bool wQSxSzsY6nl;

	private string e3uxWVw5xe2;

	internal static object Jk5Zvn6Nc6QyjDcx4J6N;

	public string Name
	{
		get
		{
			return e3uxWVw5xe2;
		}
		set
		{
			e3uxWVw5xe2 = value;
			GMOxStiy5g1("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return wQSxSzsY6nl;
		}
		set
		{
			wQSxSzsY6nl = value;
			GMOxStiy5g1("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void GMOxStiy5g1([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool QqCKdg6NTTV4JlnQokeE()
	{
		return Jk5Zvn6Nc6QyjDcx4J6N == null;
	}
}
