using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class PierDcResultItem : INotifyPropertyChanged
{
	private string RduNn3tOndx = "";

	private string coVNnZ2xZ6k = "";

	private string sklNnPK26Mu = "";

	private double nV7NnR21EbT;

	private double cZINnJl7gMj;

	private double It5NnDbALgi;

	private double RuANnbdSwBw;

	private double EFwNnv7VqkT;

	private double g9QNnBLFJje;

	private double b62NnG9hnfM;

	private string I3mNnhPqLel = "OK";

	[CompilerGenerated]
	private double gaXNnwCTP7F;

	[CompilerGenerated]
	private double Y7yNnQ3VEiW;

	[CompilerGenerated]
	private double JluNn6ZLfho;

	[CompilerGenerated]
	private string rXjNnrp1XUc;

	private static object tmvDLe6OejHaBn6k9Zxd;

	public string PierName
	{
		get
		{
			return RduNn3tOndx;
		}
		set
		{
			RduNn3tOndx = value;
			OnPropertyChanged("PierName");
		}
	}

	public string Story
	{
		get
		{
			return coVNnZ2xZ6k;
		}
		set
		{
			coVNnZ2xZ6k = value;
			OnPropertyChanged("Story");
		}
	}

	public string LoadCombo
	{
		get
		{
			return sklNnPK26Mu;
		}
		set
		{
			sklNnPK26Mu = value;
			OnPropertyChanged("LoadCombo");
		}
	}

	public double P
	{
		get
		{
			return nV7NnR21EbT;
		}
		set
		{
			nV7NnR21EbT = value;
			OnPropertyChanged("P");
		}
	}

	public double M2
	{
		get
		{
			return cZINnJl7gMj;
		}
		set
		{
			cZINnJl7gMj = value;
			OnPropertyChanged("M2");
		}
	}

	public double M3
	{
		get
		{
			return It5NnDbALgi;
		}
		set
		{
			It5NnDbALgi = value;
			OnPropertyChanged("M3");
		}
	}

	public double Nu
	{
		get
		{
			return RuANnbdSwBw;
		}
		set
		{
			RuANnbdSwBw = value;
			OnPropertyChanged("Nu");
		}
	}

	public double Mxu
	{
		get
		{
			return EFwNnv7VqkT;
		}
		set
		{
			EFwNnv7VqkT = value;
			OnPropertyChanged("Mxu");
		}
	}

	public double Myu
	{
		get
		{
			return g9QNnBLFJje;
		}
		set
		{
			g9QNnBLFJje = value;
			OnPropertyChanged("Myu");
		}
	}

	public double DCRatio
	{
		get
		{
			return b62NnG9hnfM;
		}
		set
		{
			b62NnG9hnfM = value;
			OnPropertyChanged("DCRatio");
		}
	}

	public string Status
	{
		get
		{
			return I3mNnhPqLel;
		}
		set
		{
			I3mNnhPqLel = value;
			OnPropertyChanged("Status");
			OnPropertyChanged("StatusText");
		}
	}

	public string StatusText
	{
		get
		{
			if (I3mNnhPqLel == "OK" || I3mNnhPqLel == "Đạt")
			{
				return "Đạt";
			}
			if (I3mNnhPqLel == "REVIEW")
			{
				return "Cần kiểm tra";
			}
			return "Không đạt";
		}
	}

	public double ConcreteUR
	{
		[CompilerGenerated]
		get
		{
			return gaXNnwCTP7F;
		}
		[CompilerGenerated]
		set
		{
			gaXNnwCTP7F = value;
		}
	}

	public double SteelUR
	{
		[CompilerGenerated]
		get
		{
			return Y7yNnQ3VEiW;
		}
		[CompilerGenerated]
		set
		{
			Y7yNnQ3VEiW = value;
		}
	}

	public double ShearUR
	{
		[CompilerGenerated]
		get
		{
			return JluNn6ZLfho;
		}
		[CompilerGenerated]
		set
		{
			JluNn6ZLfho = value;
		}
	}

	public string Reason
	{
		[CompilerGenerated]
		get
		{
			return rXjNnrp1XUc;
		}
		[CompilerGenerated]
		set
		{
			rXjNnrp1XUc = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool CjjMI36OlVn9gl5rDUKy()
	{
		return tmvDLe6OejHaBn6k9Zxd == null;
	}
}
