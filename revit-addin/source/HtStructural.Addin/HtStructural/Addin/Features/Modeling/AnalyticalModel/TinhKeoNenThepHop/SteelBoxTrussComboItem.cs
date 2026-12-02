using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public sealed class SteelBoxTrussComboItem : INotifyPropertyChanged
{
	private bool Gf49nSGSVrT;

	private string O9F9nW4PX5U = string.Empty;

	internal static object oWo3PCQk9El30G2NP2ib;

	public string Name
	{
		get
		{
			return O9F9nW4PX5U;
		}
		set
		{
			O9F9nW4PX5U = value;
			cDG9nyJLWkU("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return Gf49nSGSVrT;
		}
		set
		{
			Gf49nSGSVrT = value;
			cDG9nyJLWkU("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void cDG9nyJLWkU([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool KKK8bXQkxaeL8H41Rw9A()
	{
		return oWo3PCQk9El30G2NP2ib == null;
	}
}
