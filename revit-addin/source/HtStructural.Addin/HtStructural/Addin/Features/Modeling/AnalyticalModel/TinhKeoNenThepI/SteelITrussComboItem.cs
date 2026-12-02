using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public sealed class SteelITrussComboItem : INotifyPropertyChanged
{
	private bool bqjMaXSNpj3;

	private string xuEMa0xlPKN = string.Empty;

	private static object ScemtKQK6HU95m1g5V7b;

	public string Name
	{
		get
		{
			return xuEMa0xlPKN;
		}
		set
		{
			xuEMa0xlPKN = value;
			Tq0MarpJp4M("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return bqjMaXSNpj3;
		}
		set
		{
			bqjMaXSNpj3 = value;
			Tq0MarpJp4M("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void Tq0MarpJp4M([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool P4TCG8QKrpwuVe0GG2GB()
	{
		return ScemtKQK6HU95m1g5V7b == null;
	}
}
