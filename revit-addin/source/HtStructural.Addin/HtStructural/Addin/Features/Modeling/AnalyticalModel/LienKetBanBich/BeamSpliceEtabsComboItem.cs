using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public class BeamSpliceEtabsComboItem : INotifyPropertyChanged
{
	private string uvnxZlGJvqK;

	private bool vY8xZMtdDtP = true;

	internal static object fosnaf6lMHggcxRxvrGK;

	public string Name
	{
		get
		{
			return uvnxZlGJvqK;
		}
		set
		{
			uvnxZlGJvqK = value;
			IrhxZe03Bft("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return vY8xZMtdDtP;
		}
		set
		{
			vY8xZMtdDtP = value;
			IrhxZe03Bft("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void IrhxZe03Bft([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool BJEKHo6l9xdVG2ebB7KY()
	{
		return fosnaf6lMHggcxRxvrGK == null;
	}
}
