using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentEtabsComboItem : INotifyPropertyChanged
{
	private bool oZnxwbZNMDr = true;

	private string nYIxwvqxhXB;

	private static object AoFCYn6xM47YVomuxUOI;

	public string Name
	{
		get
		{
			return nYIxwvqxhXB;
		}
		set
		{
			nYIxwvqxhXB = value;
			rCJxwD4jnIx("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return oZnxwbZNMDr;
		}
		set
		{
			oZnxwbZNMDr = value;
			rCJxwD4jnIx("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void rCJxwD4jnIx([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool AZqj116x9v7LMfgpKWCc()
	{
		return AoFCYn6xM47YVomuxUOI == null;
	}
}
