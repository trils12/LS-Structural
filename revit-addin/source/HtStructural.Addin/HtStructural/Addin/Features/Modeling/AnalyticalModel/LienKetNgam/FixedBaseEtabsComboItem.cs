using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseEtabsComboItem : INotifyPropertyChanged
{
	private bool S0Xx2syuiqd;

	private string r7qx2HZVMxO;

	internal static object xgh72N6m1KqhsXHrPgIf;

	public string Name
	{
		get
		{
			return r7qx2HZVMxO;
		}
		set
		{
			r7qx2HZVMxO = value;
			P7Tx2n2BT3Y("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return S0Xx2syuiqd;
		}
		set
		{
			S0Xx2syuiqd = value;
			P7Tx2n2BT3Y("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void P7Tx2n2BT3Y([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool lDXty86m7qKmUOgQEiu4()
	{
		return xgh72N6m1KqhsXHrPgIf == null;
	}
}
