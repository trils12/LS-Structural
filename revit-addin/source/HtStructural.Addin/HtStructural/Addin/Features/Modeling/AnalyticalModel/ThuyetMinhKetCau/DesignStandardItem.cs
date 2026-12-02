using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class DesignStandardItem : INotifyPropertyChanged
{
	private bool dGgmXV8OqjZ;

	[CompilerGenerated]
	private string PPRmXnH3nrJ;

	[CompilerGenerated]
	private string zrrmXsAkZFm;

	internal static object EdvmVE6v8WBjd2S3Ss1l;

	public bool IsSelected
	{
		get
		{
			return dGgmXV8OqjZ;
		}
		set
		{
			dGgmXV8OqjZ = value;
			ebnmrzAPscO("IsSelected");
		}
	}

	public string MaTieuChuan
	{
		[CompilerGenerated]
		get
		{
			return PPRmXnH3nrJ;
		}
		[CompilerGenerated]
		set
		{
			PPRmXnH3nrJ = value;
		}
	}

	public string TenTieuChuan
	{
		[CompilerGenerated]
		get
		{
			return zrrmXsAkZFm;
		}
		[CompilerGenerated]
		set
		{
			zrrmXsAkZFm = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ebnmrzAPscO([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool HHKo1P6v5rpmEHHH865X()
	{
		return EdvmVE6v8WBjd2S3Ss1l == null;
	}
}
