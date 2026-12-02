using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class MaterialMappingItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string qBtjJSJIF0e;

	[CompilerGenerated]
	private string cpfjJWr2NcJ;

	[CompilerGenerated]
	private string n95jJ81a95i;

	[CompilerGenerated]
	private bool S4SjJ5wUa8q;

	private string PRUjJuPelQT;

	private static object YTRf0Q6f0UtQUhFHuijK;

	public string RevitMaterialName
	{
		[CompilerGenerated]
		get
		{
			return qBtjJSJIF0e;
		}
		[CompilerGenerated]
		set
		{
			qBtjJSJIF0e = value;
		}
	}

	public string RevitMaterialType
	{
		[CompilerGenerated]
		get
		{
			return cpfjJWr2NcJ;
		}
		[CompilerGenerated]
		set
		{
			cpfjJWr2NcJ = value;
		}
	}

	public string UsedBySections
	{
		[CompilerGenerated]
		get
		{
			return n95jJ81a95i;
		}
		[CompilerGenerated]
		set
		{
			n95jJ81a95i = value;
		}
	}

	public bool IsMissingInRevit
	{
		[CompilerGenerated]
		get
		{
			return S4SjJ5wUa8q;
		}
		[CompilerGenerated]
		set
		{
			S4SjJ5wUa8q = value;
		}
	}

	public string StatusText
	{
		get
		{
			if (IsMissingInRevit)
			{
				return "CHƯA GÁN VL";
			}
			return "OK";
		}
	}

	public string EtabsMaterialName
	{
		get
		{
			return PRUjJuPelQT;
		}
		set
		{
			PRUjJuPelQT = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("EtabsMaterialName"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool F99atm6f2Ta1VTK3Y2nB()
	{
		return YTRf0Q6f0UtQUhFHuijK == null;
	}
}
