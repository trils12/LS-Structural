using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class ThuyetMinhKetCauFloorLoadItem : INotifyPropertyChanged
{
	private string takm0tpeUhH = "";

	private double ggcm0z1YTAI = 1.2;

	private double u3Pm2VMPeHL = 2.0;

	internal static object lm4N3u6BNMhb0M5SkqQ9;

	public string KhuVuc
	{
		get
		{
			return takm0tpeUhH;
		}
		set
		{
			takm0tpeUhH = value ?? "";
			JO3m0pqUlIJ("KhuVuc");
		}
	}

	public double TinhTaiHoanThien
	{
		get
		{
			return ggcm0z1YTAI;
		}
		set
		{
			ggcm0z1YTAI = value;
			JO3m0pqUlIJ("TinhTaiHoanThien");
			JO3m0pqUlIJ("TongTinhTai");
		}
	}

	public double HoatTai
	{
		get
		{
			return u3Pm2VMPeHL;
		}
		set
		{
			u3Pm2VMPeHL = value;
			JO3m0pqUlIJ("HoatTai");
			JO3m0pqUlIJ("TongTinhTai");
		}
	}

	public double TongTinhTai => TinhTaiHoanThien * 1.1 + HoatTai * 1.2;

	public event PropertyChangedEventHandler PropertyChanged;

	protected void JO3m0pqUlIJ([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool kdYLVE6Bc1cJlRbUoYoh()
	{
		return lm4N3u6BNMhb0M5SkqQ9 == null;
	}
}
