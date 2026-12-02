using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class CapturedImageItem : INotifyPropertyChanged
{
	private string FXYmXW247o2;

	private string nehmX8yuOvi;

	private static object QHwG946vp4koZYptO2KG;

	public string TenHienThi
	{
		get
		{
			return FXYmXW247o2;
		}
		set
		{
			FXYmXW247o2 = value;
			SfLmXSAJiep("TenHienThi");
		}
	}

	public string ImagePath
	{
		get
		{
			return nehmX8yuOvi;
		}
		set
		{
			nehmX8yuOvi = value;
			SfLmXSAJiep("ImagePath");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void SfLmXSAJiep([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool ioAc6Q6vtWa5wPZJSRGK()
	{
		return QHwG946vp4koZYptO2KG == null;
	}
}
