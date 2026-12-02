using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class LoadsSectionData : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly ObservableCollection<WallLoadItem> iuNm0WbhhWY = new ObservableCollection<WallLoadItem>
	{
		new WallLoadItem
		{
			LoaiTuong = "Tường gạch 200mm",
			ChieuDay = 0.2,
			GammaTuong = 18.0,
			ChieuCaoTang = 3.4
		},
		new WallLoadItem
		{
			LoaiTuong = "Tường gạch 100mm",
			ChieuDay = 0.1,
			GammaTuong = 18.0,
			ChieuCaoTang = 3.4
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<ThuyetMinhKetCauFloorLoadItem> rcxm08rFaUg = new ObservableCollection<ThuyetMinhKetCauFloorLoadItem>
	{
		new ThuyetMinhKetCauFloorLoadItem
		{
			KhuVuc = "Sàn văn phòng",
			TinhTaiHoanThien = 1.5,
			HoatTai = 2.0
		},
		new ThuyetMinhKetCauFloorLoadItem
		{
			KhuVuc = "Sàn nhà ở",
			TinhTaiHoanThien = 1.2,
			HoatTai = 1.5
		},
		new ThuyetMinhKetCauFloorLoadItem
		{
			KhuVuc = "Sàn mái",
			TinhTaiHoanThien = 2.0,
			HoatTai = 0.75
		},
		new ThuyetMinhKetCauFloorLoadItem
		{
			KhuVuc = "Sàn hành lang",
			TinhTaiHoanThien = 1.2,
			HoatTai = 3.0
		}
	};

	private int ajPm05b8FKa = 2;

	private string elim0uZtPD8 = "B";

	private double UlBm01LVdVo = 30.0;

	[CompilerGenerated]
	private double R0dm07dku1L = 0.8;

	[CompilerGenerated]
	private double wnwm0O0A8QE = -0.5;

	[CompilerGenerated]
	private readonly ObservableCollection<WindPressureResult> UZIm0qM3Ynw = new ObservableCollection<WindPressureResult>();

	private bool QsNm0gKbfrW;

	private LoadComboData rxgm0a6XI0N;

	internal static object lCETXT6BlHb6e6SsqFEv;

	public ObservableCollection<WallLoadItem> DanhSachTaiTuong
	{
		[CompilerGenerated]
		get
		{
			return iuNm0WbhhWY;
		}
	}

	public ObservableCollection<ThuyetMinhKetCauFloorLoadItem> DanhSachTaiSan
	{
		[CompilerGenerated]
		get
		{
			return rcxm08rFaUg;
		}
	}

	public int VungGio
	{
		get
		{
			return ajPm05b8FKa;
		}
		set
		{
			ajPm05b8FKa = ((value < 1) ? 1 : ((value > 4) ? 4 : value));
			hGHm0SALIRo("VungGio");
			hGHm0SALIRo("W0");
		}
	}

	public double W0 => ajPm05b8FKa switch
	{
		4 => 1.55, 
		1 => 0.55, 
		2 => 0.83, 
		3 => 1.1, 
		_ => 0.83, 
	};

	public string DangDiaChinh
	{
		get
		{
			return elim0uZtPD8;
		}
		set
		{
			elim0uZtPD8 = value ?? "B";
			hGHm0SALIRo("DangDiaChinh");
		}
	}

	public double ChieuCaoCongTrinh
	{
		get
		{
			return UlBm01LVdVo;
		}
		set
		{
			UlBm01LVdVo = ((value >= 0.0) ? value : 0.0);
			hGHm0SALIRo("ChieuCaoCongTrinh");
		}
	}

	public double Cd
	{
		[CompilerGenerated]
		get
		{
			return R0dm07dku1L;
		}
		[CompilerGenerated]
		set
		{
			R0dm07dku1L = value;
		}
	}

	public double Ce
	{
		[CompilerGenerated]
		get
		{
			return wnwm0O0A8QE;
		}
		[CompilerGenerated]
		set
		{
			wnwm0O0A8QE = value;
		}
	}

	public ObservableCollection<WindPressureResult> KetQuaGio
	{
		[CompilerGenerated]
		get
		{
			return UZIm0qM3Ynw;
		}
	}

	public bool CoTaiDongDat
	{
		get
		{
			return QsNm0gKbfrW;
		}
		set
		{
			QsNm0gKbfrW = value;
			hGHm0SALIRo("CoTaiDongDat");
		}
	}

	public LoadComboData ComboData
	{
		get
		{
			return rxgm0a6XI0N;
		}
		set
		{
			rxgm0a6XI0N = value;
			hGHm0SALIRo("ComboData");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void hGHm0SALIRo([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool xXjvip6BM5EMHJIvEPTA()
	{
		return lCETXT6BlHb6e6SsqFEv == null;
	}
}
