using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class PierForceInputItem : INotifyPropertyChanged
{
	private bool kasNns0cFLn = true;

	private string vHnNnHjNLuP = "W1";

	private string yO6NnUOQ9DX = "Tầng 1";

	private string oFpNnL5mnIv = "COMB1";

	private double WxENnCNoLyx = -1000.0;

	private double LcgNnibOKKV = 150.0;

	private double Y8GNnesMWZ9 = 300.0;

	private double pXHNnlKJALr = 50.0;

	private double oFGNnMsp0Nj = 100.0;

	private double FolNn9W0B8N = 10.0;

	private double AMXNnxqBIIk;

	private double b26Nnmsrqkl;

	[CompilerGenerated]
	private string gpANnjNKqLH = "";

	[CompilerGenerated]
	private string tYbNnNlKbgQ = "Nhập tay: N nén âm, Mx = M3, My = M2; kN, kN·m.";

	private static object sMMrcp6OLMjB5CsYRVmm;

	public bool IsChecked
	{
		get
		{
			return kasNns0cFLn;
		}
		set
		{
			kasNns0cFLn = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string PierName
	{
		get
		{
			return vHnNnHjNLuP;
		}
		set
		{
			vHnNnHjNLuP = value;
			OnPropertyChanged("PierName");
		}
	}

	public string Story
	{
		get
		{
			return yO6NnUOQ9DX;
		}
		set
		{
			yO6NnUOQ9DX = value;
			OnPropertyChanged("Story");
		}
	}

	public string LoadCombo
	{
		get
		{
			return oFpNnL5mnIv;
		}
		set
		{
			oFpNnL5mnIv = value;
			OnPropertyChanged("LoadCombo");
		}
	}

	public string Location
	{
		[CompilerGenerated]
		get
		{
			return gpANnjNKqLH;
		}
		[CompilerGenerated]
		set
		{
			gpANnjNKqLH = value;
		}
	}

	public string SourceConvention
	{
		[CompilerGenerated]
		get
		{
			return tYbNnNlKbgQ;
		}
		[CompilerGenerated]
		set
		{
			tYbNnNlKbgQ = value;
		}
	}

	public double P
	{
		get
		{
			return WxENnCNoLyx;
		}
		set
		{
			WxENnCNoLyx = value;
			OnPropertyChanged("P");
		}
	}

	public double M2
	{
		get
		{
			return LcgNnibOKKV;
		}
		set
		{
			LcgNnibOKKV = value;
			OnPropertyChanged("M2");
		}
	}

	public double M3
	{
		get
		{
			return Y8GNnesMWZ9;
		}
		set
		{
			Y8GNnesMWZ9 = value;
			OnPropertyChanged("M3");
		}
	}

	public double V2
	{
		get
		{
			return pXHNnlKJALr;
		}
		set
		{
			pXHNnlKJALr = value;
			OnPropertyChanged("V2");
		}
	}

	public double V3
	{
		get
		{
			return oFGNnMsp0Nj;
		}
		set
		{
			oFGNnMsp0Nj = value;
			OnPropertyChanged("V3");
		}
	}

	public double T
	{
		get
		{
			return FolNn9W0B8N;
		}
		set
		{
			FolNn9W0B8N = value;
			OnPropertyChanged("T");
		}
	}

	public double VInPlane
	{
		get
		{
			return AMXNnxqBIIk;
		}
		set
		{
			AMXNnxqBIIk = value;
			OnPropertyChanged("VInPlane");
		}
	}

	public double VOutPlane
	{
		get
		{
			return b26Nnmsrqkl;
		}
		set
		{
			b26Nnmsrqkl = value;
			OnPropertyChanged("VOutPlane");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool YfPPxD6OCVX1XwCUiSYf()
	{
		return sMMrcp6OLMjB5CsYRVmm == null;
	}
}
