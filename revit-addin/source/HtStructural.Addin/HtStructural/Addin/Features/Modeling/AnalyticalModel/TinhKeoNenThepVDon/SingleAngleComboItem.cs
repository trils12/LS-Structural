using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public sealed class SingleAngleComboItem : INotifyPropertyChanged
{
	private bool edxMo9fmgJb;

	private string pNxMoxYLPC8 = string.Empty;

	private static object xv8vgkQEBdF5qvo9roKu;

	public string Name
	{
		get
		{
			return pNxMoxYLPC8;
		}
		set
		{
			pNxMoxYLPC8 = value;
			gSDMoMBimL5("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return edxMo9fmgJb;
		}
		set
		{
			edxMo9fmgJb = value;
			gSDMoMBimL5("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void gSDMoMBimL5([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool jjGjCLQEGukD5OsEVCL5()
	{
		return xv8vgkQEBdF5qvo9roKu == null;
	}
}
