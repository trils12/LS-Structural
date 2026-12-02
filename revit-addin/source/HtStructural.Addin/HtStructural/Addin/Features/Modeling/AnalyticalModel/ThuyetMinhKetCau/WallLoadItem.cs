using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class WallLoadItem : INotifyPropertyChanged
{
	private string NRPm0oUQVQp = "";

	private double EWBm0kxgXnW = 0.2;

	private double RFkm0A9Bsod = 18.0;

	private double Ttym0Fi1ijd = 3.4;

	internal static object R2t2sB6BxPlG5nnuyWvj;

	public string LoaiTuong
	{
		get
		{
			return NRPm0oUQVQp;
		}
		set
		{
			NRPm0oUQVQp = value ?? "";
			msXm04YqTHG("LoaiTuong");
			msXm04YqTHG("TaiPhanBo");
		}
	}

	public double ChieuDay
	{
		get
		{
			return EWBm0kxgXnW;
		}
		set
		{
			EWBm0kxgXnW = value;
			msXm04YqTHG("ChieuDay");
			msXm04YqTHG("TaiPhanBo");
		}
	}

	public double GammaTuong
	{
		get
		{
			return RFkm0A9Bsod;
		}
		set
		{
			RFkm0A9Bsod = value;
			msXm04YqTHG("GammaTuong");
			msXm04YqTHG("TaiPhanBo");
		}
	}

	public double ChieuCaoTang
	{
		get
		{
			return Ttym0Fi1ijd;
		}
		set
		{
			Ttym0Fi1ijd = value;
			msXm04YqTHG("ChieuCaoTang");
			msXm04YqTHG("TaiPhanBo");
		}
	}

	public double TaiPhanBo => GammaTuong * ChieuDay * ChieuCaoTang * 0.95;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void msXm04YqTHG([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool yPftqc6BmAcQuIGWghIg()
	{
		return R2t2sB6BxPlG5nnuyWvj == null;
	}
}
